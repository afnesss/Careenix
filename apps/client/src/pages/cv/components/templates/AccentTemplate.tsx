import '@fontsource-variable/manrope'
import { CvHeader, cvTheme, TemplateSection, type TemplateProps } from './blocks'

const TITLE =
  'mb-[0.6em] w-fit border-b-[0.15em] border-(--cv-accent) pb-[0.15em] text-[0.85em] font-extrabold tracking-widest text-(--cv-accent) uppercase'

const FONTS = {
  body: "'Manrope Variable', Arial, sans-serif",
  heading: "'Manrope Variable', Arial, sans-serif",
}

function AccentTemplate({ cv, t, sections, name }: TemplateProps) {
  return (
    <div className="flex flex-1 flex-col" style={cvTheme('#1e3a8a', '#64748b', FONTS, '"▸ "')}>
      <CvHeader
        cv={cv}
        name={name}
        className="border-l-[0.5em] border-(--cv-accent) bg-gray-100 px-[5%] py-[4%]"
      />
      <div className="flex flex-col gap-[1.4em] px-[5%] py-[4%]">
        {sections.map((key) => (
          <TemplateSection
            key={key}
            cv={cv}
            t={t}
            sectionKey={key}
            titleClassName={TITLE}
            skillChips
          />
        ))}
      </div>
    </div>
  )
}

export { AccentTemplate }
