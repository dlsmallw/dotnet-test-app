import { app, shell, BrowserWindow, ipcMain } from 'electron'
import { join } from 'path'
import { electronApp, optimizer, is } from '@electron-toolkit/utils'
import icon from '../../resources/icon.png?asset'

import { spawn, ChildProcess } from 'child_process'

// eslint-disable-next-line @typescript-eslint/no-unused-vars
let backendProcess: ChildProcess | null = null
let apiPort: number | null = null
let bin: string = ''

// eslint-disable-next-line @typescript-eslint/explicit-function-return-type
async function startExternalBackend(): Promise<number> {
  return new Promise((resolve, reject) => {
    if (is.dev) {
      // Development: run script directly
      backendProcess = spawn('dotnet', ['run', '--project', 'backend/AppBackend/TestAPI'], {
        stdio: ['ignore', 'pipe', 'pipe']
      })
    } else {
      // Production: run bundled binary from resourcesPath
      const binPath = join(process.resourcesPath, 'backend', 'TestAPI.exe')
      bin = binPath
      backendProcess = spawn(binPath, {
        stdio: ['ignore', 'pipe', 'pipe']
      })
    }

    backendProcess.stdout?.on('data', (data: Buffer) => {
      const lines = data.toString().split(/\r?\n/)
      for (const line of lines) {
        if (line.startsWith('ELECTRON_PORT:')) {
          const port = parseInt(line.split(':')[1], 10)
          apiPort = port
          console.log(`API Port: ${apiPort}`)
          resolve(port)
        }
      }
    })

    backendProcess.stderr?.on('data', (data) => {
      console.error(`Backend Error: ${data}`)
    })

    backendProcess.on('error', (err) => reject(err))
  })
}

// eslint-disable-next-line @typescript-eslint/explicit-function-return-type
function stopExternalBackend() {
  if (backendProcess) {
    backendProcess.kill()
    backendProcess = null
  }
}

function createWindow(): void {
  // Create the browser window.
  const mainWindow = new BrowserWindow({
    width: 900,
    height: 670,
    show: false,
    autoHideMenuBar: true,
    ...(process.platform === 'linux' ? { icon } : {}),
    webPreferences: {
      preload: join(__dirname, '../preload/index.js'),
      sandbox: false
    }
  })

  mainWindow.on('ready-to-show', () => {
    mainWindow.show()
    mainWindow.webContents.send('backend-bin', bin)
  })

  mainWindow.webContents.setWindowOpenHandler((details) => {
    shell.openExternal(details.url)
    return { action: 'deny' }
  })

  // HMR for renderer base on electron-vite cli.
  // Load the remote URL for development or the local html file for production.
  if (is.dev && process.env['ELECTRON_RENDERER_URL']) {
    mainWindow.loadURL(process.env['ELECTRON_RENDERER_URL'])
  } else {
    mainWindow.loadFile(join(__dirname, '../renderer/index.html'))
  }
}

// This method will be called when Electron has finished
// initialization and is ready to create browser windows.
// Some APIs can only be used after this event occurs.
app.whenReady().then(() => {
  // Set app user model id for windows
  electronApp.setAppUserModelId('com.electron')

  // Default open or close DevTools by F12 in development
  // and ignore CommandOrControl + R in production.
  // see https://github.com/alex8088/electron-toolkit/tree/master/packages/utils
  app.on('browser-window-created', (_, window) => {
    optimizer.watchWindowShortcuts(window)
  })

  // IPC test
  ipcMain.on('ping', async (event) => {
    const res = await fetch(`http://localhost:${apiPort}/weatherforecast/`)
    const data = await res.json()
    event.reply('pong', JSON.stringify(data))
  })

  startExternalBackend()
  createWindow()

  app.on('activate', function () {
    // On macOS it's common to re-create a window in the app when the
    // dock icon is clicked and there are no other windows open.
    if (BrowserWindow.getAllWindows().length === 0) createWindow()
  })
  app.on('before-quit', () => {
    stopExternalBackend()
  })
})

// Quit when all windows are closed, except on macOS. There, it's common
// for applications and their menu bar to stay active until the user quits
// explicitly with Cmd + Q.
app.on('window-all-closed', () => {
  if (process.platform !== 'darwin') {
    app.quit()
  }
})

// In this file you can include the rest of your app's specific main process
// code. You can also put them in separate files and require them here.
