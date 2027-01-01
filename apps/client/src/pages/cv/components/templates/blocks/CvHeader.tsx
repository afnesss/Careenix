import type { CSSProperties } from 'react'

import { joinParts } from '@/features/cv/lib/preview'
import type { Cv } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { getContacts } from './contacts'
import { CvText } from './CvText'

function CvHeader({
  cv,
  name,
  className,
  style,
}: {
  cv: Cv
  name: string
  className?: string
  style?: CSSProperties
}) {
  const { contacts, location, links } = getContacts(cv)
  const contactLine = joinParts([...contacts, location])

  return (
    <header className={cn('flex flex-col gap-[0.2em]', className)} style={style}>
      <p className="font-(family-name:--cv-heading) text-[1.9em] leading-tight font-bold text-(--cv-accent)">
        {name}
      </p>
      {cv.content.headline && (
        <p className="text-[1.1em]">
          <CvText section="headline" field="headline" text={cv.content.headline} />
        </p>
      )}
      {contactLine && <p className="text-[0.8em] text-(--cv-muted)">{contactLine}</p>}
      {links.length > 0 && (
        <p className="flex flex-wrap gap-x-[0.8em] text-[0.8em] text-(--cv-muted)">
          {links.map((link) => (
            <span key={link.url}>
              <a
                href={/^https?:\/\//i.test(link.url) ? link.url : `https://${link.url}`}
                target="_blank"
                rel="noreferrer"
                className="underline underline-offset-2"
              >
                {link.url.replace(/^https?:\/\//i, '')}
              </a>
            </span>
          ))}
        </p>
      )}
    </header>
  )
}

export { CvHeader }
