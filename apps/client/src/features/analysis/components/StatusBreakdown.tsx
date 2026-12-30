import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { inStatusGroup, STATUS_GROUP_ORDER, type StatusGroup } from '../lib/statusGroups'
import type { Requirement } from '../types'

const GROUP_TONES: Record<StatusGroup, string> = {
  met: 'bg-success',
  partial: 'bg-gold',
  missing: 'bg-orange',
}

function StatusBreakdown({
  requirements,
  className,
}: {
  requirements: Requirement[]
  className?: string
}) {
  const { t } = useTranslation()
  const breakdown = STATUS_GROUP_ORDER.map((group) => ({
    group,
    count: requirements.filter((requirement) => inStatusGroup(requirement, group)).length,
  })).filter((item) => item.count > 0)

  return (
    <div className={cn('flex flex-col gap-1.5', className)}>
      <div aria-hidden="true" className="flex h-2 gap-0.5 overflow-hidden rounded-full">
        {breakdown.map((item) => (
          <span
            key={item.group}
            className={GROUP_TONES[item.group]}
            style={{ flexGrow: item.count }}
          />
        ))}
      </div>
      <ul className="text-text-muted flex flex-wrap gap-x-3.5 gap-y-1 text-xs">
        {breakdown.map((item) => (
          <li key={item.group} className="flex items-center gap-1.5">
            <span
              aria-hidden="true"
              className={cn('size-2 rounded-full', GROUP_TONES[item.group])}
            />
            {t(`vacancyDetail.requirements.filter.${item.group}`)}
            <strong>{item.count}</strong>
          </li>
        ))}
      </ul>
    </div>
  )
}

export { StatusBreakdown }
