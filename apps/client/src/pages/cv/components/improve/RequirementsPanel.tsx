import { useId } from 'react'
import { useTranslation } from 'react-i18next'

import { CvFitRing } from '@/features/analysis/components/CvFitRing'
import { RequirementItem } from '@/features/analysis/components/RequirementItem'
import { StatusBreakdown } from '@/features/analysis/components/StatusBreakdown'
import type { Requirement, RequirementStatus } from '@/features/analysis/types'
import { cn } from '@/shared/lib/cn'

type RequirementRow = {
  requirement: Requirement
  improved: boolean
  pendingSuggestionId: string | null
  nextStatus: RequirementStatus | null
}

type RequirementsPanelProps = {
  rows: RequirementRow[]
  fitPercent: number
  selectedId: string | null
  onSelect: (suggestionId: string) => void
  className?: string
}

function RequirementsPanel({
  rows,
  fitPercent,
  selectedId,
  onSelect,
  className,
}: RequirementsPanelProps) {
  const { t } = useTranslation()
  const titleId = useId()
  const groups = (['must', 'nice'] as const)
    .map((importance) => ({
      importance,
      rows: rows.filter((row) => row.requirement.importance === importance),
    }))
    .filter((group) => group.rows.length > 0)

  return (
    <div aria-labelledby={titleId} className={cn('flex min-w-0 flex-col gap-4', className)}>
      <div className="flex items-center gap-6">
        <div className="flex min-w-0 flex-1 flex-col gap-2.5">
          <h2 id={titleId} className="text-base font-semibold">
            {t('vacancyDetail.requirements.title')}
          </h2>
          <StatusBreakdown requirements={rows.map((row) => row.requirement)} className="gap-2.5" />
        </div>
        <CvFitRing percent={fitPercent} className="size-17 shrink-0" />
      </div>
      {groups.map((group) => (
        <div key={group.importance} className="flex flex-col gap-2">
          <h3 className="text-text-muted font-sans text-xs font-semibold tracking-wide uppercase">
            {t(`vacancyDetail.requirements.${group.importance}`)}
          </h3>
          <ul className="flex flex-col gap-2">
            {group.rows.map(({ requirement, improved, pendingSuggestionId, nextStatus }) => (
              <RequirementItem
                key={requirement.id}
                requirement={requirement}
                improved={improved}
                nextStatus={nextStatus}
                selected={!!pendingSuggestionId && pendingSuggestionId === selectedId}
                onSelect={pendingSuggestionId ? () => onSelect(pendingSuggestionId) : undefined}
              />
            ))}
          </ul>
        </div>
      ))}
    </div>
  )
}

export type { RequirementRow }

export { RequirementsPanel }
