import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import StoreRouter from './components/StoreRouter.jsx'

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <StoreRouter />
  </StrictMode>,
)
