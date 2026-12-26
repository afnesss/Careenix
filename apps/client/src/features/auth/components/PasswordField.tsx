import { Eye, EyeOff } from 'lucide-react'
import * as React from 'react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { Input } from '@/shared/ui/input'

function PasswordField({ className, ...props }: React.ComponentProps<typeof Input>) {
  const { t } = useTranslation()
  const [isVisible, setIsVisible] = useState(false)
  const label = isVisible ? t('auth.fields.hidePassword') : t('auth.fields.showPassword')

  return (
    <div className="relative">
      <Input
        type={isVisible ? 'text' : 'password'}
        className={cn('pr-11', className)}
        {...props}
      />

      <button
        type="button"
        onClick={() => setIsVisible((visible) => !visible)}
        aria-label={label}
        aria-pressed={isVisible}
        title={label}
        className={cn(
          'absolute inset-y-0 right-0 flex w-11 cursor-pointer items-center justify-center',
          'rounded-r-xl text-text-muted transition-colors duration-150 hover:text-text-body',
          'outline-none focus-visible:outline-2 focus-visible:-outline-offset-2 focus-visible:outline-gold-ink',
          'motion-reduce:transition-none',
        )}
      >
        {isVisible ? (
          <EyeOff aria-hidden="true" className="size-4" />
        ) : (
          <Eye aria-hidden="true" className="size-4" />
        )}
      </button>
    </div>
  )
}

export { PasswordField }
