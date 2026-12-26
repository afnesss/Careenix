import { zodResolver } from '@hookform/resolvers/zod'
import { Mail, Send } from 'lucide-react'
import { useTranslation } from 'react-i18next'
import { useForm } from 'react-hook-form'

import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { resendEmailSchema, type ResendEmailRequest } from '../../types'
import { useForgotPassword } from '../../passwordReset'
import { AuthSwitch } from '../SocialAuth'

function ForgotPasswordForm({ onSwitchToLogin }: { onSwitchToLogin: () => void }) {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<ResendEmailRequest>({ resolver: zodResolver(resendEmailSchema) })

  const { t } = useTranslation()
  const { mutate, isPending, isSuccess } = useForgotPassword()

  return (
    <div className="mt-6">
      <form className="space-y-5" onSubmit={handleSubmit((values) => mutate(values))}>
        <FormField
          label={t('auth.fields.email')}
          icon={Mail}
          type="email"
          autoComplete="email"
          placeholder={t('auth.fields.emailPlaceholder')}
          {...register('email')}
          error={errors.email?.message && t(errors.email.message)}
        />

        <Button
          type="submit"
          size="lg"
          className="w-full"
          loading={isPending}
          disabled={isSuccess}
        >
          <Send aria-hidden="true" />
          {isSuccess ? t('auth.forgotPassword.sent') : t('auth.forgotPassword.submit')}
        </Button>

        <p aria-live="polite" className="text-center text-xs text-text-muted">
          {isSuccess && t('auth.forgotPassword.sentHint')}
        </p>

        <div className="border-t border-border-ui pt-5">
          <AuthSwitch
            question={t('auth.forgotPassword.remembered')}
            action={t('auth.backToLogin')}
            onAction={onSwitchToLogin}
          />
        </div>
      </form>
    </div>
  )
}

export { ForgotPasswordForm }
