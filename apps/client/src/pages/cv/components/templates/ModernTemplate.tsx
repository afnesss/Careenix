import '@fontsource-variable/inter'
import { CvHeader, cvTheme, TemplateSection, type TemplateProps } from './blocks'

const TITLE = 'mb-[0.4em] border-l-[0.25em] border-(--cv-accent) pl-[0.5em] text-[0.95em] font-bold text-(--cv-accent)'

const FONTS = {
  body: "'Inter Variable', Arial, sans-serif",
  heading: "'Inter Variable', Arial, sans-serif",
}

function ModernTemplate({ cv, t, sections, name }: TemplateProps) {
  return (
    <div
      className="flex flex-1 flex-col text-slate-700"
      style={cvTheme('#0f766e', '#64748b', FONTS, '"– "')}
    >
      <CvHeader
        cv={cv}
        name={name}
        className="bg-teal-800 px-[5%] py-[4%] text-white"
        style={cvTheme('#ffffff', '#ccfbf1')}
      />
      <div className="flex flex-col gap-[1.2em] px-[5%] py-[4%]">
        {sections.map((key) => (
          <TemplateSection key={key} cv={cv} t={t} sectionKey={key} titleClassName={TITLE} />
        ))}
      </div>
    </div>
  )
}

export { ModernTemplate }
