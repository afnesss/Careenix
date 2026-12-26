import * as React from 'react'
import { useId } from 'react'
import type { FieldError } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { Label } from '@/shared/ui/label'
import { Textarea } from '@/shared/ui/textarea'

const emptyToNull = (value: unknown) =>
  typeof value === 'string' && value.trim() === '' ? null : value

const nullable = { setValueAs: emptyToNull }

function useErrorText() {
  const { t } = useTranslation()
  return (error?: FieldError) => (error?.message ? t(error.message) : undefined)
}

function TextAreaField({
  label,
  error,
  className,
  ...props
}: React.ComponentProps<'textarea'> & { label: string; error?: string }) {
  const id = useId()
  const errorId = error ? `${id}-error` : undefined

  return (
    <div className={cn('flex flex-col gap-2', className)}>
      <Label htmlFor={id}>{label}</Label>
      <Textarea
        id={id}
        aria-invalid={error ? true : undefined}
        aria-describedby={errorId}
        className="border-border-ui bg-surface min-h-24 rounded-xl"
        {...props}
      />
      {error && (
        <p id={errorId} className="text-error text-xs">
          {error}
        </p>
      )}
    </div>
  )
}

function newId() {
  return crypto.randomUUID()
}

export { newId, nullable, TextAreaField, useErrorText }
