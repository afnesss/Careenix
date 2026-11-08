import { useState } from 'react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { useFuzzyItems } from '@/shared/lib/useFuzzyItems'
import {
  Combobox,
  ComboboxContent,
  ComboboxEmpty,
  ComboboxInput,
  ComboboxItem,
  ComboboxList,
} from '@/shared/ui/combobox'

type SingleComboboxProps = {
  items: string[]
  value: string | null
  onChange: (value: string | null) => void
  placeholder?: string
  getLabel?: (item: string) => string
  clearable?: boolean
  id?: string
  className?: string
  'aria-label'?: string
}

function SingleCombobox({
  items,
  value,
  onChange,
  placeholder,
  getLabel = (item) => item,
  clearable = false,
  id,
  className,
  'aria-label': ariaLabel,
}: SingleComboboxProps) {
  const { t } = useTranslation()
  const [query, setQuery] = useState('')
  const isSelectedLabel = value !== null && query === getLabel(value)
  const filteredItems = useFuzzyItems(
    items.map((item) => ({ value: item, searchTexts: [getLabel(item)] })),
    isSelectedLabel ? '' : query,
  )

  return (
    <Combobox
      items={filteredItems}
      filter={null}
      onInputValueChange={setQuery}
      value={value}
      onValueChange={onChange}
      itemToStringLabel={getLabel}
    >
      <ComboboxInput
        id={id}
        aria-label={ariaLabel}
        placeholder={placeholder}
        showClear={clearable && value !== null}
        className={cn('w-full', className)}
      />
      <ComboboxContent>
        <ComboboxEmpty>{t('common.noResults')}</ComboboxEmpty>
        <ComboboxList>
          {(item: string) => (
            <ComboboxItem key={item} value={item}>
              {getLabel(item)}
            </ComboboxItem>
          )}
        </ComboboxList>
      </ComboboxContent>
    </Combobox>
  )
}

export { SingleCombobox }
