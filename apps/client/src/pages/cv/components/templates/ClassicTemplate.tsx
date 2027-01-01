import '@fontsource-variable/source-serif-4'
import { CvHeader, cvTheme, TemplateSection, type TemplateProps } from './blocks'

const TITLE =
  'mb-[0.5em] border-b border-neutral-300 pb-[0.2em] text-[0.8em] font-semibold tracking-widest text-neutral-500 uppercase'

const FONTS = {
  body: "'Source Serif 4 Variable', Georgia, serif",
  heading: "'Source Serif 4 Variable', Georgia, serif",
}

function ClassicTemplate({ cv, t, sections, name }: TemplateProps) {
  return (
    <div
      className="flex flex-1 flex-col gap-[1.2em] px-[6%] py-[5%]"
      style={cvTheme('#171717', '#737373', FONTS)}
    >
      <CvHeader cv={cv} name={name} className="text-center [&_p]:justify-center" />
      {sections.map((key) => (
        <TemplateSection key={key} cv={cv} t={t} sectionKey={key} titleClassName={TITLE} />
      ))}
    </div>
  )
}

export { ClassicTemplate }
