import { ArrowRight } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Container } from '@/shared/ui/container'
import { Button } from '@/shared/ui/button'
import { useAuthDialog } from '@/features/auth/hooks/useAuthDialog'

function FinalCta() {
  const { t } = useTranslation()
  const { openAuth } = useAuthDialog()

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
              {t('home.cta.title')}
            </h2>

            <div className="mt-8 flex flex-col justify-center gap-3 sm:flex-row">
              <Button
                size="lg"
                className="w-full sm:w-auto"
                icon={ArrowRight}
                iconPosition="end"
                onClick={() => openAuth('register')}
              >
                {t('common.getStarted')}
              </Button>
              <Button
                variant="secondary"
                size="lg"
                className="w-full sm:w-auto"
                onClick={() => openAuth('login')}
              >
                {t('common.logIn')}
              </Button>
            </div>
          </div>
        </div>
      </Container>
    </section>
  )
}

export { FinalCta }
