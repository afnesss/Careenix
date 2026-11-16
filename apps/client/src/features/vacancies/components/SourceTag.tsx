import { useState } from 'react'

import { cn } from '@/shared/lib/cn'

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

export { SourceTag }
