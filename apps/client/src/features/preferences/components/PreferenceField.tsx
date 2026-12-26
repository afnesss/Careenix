import * as React from 'react'

import { cn } from '@/shared/lib/cn'
import { Label } from '@/shared/ui/label'

type PreferenceFieldProps = {
  label: string
  htmlFor?: string
  hint?: string
  className?: string
  children: React.ReactNode
}

function PreferenceField({ label, htmlFor, hint, className, children }: PreferenceFieldProps) {
  return (
    <div className={cn('flex flex-col gap-2', className)}>
      <Label htmlFor={htmlFor}>{label}</Label>
      {children}
      {hint && <p className="text-xs text-text-muted">{hint}</p>}
    </div>
  )
}

export { PreferenceField }
