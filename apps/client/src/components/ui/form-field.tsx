import { type LucideIcon } from 'lucide-react'
import * as React from 'react'
import { useId } from 'react'

import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { cn } from '@/lib/utils'

type FormFieldProps = React.ComponentProps<'input'> & {
  label: string
  action?: React.ReactNode
  hint?: string
  error?: string
  icon?: LucideIcon
  control?: React.ComponentType<React.ComponentProps<'input'>>
  className?: string
  inputClassName?: string
}

function FormField({
  label,
  action,
  hint,
  error,
  icon: Icon,
  control: Control = Input,
  className,
  inputClassName,
  id,
  ...props
}: FormFieldProps) {
  const generatedId = useId()
  const fieldId = id ?? generatedId
  const hintId = hint ? `${fieldId}-hint` : undefined
  const errorId = error ? `${fieldId}-error` : undefined
  const describedBy = [errorId, hintId].filter(Boolean).join(' ') || undefined

  return (
    <div className={cn('space-y-2', className)}>
      <div className="flex items-baseline justify-between gap-3">
        <Label htmlFor={fieldId}>{label}</Label>
        {action}
      </div>

      <div className="relative">
        {Icon && (
          <Icon
            aria-hidden="true"
            className="pointer-events-none absolute top-1/2 left-3.5 z-10 size-4 -translate-y-1/2 text-text-muted"
          />
        )}

        <Control
          id={fieldId}
          aria-invalid={error ? true : undefined}
          aria-describedby={describedBy}
          className={cn(Icon && 'pl-10', inputClassName)}
          {...props}
        />
      </div>

      {error && (
        <p id={errorId} className="text-xs text-error">
          {error}
        </p>
      )}
      {hint && (
        <p id={hintId} className="text-xs text-text-muted">
          {hint}
        </p>
      )}
    </div>
  )
}

export { FormField }
