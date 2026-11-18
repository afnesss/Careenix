import { ChevronDown, type LucideIcon } from 'lucide-react'
import { Collapsible } from 'radix-ui'
import { useRef, type AnimationEvent, type ReactNode } from 'react'

import { IconChip } from './IconChip'

function EditorSection({
  title,
  icon,
  count,
  children,
}: {
  title: string
  icon: LucideIcon
  count?: number
  children: ReactNode
}) {
  const sectionRef = useRef<HTMLDivElement>(null)

  function handleAnimationEnd(event: AnimationEvent<HTMLDivElement>) {
    if (event.target !== event.currentTarget || event.animationName !== 'collapsible-down') return
    sectionRef.current?.scrollIntoView({ behavior: 'smooth', block: 'start' })
  }

  return (
    <Collapsible.Root
      ref={sectionRef}
      defaultOpen
      className="group border-border-ui bg-surface shrink-0 overflow-hidden rounded-2xl border shadow-sm"
    >
      <Collapsible.Trigger className="hover:bg-soft/40 focus-visible:outline-gold-ink flex w-full cursor-pointer items-center gap-3 px-4 py-3 text-left font-semibold transition-colors duration-150 outline-none focus-visible:outline-2 focus-visible:-outline-offset-2 motion-reduce:transition-none">
        <IconChip icon={icon} />
        <span className="min-w-0 flex-1">{title}</span>
        {count !== undefined && count > 0 && (
          <span className="bg-soft text-soft-ink rounded-full px-2 py-0.5 text-xs font-medium tabular-nums">
            {count}
          </span>
        )}
        <ChevronDown
          aria-hidden="true"
          className="text-text-muted size-4 transition-transform duration-200 group-data-[state=open]:rotate-180 motion-reduce:transition-none"
        />
      </Collapsible.Trigger>
      <Collapsible.Content
        className="overflow-hidden data-[state=open]:animate-collapsible-down 
        data-[state=closed]:animate-collapsible-up motion-reduce:animate-none "
        onAnimationEnd={handleAnimationEnd}>
        <div className="border-border-ui flex flex-col gap-4 border-t p-2.5 md:p-4">
          {children}
        </div>
      </Collapsible.Content>
    </Collapsible.Root>
  )
}

export { EditorSection }
