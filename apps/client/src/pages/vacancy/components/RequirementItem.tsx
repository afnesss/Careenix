import { Check, ChevronDown, Minus, X } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'

import type { Requirement } from '@/features/analysis/types'
import { Chip } from '@/features/vacancies/components'
import { cn } from '@/shared/lib/cn'

const STATUS = {
  met: { icon: Check, tone: 'bg-success/10 text-success' },
  partial: { icon: Minus, tone: 'bg-gold/20 text-gold-hover' },
  missing: { icon: X, tone: 'bg-orange/15 text-orange' },
} as const

function RequirementItem({ requirement }: { requirement: Requirement }) {
  const { t } = useTranslation()
  const [isOpen, setIsOpen] = useState(false)
  const { icon: Icon, tone } = STATUS[requirement.status]

  return (
    <li className="bg-bg flex flex-col gap-2 rounded-xl px-3.5 py-3">
      <div className="flex items-start gap-3 cursor-pointer"
        onClick={() => setIsOpen((open) => !open)}>
        <span aria-hidden="true" className={cn('mt-px flex size-5.5 shrink-0 items-center justify-center rounded-full', tone)}>
          <Icon className="size-3.5" strokeWidth={2.5} />
        </span>
        <p className="min-w-0 flex-1 text-sm leading-normal">{requirement.text}</p>
        <Chip className={cn('font-medium', tone)}>{t(`vacancyDetail.requirements.status.${requirement.status}`)}</Chip>
        <button
          type="button"
          aria-expanded={isOpen}
          aria-label={t('vacancyDetail.requirements.showEvidence')}
          // onClick={() => setIsOpen((open) => !open)}
          className="text-text-muted hover:bg-surface-tint -mt-1 -mr-1.5 flex size-7 shrink-0 cursor-pointer items-center justify-center rounded-lg"
        >
          <ChevronDown aria-hidden="true" className={cn('size-4 transition-transform', isOpen && 'rotate-180')} />
        </button>
      </div>

      {isOpen && (
        <div className="border-border-ui bg-surface ml-8.5 flex flex-col gap-1 rounded-lg border px-3 py-2.5">
          <span className="text-text-muted text-[0.7rem] font-semibold tracking-wide uppercase">
            {t(requirement.evidence ? 'vacancyDetail.requirements.fromCv' : 'vacancyDetail.requirements.notInCv')}
          </span>
          <p className="text-sm leading-normal">{requirement.evidence ?? t('vacancyDetail.requirements.notInCvHint')}</p>
        </div>
      )}
    </li>
  )
}

export { RequirementItem }
