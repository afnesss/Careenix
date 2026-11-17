import { useTranslation } from 'react-i18next'
import { Navigate, Outlet } from 'react-router'

import { AppHeader } from '@/widgets/AppHeader'
import { useGoogleLoginCallback } from '../hooks/useGoogleLoginCallback'
import { useSession } from '../session'
import { Loader2 } from 'lucide-react'

function ProtectedRoute() {
  const { t } = useTranslation()
  useGoogleLoginCallback()

  const { data: user, isPending, isError } = useSession()

  if (isPending) {
    return (
      <main className="grid min-h-screen place-items-center">
        <div className="flex items-center gap-3 text-text-muted">
          <Loader2 data-slot="loading-icon" aria-hidden="true" className="size-6 animate-spin motion-reduce:animate-none" />
          <p className="text-base">{t('common.loading')}</p>
        </div>
      </main>
    )
  }

  if (isError || !user) {
    return <Navigate to="/?auth=login" replace />
  }

  return (
    <>
      <AppHeader user={user} />
      <Outlet />
    </>
  )
}

export { ProtectedRoute }
