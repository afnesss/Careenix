import { CvHeader, cvTheme, TemplateSection, type TemplateProps } from './blocks'

const TITLE =
  'mb-[0.5em] border-b border-neutral-200 pb-[0.2em] text-[0.8em] font-semibold tracking-widest text-neutral-500 uppercase'

function ClassicTemplate({ cv, t, sections, name }: TemplateProps) {
  return (
    <div className="flex flex-1 flex-col gap-[1.2em] p-[6%]" style={cvTheme('#171717', '#737373')}>
      <CvHeader cv={cv} name={name} />
      {sections.map((key) => (
        <TemplateSection key={key} cv={cv} t={t} sectionKey={key} titleClassName={TITLE} />
      ))}
    </div>
  )
}

export { ClassicTemplate }
