import type { LucideIcon } from 'lucide-react'
import { useId, type ReactNode } from 'react'

import { cn } from '@/shared/lib/cn'

const ICON_TONES = {
  accent: 'bg-accent/15 text-accent',
  success: 'bg-success/10 text-success',
} as const

type SectionCardProps = {
  icon: LucideIcon
  iconTone?: keyof typeof ICON_TONES
  title: string
  aside?: ReactNode
  children: ReactNode
}

function SectionCard({ icon: Icon, iconTone = 'accent', title, aside, children }: SectionCardProps) {
  const titleId = useId()

  return (
    <section
      aria-labelledby={titleId}
      className="border-border-ui bg-surface flex flex-col gap-4 rounded-2xl border p-5"
    >
      <div className="flex flex-wrap items-center gap-3">
        <span
          aria-hidden="true"
          className={cn('flex size-8 items-center justify-center rounded-lg', ICON_TONES[iconTone])}
        >
          <Icon className="size-4" />
        </span>
        <h2 id={titleId} className="flex-1 text-base font-semibold">
          {title}
        </h2>
        {aside}
      </div>
      {children}
    </section>
  )
}

export { SectionCard }
