import { useState, type KeyboardEvent } from 'react'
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

const MAX_VISIBLE_ITEMS = 50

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
  freeText?: boolean
  openOnEmpty?: boolean
  'aria-label'?: string
}

function MultiSelect({
  options,
  value,
  onChange,
  placeholder,
  id,
  size = 'default',
  freeText = false,
  openOnEmpty = true,
  'aria-label': ariaLabel,
}: MultiSelectProps) {
  const { t } = useTranslation()
  const anchor = useComboboxAnchor()
  const [query, setQuery] = useState('')
  const [open, setOpen] = useState(false)
  const [highlighted, setHighlighted] = useState<string>()
  const hasPopup = !freeText || options.length > 0
  const typed = query.trim()
  const byValue = new Map(options.map((option) => [option.value, option]))
  const getLabel = (item: string) => byValue.get(item)?.label ?? item
  const items = useFuzzyItems(
    options.map((option) => ({
      value: option.value,
      searchTexts: [option.label, ...(option.aliases ?? [])],
    })),
    query,
  )

  function addTyped(event: KeyboardEvent<HTMLInputElement>) {
    if (
      !freeText ||
      highlighted !== undefined ||
      event.key !== 'Enter' ||
      event.nativeEvent.isComposing
    )
      return
    event.preventDefault()
    if (typed && !value.some((item) => item.toLowerCase() === typed.toLowerCase()))
      onChange([...value, typed])
    setQuery('')
  }

  return (
    <Combobox
      modal
      items={items.slice(0, MAX_VISIBLE_ITEMS)}
      multiple
      filter={null}
      open={hasPopup && open && (openOnEmpty || typed !== '')}
      onOpenChange={setOpen}
      inputValue={query}
      onInputValueChange={setQuery}
      value={value}
      onValueChange={onChange}
      onItemHighlighted={setHighlighted}
      itemToStringLabel={getLabel}
    >
      <ComboboxChips
        ref={anchor}
        size={size}
        className="max-h-40 w-full overflow-y-auto overscroll-contain"
      >
        <ComboboxValue>
          {value.map((item) => (
            <ComboboxChip key={item}>{getLabel(item)}</ComboboxChip>
          ))}
        </ComboboxValue>
        <ComboboxChipsInput
          id={id}
          aria-label={ariaLabel}
          placeholder={value.length === 0 ? placeholder : undefined}
          onKeyDown={addTyped}
        />
        {hasPopup && openOnEmpty && (
          <ComboboxTrigger className="ml-auto" aria-label={t('common.showOptions')} />
        )}
      </ComboboxChips>
      {hasPopup && (
        <ComboboxContent anchor={anchor}>
          <ComboboxEmpty>
            {freeText && typed ? t('common.enterToAdd', { value: typed }) : t('common.noResults')}
          </ComboboxEmpty>
          <ComboboxList>
            {(item: string) => {
              const count = byValue.get(item)?.count

              return (
                <ComboboxItem key={item} value={item}>
                  <span className="min-w-0 flex-1 truncate">{getLabel(item)}</span>
                  {count !== undefined && (
                    <span className="text-text-muted shrink-0 text-xs font-normal tabular-nums">
                      {count}
                      <span className="sr-only"> {t('search.panel.jobsCount')}</span>
                    </span>
                  )}
                </ComboboxItem>
              )
            }}
          </ComboboxList>
          {items.length > MAX_VISIBLE_ITEMS && (
            <p className="text-text-muted border-border-ui border-t px-3 py-2 text-xs">
              {t('common.showingFirst', { count: MAX_VISIBLE_ITEMS })}
            </p>
          )}
        </ComboboxContent>
      )}
    </Combobox>
  )
}

export type { Option }
export { MultiSelect }
