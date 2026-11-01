import { useTranslation } from 'react-i18next'

import googleIcon from '@/assets/icons/google-icon.svg'
import { Button } from '@/shared/ui/button'

function GoogleAuthButton({ label }: { label: string }) {
  const handleGoogleLogin = () =>
    window.location.assign('/api/auth/google')

  return (
    <Button type="button" variant="social" size="lg" className="w-full" onClick={handleGoogleLogin}>
      <img src={googleIcon} alt="" aria-hidden="true" className="size-5" />
      {label}
    </Button>
  )
}

function AuthDivider() {
  const { t } = useTranslation()

  return (
    <div className="my-4 flex items-center gap-4">
      <span aria-hidden="true" className="h-px flex-1 bg-border-ui" />
      <span className="text-xs tracking-wide text-text-muted uppercase">{t('common.or')}</span>
      <span aria-hidden="true" className="h-px flex-1 bg-border-ui" />
    </div>
  )
}

function AuthSwitch({
  question,
  action,
  onAction,
}: {
  question: string
  action: string
  onAction: () => void
}) {
  return (
    <p className="text-center text-sm text-text-muted">
      {question}{' '}
      <Button type="button" variant="underlined" onClick={onAction} size={'xs'}>
        {action}
      </Button>
    </p>
  )
}

function AuthLegalNote() {
  const { t } = useTranslation()

  return (
    <p className="text-center text-xs text-text-muted">
      {t('auth.legal.agree')}{' '}
      <Button type="button" variant="underlined" size={'xs'}>
        {t('auth.legal.terms')}
      </Button>{' '}
      {t('auth.legal.and')}{' '}
      <Button type="button" variant="underlined" size={'xs'}>
        {t('auth.legal.privacy')}
      </Button>
      .
    </p>
  )
}

export { AuthDivider, AuthLegalNote, AuthSwitch, GoogleAuthButton }
