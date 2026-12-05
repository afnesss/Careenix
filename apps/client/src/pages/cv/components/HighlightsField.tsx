import { useTranslation } from 'react-i18next'

import { Label } from '@/shared/ui/label'
import { TextItemsField } from './TextItemsField'

type HighlightsPath =
  | `content.experience.${number}`
  | `content.volunteer.${number}`
  | `content.projects.${number}`

function HighlightsField({ path }: { path: HighlightsPath }) {
  const { t } = useTranslation()

  return (
    <div className="flex flex-col gap-2">
      <Label>{t('cv.editor.fields.highlights')}</Label>
      <TextItemsField
        path={`${path}.highlights`}
        itemLabel={(number) => t('cv.editor.fields.highlight', { number })}
        addLabel={t('cv.editor.addHighlight')}
        removeLabel={t('cv.editor.removeHighlight')}
        addVariant="underlined"
      />
    </div>
  )
}

export { HighlightsField }
