import { zodResolver } from '@hookform/resolvers/zod'
import { MailCheck, RotateCw, Send } from 'lucide-react'
import { useEffect, useState } from 'react'
import { useForm } from 'react-hook-form'

import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { AuthSwitch } from '../SocialAuth'
import { resendConfirmationSchema, type ResendConfirmationRequest } from '../../types'

const RESEND_COOLDOWN_SECONDS = 60

function CheckEmailForm({
  email,
  onResend,
  isResending = false,
  onSwitchToLogin,
}: {
  email?: string
  onResend: (email: string) => void
  isResending?: boolean
  onSwitchToLogin: () => void
}) {
  const [secondsLeft, setSecondsLeft] = useState(0)
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<ResendConfirmationRequest>({ resolver: zodResolver(resendConfirmationSchema) })

  useEffect(() => {
    if (secondsLeft === 0) return

    const timer = setTimeout(() => setSecondsLeft((seconds) => seconds - 1), 1000)
    return () => clearTimeout(timer)
  }, [secondsLeft])

  const startCooldown = () => setSecondsLeft(RESEND_COOLDOWN_SECONDS)
  const isCoolingDown = secondsLeft > 0

  return (
    <div className="mt-6">
      <div className="flex flex-col items-center rounded-2xl bg-soft px-5 py-8 text-center">
        <span
          aria-hidden="true"
          className="flex size-12 items-center justify-center rounded-2xl bg-gold-ink/15 text-gold-ink"
        >
          <MailCheck className="size-6" />
        </span>

        <p className="mt-4 text-sm text-text-muted">
          We sent a confirmation link to
          {email ? (
            <>
              {' '}
              <span className="font-medium break-all text-text-body">{email}</span>.
            </>
          ) : (
            ' your inbox.'
          )}{' '}
          Open it to activate your account.
        </p>

        <p className="mt-3 text-xs text-text-muted">
          Nothing there? Check your spam folder — the link is valid for 24 hours.
        </p>
      </div>

      {email ? (
        <Button
          type="button"
          variant="secondary"
          size="lg"
          className="mt-6 w-full"
          disabled={isResending || isCoolingDown}
          onClick={() => {
            onResend(email)
            startCooldown()
          }}
        >
          <RotateCw
            aria-hidden="true"
            className={isResending ? 'animate-spin motion-reduce:animate-none' : undefined}
          />
          {isCoolingDown ? `Resend in ${secondsLeft}s` : 'Resend the email'}
        </Button>
      ) : (
        <form
          className="mt-6 space-y-4"
          onSubmit={handleSubmit(({ email: typedEmail }) => {
            onResend(typedEmail)
            startCooldown()
          })}
        >
          <FormField
            label="Your email"
            type="email"
            autoComplete="email"
            placeholder="you@example.com"
            error={errors.email?.message}
            {...register('email')}
          />

          <Button
            type="submit"
            variant="secondary"
            size="lg"
            className="w-full"
            disabled={isResending || isCoolingDown}
          >
            <Send aria-hidden="true" />
            {isCoolingDown ? `Resend in ${secondsLeft}s` : 'Send a new link'}
          </Button>
        </form>
      )}

      <p aria-live="polite" className="mt-3 text-center text-xs text-text-muted">
        {isCoolingDown && 'If the account exists, a new link is on its way.'}
      </p>

      <div className="mt-5 border-t border-border-ui pt-5">
        <AuthSwitch
          question="Wrong address or already confirmed?"
          action="Back to log in"
          onAction={onSwitchToLogin}
        />
      </div>
    </div>
  )
}

export { CheckEmailForm }
