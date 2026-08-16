import { type LucideIcon } from 'lucide-react'
import * as React from 'react'

import { cn } from '@/shared/lib/cn'

const TONE_CLASSES = {
  success: 'bg-success/10 text-success',
  error: 'bg-error/10 text-error',
  neutral: 'bg-surface-tint text-text-muted',
} as const

type StatusCardProps = {
  icon: LucideIcon
  tone: keyof typeof TONE_CLASSES
  title: string
  description: React.ReactNode
  spin?: boolean
  children?: React.ReactNode
}

function StatusCard({ icon: Icon, tone, title, description, spin = false, children }: StatusCardProps) {
  return (
    <div className="text-center">
      <span
        aria-hidden="true"
        className={cn(
          'mx-auto flex size-14 items-center justify-center rounded-2xl',
          TONE_CLASSES[tone],
        )}
      >
        <Icon className={cn('size-7', spin && 'animate-spin motion-reduce:animate-none')} />
      </span>

      <h1 className="mt-6 text-2xl font-semibold tracking-tight">{title}</h1>
      <p className="mt-3 text-sm text-text-muted">{description}</p>

      {children && <div className="mt-8 flex flex-col gap-3">{children}</div>}
    </div>
  )
}

export { StatusCard }
