import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'

const RADIUS = 42
const CIRCUMFERENCE = 2 * Math.PI * RADIUS

function CvFitRing({
  percent,
  label,
  className,
}: {
  percent: number
  label?: string
  className?: string
}) {
  const { t } = useTranslation()

  return (
    <div
      role="img"
      aria-label={label ?? t('vacancyDetail.summary.ringLabel', { percent })}
      className={cn('@container relative size-24', className)}
    >
      <svg viewBox="0 0 100 100" aria-hidden="true" className="size-full -rotate-90">
        <circle
          cx="50"
          cy="50"
          r={RADIUS}
          fill="none"
          strokeWidth="10"
          className="stroke-surface-tint"
        />
        <circle
          cx="50"
          cy="50"
          r={RADIUS}
          fill="none"
          strokeWidth="10"
          strokeLinecap="round"
          strokeDasharray={CIRCUMFERENCE}
          strokeDashoffset={CIRCUMFERENCE * (1 - percent / 100)}
          className="stroke-gold"
        />
      </svg>
      <span className="font-display absolute inset-0 flex items-center justify-center text-[25cqw] font-bold">
        {percent}%
      </span>
    </div>
  )
}

export { CvFitRing }
