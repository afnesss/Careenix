import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import type { SeniorityMeter } from '../lib/seniority'

function SeniorityProgress({ meter }: { meter: SeniorityMeter }) {
  const { t } = useTranslation()
  const ariaKey = meter.to === meter.from ? 'vacancy.card.seniorityLevel' : 'vacancy.card.seniorityRange'

  return (
    <span
      role="img"
      aria-label={t(ariaKey, { ...meter, label: meter.label.toLowerCase() })}
      className="inline-flex items-center gap-2"
    >
      <span
        aria-hidden="true"
        className="bg-surface-tint inline-flex items-center gap-0.5 rounded-full p-1"
      >
        {Array.from({ length: meter.segments }, (_, index) => {
          const segment = index + 1
          const withinBand = segment >= meter.from && segment <= meter.to
          const belowBand = segment < meter.from

          return (
            <span
              key={segment}
              className={cn(
                'h-1.5 w-2.5 rounded-full',
                withinBand && 'bg-gold',
                belowBand && 'bg-gold/40',
                segment > meter.to && 'bg-text-muted/25',
              )}
            />
          )
        })}
      </span>

      <span className="text-gold-ink font-mono text-[0.7rem] font-medium tracking-wide break-words uppercase">
        {meter.label}
      </span>
    </span>
  )
}

export { SeniorityProgress }
