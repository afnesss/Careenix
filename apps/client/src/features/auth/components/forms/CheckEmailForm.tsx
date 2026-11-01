import { zodResolver } from '@hookform/resolvers/zod'
import { MailCheck, RotateCw, Send } from 'lucide-react'
import { useEffect, useState } from 'react'
import { useForm } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { AuthSwitch } from '../SocialAuth'
import { resendEmailSchema, type ResendEmailRequest } from '../../types'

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
  const { t } = useTranslation()
  const [secondsLeft, setSecondsLeft] = useState(0)
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<ResendEmailRequest>({ resolver: zodResolver(resendEmailSchema) })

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
          {t('auth.checkEmail.sentTo')}
          {email ? (
            <>
              {' '}
              <span className="font-medium break-all text-text-body">{email}</span>.
            </>
          ) : (
            ` ${t('auth.checkEmail.yourInbox')}`
          )}{' '}
          {t('auth.checkEmail.openIt')}
        </p>

        <p className="mt-3 text-xs text-text-muted">
          {t('auth.checkEmail.spamHint')}
        </p>
      </div>

      {email ? (
        <Button
          type="button"
          variant="secondary"
          size="lg"
          className="mt-6 w-full"
          loading={isResending}
          disabled={isCoolingDown}
          onClick={() => {
            onResend(email)
            startCooldown()
          }}
        >
          <RotateCw aria-hidden="true" />
          {isCoolingDown ? t('auth.checkEmail.resendIn', { seconds: secondsLeft }) : t('auth.checkEmail.resend')}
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
            label={t('auth.fields.yourEmail')}
            type="email"
            autoComplete="email"
            placeholder={t('auth.fields.emailPlaceholder')}
            error={errors.email?.message && t(errors.email.message)}
            {...register('email')}
          />

          <Button
            type="submit"
            variant="secondary"
            size="lg"
            className="w-full"
            loading={isResending}
            disabled={isCoolingDown}
          >
            <Send aria-hidden="true" />
            {isCoolingDown ? t('auth.checkEmail.resendIn', { seconds: secondsLeft }) : t('auth.checkEmail.sendNew')}
          </Button>
        </form>
      )}

      <p aria-live="polite" className="mt-3 text-center text-xs text-text-muted">
        {isCoolingDown && t('auth.checkEmail.onItsWay')}
      </p>

      <div className="mt-5 border-t border-border-ui pt-5">
        <AuthSwitch
          question={t('auth.checkEmail.wrongAddress')}
          action={t('auth.backToLogin')}
          onAction={onSwitchToLogin}
        />
      </div>
    </div>
  )
}

export { CheckEmailForm }
