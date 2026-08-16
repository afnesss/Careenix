import { ArrowRight, Lock, Mail, User } from 'lucide-react'

import { Button } from '@/components/ui/button'
import { FormField } from '@/components/ui/form-field'
import { PasswordField } from '../PasswordField'
import { AuthDivider, AuthLegalNote, AuthSwitch, GoogleAuthButton } from '../SocialAuth'
import { useForm } from 'react-hook-form'
import { useRegister } from '@/api/auth'
import type { RegisterRequest } from '@/types/auth'


type RegisterFormValues = RegisterRequest & {
  confirmPassword: string
}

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
    getValues,
    formState: { errors }
  } = useForm<RegisterFormValues>()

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
          {...register("displayName")}
          error={errors.displayName?.message?.toString()}
        />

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
          autoComplete="new-password"
          placeholder="Your password"
          error={errors.password?.message?.toString()}
          {...register("password", {
            required: "Password is required",
            minLength: { value: 8, message: 'Password must be at least 8 characters' },
            pattern: {
              value: /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$/,
              message: 'Include an uppercase letter, a lowercase letter and a number',
            },
          })}
        />

        <FormField
          label="Confirm password"
          icon={Lock}
          control={PasswordField}
          autoComplete="new-password"
          placeholder="Repeat your password"
          error={errors.confirmPassword?.message?.toString()}
          {...register("confirmPassword", {
            required: "Please confirm your password",
            validate: (value) =>
              value === getValues('password') || 'Passwords do not match'
          })}
        />

        <Button type="submit" size="lg" className="w-full mb-0 mt-3" disabled={isPending}>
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
