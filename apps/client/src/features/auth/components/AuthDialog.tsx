import { X } from 'lucide-react'
import { Dialog } from 'radix-ui'
import { Button } from '@/shared/ui/button'
import { useResendConfirmation } from '../registration'
import { useAuthDialog, type AuthMode } from '../hooks/useAuthDialog'
import { cn } from '@/shared/lib/cn'
import { LoginForm } from './forms/LoginForm'
import { RegisterForm } from './forms/RegisterForm'
import { useState, type ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { ForgotPasswordForm } from './forms/ForgotPasswordForm'
import { CheckEmailForm } from './forms/CheckEmailForm'

const COPY_KEY: Record<AuthMode, string> = {
  login: 'login',
  register: 'register',
  'forgot-password': 'forgotPassword',
  'check-email': 'checkEmail',
}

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
      onSwitchToForgotPassword={() => openAuth('forgot-password')}
      onNeedsConfirmation={onNeedsConfirmation}
    />
  ),
  register: ({ openAuth, onNeedsConfirmation }) => (
    <RegisterForm onSwitchToLogin={() => openAuth('login')} onRegistered={onNeedsConfirmation} />
  ),
  'forgot-password': ({ openAuth }) => (
    <ForgotPasswordForm onSwitchToLogin={() => openAuth('login')} />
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
  const { t } = useTranslation()
  const { mode, isOpen, openAuth, closeAuth } = useAuthDialog()
  const [lastMode, setLastMode] = useState<AuthMode>('login')

  if (mode && mode !== lastMode) setLastMode(mode)

  const activeMode = mode ?? lastMode
  const copyKey = COPY_KEY[activeMode]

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
                icon={X}
                aria-label={t('common.close')}
                className="absolute top-4 right-4 text-text-muted"
              />
            </Dialog.Close>

            <Dialog.Title className="pr-10 text-2xl font-semibold tracking-tight">
              {t(`auth.dialog.${copyKey}.title`)}
            </Dialog.Title>
            <Dialog.Description className="mt-2 text-sm text-text-muted">
              {t(`auth.dialog.${copyKey}.description`)}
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
