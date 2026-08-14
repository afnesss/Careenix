import { ArrowRight } from 'lucide-react'
import { useNavigate } from 'react-router'

import { Container } from '@/components/layout/Container'
import { Button } from '@/components/ui/button'

function FinalCta() {
  const navigate = useNavigate()

  return (
    <section aria-labelledby="cta-heading" className="pb-16 sm:pb-20 lg:pb-24">
      <Container>
        <div className="relative overflow-hidden rounded-3xl bg-soft px-6 py-14 text-center shadow-sm sm:px-12 sm:py-20">
          <span
            aria-hidden="true"
            className="glow-top pointer-events-none absolute inset-0 hidden dark:block"
          />
          <span
            aria-hidden="true"
            className="pointer-events-none absolute inset-x-0 top-0 h-px bg-gradient-to-r from-transparent via-accent/40 to-transparent"
          />

          <div className="relative">
            <h2
              id="cta-heading"
              className="text-2xl font-semibold tracking-tight text-balance sm:text-3xl"
            >
              Start your search in one place
            </h2>
            <p className="mx-auto mt-4 max-w-xl text-base text-text-muted">
              Add your CV, set your preferences, and let the ranking do the first pass for you.
            </p>

            <div className="mt-8 flex flex-col justify-center gap-3 sm:flex-row">
              <Button size="lg" className="w-full sm:w-auto">
                Get started
                <ArrowRight aria-hidden="true" />
              </Button>
              <Button
                variant="secondary"
                size="lg"
                className="w-full sm:w-auto"
                onClick={() => navigate('/login')}
              >
                Log in
              </Button>
            </div>
          </div>
        </div>
      </Container>
    </section>
  )
}

export { FinalCta }
