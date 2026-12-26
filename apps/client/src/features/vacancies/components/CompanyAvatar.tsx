import { Building2 } from 'lucide-react'
import { useState } from 'react'

import { cn } from '@/shared/lib/cn'
import { companyInitials } from '../lib/format'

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

export { CompanyAvatar }
