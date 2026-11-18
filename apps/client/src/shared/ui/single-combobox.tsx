import type { LucideIcon } from 'lucide-react'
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
import { InputGroupAddon } from '@/shared/ui/input-group'

type SingleComboboxProps = {
  items: string[]
  value: string | null
  onChange: (value: string | null) => void
  placeholder?: string
  getLabel?: (item: string) => string
  clearable?: boolean
  id?: string
  className?: string
  openOnEmpty?: boolean
  icon?: LucideIcon
  'aria-label'?: string
  'aria-invalid'?: boolean
  'aria-describedby'?: string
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
  openOnEmpty = true,
  icon: Icon,
  'aria-label': ariaLabel,
  'aria-invalid': ariaInvalid,
  'aria-describedby': ariaDescribedBy,
}: SingleComboboxProps) {
  const { t } = useTranslation()
  const [query, setQuery] = useState('')
  const [open, setOpen] = useState(false)
  const isSelectedLabel = value !== null && query === getLabel(value)
  const filteredItems = useFuzzyItems(
    items.map((item) => ({ value: item, searchTexts: [getLabel(item)] })),
    isSelectedLabel ? '' : query,
  )

  return (
    <Combobox
      items={filteredItems}
      filter={null}
      open={open && (openOnEmpty || (query.trim() !== '' && !isSelectedLabel))}
      onOpenChange={setOpen}
      onInputValueChange={setQuery}
      value={value}
      onValueChange={onChange}
      itemToStringLabel={getLabel}
    >
      <ComboboxInput
        id={id}
        aria-label={ariaLabel}
        aria-invalid={ariaInvalid}
        aria-describedby={ariaDescribedBy}
        placeholder={placeholder}
        showClear={clearable && value !== null}
        className={cn('w-full', className)}
      >
        {Icon && (
          <InputGroupAddon className="pr-1.25 pl-3.25">
            <Icon aria-hidden="true" />
          </InputGroupAddon>
        )}
      </ComboboxInput>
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
