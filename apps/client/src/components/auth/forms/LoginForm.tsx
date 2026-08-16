import { Lock, LogIn, Mail } from 'lucide-react'

import { Button } from '@/components/ui/button'
import { FormField } from '@/components/ui/form-field'
import { cn } from '@/lib/utils'
import { authLinkClasses } from '../authClasses'
import { PasswordField } from '../PasswordField'
import { AuthDivider, AuthLegalNote, AuthSwitch, GoogleAuthButton } from '../SocialAuth'
import { useForm } from "react-hook-form";
import { useLogin } from '@/api/auth'
import type { LoginRequest } from '@/types/auth'

function LoginForm({
  onSwitchToRegister,
  onSwitchToResetPassword,
  onNeedsConfirmation,
}: {
  onSwitchToRegister: () => void
  onSwitchToResetPassword: () => void
  onNeedsConfirmation: (email: string) => void
}) {
  const {
    register,
    handleSubmit,
    formState: { errors }
  } = useForm<LoginRequest>()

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
          {...register("email", {
            required: "Email is required",
          })}
          error={errors.email?.message?.toString()}
        />

        <FormField
          label="Password"
          icon={Lock}
          control={PasswordField}
          autoComplete="current-password"
          placeholder="Your password"
          error={errors.password?.message?.toString()}
          {...register("password", {
            required: "Password is required",
          })}
          action={
            <button type="button" className={cn(authLinkClasses, 'text-sm')} onClick={onSwitchToResetPassword}>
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
