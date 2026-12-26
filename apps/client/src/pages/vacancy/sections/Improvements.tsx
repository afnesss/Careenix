import { TrendingUp } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import type { Improvement } from '@/features/analysis/types'
import { Chip } from '@/features/vacancies/components'
import { cn } from '@/shared/lib/cn'
import { SectionCard } from '../components/SectionCard'

const KIND_TONES = {
  'add-to-cv': 'bg-soft text-soft-ink',
  learn: 'bg-accent/10 text-accent',
} as const

function Improvements({ improvements }: { improvements: Improvement[] }) {
  const { t } = useTranslation()

  return (
    <SectionCard icon={TrendingUp} title={t('vacancyDetail.improvements.title')}>
      <ul className="flex flex-col gap-2">
        {improvements.map((improvement) => (
          <li
            key={improvement.text}
            className="bg-bg flex flex-wrap items-start gap-x-3 gap-y-2 rounded-xl px-3.5 py-3 max-sm:items-center"
          >
            <Chip className={cn('order-1 font-medium', KIND_TONES[improvement.kind])}>
              {t(`vacancyDetail.improvements.kind.${improvement.kind}`)}
            </Chip>
            <p className="order-3 min-w-0 flex-1 basis-full text-sm leading-normal sm:order-2 sm:basis-64">
              {improvement.text}
            </p>
            <span className="text-text-muted order-2 ml-auto font-mono text-[0.7rem] font-medium tracking-wide uppercase sm:order-3 sm:ml-0">
              {t(`vacancyDetail.improvements.impact.${improvement.impact}`)}
            </span>
          </li>
        ))}
      </ul>
    </SectionCard>
  )
}

export { Improvements }
