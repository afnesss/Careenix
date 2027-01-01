import { cn } from '@/shared/lib/cn'

type BreakdownItem = { key: string; count: number; tone: string; label: string }

function Breakdown({ items, className }: { items: BreakdownItem[]; className?: string }) {
  const visible = items.filter((item) => item.count > 0)

  return (
    <div className={cn('flex flex-col gap-1.5', className)}>
      <div aria-hidden="true" className="flex h-2 gap-0.5 overflow-hidden rounded-full">
        {visible.map((item) => (
          <span key={item.key} className={item.tone} style={{ flexGrow: item.count }} />
        ))}
      </div>
      <ul className="text-text-muted flex flex-wrap gap-x-3.5 gap-y-1 text-xs">
        {visible.map((item) => (
          <li key={item.key} className="flex items-center gap-1.5">
            <span aria-hidden="true" className={cn('size-2 rounded-full', item.tone)} />
            {item.label}
            <strong>{item.count}</strong>
          </li>
        ))}
      </ul>
    </div>
  )
}

export type { BreakdownItem }

export { Breakdown }
