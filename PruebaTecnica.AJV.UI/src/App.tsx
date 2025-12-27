import { useState } from 'react'
import './App.css'
import { Navigate, Route, Routes } from 'react-router-dom'
import { AreaPage } from './pages/AreaPage'
import { LogInPage } from './pages/LogInPage'
import { RequireAuthentication } from './features/authentication/requireAuthentication'

function App() {
  const [count, setCount] = useState(0)

  return (
    <Routes>
      <Route path='/logIn' element={<LogInPage />} />
      <Route path='/areas' element={<RequireAuthentication><AreaPage /></RequireAuthentication>} />
    </Routes>
  )
}

export default App
