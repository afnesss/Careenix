import googleIcon from '@/assets/icons/google-icon.svg'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'

const linkClasses = cn(
  'cursor-pointer rounded-md font-medium text-accent transition-colors duration-150',
  'hover:text-soft-ink hover:underline',
  'outline-none focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-gold-ink',
  'motion-reduce:transition-none',
)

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
  return (
    <div className="my-4 flex items-center gap-4">
      <span aria-hidden="true" className="h-px flex-1 bg-border-ui" />
      <span className="text-xs tracking-wide text-text-muted uppercase">or</span>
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
      <button type="button" onClick={onAction} className={linkClasses}>
        {action}
      </button>
    </p>
  )
}

function AuthLegalNote() {
  return (
    <p className="text-center text-xs text-text-muted">
      By continuing you agree to our{' '}
      <button type="button" className={cn(linkClasses, 'text-xs')}>
        Terms
      </button>{' '}
      and{' '}
      <button type="button" className={cn(linkClasses, 'text-xs')}>
        Privacy policy
      </button>
      .
    </p>
  )
}

export { AuthDivider, AuthLegalNote, AuthSwitch, GoogleAuthButton }
