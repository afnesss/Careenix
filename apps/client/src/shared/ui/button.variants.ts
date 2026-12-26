import { cva } from 'class-variance-authority'


export const buttonVariants = cva(
  [
    'group/button relative inline-flex shrink-0 items-center justify-center gap-2 cursor-pointer ',
    'rounded-xl border bg-clip-padding font-medium whitespace-nowrap select-none',
    'transition-[color,background-color, border-color box-shadow,transform] duration-150 ease-out',
    'outline-none focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-gold-ink',
    'hover:scale-[1.03] active:scale-[0.97]',
    'disabled:pointer-events-none disabled:opacity-50',
    'motion-reduce:transition-none motion-reduce:hover:scale-100 motion-reduce:active:scale-100',
    " [&_svg]:shrink-0 [&_svg:not([class*='size-'])]:size-4",
    '[&[data-loading]_svg:not([data-slot="loading-icon"])]:hidden',
  ],
  {
    variants: {
      variant: {
        primary: [
          'border-none bg-gold text-on-gold shadow-sm',
          'hover:bg-gold-hover hover:shadow-md',
          'active:bg-gold-hover active:shadow-sm',
        ],
        secondary: [
          'border-text-body/30 bg-transparent',
          'hover:border-text-body/50 hover:bg-text-body/10',
          'active:bg-text-body/15',
          'focus-visible:outline-text-body',
        ],
        ghost: [
          'border-transparent bg-transparent text-text-body',
          'hover:bg-surface-tint hover:text-soft-ink',
          'active:bg-surface-tint active:text-soft-ink',
        ],
        social: [
          'border-border-ui bg-surface text-text-body shadow-sm',
          'hover:border-text-body/25 hover:bg-surface-tint hover:shadow-md',
          'active:bg-surface-tint active:shadow-sm',
          'hover:scale-100 active:scale-[0.99]',
        ],
        dashed: [
          'border-dashed border-border-ui bg-transparent text-text-muted',
          'hover:border-accent hover:text-accent',
          'hover:scale-100 active:scale-[0.99]',
        ],
        underlined: [
          'rounded-md border-none text-accent transition-colors',
          'hover:text-soft-ink hover:underline',
          'hover:scale-100 active:scale-100',
        ],
      },
      size: {
        xs: 'px-0',
        sm: 'h-8 px-3 text-sm',
        default: 'h-9 px-4 text-sm',
        lg: "h-11 px-5 text-base [&_svg:not([class*='size-'])]:size-5",
        icon: 'size-9',
        'icon-sm': 'size-8',
      },
    },
    defaultVariants: {
      variant: 'primary',
      size: 'default',
    },
  },
)
