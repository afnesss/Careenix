import { BrowserRouter, Route, Routes } from 'react-router'
import { AuthDialog } from './components/auth/AuthDialog'
import HomePage from './pages/HomePage'
import ConfirmEmailPage from './pages/ConfirmEmailPage'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route
          index
          element={<HomePage />}
        />
        <Route
          path='/confirm-email'
          element={<ConfirmEmailPage />}
        />
      </Routes>

      <AuthDialog />
    </BrowserRouter>
  )
}

export default App
