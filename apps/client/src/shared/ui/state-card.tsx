import type { ReactNode } from 'react'

import { cn } from '@/shared/lib/cn'

type StateCardProps = {
  icon: ReactNode
  title: string
  description: string
  children?: ReactNode
  className?: string
}

function StateCard({ icon, title, description, children, className }: StateCardProps) {
  return (
    <div
      className={cn(
        'flex flex-col items-center gap-4 rounded-2xl border border-border-ui bg-surface px-6 py-12 text-center shadow-sm',
        className,
      )}
    >
      <span
        aria-hidden="true"
        className="flex size-12 items-center justify-center rounded-2xl bg-soft text-soft-ink [&_svg]:size-6"
      >
        {icon}
      </span>
      <div className="flex max-w-md flex-col gap-1.5">
        <h2 className="text-lg font-semibold">{title}</h2>
        <p className="text-sm text-text-muted">{description}</p>
      </div>
      {children && <div className="flex flex-wrap justify-center gap-2">{children}</div>}
    </div>
  )
}

export { StateCard }
