import { X } from 'lucide-react'
import { Dialog as DialogPrimitive } from 'radix-ui'
import * as React from 'react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'

const Dialog = DialogPrimitive.Root
const DialogClose = DialogPrimitive.Close

const overlayClasses = cn(
  'fixed inset-0 z-50 bg-black/50 backdrop-blur-sm',
  'data-[state=open]:animate-in data-[state=open]:fade-in-0',
  'data-[state=closed]:animate-out data-[state=closed]:fade-out-0',
)

const contentClasses = cn(
  'relative w-full max-w-lg rounded-3xl border border-border-ui bg-surface p-6 sm:p-8',
  'text-text-body shadow-2xl outline-none duration-200',
  'data-[state=open]:animate-in data-[state=open]:fade-in-0 data-[state=open]:zoom-in-95',
  'data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=closed]:zoom-out-95',
)

function DialogContent({
  className,
  wrapperClassName,
  closeClassName,
  children,
  ...props
}: React.ComponentProps<typeof DialogPrimitive.Content> & {
  wrapperClassName?: string
  closeClassName?: string
}) {
  const { t } = useTranslation()

  return (
    <DialogPrimitive.Portal>
      <DialogPrimitive.Overlay className={overlayClasses} />

      <div
        className={cn(
          'fixed inset-0 z-50 grid place-items-center overflow-y-auto overscroll-contain p-4',
          wrapperClassName,
        )}
      >
        <DialogPrimitive.Content className={cn(contentClasses, className)} {...props}>
          <DialogPrimitive.Close asChild>
            <Button
              type="button"
              variant="ghost"
              size="icon-sm"
              icon={X}
              aria-label={t('common.close')}
              className={cn('text-text-muted absolute top-4 right-4 z-10', closeClassName)}
            />
          </DialogPrimitive.Close>

          {children}
        </DialogPrimitive.Content>
      </div>
    </DialogPrimitive.Portal>
  )
}

function DialogTitle({ className, ...props }: React.ComponentProps<typeof DialogPrimitive.Title>) {
  return (
    <DialogPrimitive.Title
      className={cn('pr-10 text-2xl font-semibold tracking-tight', className)}
      {...props}
    />
  )
}

function DialogDescription({
  className,
  ...props
}: React.ComponentProps<typeof DialogPrimitive.Description>) {
  return (
    <DialogPrimitive.Description
      className={cn('text-text-muted mt-2 text-sm', className)}
      {...props}
    />
  )
}

function DialogFooter({ className, ...props }: React.ComponentProps<'div'>) {
  return (
    <div
      className={cn('mt-8 flex flex-col-reverse gap-3 sm:flex-row sm:justify-end', className)}
      {...props}
    />
  )
}

export { Dialog, DialogClose, DialogContent, DialogDescription, DialogFooter, DialogTitle }
