import { useTranslation } from 'react-i18next'

import { languageLevelSchema } from '@/features/preferences/types'
import { Input } from '@/shared/ui/input'
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/shared/ui/select'

type PlaceholderFieldsProps = {
  labels: string[]
  values: string[]
  levels?: boolean
  onChange: (index: number, value: string) => void
}

function PlaceholderFields({ labels, values, levels = false, onChange }: PlaceholderFieldsProps) {
  const { t } = useTranslation()

  return (
    <div className="flex flex-col gap-2">
      {labels.map((label, index) =>
        levels ? (
          <Select
            key={index}
            value={values[index] ?? ''}
            onValueChange={(value) => onChange(index, value)}
          >
            <SelectTrigger size="sm" aria-label={label}>
              <SelectValue placeholder={label} />
            </SelectTrigger>
            <SelectContent data-keep-selection>
              {languageLevelSchema.options.map((level) => (
                <SelectItem key={level} value={level}>
                  {t(`languageLevel.${level}`)}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        ) : (
          <Input
            key={index}
            size="sm"
            value={values[index] ?? ''}
            placeholder={label}
            aria-label={label}
            onChange={(event) => onChange(index, event.target.value)}
          />
        ),
      )}
    </div>
  )
}

export { PlaceholderFields }
