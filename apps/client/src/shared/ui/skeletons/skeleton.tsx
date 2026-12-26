import { cn } from '@/shared/lib/cn'

function Skeleton({ className }: { className?: string }) {
  return (
    <div
      aria-hidden="true"
      className={cn('bg-surface-tint animate-pulse rounded-md motion-reduce:animate-none', className)}
    />
  )
}

export { Skeleton }
