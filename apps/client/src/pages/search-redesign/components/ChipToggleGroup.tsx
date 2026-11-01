import { useState } from 'react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { ToggleGroup, ToggleGroupItem } from '@/shared/ui/toggle-group'

const chipClasses = cn(
  'group/chip gap-1.5 hover:scale-100 active:scale-[0.98]',
  'hover:border-text-body/30 hover:bg-surface-tint hover:text-text-body',
  'data-[state=on]:border-gold-ink data-[state=on]:bg-gold/15 data-[state=on]:text-text-body',
  'data-[state=on]:hover:border-gold-ink data-[state=on]:hover:bg-gold/25',
)

type ChipToggleGroupProps<T extends string> = {
  main: T[]
  extra?: T[]
  getLabel: (item: T) => string
  value: T[]
  onChange: (value: T[]) => void
  'aria-label': string
}

function ChipToggleGroup<T extends string>({
  main,
  extra = [],
  getLabel,
  value,
  onChange,
  'aria-label': ariaLabel,
}: ChipToggleGroupProps<T>) {
  const { t } = useTranslation()
  const hasExtraSelected = value.some((item) => extra.includes(item))
  const [isExpanded, setIsExpanded] = useState(hasExtraSelected)
  const isOpen = isExpanded || hasExtraSelected
  const items = isOpen ? [...main, ...extra] : main

  return (
    <div className="flex flex-col items-start gap-2">
      <ToggleGroup
        type="multiple"
        variant="outline"
        aria-label={ariaLabel}
        value={value}
        onValueChange={(next) => onChange(next as T[])}
        className="gap-1.5"
      >
        {items.map((item) => (
          <ToggleGroupItem key={item} value={item} className={chipClasses}>
            {getLabel(item)}
          </ToggleGroupItem>
        ))}
      </ToggleGroup>

      {extra.length > 0 && !hasExtraSelected && (
        <Button
          type="button"
          variant="underlined"
          size="xs"
          className="text-sm"
          aria-expanded={isOpen}
          onClick={() => setIsExpanded(!isOpen)}
        >
          {isOpen ? t('search.panel.showFewer') : t('search.panel.showMore', { count: extra.length })}
        </Button>
      )}
    </div>
  )
}

export { ChipToggleGroup }
