import { List } from 'lucide-react'
import { useFormContext, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import { CUSTOM_SECTION_PREFIX, type Cv } from '@/features/cv/types'
import { EditorSectionCard } from '../EditorSection'
import { TextItemsField } from './TextItemsField'

function CustomSection({ index }: { index: number }) {
  const { t } = useTranslation()
  const { control, getValues, setValue } = useFormContext<Cv>()
  const title = useWatch({ control, name: `content.customSections.${index}.title` })
  const items = useWatch({ control, name: `content.customSections.${index}.items` })

  const rename = (next: string) => {
    const trimmed = next.trim()
    if (!trimmed || trimmed === title) return
    setValue(`content.customSections.${index}.title`, trimmed, { shouldDirty: true })
  }

  const removeSection = () => {
    const { id } = getValues(`content.customSections.${index}`)
    setValue(
      'content.customSections',
      getValues('content.customSections').filter((section) => section.id !== id),
      { shouldDirty: true },
    )
    setValue(
      'content.sectionOrder',
      getValues('content.sectionOrder').filter((key) => key !== CUSTOM_SECTION_PREFIX + id),
      { shouldDirty: true },
    )
  }

  return (
    <EditorSectionCard
      title={title}
      onRename={rename}
      onRemove={removeSection}
      icon={List}
      count={items.length}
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
