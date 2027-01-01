import type { TemplateProps } from './blocks'
import { AccentTemplate } from './AccentTemplate'
import { ClassicTemplate } from './ClassicTemplate'
import { ModernTemplate } from './ModernTemplate'

function CvTemplate(props: TemplateProps) {
  switch (props.cv.templateId) {
    case 'modern':
      return <ModernTemplate {...props} />
    case 'accent':
      return <AccentTemplate {...props} />
    default:
      return <ClassicTemplate {...props} />
  }
}

export { CvTemplate }
