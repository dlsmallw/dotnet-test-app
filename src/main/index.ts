import { app, shell, BrowserWindow, ipcMain } from 'electron'
import { join } from 'path'
import { electronApp, optimizer, is } from '@electron-toolkit/utils'
import icon from '../../resources/icon.png?asset'

import { spawn, ChildProcess } from 'child_process'

let coreAPIProcess: ChildProcess | null = null
let coreAPIPort: number | null = null
let coreAPIBin: string = ''

let oauthAPIProcess: ChildProcess | null = null
let oauthAPIPort: number | null = null
let oauthAPIBin: string = ''

// let backendProcess: ChildProcess | null = null
// let apiPort: number | null = null
// let bin: string = ''

async function startExternalBackend(): Promise<number> {
  return new Promise((resolve, reject) => {
    if (is.dev) {
      // Development: run script directly
      coreAPIProcess = spawn('dotnet', ['run', '--project', 'backend/CoreAPI'], {
        stdio: ['ignore', 'pipe', 'pipe']
      })

      oauthAPIProcess = spawn('dotnet', ['run', '--project', 'backend/OAuthAPI'], {
        stdio: ['ignore', 'pipe', 'pipe']
      })
    } else {
      // Production: run bundled binary from resourcesPath
      coreAPIBin = join(process.resourcesPath, 'backend/coreapi', 'CoreAPI.exe')
      oauthAPIBin = join(process.resourcesPath, 'backend/oauthapi', 'OAuthAPI.exe')

      coreAPIProcess = spawn(coreAPIBin, {
        stdio: ['ignore', 'pipe', 'pipe']
      })
      oauthAPIProcess = spawn(oauthAPIBin, {
        stdio: ['ignore', 'pipe', 'pipe']
      })
    }

    coreAPIProcess.stdout?.on('data', (data: Buffer) => {
      const lines = data.toString().split(/\r?\n/)
      for (const line of lines) {
        if (line.startsWith('ELECTRON_CORE_API_PORT:')) {
          const port = parseInt(line.split(':')[1], 10)
          coreAPIPort = port
          console.log(`CoreAPI Port: ${coreAPIPort}`)
          resolve(port)
        }
      }
    })

    oauthAPIProcess.stdout?.on('data', (data: Buffer) => {
      const lines = data.toString().split(/\r?\n/)
      for (const line of lines) {
        if (line.startsWith('ELECTRON_OAUTH_API_PORT:')) {
          const port = parseInt(line.split(':')[1], 10)
          oauthAPIPort = port
          console.log(`OAuthAPI Port: ${oauthAPIPort}`)
          resolve(port)
        }
      }
    })

    coreAPIProcess.stderr?.on('data', (data) => {
      console.error(`Backend Error: ${data}`)
    })

    oauthAPIProcess.stderr?.on('data', (data) => {
      console.error(`OAuth Backend Error: ${data}`)
    })

    coreAPIProcess.on('error', (err) => reject(err))
    oauthAPIProcess.on('error', (err) => reject(err))
  })
}

// eslint-disable-next-line @typescript-eslint/explicit-function-return-type
function stopExternalBackend() {
  if (coreAPIProcess) {
    coreAPIProcess.kill()
    coreAPIProcess = null
  }
  if (oauthAPIProcess) {
    oauthAPIProcess.kill()
    oauthAPIProcess = null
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
    mainWindow.webContents.send('backend-bin', coreAPIBin)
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
    const res1 = await fetch(`http://localhost:${coreAPIPort}/health`)
    const res2 = await fetch(`http://localhost:${oauthAPIPort}/health`)
    const data1 = await res1.json()
    const data2 = await res2.json()
    event.reply('pong', JSON.stringify({ core: data1, oauth: data2 }))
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
