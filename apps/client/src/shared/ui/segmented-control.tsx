import { ToggleGroup as ToggleGroupPrimitive } from 'radix-ui'
import type { ReactNode } from 'react'

import { cn } from '@/shared/lib/cn'

type SegmentedOption<T extends string> = {
  value: T
  label: ReactNode
}

type SegmentedControlProps<T extends string> = {
  value: T
  options: SegmentedOption<T>[]
  onValueChange: (value: T) => void
  'aria-label': string
  className?: string
}

function SegmentedControl<T extends string>({
  value,
  options,
  onValueChange,
  className,
  ...props
}: SegmentedControlProps<T>) {
  return (
    <ToggleGroupPrimitive.Root
      type="single"
      value={value}
      onValueChange={(next) => next && onValueChange(next as T)}
      className={cn('bg-soft flex rounded-xl p-1', className)}
      {...props}
    >
      {options.map((option) => (
        <ToggleGroupPrimitive.Item
          key={option.value}
          value={option.value}
          className={cn(
            'text-text-muted h-9 flex-1 cursor-pointer rounded-lg px-4 text-sm font-semibold whitespace-nowrap',
            'transition-[color,background-color,box-shadow] duration-150 ease-out motion-reduce:transition-none',
            'hover:text-text-body data-[state=on]:bg-surface data-[state=on]:text-accent data-[state=on]:shadow-sm',
            'focus-visible:outline-gold-ink outline-none focus-visible:outline-2 focus-visible:outline-offset-2',
          )}
        >
          {option.label}
        </ToggleGroupPrimitive.Item>
      ))}
    </ToggleGroupPrimitive.Root>
  )
}

export { SegmentedControl }
