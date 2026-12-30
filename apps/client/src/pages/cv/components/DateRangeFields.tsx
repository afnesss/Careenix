import { CalendarDays } from 'lucide-react'
import { useId } from 'react'
import { Controller, useFormContext, useWatch, type FieldPathByValue } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { FormField } from '@/shared/ui/form-field'
import { Label } from '@/shared/ui/label'
import { MonthYearPicker } from '@/shared/ui/month-picker'
import { Switch } from '@/shared/ui/switch'

type DatePath =
  | `content.experience.${number}`
  | `content.volunteer.${number}`
  | `content.projects.${number}`
  | `content.education.${number}`

function DateField({ name, label }: { name: FieldPathByValue<Cv, string | null>; label: string }) {
  const { t } = useTranslation()
  const { control } = useFormContext<Cv>()
  const id = useId()

  return (
    <div className="space-y-2">
      <Label htmlFor={id} className="block">{label}</Label>
      <Controller
        control={control}
        name={name}
        render={({ field, fieldState }) => (
          <>
            <MonthYearPicker
              id={id}
              value={field.value}
              onChange={field.onChange}
              placeholder={t('cv.editor.datePlaceholder')}
              aria-invalid={fieldState.invalid || undefined}
              aria-describedby={fieldState.error ? `${id}-error` : undefined}
            />
            {fieldState.error?.message && (
              <p id={`${id}-error`} className="text-error text-xs">
                {t(fieldState.error.message)}
              </p>
            )}
          </>
        )}
      />
    </div>
  )
}

function DateRangeFields({ path }: { path: DatePath }) {
  const { t } = useTranslation()
  const { control, setValue } = useFormContext<Cv>()
  const isCurrent = useWatch({ control, name: `${path}.isCurrent` })

  return (
    <div className="flex flex-col gap-3">
      <div className="grid gap-4 sm:grid-cols-2">
        <DateField name={`${path}.startDate`} label={t('cv.editor.fields.startDate')} />
        {isCurrent ? (
          <FormField
            size="default"
            label={t('cv.editor.fields.endDate')}
            icon={CalendarDays}
            value={t('cv.editor.present')}
            disabled
            readOnly
          />
        ) : (
          <DateField name={`${path}.endDate`} label={t('cv.editor.fields.endDate')} />
        )}
      </div>

      <Controller
        control={control}
        name={`${path}.isCurrent`}
        render={({ field }) => (
          <Label className="flex w-fit cursor-pointer items-center gap-3">
            <Switch
              checked={field.value}
              onCheckedChange={(checked) => {
                field.onChange(checked)
                if (checked) setValue(`${path}.endDate`, null, { shouldDirty: true })
              }}
            />
            {t('cv.editor.fields.isCurrent')}
          </Label>
        )}
      />
    </div>
  )
}

export { DateField, DateRangeFields }
