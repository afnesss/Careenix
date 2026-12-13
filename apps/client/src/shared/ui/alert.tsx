import type { LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'

import { cn } from '@/shared/lib/cn'

const TONE_CLASSES = {
  error: 'border-error/25 bg-error/10 text-error',
  warning: 'border-warning/30 bg-warning/10 text-warning',
  neutral: 'border-transparent bg-surface-tint text-text-muted',
} as const

type AlertProps = {
  icon: LucideIcon
  tone: keyof typeof TONE_CLASSES
  children: ReactNode
  action?: ReactNode
  className?: string
}

function Alert({ icon: Icon, tone, children, action, className }: AlertProps) {
  return (
    <div
      role={tone === 'error' ? 'alert' : 'status'}
      className={cn('flex flex-wrap items-center gap-3 rounded-2xl border px-4 py-3.5', TONE_CLASSES[tone], className)}
    >
      <Icon aria-hidden="true" className="size-5 shrink-0" />
      <div className="text-text-body min-w-0 flex-1 text-sm">{children}</div>
      {action}
    </div>
  )
}

export { Alert }
