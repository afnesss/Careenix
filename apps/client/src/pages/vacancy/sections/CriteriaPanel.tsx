import { Check, X } from 'lucide-react'
import { useId } from 'react'
import { Trans, useTranslation } from 'react-i18next'
import { Link } from 'react-router'

import type { PreferencesDto } from '@/features/preferences/types'
import { Chip } from '@/features/vacancies/components'
import { compareCriteria, type CriterionState } from '@/features/vacancies/lib/criteria'
import type { MatchedVacancy } from '@/features/vacancies/types'
import { cn } from '@/shared/lib/cn'

const STATE_TONES: Record<CriterionState, string> = {
  match: 'bg-success/10 text-success',
  mismatch: 'bg-orange/15 text-orange',
  unknown: 'bg-surface-tint text-text-muted',
}

const BAR_TONES: Record<CriterionState, string> = {
  match: 'bg-success',
  mismatch: 'bg-orange',
  unknown: 'bg-border-ui',
}

function StateIcon({ state }: { state: CriterionState }) {
  if (state === 'match') return <Check className="size-3.5" strokeWidth={2.5} />
  if (state === 'mismatch') return <X className="size-3.5" strokeWidth={2.5} />
  return <span className="text-xs font-bold">?</span>
}

type CriteriaPanelProps = {
  vacancy: MatchedVacancy
  preferences: PreferencesDto
}

function CriteriaPanel({ vacancy, preferences }: CriteriaPanelProps) {
  const { t } = useTranslation()
  const titleId = useId()
  const rows = compareCriteria(vacancy, preferences, t)
  const matched = rows.filter((row) => row.state === 'match').length

  return (
    <section aria-labelledby={titleId} className="border-border-ui bg-surface flex flex-col gap-3 rounded-2xl border p-5">
      <div className="flex flex-col gap-2">
        <div className="flex items-baseline justify-between gap-2.5">
          <h2 id={titleId} className="text-base font-semibold">
            {t('vacancyDetail.criteria.title')}
          </h2>
          <span className="text-text-muted text-sm">
            <Trans
              i18nKey="vacancyDetail.criteria.count"
              values={{ matched, total: rows.length }}
              components={{ strong: <strong className="text-text-body font-semibold" /> }}
            />
          </span>
        </div>
        <p className="text-text-muted text-sm">{t('vacancyDetail.criteria.subtitle')}</p>
        <div aria-hidden="true" className="flex gap-1">
          {rows.map((row) => (
            <span key={row.key} className={cn('h-1.5 flex-1 rounded-full', BAR_TONES[row.state])} />
          ))}
        </div>
      </div>

      <ul className="flex flex-col">
        {rows.map((row) => (
          <li key={row.key} className="border-border-ui flex items-start gap-2.5 border-t py-2.5">
            <span
              aria-hidden="true"
              className={cn('mt-0.5 flex size-5.5 shrink-0 items-center justify-center rounded-full', STATE_TONES[row.state])}
            >
              <StateIcon state={row.state} />
            </span>
            <div className="flex min-w-0 flex-1 flex-col gap-0.5">
              <span className="text-text-muted text-xs">{t(`vacancyDetail.criteria.label.${row.key}`)}</span>
              <span className="text-sm font-medium">{row.vacancy ?? t('vacancyDetail.criteria.notStated')}</span>
              <span className="text-text-muted text-xs">
                {t('vacancyDetail.criteria.yours', { value: row.yours ?? t('vacancyDetail.criteria.any') })}
              </span>
            </div>
            <Chip className={cn('font-medium', STATE_TONES[row.state])}>
              {t(`vacancyDetail.criteria.state.${row.state}`)}
            </Chip>
          </li>
        ))}
      </ul>

      <Link to="/jobs" className="text-accent hover:text-soft-ink text-sm font-medium hover:underline">
        {t('vacancyDetail.criteria.edit')}
      </Link>
    </section>
  )
}

export { CriteriaPanel }
