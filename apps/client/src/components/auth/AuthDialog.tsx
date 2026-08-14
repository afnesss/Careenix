import { X } from 'lucide-react'
import { Dialog } from 'radix-ui'
import { Button } from '@/components/ui/button'
import { useAuthDialog } from '@/hooks/useAuthDialog'
import { cn } from '@/lib/utils'
import { LoginForm } from './forms/LoginForm'
import { SignUpForm } from './forms/SignUpForm'
import { useRef } from 'react'
import ResetPasswordForm from './forms/ResetPasswordForm'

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
} as const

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
  const lastModeRef = useRef<keyof typeof COPY>('login')
  if (mode) lastModeRef.current = mode

  const activeMode = mode ?? lastModeRef.current
  const copy = COPY[activeMode]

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

            {activeMode === 'register' ? (
              <SignUpForm onSwitchToLogin={() => openAuth('login')} />
            ) : activeMode === 'login' ? (
              <LoginForm onSwitchToSignUp={() => openAuth('register')} onSwitchToResetPassword={() => openAuth('reset-password')} />
            ) : (
              <ResetPasswordForm onSwitchToLogin={() => openAuth('login')} />
            )}
          </Dialog.Content>
        </div>
      </Dialog.Portal>
    </Dialog.Root>
  )
}

export { AuthDialog }
