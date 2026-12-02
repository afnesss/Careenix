import { List, Plus } from 'lucide-react'
import { DropdownMenu } from 'radix-ui'
import { useTranslation } from 'react-i18next'

import type { CvSectionKey } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { MenuItem, MenuSeparator } from './CvCardMenu'

function AddSectionMenu({
  missingSections,
  onAddSection,
  onAddCustomSection,
}: {
  missingSections: CvSectionKey[]
  onAddSection: (key: CvSectionKey) => void
  onAddCustomSection: () => void
}) {
  const { t } = useTranslation()

  return (
    <DropdownMenu.Root modal={false}>
      <DropdownMenu.Trigger asChild>
        <Button type="button" variant="secondary" icon={Plus} size="lg">
          {t('cv.editor.addSection')}
        </Button>
      </DropdownMenu.Trigger>
      <DropdownMenu.Portal>
        <DropdownMenu.Content
          side="top"
          align="start"
          sideOffset={6}
          onCloseAutoFocus={(event) => event.preventDefault()}
          className={cn(
            'border-border-ui bg-surface text-text-body z-50 min-w-48 rounded-2xl border p-1.5 shadow-xl duration-150 outline-none',
            'data-[state=open]:animate-in data-[state=open]:fade-in-0 data-[state=open]:zoom-in-95',
            'data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=closed]:zoom-out-95',
          )}
        >
          {missingSections.map((key) => (
            <MenuItem
              key={key}
              icon={Plus}
              label={t(`cv.editor.sections.${key}`)}
              onSelect={() => onAddSection(key)}
            />
          ))}
          {missingSections.length > 0 && <MenuSeparator />}
          <MenuItem icon={List} label={t('cv.editor.customSection')} onSelect={onAddCustomSection} />
        </DropdownMenu.Content>
      </DropdownMenu.Portal>
    </DropdownMenu.Root>
  )
}

export { AddSectionMenu }
