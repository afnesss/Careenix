import { ArrowRight, Lock, Mail, User } from 'lucide-react'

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
    confirmPassword: z.string().min(1, 'Please confirm your password'),
  })
  .refine((values) => values.password === values.confirmPassword, {
    message: 'Passwords do not match',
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

  const { mutate, isPending } = useRegister()

  const onSubmit = ({ email, password, displayName }: RegisterFormValues) => {
    mutate(
      { email, password, displayName },
      { onSuccess: () => onRegistered(email) },
    )
  }

  return (
    <div className="mt-6">
      <GoogleAuthButton label="Sign up with Google" />
      <AuthDivider />

      <form className="space-y-4" onSubmit={handleSubmit(onSubmit)}>
        <FormField
          label="Name"
          icon={User}
          type="text"
          autoComplete="name"
          placeholder="Your Name"
          {...register('displayName')}
          error={errors.displayName?.message}
        />

        <FormField
          label="Email"
          icon={Mail}
          type="email"
          autoComplete="email"
          placeholder="you@example.com"
          {...register('email')}
          error={errors.email?.message}
        />

        <FormField
          label="Password"
          icon={Lock}
          control={PasswordField}
          autoComplete="new-password"
          placeholder="Your password"
          error={errors.password?.message}
          {...register('password')}
        />

        <FormField
          label="Confirm password"
          icon={Lock}
          control={PasswordField}
          autoComplete="new-password"
          placeholder="Repeat your password"
          error={errors.confirmPassword?.message}
          {...register('confirmPassword')}
        />

        <Button type="submit" size="lg" className="w-full mb-0 mt-3" loading={isPending}>
          Create account
          <ArrowRight aria-hidden="true" />
        </Button>

        <div className="space-y-3 border-t border-border-ui pt-5">
          <AuthSwitch
            question="Already have an account?"
            action="Log in"
            onAction={onSwitchToLogin}
          />
          <AuthLegalNote />
        </div>
      </form>
    </div>
  )
}

export { RegisterForm }
