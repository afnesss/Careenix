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
          <li key={improvement.text} className="bg-bg flex flex-wrap items-start gap-x-3 gap-y-2 rounded-xl px-3.5 py-3">
            <Chip className={cn('font-medium', KIND_TONES[improvement.kind])}>
              {t(`vacancyDetail.improvements.kind.${improvement.kind}`)}
            </Chip>
            <p className="min-w-0 flex-1 basis-64 text-sm leading-normal">{improvement.text}</p>
            <span className="text-text-muted font-mono text-[0.7rem] font-medium tracking-wide uppercase">
              {t(`vacancyDetail.improvements.impact.${improvement.impact}`)}
            </span>
          </li>
        ))}
      </ul>
    </SectionCard>
  )
}

export { Improvements }
