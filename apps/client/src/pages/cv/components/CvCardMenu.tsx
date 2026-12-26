import { Ellipsis, type LucideIcon } from 'lucide-react'
import { DropdownMenu } from 'radix-ui'
import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'

type CvCardMenuProps = {
  displayName?: string
  className?: string
  trigger?: ReactNode
  children: ReactNode
}

function MenuItem({
  icon: Icon,
  label,
  onSelect,
  danger = false,
}: {
  icon: LucideIcon
  label: string
  onSelect?: () => void
  danger?: boolean
}) {
  return (
    <DropdownMenu.Item
      disabled={!onSelect}
      onSelect={onSelect}
      className={cn(
        'flex cursor-pointer items-center gap-3 rounded-xl px-3 py-2 text-sm font-medium outline-none select-none data-disabled:cursor-default data-disabled:opacity-50',
        danger ? 'text-error data-highlighted:bg-error/10' : 'data-highlighted:bg-surface-tint',
      )}
    >
      <Icon aria-hidden="true" className="size-4" />
      {label}
    </DropdownMenu.Item>
  )
}

function MenuSeparator() {
  return <DropdownMenu.Separator className="bg-border-ui mx-1.5 my-1 h-px" />
}

function CvCardMenu({ displayName, className, trigger, children }: CvCardMenuProps) {
  const { t } = useTranslation()

  return (
    <DropdownMenu.Root>
      <DropdownMenu.Trigger asChild>
        {trigger ?? (
          <Button
            type="button"
            variant="ghost"
            size="icon-sm"
            icon={Ellipsis}
            aria-label={t('cv.card.menu', { name: displayName })}
            title={t('cv.card.menuShort')}
            className={className}
          />
        )}
      </DropdownMenu.Trigger>

      <DropdownMenu.Portal>
        <DropdownMenu.Content
          align="end"
          sideOffset={6}
          onCloseAutoFocus={(event) => event.preventDefault()}
          className={cn(
            'border-border-ui bg-surface text-text-body z-50 min-w-48 rounded-2xl border p-1.5 shadow-xl duration-150 outline-none',
            'data-[state=open]:animate-in data-[state=open]:fade-in-0 data-[state=open]:zoom-in-95',
            'data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=closed]:zoom-out-95',
          )}
        >
          {children}
        </DropdownMenu.Content>
      </DropdownMenu.Portal>
    </DropdownMenu.Root>
  )
}

export { CvCardMenu, MenuItem, MenuSeparator }
