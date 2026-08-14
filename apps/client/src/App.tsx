import { BrowserRouter, Route, Routes } from 'react-router'
import HomePage from './pages/HomePage'
import LoginPage from './pages/LoginPage'

function App() {
  return (
  <BrowserRouter>
    <Routes>
      <Route
        index
        element={<HomePage  />}
      /> 
      <Route
        path='/login'
        element={<LoginPage  />}
      /> 
    </Routes>
  </BrowserRouter>
  )
}

export default App
