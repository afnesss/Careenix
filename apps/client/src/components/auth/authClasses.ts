import { cn } from '@/shared/lib/cn'

export const authLinkClasses = cn(
  'cursor-pointer rounded-md font-medium text-accent transition-colors duration-150',
  'hover:text-soft-ink hover:underline',
  'outline-none focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-gold-ink',
  'motion-reduce:transition-none',
)
