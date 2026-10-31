import { zodResolver } from '@hookform/resolvers/zod'
import { Mail, Send } from 'lucide-react'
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

  const { mutate, isPending, isSuccess } = useForgotPassword()

  return (
    <div className="mt-6">
      <form className="space-y-5" onSubmit={handleSubmit((values) => mutate(values))}>
        <FormField
          label="Email"
          icon={Mail}
          type="email"
          autoComplete="email"
          placeholder="you@example.com"
          {...register('email')}
          error={errors.email?.message}
        />

        <Button
          type="submit"
          size="lg"
          className="w-full"
          loading={isPending}
          disabled={isSuccess}
        >
          <Send aria-hidden="true" />
          {isSuccess ? 'Link sent' : 'Send reset link'}
        </Button>

        <p aria-live="polite" className="text-center text-xs text-text-muted">
          {isSuccess && 'Open the link from the email to choose a new password.'}
        </p>

        <div className="border-t border-border-ui pt-5">
          <AuthSwitch
            question="Remembered your password?"
            action="Back to log in"
            onAction={onSwitchToLogin}
          />
        </div>
      </form>
    </div>
  )
}

export { ForgotPasswordForm }
