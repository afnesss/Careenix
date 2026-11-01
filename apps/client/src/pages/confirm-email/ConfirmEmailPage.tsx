import { CheckCircle2, CircleAlert, Link2Off, Loader2 } from 'lucide-react'
import { useTranslation } from 'react-i18next'
import { Link, useSearchParams } from 'react-router'

import { useConfirmEmail } from '@/features/auth/registration'
import { Button } from '@/shared/ui/button'
import { StatusCard } from '@/shared/ui/status-card'
import { Header } from '@/widgets/Header'

const ConfirmEmailPage = () => {
  const { t } = useTranslation()
  const [searchParams] = useSearchParams()

  const userId = searchParams.get('userId')
  const code = searchParams.get('code')
  const isInvalidLink = !userId || !code

  const { isSuccess, isError } = useConfirmEmail(userId, code)

  return (
    <div className="flex min-h-dvh flex-col bg-bg text-text-body">
      <Header minimal />

      <main className="flex flex-1 items-center justify-center px-4 py-16">
        <div className="w-full max-w-md rounded-3xl border border-border-ui bg-surface p-8 shadow-md">
          {isInvalidLink ? (
            <StatusCard
              icon={Link2Off}
              tone="error"
              title={t('confirmEmail.incomplete.title')}
              description={t('confirmEmail.incomplete.description')}
            >
              <Button size="lg" asChild className="w-full">
                <Link to="/">{t('common.backToCareenix')}</Link>
              </Button>
            </StatusCard>
          ) : isSuccess ? (
            <StatusCard
              icon={CheckCircle2}
              tone="success"
              title={t('confirmEmail.success.title')}
              description={t('confirmEmail.success.description')}
            >
              <Button size="lg" asChild className="w-full">
                <Link to="/?auth=login">{t('common.logIn')}</Link>
              </Button>
            </StatusCard>
          ) : isError ? (
            <StatusCard
              icon={CircleAlert}
              tone="error"
              title={t('confirmEmail.failed.title')}
              description={t('confirmEmail.failed.description')}
            >
              <Button size="lg" asChild className="w-full">
                <Link to="/?auth=login">{t('common.logIn')}</Link>
              </Button>
              <Button variant="secondary" size="lg" asChild className="w-full">
                <Link to="/">{t('common.backToCareenix')}</Link>
              </Button>
            </StatusCard>
          ) : (
            <StatusCard
              icon={Loader2}
              tone="neutral"
              spin
              title={t('confirmEmail.pending.title')}
              description={t('confirmEmail.pending.description')}
            />
          )}
        </div>
      </main>
    </div>
  )
}

export default ConfirmEmailPage
