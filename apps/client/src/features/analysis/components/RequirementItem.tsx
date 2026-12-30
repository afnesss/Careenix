import { ArrowRight, Check, ChevronDown, Minus, X } from 'lucide-react'
import { useId, useState } from 'react'
import { useTranslation } from 'react-i18next'

import { Chip } from '@/features/vacancies/components'
import { cn } from '@/shared/lib/cn'
import type { Requirement, RequirementStatus } from '../types'

const STATUS = {
  met: { icon: Check, tone: 'bg-success/10 text-success' },
  mostly: { icon: Check, tone: 'bg-gold/20 text-gold-hover' },
  partial: { icon: Minus, tone: 'bg-gold/20 text-gold-hover' },
  weak: { icon: Minus, tone: 'bg-orange/15 text-orange' },
  missing: { icon: X, tone: 'bg-orange/15 text-orange' },
} as const

type RequirementItemProps = {
  requirement: Requirement
  nextStatus?: RequirementStatus | null
  improved?: boolean
  selected?: boolean
  onSelect?: () => void
}

function RequirementItem({ requirement, nextStatus, improved, selected, onSelect }: RequirementItemProps) {
  const { t } = useTranslation()
  const [isOpen, setIsOpen] = useState(false)
  const evidenceId = useId()
  const { icon: Icon, tone } = STATUS[requirement.status]
  const evidence = requirement.status === 'met' || requirement.status === 'missing' ? null : requirement.evidence

  const statusChip = (status: RequirementStatus, className?: string) => (
    <Chip className={cn('font-medium', STATUS[status].tone, className)}>
      {t(`vacancyDetail.requirements.status.${status}`)}
    </Chip>
  )

  const row = (
    <>
      <span
        aria-hidden="true"
        className={cn(
          'mt-px flex size-5.5 shrink-0 items-center justify-center rounded-full max-sm:hidden',
          tone,
        )}
      >
        <Icon className="size-3.5" strokeWidth={2.5} />
      </span>
      <span className="min-w-0 flex-1 text-sm leading-normal">
        {requirement.text}
        {improved && (
          <span className="text-success block text-xs">{t('cvImprove.requirements.improved')}</span>
        )}
      </span>
      {nextStatus ? (
        <span className="flex shrink-0 items-center gap-1">
          {statusChip(requirement.status)}
          <ArrowRight aria-hidden="true" className="text-text-muted size-3" />
          {statusChip(nextStatus, 'opacity-60')}
        </span>
      ) : (
        statusChip(requirement.status)
      )}
    </>
  )

  if (onSelect) {
    return (
      <li>
        <button
          type="button"
          onClick={onSelect}
          className={cn(
            'flex w-full cursor-pointer items-start gap-3 rounded-xl border px-3.5 py-3 text-left',
            selected ? 'border-gold bg-surface-tint' : 'bg-bg hover:bg-surface-tint border-transparent',
          )}
        >
          {row}
        </button>
      </li>
    )
  }

  if (!evidence) {
    return (
      <li className={cn('bg-bg flex items-start gap-3 rounded-xl px-3.5 py-3', improved && 'bg-success/5')}>
        {row}
      </li>
    )
  }

  return (
    <li className={cn('bg-bg rounded-xl px-3.5 py-3', improved && 'bg-success/5')}>
      <button
        type="button"
        aria-expanded={isOpen}
        aria-controls={evidenceId}
        onClick={() => setIsOpen((open) => !open)}
        className="flex w-full cursor-pointer items-start gap-3 text-left"
      >
        {row}
        <ChevronDown
          aria-hidden="true"
          className={cn(
            'text-text-muted mt-0.5 size-4 shrink-0 transition-[rotate] duration-200 motion-reduce:transition-none',
            isOpen && 'rotate-180',
          )}
        />
      </button>

      <div
        id={evidenceId}
        inert={!isOpen}
        className={cn(
          'grid transition-[grid-template-rows,opacity] duration-200 ease-out motion-reduce:transition-none',
          isOpen ? 'grid-rows-[1fr] opacity-100' : 'grid-rows-[0fr] opacity-0',
        )}
      >
        <div className="overflow-hidden">
          <p className="bg-surface mt-2 rounded-lg sm:ml-8.5 px-3 py-2.5 text-sm leading-normal">
            {evidence}
          </p>
        </div>
      </div>
    </li>
  )
}

export { RequirementItem }
