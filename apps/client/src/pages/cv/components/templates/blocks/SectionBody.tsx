import type { TFunction } from 'i18next'

import { findCustomSection, formatRange, joinParts } from '@/features/cv/lib/preview'
import type { Cv } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { formatMonthYear } from '@/shared/lib/date'
import { languageName } from '@/shared/lib/languages'
import { CvText } from './CvText'
import { Entry } from './Entry'

function SectionBody({
  cv,
  t,
  sectionKey,
  compact,
  skillChips = false,
}: {
  cv: Cv
  t: TFunction
  sectionKey: string
  compact: boolean
  skillChips?: boolean
}) {
  const { content } = cv

  const datesOf = (
    section: string,
    item: { id: string; startDate: string | null; endDate: string | null; isCurrent: boolean },
  ) => {
    const range = formatRange(item.startDate, item.endDate, item.isCurrent, t, content.language)
    return item.startDate ? (
      range
    ) : (
      <CvText section={section} itemId={item.id} field="startDate" text={range} />
    )
  }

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
          date={datesOf(sectionKey, item)}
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
          date={datesOf(sectionKey, item)}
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
        .map((group) => {
          const skills = (
            <CvText
              section="skills"
              itemId={group.id}
              field="skills"
              text={group.skills.join(', ')}
              fallback={
                skillChips ? (
                  <ul className="flex flex-wrap gap-[0.4em]">
                    {group.skills.map((skill) => (
                      <li
                        key={skill}
                        className="rounded-full bg-slate-100 px-[0.7em] py-[0.15em] text-(--cv-accent)"
                      >
                        {skill}
                      </li>
                    ))}
                  </ul>
                ) : compact ? (
                  group.skills.map((skill) => <p key={skill}>{skill}</p>)
                ) : undefined
              }
            />
          )
          return skillChips || compact ? (
            <div key={group.id} className={cn(skillChips && 'flex flex-col gap-[0.3em]')}>
              {group.title && <p className="font-semibold text-(--cv-accent)">{group.title}</p>}
              {skills}
            </div>
          ) : (
            <p key={group.id}>
              {group.title && (
                <span className="font-semibold text-(--cv-accent)">{group.title}: </span>
              )}
              {skills}
            </p>
          )
        })

    case 'languages': {
      const items = content.languages.map((language) => (
        <span key={language.id}>
          {languageName(language.code, content.language)}
          <CvText
            section="languages"
            itemId={language.id}
            field="level"
            text={language.level ? ` — ${t(`languageLevel.${language.level.toLowerCase()}`)}` : ''}
          />
        </span>
      ))
      return compact ? (
        items.map((item) => <p key={item.key}>{item}</p>)
      ) : (
        <p>{items.map((item, index) => [index > 0 && ', ', item])}</p>
      )
    }

    case 'interests':
      return <p>{content.interests.map((item) => item.text).join(', ')}</p>

    default:
      return (
        <Entry
          section="customSections"
          highlights={findCustomSection(content, sectionKey)?.items}
        />
      )
  }
}

export { SectionBody }
