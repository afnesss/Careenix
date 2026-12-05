import { ChevronDown, GripVertical, type LucideIcon } from 'lucide-react'
import type { ComponentProps, ElementType, ReactNode } from 'react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { IconChip } from './IconChip'

type SectionHeaderData = {
  icon: LucideIcon
  title: string
  count?: number
}

type SectionHeaderProps = SectionHeaderData & {
  hasHandle?: boolean
  handleProps?: ComponentProps<'button'>
  trigger?: ElementType
  actions?: ReactNode
  editor?: ReactNode
}

function SectionHeader({
  icon,
  title,
  count,
  hasHandle = false,
  handleProps,
  trigger: Trigger = 'div',
  actions,
  editor,
}: SectionHeaderProps) {
  const { t } = useTranslation()
  const padding = hasHandle ? 'pl-1' : 'pl-4'

  return (
    <div className="hover:bg-soft/40 flex items-center gap-1 pr-2 transition-colors duration-150 motion-reduce:transition-none">
      {hasHandle && (
        <Button
          type="button"
          variant="ghost"
          size="icon-sm"
          icon={GripVertical}
          aria-label={t('cv.editor.moveSection')}
          className="text-text-muted ml-1 shrink-0 cursor-grab touch-none active:cursor-grabbing"
          {...handleProps}
        />
      )}
      {editor ? (
        <div className={cn('flex min-w-0 flex-1 items-center gap-3 py-3', padding)}>
          <IconChip icon={icon} />
          {editor}
        </div>
      ) : (
        <Trigger
          className={cn(
            'focus-visible:outline-gold-ink flex min-w-0 flex-1 cursor-pointer items-center gap-3 py-3 text-left font-semibold outline-none focus-visible:outline-2 focus-visible:-outline-offset-2',
            padding,
          )}
        >
          <IconChip icon={icon} />
          <span className="min-w-0 flex-1">{title}</span>
          {count !== undefined && count > 0 && (
            <span className="bg-soft text-soft-ink rounded-full px-2 py-0.5 text-xs font-medium tabular-nums">
              {count}
            </span>
          )}
        </Trigger>
      )}
      {actions}
      <Trigger
        tabIndex={-1}
        aria-hidden="true"
        className="flex size-8 shrink-0 cursor-pointer items-center justify-center"
      >
        <ChevronDown className="text-text-muted size-4 transition-transform duration-200 group-data-[state=open]:rotate-180 motion-reduce:transition-none" />
      </Trigger>
    </div>
  )
}

export { SectionHeader, type SectionHeaderData }
