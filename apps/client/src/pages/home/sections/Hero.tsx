import { ArrowRight } from 'lucide-react'

import { Container } from '@/shared/ui/container'
import { Button } from '@/shared/ui/button'
import { useAuthDialog } from '@/features/auth/hooks/useAuthDialog'

function Hero() {
  const { openAuth } = useAuthDialog()

  return (
    <section className="pt-12 pb-16 sm:pt-16 sm:pb-20 lg:pt-20 lg:pb-28">
      <Container>
        <div className="grid items-center gap-16 lg:grid-cols-2 lg:gap-16">
          <div>
            <p className="inline-flex items-center gap-2 rounded-full bg-soft px-3 py-1 text-sm text-soft-ink">
              <span aria-hidden="true" className="size-1.5 rounded-full bg-gold" />
              Job search · Built around you
            </p>

            <h1 className="mt-6 text-4xl font-semibold tracking-tight text-balance sm:text-5xl">
              Career opportunities,{' '}
              <span className="font-serif text-accent italic">
                ranked
              </span>{' '}
              for you.
            </h1>

            <p className="mt-5 max-w-xl text-base text-text-muted sm:text-lg">
              Careenix collects vacancies from several job sources into one place and ranks them
              against your CV and preferences. Every match comes with a score and a short reason,
              so you know what is worth opening.
            </p>

            <div className="mt-8 flex gap-3 max-sm:flex-col">
              <Button size="lg" className="w-auto" onClick={() => openAuth('register')}>
                Get started
                <ArrowRight aria-hidden="true" />
              </Button>
              <Button variant="secondary" size="lg" asChild className="w-full sm:w-auto">
                <a href="#how-it-helps">See how it works</a>
              </Button>
            </div>

            <p className="mt-5 text-sm text-text-muted">
              Free tier with a monthly credit allowance. No card needed to start.
            </p>
          </div>

          <div className="flex items-center justify-center lg:justify-start">
            <div className="relative mx-auto w-full max-w-sm translate-y-6 sm:max-w-md lg:mx-0">


              <div className="absolute inset-0 -translate-y-17 rotate-6 transition-transform duration-300 ease-out hover:rotate-1 rounded-2xl bg-surface p-5 opacity-70 shadow-xl">
                <div className="flex items-center justify-between gap-2">
                  <span className="rounded-full bg-surface-tint px-2.5 py-1 font-mono text-xs text-text-muted">
                    startupjobs.cz
                  </span>
                  <span className="rounded-full bg-warning/30 px-2.5 py-1 font-mono text-xs text-soft-ink">
                    71% match
                  </span>
                </div>

                <h2 className="mt-4 text-lg font-semibold">Middle Full-Stack</h2>
                <p className="mt-1 text-sm text-text-muted">TapChain · Brno · Onsite</p>

                <div className="mt-4 rounded-xl bg-warning/10 p-3 font-mono text-xs text-soft-ink">
                  Matches 3/5 required skills (.NET, PostgreSQL, Docker) · onsite only
                </div>
              </div>

              <div className="relative -rotate-3 rounded-2xl bg-surface p-5 shadow-xl transition-transform duration-300 ease-out hover:rotate-0 motion-reduce:transition-none">
                <div className="flex items-center justify-between gap-2">
                  <span className="rounded-full bg-surface-tint px-2.5 py-1 font-mono text-xs text-text-muted">
                    jobs.cz
                  </span>
                  <span className="rounded-full bg-success/10 px-2.5 py-1 font-mono text-xs font-medium text-success">
                    94% match
                  </span>
                </div>

                <h2 className="mt-4 text-lg font-semibold">Senior .NET Developer</h2>
                <p className="mt-1 text-sm text-text-muted">Keboola · Prague · Remote friendly</p>

                <div className="mt-4 rounded-xl bg-success/10 p-3 font-mono text-xs text-success">
                  Matches 4/5 required skills (.NET, PostgreSQL, EF Core, Docker) · salary within
                  your range
                </div>
              </div>
            </div>
          </div>
        </div>
      </Container>
    </section>
  )
}

export { Hero }
