import { ListChecks } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'

import type { Requirement, RequirementStatus } from '@/features/analysis/types'
import { SegmentedControl } from '@/shared/ui/segmented-control'
import { RequirementItem } from '../components/RequirementItem'
import { SectionCard } from '../components/SectionCard'

type Filter = 'all' | RequirementStatus

const FILTERS: Filter[] = ['all', 'met', 'partial', 'missing']

function Requirements({ requirements }: { requirements: Requirement[] }) {
  const { t } = useTranslation()
  const [filter, setFilter] = useState<Filter>('all')

  const shown = requirements.filter((requirement) => filter === 'all' || requirement.status === filter)
  const groups = (['must', 'nice'] as const)
    .map((importance) => ({ importance, items: shown.filter((requirement) => requirement.importance === importance) }))
    .filter((group) => group.items.length > 0)

  const options = FILTERS.map((value) => ({
    value,
    label: t(`vacancyDetail.requirements.filter.${value}`, {
      count: value === 'all' ? requirements.length : requirements.filter((r) => r.status === value).length,
    }),
  }))

  return (
    <SectionCard
      icon={ListChecks}
      title={t('vacancyDetail.requirements.title')}
      aside={
        <SegmentedControl
          value={filter}
          options={options}
          onValueChange={setFilter}
          aria-label={t('vacancyDetail.requirements.filterLabel')}
          className="max-sm:w-full"
        />
      }
    >
      {groups.map((group) => (
        <div key={group.importance} className="flex flex-col gap-2">
          <h3 className="text-text-muted font-sans text-xs font-semibold tracking-wide uppercase">
            {t(`vacancyDetail.requirements.${group.importance}`)}
          </h3>
          <ul className="flex flex-col gap-2">
            {group.items.map((requirement) => (
              <RequirementItem key={requirement.id} requirement={requirement} />
            ))}
          </ul>
        </div>
      ))}
    </SectionCard>
  )
}

export { Requirements }
