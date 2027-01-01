import type { TFunction } from 'i18next'

import { findCustomSection, formatRange, joinParts } from '@/features/cv/lib/preview'
import type { Cv } from '@/features/cv/types'
import { formatMonthYear } from '@/shared/lib/date'
import { languageName } from '@/shared/lib/languages'
import { CvText } from './CvText'
import { Entry } from './Entry'

function SectionBody({
  cv,
  t,
  sectionKey,
  compact,
}: {
  cv: Cv
  t: TFunction
  sectionKey: string
  compact: boolean
}) {
  const { content } = cv

  switch (sectionKey) {
    case 'summary':
      return (
        <p className="whitespace-pre-line">
          <CvText section="summary" field="summary" text={content.summary ?? ''} />
        </p>
      )

    case 'experience':
    case 'volunteer':
      return content[sectionKey].map((item) => (
        <Entry
          key={item.id}
          section={sectionKey}
          itemId={item.id}
          compact={compact}
          title={item.title}
          date={formatRange(item.startDate, item.endDate, item.isCurrent, t, content.language)}
          meta={joinParts([item.company, item.city])}
          description={item.description}
          highlights={item.highlights}
        />
      ))

    case 'education':
      return content.education.map((item) => (
        <Entry
          key={item.id}
          section={sectionKey}
          itemId={item.id}
          compact={compact}
          title={item.institution}
          date={formatRange(item.startDate, item.endDate, item.isCurrent, t, content.language)}
          meta={joinParts([item.degree, item.field], ', ')}
        />
      ))

    case 'projects':
      return content.projects.map((item) => (
        <Entry
          key={item.id}
          section={sectionKey}
          itemId={item.id}
          compact={compact}
          title={item.name}
          date={formatRange(item.startDate, item.endDate, item.isCurrent, t, content.language)}
          meta={item.url ?? undefined}
          description={item.description}
          highlights={item.highlights}
        />
      ))

    case 'certificates':
    case 'awards':
    case 'publications':
      return content[sectionKey].map((item) => (
        <Entry
          key={item.id}
          section={sectionKey}
          itemId={item.id}
          compact={compact}
          title={item.name}
          date={item.date && formatMonthYear(item.date, content.language)}
          meta={joinParts([item.issuer, item.url])}
          description={item.description}
        />
      ))

    case 'skills':
      return content.skills
        .filter((group) => group.skills.length > 0)
        .map((group) =>
          compact ? (
            <div key={group.id}>
              {group.title && <p className="font-semibold text-(--cv-accent)">{group.title}</p>}
              {group.skills.map((skill) => (
                <p key={skill}>{skill}</p>
              ))}
            </div>
          ) : (
            <p key={group.id}>
              {group.title && (
                <span className="font-semibold text-(--cv-accent)">{group.title}: </span>
              )}
              {group.skills.join(', ')}
            </p>
          ),
        )

    case 'languages': {
      const lines = content.languages.map((language) =>
        joinParts(
          [
            languageName(language.code, content.language),
            language.level && t(`languageLevel.${language.level.toLowerCase()}`),
          ],
          ' — ',
        ),
      )
      return compact ? lines.map((line) => <p key={line}>{line}</p>) : <p>{lines.join(', ')}</p>
    }

    case 'interests':
      return <p>{content.interests.map((item) => item.text).join(', ')}</p>

    default:
      return <Entry section="customSections" highlights={findCustomSection(content, sectionKey)?.items} />
  }
}

export { SectionBody }
