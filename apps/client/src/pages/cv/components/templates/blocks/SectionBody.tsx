import type { TFunction } from 'i18next'

import {
  findCustomSection,
  formatRange,
  joinParts,
  skillGroups,
} from '@/features/cv/lib/preview'
import type { Cv } from '@/features/cv/types'
import { formatMonthYear } from '@/shared/lib/date'
import { languageName } from '@/shared/lib/languages'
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
      return <p className="whitespace-pre-line">{content.summary}</p>

    case 'experience':
    case 'volunteer':
      return content[sectionKey].map((item) => (
        <Entry
          key={item.id}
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
          compact={compact}
          title={item.name}
          date={item.date && formatMonthYear(item.date, content.language)}
          meta={joinParts([item.issuer, item.url])}
          description={item.description}
        />
      ))

    case 'skills':
      return skillGroups(content.skills).map((group) => {
        const label = t(`cv.skillCategories.${group.category}`)

        return compact ? (
          <div key={group.category}>
            <p className="font-semibold text-(--cv-accent)">{label}</p>
            {group.names.map((skill) => (
              <p key={skill}>{skill}</p>
            ))}
          </div>
        ) : (
          <p key={group.category}>
            <span className="font-semibold text-(--cv-accent)">{label}:</span>{' '}
            {group.names.join(', ')}
          </p>
        )
      })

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
      return <Entry highlights={findCustomSection(content, sectionKey)?.items} />
  }
}

export { SectionBody }
