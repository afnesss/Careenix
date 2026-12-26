import type { TemplateProps } from './blocks'
import { ClassicTemplate } from './ClassicTemplate'
import { ModernTemplate } from './ModernTemplate'
import { TwoColumnTemplate } from './TwoColumnTemplate'

function CvTemplate(props: TemplateProps) {
  switch (props.cv.templateId) {
    case 'modern':
      return <ModernTemplate {...props} />
    case 'two-column':
      return <TwoColumnTemplate {...props} />
    default:
      return <ClassicTemplate {...props} />
  }
}

export { CvTemplate }
