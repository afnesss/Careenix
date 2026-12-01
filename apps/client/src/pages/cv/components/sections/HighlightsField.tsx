import { Plus, X } from 'lucide-react'
import { useFieldArray, useFormContext } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { Button } from '@/shared/ui/button'
import { Input } from '@/shared/ui/input'
import { Label } from '@/shared/ui/label'
import { Tooltip } from '@/shared/ui/tooltip'
import { newId, useErrorText } from '../fields'

type HighlightsPath =
  | `content.experience.${number}`
  | `content.volunteer.${number}`
  | `content.projects.${number}`

function HighlightsField({ path }: { path: HighlightsPath }) {
  const { t } = useTranslation()
  const errorText = useErrorText()
  const { control, register, getFieldState, formState } = useFormContext<Cv>()
  const { fields, append, remove } = useFieldArray({
    control,
    name: `${path}.highlights`,
    keyName: 'key',
  })

  return (
    <div className="flex flex-col gap-2">
      <Label>{t('cv.editor.fields.highlights')}</Label>

      {fields.map((field, highlightIndex) => {
        const error = getFieldState(`${path}.highlights.${highlightIndex}.text`, formState).error

        return (
          <div key={field.key} className="flex flex-col gap-1">
            <div className="flex items-center gap-2">
              <Input
                aria-label={t('cv.editor.fields.highlight', { number: highlightIndex + 1 })}
                aria-invalid={error ? true : undefined}
                {...register(`${path}.highlights.${highlightIndex}.text`)}
              />
              <Tooltip content={t('cv.editor.removeHighlight')}>
                <Button
                  type="button"
                  variant="ghost"
                  size="icon-sm"
                  icon={X}
                  aria-label={t('cv.editor.removeHighlight')}
                  onClick={() => remove(highlightIndex)}
                />
              </Tooltip>
            </div>
            {error && <p className="text-error text-xs">{errorText(error)}</p>}
          </div>
        )
      })}

      <Button
        type="button"
        variant="underlined"
        size="sm"
        icon={Plus}
        className="self-start px-0"
        onClick={() => append({ id: newId(), text: '' })}
      >
        {t('cv.editor.addHighlight')}
      </Button>
    </div>
  )
}

export { HighlightsField }
