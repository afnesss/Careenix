import * as React from 'react'
import { cva, type VariantProps } from 'class-variance-authority'
import { Toggle as TogglePrimitive } from 'radix-ui'
import { cn } from '@/shared/lib/cn'

const toggleVariants = cva(
  [
    'inline-flex shrink-0 cursor-pointer items-center justify-center gap-1 rounded-xl bg-surface font-medium text-text-muted whitespace-nowrap',
    'transition-[color,background-color,border-color,scale] duration-150 ease-out',
    'outline-none focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-gold-ink',
    'hover:scale-[1.03] hover:bg-gold/10 hover:text-soft-ink active:scale-[0.97]',
    'data-[state=on]:bg-selected-bg/80 data-[state=on]:text-gold-ink data-[state=on]:hover:bg-selected-bg-hover',
    'disabled:pointer-events-none disabled:opacity-50',
    'motion-reduce:transition-none motion-reduce:hover:scale-100 motion-reduce:active:scale-100',
  ],
  {
    variants: {
      variant: {
        default: '',
        outline: [
          'border border-input',
          'hover:border-text-body/25',
          'data-[state=on]:border-gold-ink/60 data-[state=on]:hover:border-selected',
        ],
      },
      size: {
        sm: 'h-7 px-2.5 text-xs',
        default: 'h-8 px-3 text-sm',
        lg: 'h-9 px-4 text-sm',
      },
    },
    defaultVariants: {
      variant: 'default',
      size: 'default',
    },
  },
)

function Toggle({
  className,
  variant,
  size,
  ...props
}: React.ComponentProps<typeof TogglePrimitive.Root> & VariantProps<typeof toggleVariants>) {
  return (
    <TogglePrimitive.Root
      data-slot="toggle"
      className={cn(toggleVariants({ variant, size }), className)}
      {...props}
    />
  )
}

export { Toggle, toggleVariants }
