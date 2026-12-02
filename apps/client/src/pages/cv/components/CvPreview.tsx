import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'

function PreviewSection({ title, children }: { title: string; children: ReactNode }) {
  return (
    <section>
      <h3 className="mb-[0.5em] border-b border-neutral-200 pb-[0.2em] text-[0.8em] font-semibold tracking-widest text-neutral-500 uppercase">
        {title}
      </h3>
      <div className="flex flex-col gap-[0.6em]">{children}</div>
    </section>
  )
}

function CvPreview({ cv, fitPage = false }: { cv: Cv; fitPage?: boolean }) {
  const { i18n, t: uiT } = useTranslation()
  const t = i18n.getFixedT(cv.content.language || i18n.resolvedLanguage || 'en')
  const { personal, content } = cv

  const range = (start: string | null, end: string | null, isCurrent: boolean) => {
    const to = isCurrent ? t('cv.preview.present') : end
    return [start, to].filter(Boolean).join(' – ')
  }

  const sectionTitle = (section: string) =>
    content.sectionTitles.find((item) => item.section === section)?.title ||
    t(`cv.editor.sections.${section}`)

  const contacts = [
    personal.email,
    personal.phone,
    [personal.city, personal.countryCode].filter(Boolean).join(', '),
  ]
    .filter(Boolean)
    .join(' · ')

  return (
    <div className="@container w-full">
      <article
        style={{ fontSize: '2.1cqw', padding: '7cqw' }}
        className={cn(
          'flex aspect-210/297 w-full flex-col gap-[1.2em] rounded-sm bg-white leading-snug text-neutral-900 shadow-md',
          fitPage && 'overflow-y-auto overscroll-contain',
        )}
      >
        <header className="flex flex-col gap-[0.2em]">
          <p className="font-display text-[1.9em] leading-tight font-bold">
            {personal.fullName || uiT('cv.editor.fields.fullName')}
          </p>
          {content.headline && <p className="text-[1.1em]">{content.headline}</p>}
          {contacts && <p className="text-neutral-500">{contacts}</p>}
        </header>

        {content.summary && (
          <PreviewSection title={sectionTitle('summary')}>
            <p className="whitespace-pre-line">{content.summary}</p>
          </PreviewSection>
        )}

        {content.experience.length > 0 && (
          <PreviewSection title={sectionTitle('experience')}>
            {content.experience.map((item) => (
              <div key={item.id}>
                <p className="font-semibold">
                  {[item.title, item.company].filter(Boolean).join(' · ')}
                </p>
                <p className="text-neutral-500">
                  {[range(item.startDate, item.endDate, item.isCurrent), item.city]
                    .filter(Boolean)
                    .join(' · ')}
                </p>
                {item.description && (
                  <p className="mt-[0.2em] whitespace-pre-line">{item.description}</p>
                )}
                {item.highlights.length > 0 && (
                  <ul className="mt-[0.2em] list-disc pl-[1.2em]">
                    {item.highlights.map((highlight) => (
                      <li key={highlight.id}>{highlight.text}</li>
                    ))}
                  </ul>
                )}
              </div>
            ))}
          </PreviewSection>
        )}

        {content.education.length > 0 && (
          <PreviewSection title={sectionTitle('education')}>
            {content.education.map((item) => (
              <div key={item.id}>
                <p className="font-semibold">{item.institution}</p>
                <p className="text-neutral-500">
                  {[
                    [item.degree, item.field].filter(Boolean).join(', '),
                    range(item.startDate, item.endDate, item.isCurrent),
                  ]
                    .filter(Boolean)
                    .join(' · ')}
                </p>
              </div>
            ))}
          </PreviewSection>
        )}

        {content.projects.length > 0 && (
          <PreviewSection title={sectionTitle('projects')}>
            {content.projects.map((item) => (
              <div key={item.id}>
                <p className="font-semibold">{item.name}</p>
                {(item.url || item.startDate) && (
                  <p className="text-neutral-500">
                    {[range(item.startDate, item.endDate, item.isCurrent), item.url]
                      .filter(Boolean)
                      .join(' · ')}
                  </p>
                )}
                {item.description && (
                  <p className="mt-[0.2em] whitespace-pre-line">{item.description}</p>
                )}
                {item.highlights.length > 0 && (
                  <ul className="mt-[0.2em] list-disc pl-[1.2em]">
                    {item.highlights.map((highlight) => (
                      <li key={highlight.id}>{highlight.text}</li>
                    ))}
                  </ul>
                )}
              </div>
            ))}
          </PreviewSection>
        )}

        {content.skills.length > 0 && (
          <PreviewSection title={sectionTitle('skills')}>
            <p>{content.skills.map((skill) => skill.name).join(', ')}</p>
          </PreviewSection>
        )}

        {content.languages.length > 0 && (
          <PreviewSection title={sectionTitle('languages')}>
            <p>
              {content.languages
                .map((language) =>
                  [
                    t(`languageName.${language.code}`, { defaultValue: language.code }),
                    language.level && t(`languageLevel.${language.level.toLowerCase()}`),
                  ]
                    .filter(Boolean)
                    .join(' — '),
                )
                .join(', ')}
            </p>
          </PreviewSection>
        )}
      </article>
    </div>
  )
}

export { CvPreview }
