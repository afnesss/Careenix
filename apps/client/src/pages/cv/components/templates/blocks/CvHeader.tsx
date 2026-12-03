import { joinParts } from '@/features/cv/lib/preview'
import type { Cv } from '@/features/cv/types'
import { countryName } from '@/shared/lib/countries'

function CvHeader({ cv, name }: { cv: Cv; name: string }) {
  const { personal, content } = cv
  const contacts = joinParts([
    personal.email,
    personal.phone,
    joinParts(
      [personal.city, personal.countryCode && countryName(personal.countryCode, content.language)],
      ', ',
    ),
  ])

  return (
    <header className="flex flex-col gap-[0.2em]">
      <p className="font-display text-[1.9em] leading-tight font-bold text-(--cv-accent)">{name}</p>
      {content.headline && <p className="text-[1.1em]">{content.headline}</p>}
      {contacts && <p className="text-(--cv-muted)">{contacts}</p>}
    </header>
  )
}

export { CvHeader }
