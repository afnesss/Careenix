import { List, Plus, Trash2, X } from 'lucide-react'
import { useFieldArray, useFormContext, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import { CUSTOM_SECTION_PREFIX, type Cv } from '@/features/cv/types'
import { Button } from '@/shared/ui/button'
import { Input } from '@/shared/ui/input'
import { Tooltip } from '@/shared/ui/tooltip'
import { EditorSectionCard } from '../EditorSection'
import { newId, useErrorText } from '../fields'

function CustomSection({ index }: { index: number }) {
  const { t } = useTranslation()
  const errorText = useErrorText()
  const { control, register, getFieldState, formState, getValues, setValue } =
    useFormContext<Cv>()
  const title = useWatch({ control, name: `content.customSections.${index}.title` })
  const { fields, append, remove } = useFieldArray({
    control,
    name: `content.customSections.${index}.items`,
    keyName: 'key',
  })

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
    <EditorSectionCard title={title} onRename={rename} icon={List} count={fields.length}>
      {fields.map((field, itemIndex) => {
        const path = `content.customSections.${index}.items.${itemIndex}.text` as const
        const error = getFieldState(path, formState).error

        return (
          <div key={field.key} className="flex flex-col gap-1">
            <div className="flex items-center gap-2">
              <Input
                aria-label={t('cv.editor.fields.item', { number: itemIndex + 1 })}
                aria-invalid={error ? true : undefined}
                {...register(path)}
              />
              <Tooltip content={t('cv.editor.removeItem')}>
                <Button
                  type="button"
                  variant="ghost"
                  size="icon-sm"
                  icon={X}
                  aria-label={t('cv.editor.removeItem')}
                  onClick={() => remove(itemIndex)}
                />
              </Tooltip>
            </div>
            {error && <p className="text-error text-xs">{errorText(error)}</p>}
          </div>
        )
      })}

      <div className="flex items-center justify-between gap-2">
        <Button
          type="button"
          variant="secondary"
          size="sm"
          icon={Plus}
          onClick={() => append({ id: newId(), text: '' })}
        >
          {t('cv.editor.addItem')}
        </Button>
        <Tooltip content={t('cv.editor.removeSection')}>
          <Button
            type="button"
            variant="ghost"
            size="icon-sm"
            icon={Trash2}
            aria-label={t('cv.editor.removeSection')}
            className="text-error hover:text-error hover:bg-error/5"
            onClick={removeSection}
          />
        </Tooltip>
      </div>
    </EditorSectionCard>
  )
}

export { CustomSection }
