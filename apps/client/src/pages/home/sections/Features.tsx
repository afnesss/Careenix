import {
  FileText,
  Layers,
  ListChecks,
  MessageSquareText,
  Sparkles,
  Wand2,
  type LucideIcon,
} from 'lucide-react'

import { useTranslation } from 'react-i18next'

import { Container } from '@/shared/ui/container'
import { SectionHeading } from './SectionHeading'

const FEATURES: { icon: LucideIcon; key: string }[] = [
  { icon: Layers, key: 'pool' },
  { icon: Sparkles, key: 'ranking' },
  { icon: FileText, key: 'cv' },
  { icon: Wand2, key: 'tailor' },
  { icon: MessageSquareText, key: 'messages' },
  { icon: ListChecks, key: 'dashboard' },
]

function Features() {
  const { t } = useTranslation()

  return (
    <section
      id="features"
      aria-labelledby="features-heading"
      className="-scroll-mt-10 border-y border-border-ui bg-soft py-16 sm:py-20 lg:py-24"
    >
      <Container>
        <SectionHeading
          id="features-heading"
          eyebrow={t('home.features.eyebrow')}
          title={t('home.features.title')}
          description={t('home.features.description')}
        />

        <ul className="mt-10 grid gap-4 sm:grid-cols-2 lg:grid-cols-3 lg:gap-6">
          {FEATURES.map((feature) => (
            <li
              key={feature.key}
              className="rounded-2xl bg-surface p-6 shadow-md transition-[transform,box-shadow] duration-200 ease-out  hover:shadow-xl motion-reduce:transition-none motion-reduce:hover:translate-y-0"
            >
              <div className='flex gap-4 items-center'>
              <span className="flex size-8 items-center justify-center rounded-lg bg-gold-ink/20 text-gold-ink">
                <feature.icon aria-hidden="true" className="size-4" />
              </span>
              <h3 className="text-base font-semibold">{t(`home.features.${feature.key}.title`)}</h3>
              </div>
              <p className="mt-2 text-sm text-text-muted">{t(`home.features.${feature.key}.description`)}</p>
            </li>
          ))}
        </ul>
      </Container>
    </section>
  )
}

export { Features }
