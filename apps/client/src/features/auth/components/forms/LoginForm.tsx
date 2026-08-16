import { Lock, LogIn, Mail } from 'lucide-react'

import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { cn } from '@/shared/lib/cn'
import { PasswordField } from '../PasswordField'
import { AuthDivider, AuthLegalNote, AuthSwitch, GoogleAuthButton } from '../SocialAuth'
import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { useLogin } from '../../queries'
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

  const { mutate, isPending } = useLogin({ onEmailNotConfirmed: onNeedsConfirmation })

  const onSubmit = (data: LoginRequest) => {
    mutate(data)
  }

  return (
    <div className="mt-6">
      <GoogleAuthButton label="Continue with Google" />
      <AuthDivider />

      <form className="space-y-5" onSubmit={handleSubmit(onSubmit)}>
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
          autoComplete="current-password"
          placeholder="Your password"
          error={errors.password?.message}
          {...register('password')}
          action={
            <button
              type="button"
              onClick={onSwitchToForgotPassword}
              className={cn(
                'cursor-pointer rounded-md text-sm font-medium text-accent transition-colors duration-150',
                'hover:text-soft-ink hover:underline',
                'outline-none focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-gold-ink',
                'motion-reduce:transition-none',
              )}
            >
              Forgot password?
            </button>
          }
        />

        <Button type="submit" size="lg" className="w-full mb-0 mt-3" disabled={isPending}>
          <LogIn aria-hidden="true" />
          Log in
        </Button>

        <div className="space-y-3 border-t border-border-ui pt-5">
          <AuthSwitch
            question="Don't have an account?"
            action="Sign up"
            onAction={onSwitchToRegister}
          />
          <AuthLegalNote />
        </div>
      </form>
    </div>
  )
}

export { LoginForm }
