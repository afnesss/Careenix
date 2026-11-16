import type { ReactNode } from 'react'

import { cn } from '@/shared/lib/cn'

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

export { Chip }
