import { Copy, Download, Ellipsis, Pencil, Trash2, type LucideIcon } from 'lucide-react'
import { DropdownMenu } from 'radix-ui'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'

type CvCardMenuProps = {
  displayName: string
  onRename: () => void
  onDuplicate?: () => void
  onDownload?: () => void
  onDelete: () => void
  className?: string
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

function CvCardMenu({
  displayName,
  onRename,
  onDuplicate,
  onDownload,
  onDelete,
  className,
}: CvCardMenuProps) {
  const { t } = useTranslation()

  return (
    <DropdownMenu.Root>
      <DropdownMenu.Trigger asChild>
        <Button
          type="button"
          variant="ghost"
          size="icon-sm"
          icon={Ellipsis}
          aria-label={t('cv.card.menu', { name: displayName })}
          title={t('cv.card.menuShort')}
          className={className}
        />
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
          <MenuItem icon={Pencil} label={t('cv.card.renameShort')} onSelect={onRename} />
          <MenuItem icon={Copy} label={t('cv.card.duplicateShort')} onSelect={onDuplicate} />
          <MenuItem icon={Download} label={t('cv.card.downloadShort')} onSelect={onDownload} />

          <DropdownMenu.Separator className="bg-border-ui mx-1.5 my-1 h-px" />

          <MenuItem icon={Trash2} label={t('cv.card.deleteShort')} onSelect={onDelete} danger />
        </DropdownMenu.Content>
      </DropdownMenu.Portal>
    </DropdownMenu.Root>
  )
}

export { CvCardMenu }
