import { CheckCircle2, CircleAlert, Link2Off, Loader2 } from 'lucide-react'
import { useEffect, useRef } from 'react'
import { Link, useSearchParams } from 'react-router'

import { useConfirmEmail } from '@/features/auth/queries'
import { ThemeToggle } from '@/widgets/ThemeToggle'
import { Button } from '@/shared/ui/button'
import { StatusCard } from '@/shared/ui/status-card'

const ConfirmEmailPage = () => {
  const { mutate, isSuccess, isError } = useConfirmEmail()
  const [searchParams] = useSearchParams()

  const userId = searchParams.get('userId')
  const code = searchParams.get('code')
  const isInvalidLink = !userId || !code

  const hasConfirmed = useRef(false)

  useEffect(() => {
    if (hasConfirmed.current || !userId || !code) return

    hasConfirmed.current = true
    mutate({ userId, code })
  }, [userId, code, mutate])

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
              description="This confirmation link is missing information. Open it again from the email we sent you, or paste the full address into your browser."
            >
              <Button size="lg" asChild className="w-full">
                <Link to="/">Back to Careenix</Link>
              </Button>
            </StatusCard>
          ) : isSuccess ? (
            <StatusCard
              icon={CheckCircle2}
              tone="success"
              title="Email confirmed"
              description="Your account is ready. Log in to add your CV and get your first ranked list."
            >
              <Button size="lg" asChild className="w-full">
                <Link to="/?auth=login">Log in</Link>
              </Button>
            </StatusCard>
          ) : isError ? (
            <StatusCard
              icon={CircleAlert}
              tone="error"
              title="This link didn't work"
              description="It may have expired or already been used. If you have confirmed your email already, you can simply log in."
            >
              <Button size="lg" asChild className="w-full">
                <Link to="/?auth=login">Log in</Link>
              </Button>
              <Button variant="secondary" size="lg" asChild className="w-full">
                <Link to="/">Back to Careenix</Link>
              </Button>
            </StatusCard>
          ) : (
            <StatusCard
              icon={Loader2}
              tone="neutral"
              spin
              title="Confirming your email"
              description="This only takes a moment."
            />
          )}
        </div>
      </main>
    </div>
  )
}

export default ConfirmEmailPage
