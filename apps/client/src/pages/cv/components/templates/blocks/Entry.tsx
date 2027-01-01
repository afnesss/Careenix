import type { ReactNode } from 'react'

import type { CvTextItem } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { CvText } from './CvText'
import { BULLET_LIST } from './TextLines'

//jeden item v sekci (1 experience, volunteering etc)
function Entry({
  section,
  itemId,
  title,
  date,
  meta,
  description,
  highlights = [],
  compact = false,
}: {
  section: string
  itemId?: string
  title?: string
  date?: ReactNode
  meta?: string
  description?: string | null
  highlights?: CvTextItem[]
  compact?: boolean
}) {
  return (
    <div className="">
      {(title || date) && (
        <div
          className={cn('flex', compact ? 'flex-col' : 'items-baseline justify-between gap-[1em]')}
        >
          <p className="font-semibold">{title}</p>
          {date && <p className="shrink-0 text-(--cv-muted)">{date}</p>}
        </div>
      )}
      {meta && <p className="text-(--cv-muted)">{meta}</p>}
      {description && (
        <div className="mt-[0.2em] whitespace-pre-line">
          <CvText section={section} itemId={itemId} field="description" text={description} lines />
        </div>
      )}
      {highlights.length > 0 && (
        <ul className={cn('mt-[0.2em]', BULLET_LIST)}>
          {highlights.map((item) => (
            <li key={item.id}>
              <CvText section={section} itemId={item.id} field="text" text={item.text} />
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}

export { Entry }
