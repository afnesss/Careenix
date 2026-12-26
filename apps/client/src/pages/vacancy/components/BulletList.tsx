import { cn } from '@/shared/lib/cn'

function BulletList({ items, dotClassName }: { items: string[]; dotClassName: string }) {
  return (
    <ul className="flex flex-col gap-2 text-sm leading-relaxed">
      {items.map((item) => (
        <li key={item} className="flex gap-2.5">
          <span aria-hidden="true" className={cn('mt-2 size-1.5 shrink-0 rounded-full', dotClassName)} />
          {item}
        </li>
      ))}
    </ul>
  )
}

export { BulletList }
