import { BrowserRouter, Route, Routes } from 'react-router'
import { AuthDialog } from '@/features/auth/components/AuthDialog'
import HomePage from './pages/home/HomePage'
import ConfirmEmailPage from './pages/confirm-email/ConfirmEmailPage'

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
