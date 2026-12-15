import { ArrowRight } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Container } from '@/shared/ui/container'
import { Button } from '@/shared/ui/button'
import { useAuthDialog } from '@/features/auth/hooks/useAuthDialog'
import { VacancyCard } from '@/features/vacancies/components'
import { DAY_MS } from '@/features/vacancies/constants'
import type { MatchedVacancy } from '@/features/vacancies/types'

const FRONT_VACANCY: MatchedVacancy = {
  id: 'hero-front',
  title: 'The role that fits you',
  company: { name: 'Your next team', logoUrl: null },
  source: { name: 'Ranked by Careenix', logoUrl: null, url: null },
  location: { city: [], countryCode: [], remoteType: ['remote'] },
  salary: { min: 120000, max: 150000, currency: 'CZK', unit: 'month' },
  employmentType: ['full-time'],
  seniority: ['middle'],
  technologies: ['react', 'typescript', 'docker'],
  language: ['en'],
  education: null,
  industryGroup: [],
  postedAt: new Date().toISOString(),
  match: {
    percent: 96,
    criteria: [
      { type: 'seniority', value: 'middle' },
      { type: 'remote-type', value: 'remote' },
      { type: 'technology', value: 'react' },
      { type: 'technology', value: 'typescript' },
    ],
  },
}

const BACK_VACANCY: MatchedVacancy = {
  id: 'hero-back',
  title: 'One more worth opening',
  company: { name: 'Great team', logoUrl: null },
  source: { name: 'Ranked by Careenix', logoUrl: null, url: null },
  location: { city: [], countryCode: [], remoteType: ['hybrid'] },
  salary: { min: 90000, max: 110000, currency: 'CZK', unit: 'month' },
  employmentType: ['full-time'],
  seniority: ['middle'],
  technologies: ['python', 'sql', 'dbt'],
  language: ['en'],
  education: null,
  industryGroup: [],
  postedAt: new Date(Date.now() - DAY_MS).toISOString(),
  match: {
    percent: 74,
    criteria: [
      { type: 'remote-type', value: 'hybrid' },
      { type: 'technology', value: 'python' },
    ],
  },
}

function Hero() {
  const { t } = useTranslation()
  const { openAuth } = useAuthDialog()
  const source = { name: t('home.preview.source'), logoUrl: null, url: null }
  const frontVacancy = {
    ...FRONT_VACANCY,
    title: t('home.preview.frontTitle'),
    company: { name: t('home.preview.frontCompany'), logoUrl: null },
    source,
  }
  const backVacancy = {
    ...BACK_VACANCY,
    title: t('home.preview.backTitle'),
    company: { name: t('home.preview.backCompany'), logoUrl: null },
    source,
  }

  return (
    <section className="pt-8 pb-16 sm:pt-16 sm:pb-20 lg:pt-20 lg:pb-28">
      <Container>
        <div className="grid items-center gap-10 sm:gap-12 lg:grid-cols-2 lg:gap-16">
          <div className="sm:mx-auto sm:max-w-2xl sm:text-center lg:mx-0 lg:max-w-none lg:text-left">
            <p className="inline-flex items-center gap-2 rounded-full bg-soft px-3 py-1 text-sm text-soft-ink">
              <span aria-hidden="true" className="size-1.5 rounded-full bg-gold" />
              {t('home.hero.eyebrow')}
            </p>

            <h1 className="mt-6 text-4xl font-semibold tracking-tight text-balance sm:text-5xl">
              {t('home.hero.titleStart')}{' '}
              <span className="font-serif text-accent italic">
                {t('home.hero.titleAccent')}
              </span>{' '}
              {t('home.hero.titleEnd')}
            </h1>

            <p className="mt-5 max-w-xl text-base text-text-muted sm:mx-auto sm:text-lg lg:mx-0">
              {t('home.hero.lead')}
              <span className="hidden sm:inline">
                {' '}
                {t('home.hero.leadMore')}
              </span>
            </p>

            <div className="mt-8 flex flex-col gap-3 sm:flex-row sm:justify-center lg:justify-start">
              <Button
                size="lg"
                className="w-full sm:w-auto"
                icon={ArrowRight}
                iconPosition="end"
                onClick={() => openAuth('register')}
              >
                {t('common.getStarted')}
              </Button>
              <Button variant="secondary" size="lg" className="w-full sm:w-auto" asChild>
                <a href="#how-it-helps">{t('home.hero.seeHow')}</a>
              </Button>
            </div>

            <p className="mt-5 text-sm text-text-muted">
              {t('home.hero.note')}
            </p>
          </div>

          <div className="flex items-center justify-center lg:justify-start">
            <div
              aria-hidden="true"
              className="relative mx-auto mb-7 w-full max-w-md sm:mb-12 sm:max-w-lg lg:mx-0 lg:mb-0 lg:translate-y-6"
            >
              <div className="absolute inset-0 translate-y-7 scale-95 sm:translate-y-12 rounded-2xl opacity-70 shadow-xl transition-transform duration-300 ease-out hover:rotate-1 motion-reduce:transition-none sm:rotate-2 lg:-translate-y-17 lg:scale-100 lg:rotate-6">
                <div inert className="h-full">
                  <VacancyCard vacancy={backVacancy} salaryLabel="$$" seniorityLabel={t('home.preview.seniority')} />
                </div>
              </div>

              <div className="relative rounded-2xl shadow-xl sm:-rotate-2 lg:-rotate-3 transition-transform duration-300 ease-out hover:rotate-0 motion-reduce:transition-none">
                <div inert className="h-full">
                  <VacancyCard vacancy={frontVacancy} salaryLabel="$$$" seniorityLabel={t('home.preview.seniority')} />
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
