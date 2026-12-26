import { Heart } from 'lucide-react'
import { useFormContext, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { EditorSection } from '../EditorSection'
import { TextItemsField } from '../TextItemsField'

function InterestsSection() {
  const { t } = useTranslation()
  const { control } = useFormContext<Cv>()
  const interests = useWatch({ control, name: 'content.interests' })

  return (
    <EditorSection section="interests" icon={Heart} count={interests.length}>
      <TextItemsField
        path="content.interests"
        itemLabel={(number) => t('cv.editor.fields.interest', { number })}
        addLabel={t('cv.editor.addInterest')}
        removeLabel={t('cv.editor.removeItem')}
      />
    </EditorSection>
  )
}

export { InterestsSection }
