import { X } from 'lucide-react'
import { Dialog } from 'radix-ui'
import { Button } from '@/components/ui/button'
import { useResendConfirmation } from '@/api/auth'
import { useAuthDialog, type AuthMode } from '@/hooks/useAuthDialog'
import { cn } from '@/lib/utils'
import { LoginForm } from './forms/LoginForm'
import { RegisterForm } from './forms/RegisterForm'
import { useEffect, useState, type ReactNode } from 'react'
import ResetPasswordForm from './forms/ResetPasswordForm'
import { CheckEmailForm } from './forms/CheckEmailForm'

const COPY = {
  login: {
    title: 'Welcome back',
    description: 'Log in to see the vacancies ranked for you since your last visit.',
  },
  register: {
    title: 'Create your account',
    description: 'Set your preferences, add your CV, and get your first ranked list.',
  },
  'reset-password': {
    title: 'Reset your password',
    description: 'Enter the email you signed up with and we will send you a reset link.',
  },
  'check-email': {
    title: 'Confirm your email',
    description: 'One last step before your first ranked list.',
  },
} as const

type FormContext = {
  openAuth: (mode: AuthMode) => void
  pendingEmail: string | null
  onNeedsConfirmation: (email: string) => void
  onResend: (email: string) => void
  isResending: boolean
}

const FORMS: Record<AuthMode, (context: FormContext) => ReactNode> = {
  login: ({ openAuth, onNeedsConfirmation }) => (
    <LoginForm
      onSwitchToRegister={() => openAuth('register')}
      onSwitchToResetPassword={() => openAuth('reset-password')}
      onNeedsConfirmation={onNeedsConfirmation}
    />
  ),
  register: ({ openAuth, onNeedsConfirmation }) => (
    <RegisterForm onSwitchToLogin={() => openAuth('login')} onRegistered={onNeedsConfirmation} />
  ),
  'reset-password': ({ openAuth }) => (
    <ResetPasswordForm onSwitchToLogin={() => openAuth('login')} />
  ),
  'check-email': ({ openAuth, pendingEmail, onResend, isResending }) => (
    <CheckEmailForm
      email={pendingEmail ?? undefined}
      onResend={onResend}
      isResending={isResending}
      onSwitchToLogin={() => openAuth('login')}
    />
  ),
}

const overlayClasses = cn(
  'fixed inset-0 z-50 bg-black/50 backdrop-blur-sm',
  'data-[state=open]:animate-in data-[state=open]:fade-in-0',
  'data-[state=closed]:animate-out data-[state=closed]:fade-out-0',
)

const contentClasses = cn(
  'relative w-full max-w-lg rounded-3xl border border-border-ui bg-surface p-6 sm:p-8',
  'text-text-body shadow-2xl outline-none duration-200',
  'data-[state=open]:animate-in data-[state=open]:fade-in-0 data-[state=open]:zoom-in-95',
  'data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=closed]:zoom-out-95',
)

function AuthDialog() {
  const { mode, isOpen, openAuth, closeAuth } = useAuthDialog()
  const [lastMode, setLastMode] = useState<AuthMode>('login')

  useEffect(() => {
    if (mode) setLastMode(mode)
  }, [mode])

  const activeMode = mode ?? lastMode
  const copy = COPY[activeMode]

  const [pendingEmail, setPendingEmail] = useState<string | null>(null)
  const { mutate: resend, isPending: isResending } = useResendConfirmation()

  const handleNeedsConfirmation = (email: string) => {
    setPendingEmail(email)
    openAuth('check-email')
  }

  return (
    <Dialog.Root open={isOpen} onOpenChange={(next) => !next && closeAuth()}>
      <Dialog.Portal>
        <Dialog.Overlay className={overlayClasses} />

        <div className="fixed inset-0 z-50 grid place-items-center overflow-y-auto overscroll-contain p-4">
          <Dialog.Content className={contentClasses}>
            <Dialog.Close asChild>
              <Button
                type="button"
                variant="ghost"
                size="icon-sm"
                aria-label="Close"
                className="absolute top-4 right-4 text-text-muted"
              >
                <X aria-hidden="true" />
              </Button>
            </Dialog.Close>

            <Dialog.Title className="pr-10 text-2xl font-semibold tracking-tight">
              {copy.title}
            </Dialog.Title>
            <Dialog.Description className="mt-2 text-sm text-text-muted">
              {copy.description}
            </Dialog.Description>

            {FORMS[activeMode]({
              openAuth,
              pendingEmail,
              onNeedsConfirmation: handleNeedsConfirmation,
              onResend: (email) => resend({ email }),
              isResending,
            })}
          </Dialog.Content>
        </div>
      </Dialog.Portal>
    </Dialog.Root>
  )
}

export { AuthDialog }
