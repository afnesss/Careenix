import type { CvTextItem } from '@/features/cv/types'

function Entry({
  title,
  meta,
  description,
  highlights = [],
}: {
  title?: string
  meta?: string
  description?: string | null
  highlights?: CvTextItem[]
}) {
  return (
    <div className=''>
      {title && <p className="font-semibold text-(--cv-accent)">{title}</p>}
      {meta && <p className="text-(--cv-muted)">{meta}</p>}
      {description && <p className="mt-[0.2em] whitespace-pre-line">{description}</p>}
      {highlights.length > 0 && (
        <ul className="mt-[0.2em] list-disc pl-[1.2em]">
          {highlights.map((item) => (
            <li key={item.id}>{item.text}</li>
          ))}
        </ul>
      )}
    </div>
  )
}

export { Entry }
