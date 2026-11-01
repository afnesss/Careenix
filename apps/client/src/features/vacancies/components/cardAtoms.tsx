import { Building2 } from 'lucide-react'
import { useState, type ReactNode } from 'react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { companyInitials } from '../lib/format'
import type { SeniorityMeter } from '../lib/seniority'

type CompanyAvatarProps = {
  company: string | null
  logoUrl: string | null
  className?: string
  labelClassName?: string
}

function CompanyAvatar({ company, logoUrl, className, labelClassName }: CompanyAvatarProps) {
  const [failed, setFailed] = useState(false)

  const initials = companyInitials(company)
  const showLogo = Boolean(logoUrl) && !failed

  return (
    <span
      aria-hidden="true"
      className={cn(
        'bg-soft text-soft-ink flex size-10 shrink-0 items-center justify-center overflow-hidden rounded-xl',
        className,
      )}
    >
      {showLogo && logoUrl ? (
        <img
          src={logoUrl}
          alt=""
          loading="lazy"
          onError={() => setFailed(true)}
          className="size-full object-contain"
        />
      ) : initials ? (
        <span className={cn('font-display text-sm font-semibold mt-0.5', labelClassName)}>{initials}</span>
      ) : (
        <Building2 className="size-4" />
      )}
    </span>
  )
}

type SourceTagProps = {
  name: string
  logoUrl: string | null
  className?: string
}

function SourceTag({ name, logoUrl, className }: SourceTagProps) {
  const [failed, setFailed] = useState(false)

  return (
    <span
      className={cn(
        'text-text-muted inline-flex min-w-0 items-center gap-1.5 font-mono text-xs',
        className,
      )}
    >
      {logoUrl && !failed ? (
        <img
          src={logoUrl}
          alt=""
          loading="lazy"
          onError={() => setFailed(true)}
          className="size-3.5 shrink-0 rounded-[3px] object-contain"
        />
      ) : null}
      <span className="truncate">{name}</span>
    </span>
  )
}

function Chip({ children, className }: { children: ReactNode; className?: string }) {
  return (
    <span
      className={cn(
        'inline-flex max-w-full items-center rounded-full px-2 py-0.5 text-xs whitespace-nowrap',
        className,
      )}
    >
      {children}
    </span>
  )
}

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

export { Chip, CompanyAvatar, SeniorityProgress, SourceTag }
