import { createBrowserRouter, Outlet, RouterProvider } from 'react-router'
import { AuthDialog } from '@/features/auth/components/AuthDialog'
import HomePage from './pages/home/HomePage'
import ConfirmEmailPage from './pages/confirm-email/ConfirmEmailPage'
import ResetPasswordPage from './pages/reset-password/ResetPasswordPage'
import UiPreviewPage from './pages/ui-preview/UiPreviewPage'
import { ProtectedRoute } from '@/features/auth/components/ProtectedRoute'
import SearchJobsPage from './pages/search-redesign/SearchJobsPage'
import NotFoundPage from './pages/not-found/NotFoundPage'
import CvListPage from './pages/cv/CvListPage'
import CvEditorPage from './pages/cv/CvEditorPage'
import { TooltipProvider } from '@/shared/ui/tooltip'

function RootLayout() {
  return (
    <TooltipProvider>
      <Outlet />
      <AuthDialog />
    </TooltipProvider>
  )
}

const router = createBrowserRouter([
  {
    element: <RootLayout />,
    children: [
      { index: true, element: <HomePage /> },
      { path: '/confirm-email', element: <ConfirmEmailPage /> },
      { path: '/reset-password', element: <ResetPasswordPage /> },
      { path: '/ui-preview', element: <UiPreviewPage /> },
      {
        element: <ProtectedRoute />,
        children: [
          { path: '/search', element: <SearchJobsPage /> },
          { path: '/cv', element: <CvListPage /> },
          { path: '/cv/:id', element: <CvEditorPage /> },
        ],
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
])

function App() {
  return <RouterProvider router={router} />
}

export default App
