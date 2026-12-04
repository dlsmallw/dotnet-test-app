import Versions from './components/Versions'
import electronLogo from './assets/electron.svg'
import { useEffect, useState } from 'react'

function App(): React.JSX.Element {
  const [data, setData] = useState<unknown>(null)
  const [backendBin, setBackendBin] = useState<string | null>(null)

  const ipcHandle = (): void => window.electron.ipcRenderer.send('ping')

  useEffect(() => {
    window.electron.ipcRenderer.on('pong', (_event, res) => {
      console.log(res)
      setData(JSON.parse(res))
    })

    window.electron.ipcRenderer.on('backend-bin', (_event, res) => {
      console.log('Backend binary path:', res)
      setBackendBin(res)
    })
  }, [])

  return (
    <>
      {backendBin && (
        <div className="backend-bin">
          Backend binary path: <code>{backendBin}</code>
        </div>
      )}
      <img alt="logo" className="logo" src={electronLogo} />
      <div className="creator">Powered by electron-vite</div>
      <div className="text">
        Build an Electron app with <span className="react">React</span>
        &nbsp;and <span className="ts">TypeScript</span>
      </div>
      <p className="tip">
        Please try pressing <code>F12</code> to open the devTool
      </p>
      <div className="actions">
        <div className="action">
          <a href="https://electron-vite.org/" target="_blank" rel="noreferrer">
            Documentation
          </a>
        </div>
        <div className="action">
          <a target="_blank" rel="noreferrer" onClick={ipcHandle}>
            Send IPC
          </a>
        </div>
      </div>
      <div className="data">{data != null ? <pre>{JSON.stringify(data, null, 2)}</pre> : null}</div>
      <Versions></Versions>

    </>
  )
}

export default App
