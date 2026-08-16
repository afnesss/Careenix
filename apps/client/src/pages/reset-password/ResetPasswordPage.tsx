import { zodResolver } from '@hookform/resolvers/zod'
import { CheckCircle2, Link2Off, Lock } from 'lucide-react'
import { useForm } from 'react-hook-form'
import { Link, useSearchParams } from 'react-router'

import { PasswordField } from '@/features/auth/components/PasswordField'
import { useResetPassword } from '@/features/auth/queries'
import { resetPasswordFormSchema, type ResetPasswordFormValues } from '@/features/auth/types'
import { getApiProblem, getErrorMessage } from '@/shared/api/errors'
import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { StatusCard } from '@/shared/ui/status-card'
import { ThemeToggle } from '@/widgets/ThemeToggle'

const ResetPasswordPage = () => {
  const [searchParams] = useSearchParams()
  const userId = searchParams.get('userId')
  const code = searchParams.get('code')
  const isInvalidLink = !userId || !code

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<ResetPasswordFormValues>({ resolver: zodResolver(resetPasswordFormSchema) })

  const { mutate, isPending, isSuccess, error } = useResetPassword()

  const isExpiredLink =
    getApiProblem(error)?.code === 'invalid_or_expired_password_reset_token'

  const onSubmit = ({ newPassword }: ResetPasswordFormValues) => {
    if (!userId || !code) return

    mutate({ userId, code, newPassword })
  }

  return (
    <div className="flex min-h-dvh flex-col bg-bg text-text-body">
      <header className="border-b border-border-ui bg-chrome">
        <div className="mx-auto flex h-14 w-full max-w-6xl items-center justify-between px-4 sm:px-6 lg:px-8">
          <Link
            to="/"
            className="rounded-lg text-lg font-semibold tracking-tight outline-none focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-gold-ink"
          >
            Careenix
          </Link>
          <ThemeToggle />
        </div>
      </header>

      <main className="flex flex-1 items-center justify-center px-4 py-16">
        <div className="w-full max-w-md rounded-3xl border border-border-ui bg-surface p-8 shadow-md">
          {isInvalidLink ? (
            <StatusCard
              icon={Link2Off}
              tone="error"
              title="Incomplete link"
              description="This reset link is missing information. Open it again from the email we sent you, or paste the full address into your browser."
            >
              <Button size="lg" asChild className="w-full">
                <Link to="/?auth=forgot-password">Request a new link</Link>
              </Button>
            </StatusCard>
          ) : isSuccess ? (
            <StatusCard
              icon={CheckCircle2}
              tone="success"
              title="Password updated"
              description="Your new password is ready. Log in to pick up where you left off."
            >
              <Button size="lg" asChild className="w-full">
                <Link to="/?auth=login">Log in</Link>
              </Button>
            </StatusCard>
          ) : (
            <>
              <h1 className="text-2xl font-semibold tracking-tight">Choose a new password</h1>
              <p className="mt-2 text-sm text-text-muted">
                Pick something you have not used here before.
              </p>

              <form className="mt-6 space-y-4" onSubmit={handleSubmit(onSubmit)}>
                <FormField
                  label="New password"
                  icon={Lock}
                  control={PasswordField}
                  autoComplete="new-password"
                  placeholder="Your new password"
                  error={errors.newPassword?.message}
                  {...register('newPassword')}
                />

                <FormField
                  label="Confirm password"
                  icon={Lock}
                  control={PasswordField}
                  autoComplete="new-password"
                  placeholder="Repeat your new password"
                  error={errors.confirmPassword?.message}
                  {...register('confirmPassword')}
                />

                <Button type="submit" size="lg" className="mt-3 w-full" disabled={isPending}>
                  Update password
                </Button>
              </form>

              {error && (
                <div aria-live="polite" className="mt-5 border-t border-border-ui pt-5 text-center">
                  <p className="text-sm text-error">{getErrorMessage(error)}</p>
                  {isExpiredLink && (
                    <Button variant="secondary" size="lg" asChild className="mt-4 w-full">
                      <Link to="/?auth=forgot-password">Request a new link</Link>
                    </Button>
                  )}
                </div>
              )}
            </>
          )}
        </div>
      </main>
    </div>
  )
}

export default ResetPasswordPage
