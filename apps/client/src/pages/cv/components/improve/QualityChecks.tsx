import { Check, TriangleAlert, X } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { CvFitRing } from '@/features/analysis/components/CvFitRing'
import { type CheckStatus, checkScore, type CvCheck } from '@/features/cv/lib/checks'
import { cn } from '@/shared/lib/cn'
import { Breakdown } from '@/shared/ui/breakdown'
import { Button } from '@/shared/ui/button'

const STATUS: Record<CheckStatus, { icon: typeof Check; tone: string; bar: string }> = {
  ok: { icon: Check, tone: 'bg-success/10 text-success', bar: 'bg-success' },
  warn: { icon: TriangleAlert, tone: 'bg-gold/20 text-gold-hover', bar: 'bg-gold' },
  fail: { icon: X, tone: 'bg-orange/15 text-orange', bar: 'bg-orange' },
}

const STATUS_ORDER: CheckStatus[] = ['ok', 'warn', 'fail']

type QualityChecksProps = {
  checks: CvCheck[]
  fixFor: (check: CvCheck) => string | null
  onFix: (suggestionId: string) => void
}

function QualityChecks({ checks, fixFor, onFix }: QualityChecksProps) {
  const { t } = useTranslation()
  const lose = checks.filter((item) => item.status !== 'ok')
  const passed = checks.filter((item) => item.status === 'ok')
  const score = checkScore(checks)

  const row = (item: CvCheck) => {
    const { icon: Icon, tone } = STATUS[item.status]
    const suggestionId = fixFor(item)
    return (
      <li key={item.id} className="bg-bg flex items-center gap-3 rounded-xl px-3.5 py-2.5">
        <span
          aria-hidden="true"
          className={cn('flex size-6 shrink-0 items-center justify-center rounded-full', tone)}
        >
          <Icon className="size-3.5" />
        </span>
        <span className="min-w-0 flex-1 text-sm">{t(`cvImprove.checks.${item.id}`)}</span>
        {suggestionId && (
          <Button type="button" size="sm" variant="secondary" onClick={() => onFix(suggestionId)}>
            {t('cvImprove.quality.fix')}
          </Button>
        )}
      </li>
    )
  }

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center gap-6">
        <div className="flex min-w-0 flex-1 flex-col gap-2.5">
          <h2 className="text-base font-semibold">{t('cvImprove.quality.title')}</h2>
          <Breakdown
            className="gap-2.5"
            items={STATUS_ORDER.map((status) => ({
              key: status,
              count: checks.filter((item) => item.status === status).length,
              tone: STATUS[status].bar,
              label: t(`cvImprove.quality.status.${status}`),
            }))}
          />
        </div>
        <CvFitRing
          percent={score}
          label={t('cvImprove.quality.ringLabel', { percent: score })}
          className="size-17 shrink-0"
        />
      </div>
      <p className="text-text-muted text-xs leading-normal">{t('cvImprove.quality.hint')}</p>
      {lose.length > 0 && (
        <div className="flex flex-col gap-2">
          <h3 className="text-text-muted font-sans text-xs font-semibold tracking-wide uppercase">
            {t('cvImprove.quality.lose')}
          </h3>
          <ul className="flex flex-col gap-2">{lose.map(row)}</ul>
        </div>
      )}
      {passed.length > 0 && (
        <div className="flex flex-col gap-2">
          <h3 className="text-text-muted font-sans text-xs font-semibold tracking-wide uppercase">
            {t('cvImprove.quality.working')}
          </h3>
          <ul className="flex flex-col gap-2">{passed.map(row)}</ul>
        </div>
      )}
    </div>
  )
}

export { QualityChecks }
