import { Lock, LogIn, Mail } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { PasswordField } from '../PasswordField'
import { AuthDivider, AuthLegalNote, AuthSwitch, GoogleAuthButton } from '../SocialAuth'
import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { useLogin } from '../../session'
import { loginSchema, type LoginRequest } from '../../types'

function LoginForm({
  onSwitchToRegister,
  onSwitchToForgotPassword,
  onNeedsConfirmation,
}: {
  onSwitchToRegister: () => void
  onSwitchToForgotPassword: () => void
  onNeedsConfirmation: (email: string) => void
}) {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginRequest>({ resolver: zodResolver(loginSchema) })

  const { t } = useTranslation()
  const { mutate, isPending } = useLogin({ onEmailNotConfirmed: onNeedsConfirmation })

  const onSubmit = (data: LoginRequest) => {
    mutate(data)
  }

  return (
    <div className="mt-6">
      <GoogleAuthButton label={t('auth.google.continue')} />
      <AuthDivider />

      <form className="space-y-5" onSubmit={handleSubmit(onSubmit)}>
        <FormField
          label={t('auth.fields.email')}
          icon={Mail}
          type="email"
          autoComplete="email"
          placeholder={t('auth.fields.emailPlaceholder')}
          {...register('email')}
          error={errors.email?.message && t(errors.email.message)}
        />

        <FormField
          label={t('auth.fields.password')}
          icon={Lock}
          control={PasswordField}
          autoComplete="current-password"
          placeholder={t('auth.fields.passwordPlaceholder')}
          error={errors.password?.message && t(errors.password.message)}
          {...register('password')}
          action={
            <Button
              type="button"
              variant={'underlined'}
              size={'xs'}
              className="text-sm"
              onClick={onSwitchToForgotPassword}
            >
              {t('auth.login.forgotPassword')}
            </Button>
          }
        />

        <Button type="submit" size="lg" className="w-full mb-0 mt-3" loading={isPending}>
          <LogIn aria-hidden="true" />
          {t('common.logIn')}
        </Button>

        <div className="space-y-3 border-t border-border-ui pt-5">
          <AuthSwitch
            question={t('auth.login.noAccount')}
            action={t('auth.login.signUp')}
            onAction={onSwitchToRegister}
          />
          <AuthLegalNote />
        </div>
      </form>
    </div>
  )
}

export { LoginForm }
