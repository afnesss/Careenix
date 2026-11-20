import type { LucideIcon } from 'lucide-react'

import { cn } from '@/shared/lib/cn'

function IconChip({ icon: Icon, className }: { icon: LucideIcon; className?: string }) {
  return (
    <span
      aria-hidden="true"
      className={cn(
        'bg-gold-ink/20 text-gold-ink flex size-8 shrink-0 items-center justify-center rounded-lg',
        className,
      )}
    >
      <Icon className="size-4" />
    </span>
  )
}

export { IconChip }
