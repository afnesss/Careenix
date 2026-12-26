import { cn } from '@/shared/lib/cn'

/* Shared heading block so every section opens with the same rhythm. */
function SectionHeading({
  eyebrow,
  title,
  description,
  id,
  className,
}: {
  eyebrow: string
  title: string
  description?: string
  id?: string
  className?: string
}) {
  return (
    <div className={cn('max-w-2xl', className)}>
      <p className="text-sm font-medium tracking-wide text-accent uppercase">{eyebrow}</p>
      <h2 id={id} className="mt-3 text-2xl font-semibold tracking-tight text-balance sm:text-3xl">
        {title}
      </h2>
      {description && <p className="mt-4 text-base text-text-muted">{description}</p>}
    </div>
  )
}

export { SectionHeading }
