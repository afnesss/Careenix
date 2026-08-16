import { CheckCircle2, CircleAlert, Link2Off, Loader2 } from 'lucide-react'
import { useEffect, useRef } from 'react'
import { Link, useSearchParams } from 'react-router'

import { useConfirm } from '@/api/auth'
import { ThemeToggle } from '@/components/layout/ThemeToggle'
import { Button } from '@/components/ui/button'

const ConfirmEmailPage = () => {
  const confirmMutation = useConfirm()
  const [searchParams] = useSearchParams()

  const userId = searchParams.get('userId')
  const code = searchParams.get('code')
  const isInvalidLink = !userId || !code

  const hasConfirmed = useRef(false)

  useEffect(() => {
    if (hasConfirmed.current || !userId || !code) return

    hasConfirmed.current = true
    confirmMutation.mutate({ userId, code })

  }, [])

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
        <div className="w-full max-w-md rounded-3xl border border-border-ui bg-surface p-8 text-center shadow-md">
          {isInvalidLink ? (
            <>
              <StatusIcon icon={Link2Off} tone="error" />
              <h1 className="mt-6 text-2xl font-semibold tracking-tight">Incomplete link</h1>
              <p className="mt-3 text-sm text-text-muted">
                This confirmation link is missing information. Open it again from the email we sent
                you, or paste the full address into your browser.
              </p>
              <div className="mt-8">
                <Button size="lg" asChild className="w-full">
                  <Link to="/">Back to Careenix</Link>
                </Button>
              </div>
            </>
          ) : confirmMutation.isPending ? (
            <>
              <StatusIcon icon={Loader2} tone="neutral" spin />
              <h1 className="mt-6 text-2xl font-semibold tracking-tight">Confirming your email</h1>
              <p className="mt-3 text-sm text-text-muted">This only takes a moment.</p>
            </>
          ) : confirmMutation.isSuccess ? (
            <>
              <StatusIcon icon={CheckCircle2} tone="success" />
              <h1 className="mt-6 text-2xl font-semibold tracking-tight">Email confirmed</h1>
              <p className="mt-3 text-sm text-text-muted">
                Your account is ready. Log in to add your CV and get your first ranked list.
              </p>
              <div className="mt-8">
                <Button size="lg" asChild className="w-full">
                  <Link to="/?auth=login">Log in</Link>
                </Button>
              </div>
            </>
          ) : (
            <>
              <StatusIcon icon={CircleAlert} tone="error" />
              <h1 className="mt-6 text-2xl font-semibold tracking-tight">This link didn't work</h1>
              <p className="mt-3 text-sm text-text-muted">
                It may have expired or already been used. If you have confirmed your email
                already, you can simply log in.
              </p>
              <div className="mt-8 flex flex-col gap-3">
                <Button size="lg" asChild className="w-full">
                  <Link to="/?auth=login">Log in</Link>
                </Button>
                <Button variant="secondary" size="lg" asChild className="w-full">
                  <Link to="/">Back to Careenix</Link>
                </Button>
              </div>
            </>
          )}
        </div>
      </main>
    </div>
  )
}

const TONE_CLASSES = {
  success: 'bg-success/10 text-success',
  error: 'bg-error/10 text-error',
  neutral: 'bg-surface-tint text-text-muted',
} as const

function StatusIcon({
  icon: Icon,
  tone,
  spin = false,
}: {
  icon: typeof CheckCircle2
  tone: keyof typeof TONE_CLASSES
  spin?: boolean
}) {
  return (
    <span
      aria-hidden="true"
      className={`mx-auto flex size-14 items-center justify-center rounded-2xl ${TONE_CLASSES[tone]}`}
    >
      <Icon className={spin ? 'size-7 animate-spin motion-reduce:animate-none' : 'size-7'} />
    </span>
  )
}

export default ConfirmEmailPage
