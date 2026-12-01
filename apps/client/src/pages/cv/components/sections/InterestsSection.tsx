import { Heart, Plus, X } from 'lucide-react'
import { useFieldArray, useFormContext } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { Button } from '@/shared/ui/button'
import { Input } from '@/shared/ui/input'
import { Tooltip } from '@/shared/ui/tooltip'
import { EditorSection } from '../EditorSection'
import { newId, useErrorText } from '../fields'

function InterestsSection() {
  const { t } = useTranslation()
  const errorText = useErrorText()
  const { control, register, getFieldState, formState } = useFormContext<Cv>()
  const { fields, append, remove } = useFieldArray({
    control,
    name: 'content.interests',
    keyName: 'key',
  })

  return (
    <EditorSection section="interests" icon={Heart} count={fields.length}>
      {fields.map((field, index) => {
        const error = getFieldState(`content.interests.${index}.text`, formState).error

        return (
          <div key={field.key} className="flex flex-col gap-1">
            <div className="flex items-center gap-2">
              <Input
                aria-label={t('cv.editor.fields.interest', { number: index + 1 })}
                aria-invalid={error ? true : undefined}
                {...register(`content.interests.${index}.text`)}
              />
              <Tooltip content={t('cv.editor.removeItem')}>
                <Button
                  type="button"
                  variant="ghost"
                  size="icon-sm"
                  icon={X}
                  aria-label={t('cv.editor.removeItem')}
                  onClick={() => remove(index)}
                />
              </Tooltip>
            </div>
            {error && <p className="text-error text-xs">{errorText(error)}</p>}
          </div>
        )
      })}

      <Button
        type="button"
        variant="secondary"
        size="sm"
        icon={Plus}
        className="self-start"
        onClick={() => append({ id: newId(), text: '' })}
      >
        {t('cv.editor.addInterest')}
      </Button>
    </EditorSection>
  )
}

export { InterestsSection }
