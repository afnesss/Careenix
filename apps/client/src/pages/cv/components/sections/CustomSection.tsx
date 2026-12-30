import { List } from 'lucide-react'
import { useFormContext, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import { CUSTOM_SECTION_PREFIX, type Cv } from '@/features/cv/types'
import { EditorSectionCard } from '../EditorSection'
import { TextItemsField } from '../TextItemsField'

function CustomSection({ index }: { index: number }) {
  const { t } = useTranslation()
  const { control, getValues, setValue } = useFormContext<Cv>()
  const section = useWatch({ control, name: `content.customSections.${index}` })

  const rename = (next: string) => {
    const trimmed = next.trim()
    if (!trimmed || trimmed === section.title) return
    setValue(`content.customSections.${index}.title`, trimmed, { shouldDirty: true })
  }

  const removeSection = () => {
    setValue(
      'content.customSections',
      getValues('content.customSections').filter((item) => item.id !== section.id),
      { shouldDirty: true },
    )
    setValue(
      'content.sectionOrder',
      getValues('content.sectionOrder').filter((key) => key !== CUSTOM_SECTION_PREFIX + section.id),
      { shouldDirty: true },
    )
  }

  return (
    <EditorSectionCard
      title={section.title}
      onRename={rename}
      onRemove={removeSection}
      icon={List}
      count={section.items.length}
      sectionKey={CUSTOM_SECTION_PREFIX + section.id}
      errorPath={`content.customSections.${index}`}
    >
      <TextItemsField
        path={`content.customSections.${index}.items`}
        itemLabel={(number) => t('cv.editor.fields.item', { number })}
        addLabel={t('cv.editor.addItem')}
        removeLabel={t('cv.editor.removeItem')}
      />
    </EditorSectionCard>
  )
}

export { CustomSection }
