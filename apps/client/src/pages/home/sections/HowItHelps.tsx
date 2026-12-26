import { FileUp, Search, SlidersHorizontal, ClipboardList, type LucideIcon } from 'lucide-react'

import { useTranslation } from 'react-i18next'

import { Container } from '@/shared/ui/container'
import { SectionHeading } from './SectionHeading'

const STEPS: { icon: LucideIcon; key: string }[] = [
  { icon: SlidersHorizontal, key: 'preferences' },
  { icon: FileUp, key: 'cv' },
  { icon: Search, key: 'search' },
  { icon: ClipboardList, key: 'apply' },
]

function HowItHelps() {
  const { t } = useTranslation()

  return (
    <section
      id="how-it-helps"
      aria-labelledby="how-it-helps-heading"
      className="-scroll-mt-10 py-16 sm:py-20 lg:py-24"
    >
      <Container>
        <SectionHeading
          id="how-it-helps-heading"
          eyebrow={t('home.howItHelps.eyebrow')}
          title={t('home.howItHelps.title')}
          description={t('home.howItHelps.description')}
        />

        <ol className="mt-12 grid gap-6 sm:grid-cols-2 lg:grid-cols-4 lg:gap-8">
          {STEPS.map((step, index) => (
            <li key={step.key} className="relative">
              {index < STEPS.length - 1 && (
                <span
                  aria-hidden="true"
                  className="absolute top-5 -right-8 left-14 hidden border-t border-dashed border-border-ui lg:block"
                />
              )}
              <span className="mb-4 flex size-9 items-center justify-center font-semibold rounded-full bg-gold text-chrome shadow-md text-base">
                {index + 1}
              </span>
              <h3 className="mt-1 text-base font-semibold">{t(`home.howItHelps.${step.key}.title`)}</h3>
              <p className="mt-2 text-sm text-text-muted">{t(`home.howItHelps.${step.key}.description`)}</p>
            </li>
          ))}
        </ol>
      </Container>
    </section>
  )
}

export { HowItHelps }
