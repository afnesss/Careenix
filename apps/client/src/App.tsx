import { BrowserRouter, Route, Routes } from 'react-router'
import { AuthDialog } from '@/features/auth/components/AuthDialog'
import HomePage from './pages/home/HomePage'
import ConfirmEmailPage from './pages/confirm-email/ConfirmEmailPage'
import ResetPasswordPage from './pages/reset-password/ResetPasswordPage'
import UiPreviewPage from './pages/ui-preview/UiPreviewPage'
import { ProtectedRoute } from '@/features/auth/components/ProtectedRoute'
import SearchRedesignPage from './pages/search-redesign/SearchRedesignPage'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route index element={<HomePage />} />
        <Route path="/confirm-email" element={<ConfirmEmailPage />} />
        <Route path="/reset-password" element={<ResetPasswordPage />} />
        <Route path="/ui-preview" element={<UiPreviewPage />} />

        <Route element={<ProtectedRoute />}>

          <Route path="/search-redesign" element={<SearchRedesignPage />} />
        </Route>
      </Routes>

      <AuthDialog />
    </BrowserRouter>
  )
}

export default App
