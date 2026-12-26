import { createBrowserRouter, Outlet, RouterProvider } from 'react-router'
import { AuthDialog } from '@/features/auth/components/AuthDialog'
import HomePage from './pages/home/HomePage'
import ConfirmEmailPage from './pages/confirm-email/ConfirmEmailPage'
import ResetPasswordPage from './pages/reset-password/ResetPasswordPage'
import { ProtectedRoute } from '@/features/auth/components/ProtectedRoute'
import JobsPage from './pages/jobs/JobsPage'
import VacancyDetailPage from './pages/vacancy/VacancyDetailPage'
import NotFoundPage from './pages/not-found/NotFoundPage'
import CvListPage from './pages/cv/CvListPage'
import CvEditorPage from './pages/cv/CvEditorPage'
import { TooltipProvider } from '@/shared/ui/tooltip'
import { useSession } from '@/features/auth/session'
import { AppHeader } from '@/widgets/AppHeader'
import { Header } from '@/widgets/Header'

function RootLayout() {
  return (
    <TooltipProvider>
      <Outlet />
      <AuthDialog />
    </TooltipProvider>
  )
}

function SessionHeaderLayout() {
  const { data: user, isPending } = useSession()

  return (
    <>
      {!isPending && (user ? <AppHeader user={user} /> : <Header />)}
      <Outlet />
    </>
  )
}

const router = createBrowserRouter([
  {
    element: <RootLayout />,
    children: [
      { path: '/confirm-email', element: <ConfirmEmailPage /> },
      { path: '/reset-password', element: <ResetPasswordPage /> },
      {
        element: <SessionHeaderLayout />,
        children: [
          { index: true, element: <HomePage /> },
          { path: '/jobs', element: <JobsPage /> },
          { path: '/jobs/:id', element: <VacancyDetailPage /> },
          {
            element: <ProtectedRoute />,
            children: [
              { path: '/cv', element: <CvListPage /> },
              { path: '/cv/:id', element: <CvEditorPage /> },
            ],
          },
          { path: '*', element: <NotFoundPage /> },
        ],
      },
    ],
  },
])

function App() {
  return <RouterProvider router={router} />
}

export default App
