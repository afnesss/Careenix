import { useTranslation } from 'react-i18next'

import { Breakdown } from '@/shared/ui/breakdown'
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

  return (
    <Breakdown
      className={className}
      items={STATUS_GROUP_ORDER.map((group) => ({
        key: group,
        count: requirements.filter((requirement) => inStatusGroup(requirement, group)).length,
        tone: GROUP_TONES[group],
        label: t(`vacancyDetail.requirements.filter.${group}`),
      }))}
    />
  )
}

export { StatusBreakdown }
