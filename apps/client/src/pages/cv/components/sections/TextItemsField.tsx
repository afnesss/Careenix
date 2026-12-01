import { Plus, X } from 'lucide-react'
import type { ReactNode } from 'react'
import { useFieldArray, useFormContext } from 'react-hook-form'

import type { Cv } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { Input } from '@/shared/ui/input'
import { Tooltip } from '@/shared/ui/tooltip'
import { newId, useErrorText } from '../fields'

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
  addVariant = 'secondary',
  actions,
}: {
  path: TextItemsPath
  itemLabel: (number: number) => string
  addLabel: string
  removeLabel: string
  addVariant?: 'secondary' | 'underlined'
  actions?: ReactNode
}) {
  const errorText = useErrorText()
  const { control, register, getFieldState, formState } = useFormContext<Cv>()
  const { fields, append, remove } = useFieldArray({ control, name: path, keyName: 'key' })

  return (
    <div className="flex flex-col gap-2">
      {fields.map((field, index) => {
        const error = getFieldState(`${path}.${index}.text`, formState).error

        return (
          <div key={field.key} className="flex flex-col gap-1">
            <div className="flex items-center gap-2">
              <Input
                aria-label={itemLabel(index + 1)}
                aria-invalid={error ? true : undefined}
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

      <div className="flex items-center justify-between gap-2">
        <Button
          type="button"
          variant={addVariant}
          size="sm"
          icon={Plus}
          className={cn(addVariant === 'underlined' && 'px-0')}
          onClick={() => append({ id: newId(), text: '' })}
        >
          {addLabel}
        </Button>
        {actions}
      </div>
    </div>
  )
}

export { TextItemsField }
