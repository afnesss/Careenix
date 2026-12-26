import { Plus, X } from 'lucide-react'
import { useFieldArray, useFormContext } from 'react-hook-form'

import type { Cv } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { Textarea } from '@/shared/ui/textarea'
import { Tooltip } from '@/shared/ui/tooltip'
import { newId, useErrorText } from './fields'

type TextItemsPath =
  | `content.experience.${number}.highlights`
  | `content.volunteer.${number}.highlights`
  | `content.projects.${number}.highlights`
  | `content.customSections.${number}.items`
  | 'content.interests'

function TextItemsField({
  path,
  itemLabel,
  addLabel,
  removeLabel,
  addVariant = 'underlined',
}: {
  path: TextItemsPath
  itemLabel: (number: number) => string
  addLabel: string
  removeLabel: string
  addVariant?: 'secondary' | 'underlined'
}) {
  const errorText = useErrorText()
  const { control, register, getFieldState, formState } = useFormContext<Cv>()
  const { fields, append, remove } = useFieldArray({ control, name: path, keyName: 'key' })
  //z react hook form pro praci s array, abych nedelala setItems([...items, newItem]) - muzu append

  return (
    <div className="flex flex-col gap-2">
      {fields.map((field, index) => {
        const error = getFieldState(`${path}.${index}.text`, formState).error

        return (
          <div key={field.key} className="flex flex-col gap-1">
            <div className="flex items-center gap-2">
              <Textarea
                rows={1}
                aria-label={itemLabel(index + 1)}
                aria-invalid={error ? true : undefined}
                className="border-border-ui bg-surface min-h-9 resize-none rounded-xl px-3 shadow-sm"
                onKeyDown={(event) => {
                  if (event.key === 'Enter') event.preventDefault()
                }}
                {...register(`${path}.${index}.text`)}
              />
              <Tooltip content={removeLabel}>
                <Button
                  type="button"
                  variant="ghost"
                  size="icon-sm"
                  icon={X}
                  aria-label={removeLabel}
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
        variant={addVariant}
        size="sm"
        icon={Plus}
        className={cn('self-start', addVariant === 'underlined' && 'px-0')}
        onClick={() => append({ id: newId(), text: '' })}
      >
        {addLabel}
      </Button>
    </div>
  )
}

export { TextItemsField }
