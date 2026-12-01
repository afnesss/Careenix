import { CalendarDays } from 'lucide-react'
import { Controller, useFormContext, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { FormField } from '@/shared/ui/form-field'
import { Label } from '@/shared/ui/label'
import { Switch } from '@/shared/ui/switch'
import { nullable, useErrorText } from '../fields'

type DatePath =
  | `content.experience.${number}`
  | `content.volunteer.${number}`
  | `content.education.${number}`

function DateRangeFields({ path }: { path: DatePath }) {
  const { t } = useTranslation()
  const errorText = useErrorText()
  const { register, control, getFieldState, formState, setValue } = useFormContext<Cv>()
  const isCurrent = useWatch({ control, name: `${path}.isCurrent` })

  const startError = getFieldState(`${path}.startDate`, formState).error
  const endError = getFieldState(`${path}.endDate`, formState).error

  return (
    <div className="flex flex-col gap-3">
      <div className="grid gap-4 sm:grid-cols-2">
        <FormField
          size="default"
          label={t('cv.editor.fields.startDate')}
          icon={CalendarDays}
          placeholder={t('cv.editor.datePlaceholder')}
          {...register(`${path}.startDate`, nullable)}
          error={errorText(startError)}
        />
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
          <FormField
            size="default"
            label={t('cv.editor.fields.endDate')}
            icon={CalendarDays}
            placeholder={t('cv.editor.datePlaceholder')}
            {...register(`${path}.endDate`, nullable)}
            error={errorText(endError)}
          />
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
            {t(
              path.startsWith('content.education')
                ? 'cv.editor.fields.isStudying'
                : 'cv.editor.fields.isCurrent',
            )}
          </Label>
        )}
      />
    </div>
  )
}

export { DateRangeFields }
