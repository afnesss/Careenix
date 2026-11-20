import { AlignLeft } from 'lucide-react'
import { useFormContext } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { EditorSection } from '../EditorSection'
import { nullable, TextAreaField, useErrorText } from '../fields'

function SummarySection() {
  const { t } = useTranslation()
  const errorText = useErrorText()
  const {
    register,
    formState: { errors },
  } = useFormContext<Cv>()

  return (
    <EditorSection title={t('cv.editor.sections.summary')} icon={AlignLeft}>
      <TextAreaField
        label={t('cv.editor.fields.summary')}
        {...register('content.summary', nullable)}
        error={errorText(errors.content?.summary)}
      />
    </EditorSection>
  )
}

export { SummarySection }
