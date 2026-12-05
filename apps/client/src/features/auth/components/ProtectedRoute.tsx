import { isAxiosError } from 'axios'
import { Loader2, UserX } from 'lucide-react'
import { useTranslation } from 'react-i18next'
import { Navigate, Outlet } from 'react-router'

import { AppHeader } from '@/widgets/AppHeader'
import { useGoogleLoginCallback } from '../hooks/useGoogleLoginCallback'
import { Button } from '@/shared/ui/button'
import { StatusCard } from '@/shared/ui/status-card'
import { useSession } from '../session'

function ProtectedRoute() {
  const { t } = useTranslation()
  useGoogleLoginCallback()

  const { data: user, isPending, error, refetch, isRefetching } = useSession()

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

  if (error && !(isAxiosError(error) && error.response?.status === 401)) {
    return (
      <main className="grid min-h-screen place-items-center px-4">
        <div className="border-border-ui bg-surface w-full max-w-md rounded-3xl border p-8 shadow-md">
          <StatusCard
            icon={UserX}
            tone="error"
            title={t('auth.sessionError.title')}
            description={t('auth.sessionError.description')}
          >
            <Button size="lg" className="w-full" loading={isRefetching} onClick={() => refetch()}>
              {t('common.tryAgain')}
            </Button>
          </StatusCard>
        </div>
      </main>
    )
  }

  if (!user) {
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
