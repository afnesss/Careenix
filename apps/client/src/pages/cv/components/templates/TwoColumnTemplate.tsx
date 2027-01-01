import '@fontsource-variable/manrope'
import { splitSections } from '@/features/cv/lib/preview'
import { CvHeader, CvText, cvTheme, TemplateSection, type TemplateProps } from './blocks'

const SIDEBAR_KEYS = ['skills', 'languages', 'education']

const TITLE =
  'mb-[0.5em] text-[0.9em] font-bold tracking-widest text-(--cv-accent) uppercase'

const FONTS = {
  body: "'Manrope Variable', Arial, sans-serif",
  heading: "'Manrope Variable', Arial, sans-serif",
}

function TwoColumnTemplate({ cv, t, sections, name }: TemplateProps) {
  const hasSummary = sections.includes('summary')
  const { sidebar, main } = splitSections(
    sections.filter((key) => key !== 'summary'),
    SIDEBAR_KEYS,
  )
  const renderSection = (key: string, compact = false) => (
    <TemplateSection
      key={key}
      cv={cv}
      t={t}
      sectionKey={key}
      titleClassName={TITLE}
      compact={compact}
    />
  )

  return (
    <div className="flex flex-1 flex-col" style={cvTheme('#1e3a8a', '#64748b', FONTS)}>
      <div className="px-[4%] pt-[4%] pb-[1.2em] bg-gray-100">
        <CvHeader cv={cv} name={name} />
        {hasSummary && (
          <p className="mt-[0.8em] text-[0.8em] whitespace-pre-line">
            <CvText section="summary" field="summary" text={cv.content.summary ?? ''} />
          </p>
        )}
      </div>
      <div className="flex flex-1">
        <aside className="flex w-1/3 flex-col gap-[1.2em] bg-slate-100 p-[4%] pr-[3%]">
          {sidebar.map((key) => renderSection(key, true))}
        </aside>
        <main className="flex flex-1 flex-col gap-[1.2em] p-[4%] pr-[5%]">
          {main.map((key) => renderSection(key))}
        </main>
      </div>
    </div>
  )
}

export { TwoColumnTemplate }
