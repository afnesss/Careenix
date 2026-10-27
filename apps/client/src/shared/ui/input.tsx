import * as React from 'react'

import { cn } from '@/shared/lib/cn'

const sizeClasses = {
  sm: 'h-8 px-3',
  default: 'h-9 px-3',
  lg: 'h-11 px-3.5',
}

function Input({
  className,
  type,
  size = 'default',
  ...props
}: Omit<React.ComponentProps<'input'>, 'size'> & {
  size?: keyof typeof sizeClasses
}) {
  return (
    <input
      type={type}
      data-slot="input"
      data-size={size}
      className={cn(
        'w-full min-w-0 rounded-xl border border-border-ui bg-surface text-base text-text-body shadow-sm',
        sizeClasses[size],
        'transition-[color,border-color,box-shadow] duration-150 ease-out outline-none',
        'placeholder:text-text-muted/70',
        'hover:border-text-body/25',
        'focus-visible:border-gold focus-visible:ring-3 focus-visible:ring-gold/25',
        'disabled:pointer-events-none disabled:opacity-50',
        'aria-invalid:border-error aria-invalid:ring-3 aria-invalid:ring-error/20',
        'motion-reduce:transition-none sm:text-sm',
        className,
      )}
      {...props}
    />
  )
}

export { Input }
