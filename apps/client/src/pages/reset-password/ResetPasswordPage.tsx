import { zodResolver } from '@hookform/resolvers/zod'
import { CheckCircle2, Link2Off, Lock } from 'lucide-react'
import { useForm } from 'react-hook-form'
import { useTranslation } from 'react-i18next'
import { Link, useSearchParams } from 'react-router'

import { PasswordField } from '@/features/auth/components/PasswordField'
import { useResetPassword } from '@/features/auth/passwordReset'
import { resetPasswordFormSchema, type ResetPasswordFormValues } from '@/features/auth/types'
import { getApiProblem, getErrorMessage } from '@/shared/api/errors'
import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { StatusCard } from '@/shared/ui/status-card'
import { Header } from '@/widgets/Header'

const ResetPasswordPage = () => {
  const { t } = useTranslation()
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
      <Header minimal />

      <main className="flex flex-1 items-center justify-center px-4 py-16">
        <div className="w-full max-w-md rounded-3xl border border-border-ui bg-surface p-8 shadow-md">
          {isInvalidLink ? (
            <StatusCard
              icon={Link2Off}
              tone="error"
              title={t('resetPassword.incomplete.title')}
              description={t('resetPassword.incomplete.description')}
            >
              <Button size="lg" asChild className="w-full">
                <Link to="/?auth=forgot-password">{t('resetPassword.requestNew')}</Link>
              </Button>
            </StatusCard>
          ) : isSuccess ? (
            <StatusCard
              icon={CheckCircle2}
              tone="success"
              title={t('resetPassword.success.title')}
              description={t('resetPassword.success.description')}
            >
              <Button size="lg" asChild className="w-full">
                <Link to="/?auth=login">{t('common.logIn')}</Link>
              </Button>
            </StatusCard>
          ) : (
            <>
              <h1 className="text-2xl font-semibold tracking-tight">{t('resetPassword.title')}</h1>
              <p className="mt-2 text-sm text-text-muted">
                {t('resetPassword.description')}
              </p>

              <form className="mt-6 space-y-4" onSubmit={handleSubmit(onSubmit)}>
                <FormField
                  label={t('auth.fields.newPassword')}
                  icon={Lock}
                  control={PasswordField}
                  autoComplete="new-password"
                  placeholder={t('auth.fields.newPasswordPlaceholder')}
                  error={errors.newPassword?.message && t(errors.newPassword.message)}
                  {...register('newPassword')}
                />

                <FormField
                  label={t('auth.fields.confirmPassword')}
                  icon={Lock}
                  control={PasswordField}
                  autoComplete="new-password"
                  placeholder={t('auth.fields.confirmNewPasswordPlaceholder')}
                  error={errors.confirmPassword?.message && t(errors.confirmPassword.message)}
                  {...register('confirmPassword')}
                />

                <Button type="submit" size="lg" className="mt-3 w-full" loading={isPending}>
                  {t('resetPassword.submit')}
                </Button>
              </form>

              {error && (
                <div aria-live="polite" className="mt-5 border-t border-border-ui pt-5 text-center">
                  <p className="text-sm text-error">{getErrorMessage(error)}</p>
                  {isExpiredLink && (
                    <Button variant="secondary" size="lg" asChild className="mt-4 w-full">
                      <Link to="/?auth=forgot-password">{t('resetPassword.requestNew')}</Link>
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
