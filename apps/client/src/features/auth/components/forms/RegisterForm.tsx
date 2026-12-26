import { ArrowRight, Lock, Mail, User } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { PasswordField } from '../PasswordField'
import { AuthDivider, AuthLegalNote, AuthSwitch, GoogleAuthButton } from '../SocialAuth'
import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { useRegister } from '../../registration'
import { registerSchema } from '../../types'

const registerFormSchema = registerSchema
  .extend({
    confirmPassword: z.string().min(1, 'auth.validation.confirmPasswordRequired'),
  })
  .refine((values) => values.password === values.confirmPassword, {
    message: 'auth.validation.passwordsMismatch',
    path: ['confirmPassword'],
  })

type RegisterFormValues = z.infer<typeof registerFormSchema>

function RegisterForm({
  onSwitchToLogin,
  onRegistered,
}: {
  onSwitchToLogin: () => void
  onRegistered: (email: string) => void
}) {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<RegisterFormValues>({ resolver: zodResolver(registerFormSchema) })

  const { t } = useTranslation()
  const { mutate, isPending } = useRegister()

  const onSubmit = ({ email, password, displayName }: RegisterFormValues) => {
    mutate(
      { email, password, displayName },
      { onSuccess: () => onRegistered(email) },
    )
  }

  return (
    <div className="mt-6">
      <GoogleAuthButton label={t('auth.google.signUp')} />
      <AuthDivider />

      <form className="space-y-4" onSubmit={handleSubmit(onSubmit)}>
        <FormField
          label={t('auth.fields.name')}
          icon={User}
          type="text"
          autoComplete="name"
          placeholder={t('auth.fields.namePlaceholder')}
          {...register('displayName')}
          error={errors.displayName?.message && t(errors.displayName.message)}
        />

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
          autoComplete="new-password"
          placeholder={t('auth.fields.passwordPlaceholder')}
          error={errors.password?.message && t(errors.password.message)}
          {...register('password')}
        />

        <FormField
          label={t('auth.fields.confirmPassword')}
          icon={Lock}
          control={PasswordField}
          autoComplete="new-password"
          placeholder={t('auth.fields.confirmPasswordPlaceholder')}
          error={errors.confirmPassword?.message && t(errors.confirmPassword.message)}
          {...register('confirmPassword')}
        />

        <Button type="submit" size="lg" className="w-full mb-0 mt-3" loading={isPending} icon={ArrowRight} iconPosition="end">
          {t('auth.register.submit')}
        </Button>

        <div className="space-y-3 border-t border-border-ui pt-5">
          <AuthSwitch
            question={t('auth.register.haveAccount')}
            action={t('common.logIn')}
            onAction={onSwitchToLogin}
          />
          <AuthLegalNote />
        </div>
      </form>
    </div>
  )
}

export { RegisterForm }
