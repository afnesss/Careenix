import { type VariantProps } from 'class-variance-authority'
import { Loader2, type LucideIcon } from 'lucide-react'
import { Slot } from 'radix-ui'
import * as React from 'react'

import { cn } from '@/shared/lib/cn'
import { buttonVariants } from './button.variants'

function Button({
  className,
  variant = 'primary',
  size = 'default',
  asChild = false,
  loading = false,
  icon: Icon,
  iconPosition = 'start',
  children,
  disabled,
  ...props
}: React.ComponentProps<'button'> &
  VariantProps<typeof buttonVariants> & {
    asChild?: boolean
    loading?: boolean
    icon?: LucideIcon
    iconPosition?: 'start' | 'end'
  }) {
  const Comp = asChild ? Slot.Root : 'button'

  return (
    <Comp
      data-slot="button"
      data-variant={variant}
      data-size={size}
      data-loading={loading || undefined}
      aria-busy={loading || undefined}
      disabled={disabled || loading}
      className={cn(buttonVariants({ variant, size, className }))}
      {...props}
    >
      {asChild ? (
        children
      ) : (
        <>
          {loading && (
            <Loader2
              data-slot="loading-icon"
              aria-hidden="true"
              className="animate-spin motion-reduce:animate-none"
            />
          )}
          {Icon && iconPosition === 'start' && <Icon aria-hidden="true" />}
          {children}
          {Icon && iconPosition === 'end' && <Icon aria-hidden="true" />}
        </>
      )}
    </Comp>
  )
}

export { Button }
