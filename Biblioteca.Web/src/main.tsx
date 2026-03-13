import React from 'react'
import ReactDOM from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom'
import App from './App'
import { BibliotecaProvider } from './contexts/BibliotecaContext'

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <BibliotecaProvider>
      <BrowserRouter>
        <App />
      </BrowserRouter>
    </BibliotecaProvider>
  </React.StrictMode>,
)
