import { BrowserRouter, Route, Routes } from 'react-router'
import { AuthDialog } from './components/auth/AuthDialog'
import HomePage from './pages/HomePage'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route
          index
          element={<HomePage />}
        />
      </Routes>

      <AuthDialog />
    </BrowserRouter>
  )
}

export default App
