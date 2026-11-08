import { useState } from 'react'
import { useTranslation } from 'react-i18next'

import { useFuzzyItems } from '@/shared/lib/useFuzzyItems'
import {
  Combobox,
  ComboboxChip,
  ComboboxChips,
  ComboboxChipsInput,
  ComboboxContent,
  ComboboxEmpty,
  ComboboxItem,
  ComboboxList,
  ComboboxTrigger,
  ComboboxValue,
  useComboboxAnchor,
} from '@/shared/ui/combobox'

type Option = {
  value: string
  label: string
  count?: number
  aliases?: string[]
}

type MultiSelectProps = {
  options: Option[]
  value: string[]
  onChange: (value: string[]) => void
  placeholder?: string
  id?: string
  size?: 'sm' | 'default' | 'lg'
}

function MultiSelect({ options, value, onChange, placeholder, id, size = 'default' }: MultiSelectProps) {
  const { t } = useTranslation()
  const anchor = useComboboxAnchor()
  const [query, setQuery] = useState('')
  const byValue = new Map(options.map((option) => [option.value, option]))
  const getLabel = (item: string) => byValue.get(item)?.label ?? item
  const items = useFuzzyItems(
    options.map((option) => ({ value: option.value, searchTexts: [option.label, ...(option.aliases ?? [])] })),
    query,
  )

  return (
    <Combobox
      items={items}
      multiple
      filter={null}
      onInputValueChange={setQuery}
      value={value}
      onValueChange={onChange}
      itemToStringLabel={getLabel}
    >
      <ComboboxChips ref={anchor} size={size} className="w-full">
        <ComboboxValue>
          {value.map((item) => (
            <ComboboxChip key={item}>{getLabel(item)}</ComboboxChip>
          ))}
        </ComboboxValue>
        <ComboboxChipsInput id={id} placeholder={value.length === 0 ? placeholder : undefined} />
        <ComboboxTrigger className="ml-auto" aria-label={t('common.showOptions')} />
      </ComboboxChips>
      <ComboboxContent anchor={anchor}>
        <ComboboxEmpty>{t('common.noResults')}</ComboboxEmpty>
        <ComboboxList>
          {(item: string) => {
            const count = byValue.get(item)?.count

            return (
              <ComboboxItem key={item} value={item}>
                <span className="min-w-0 flex-1 truncate">{getLabel(item)}</span>
                {count !== undefined && (
                  <span className="shrink-0 text-xs font-normal text-text-muted tabular-nums">
                    {count}
                    <span className="sr-only"> {t('search.panel.vacanciesCount')}</span>
                  </span>
                )}
              </ComboboxItem>
            )
          }}
        </ComboboxList>
      </ComboboxContent>
    </Combobox>
  )
}

export type { Option }
export { MultiSelect }
