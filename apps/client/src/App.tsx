import { BrowserRouter, Route, Routes } from 'react-router'
import { AuthDialog } from '@/features/auth/components/AuthDialog'
import HomePage from './pages/home/HomePage'
import ConfirmEmailPage from './pages/confirm-email/ConfirmEmailPage'
import ResetPasswordPage from './pages/reset-password/ResetPasswordPage'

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
        <Route
          path='/reset-password'
          element={<ResetPasswordPage />}
        />
      </Routes>

      <AuthDialog />
    </BrowserRouter>
  )
}

export default App
