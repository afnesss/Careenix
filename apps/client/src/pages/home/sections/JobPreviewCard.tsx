import { cn } from '@/shared/lib/cn'

type JobPreviewCardProps = {
  source: string
  match: string
  title: string
  details: string
  reason: string
  className?: string
  matchClassName?: string
  reasonClassName?: string
}

function JobPreviewCard({
  source,
  match,
  title,
  details,
  reason,
  className,
  matchClassName,
  reasonClassName,
}: JobPreviewCardProps) {
  return (
    <article className={cn('rounded-2xl bg-surface p-5 shadow-xl', className)}>
      <div className="flex items-center justify-between gap-2">
        <span className="rounded-full bg-surface-tint px-2.5 py-1 font-mono text-xs text-text-muted">
          {source}
        </span>
        <span className={cn('rounded-full px-2.5 py-1 font-mono text-xs', matchClassName)}>
          {match}
        </span>
      </div>

      <h2 className="mt-4 text-lg font-semibold">{title}</h2>
      <p className="mt-1 text-sm text-text-muted">{details}</p>

      <div className={cn('mt-4 rounded-xl p-3 font-mono text-xs', reasonClassName)}>
        {reason}
      </div>
    </article>
  )
}

export { JobPreviewCard }
