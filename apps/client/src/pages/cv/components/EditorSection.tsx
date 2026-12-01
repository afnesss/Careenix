import { Check, ChevronDown, Pencil, type LucideIcon } from 'lucide-react'
import { Collapsible } from 'radix-ui'
import { useRef, useState, type AnimationEvent, type KeyboardEvent, type ReactNode } from 'react'
import { useFormContext, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { Button } from '@/shared/ui/button'
import { Input } from '@/shared/ui/input'
import { IconChip } from './IconChip'

type EditorSectionKey =
  | 'personal'
  | 'summary'
  | 'experience'
  | 'education'
  | 'skills'
  | 'languages'
  | 'projects'

function useSectionTitle(section: EditorSectionKey) {
  const { t } = useTranslation()
  const { control, getValues, setValue } = useFormContext<Cv>()
  const sectionTitles = useWatch({ control, name: 'content.sectionTitles' })
  const fallback = t(`cv.editor.sections.${section}`)
  const title = sectionTitles.find((item) => item.section === section)?.title || fallback

  const rename = (next: string) => {
    const trimmed = next.trim()
    if (trimmed === title) return

    const others = getValues('content.sectionTitles').filter((item) => item.section !== section)
    setValue(
      'content.sectionTitles',
      trimmed && trimmed !== fallback ? [...others, { section, title: trimmed }] : others,
      { shouldDirty: true },
    )
  }

  return { title, rename }
}

function EditorSection({
  section,
  icon,
  count,
  children,
}: {
  section: EditorSectionKey
  icon: LucideIcon
  count?: number
  children: ReactNode
}) {
  const { t } = useTranslation()
  const { title, rename } = useSectionTitle(section)
  const [draft, setDraft] = useState<string | null>(null)
  const sectionRef = useRef<HTMLDivElement>(null)
  const isRenamable = section !== 'personal'

  function handleAnimationEnd(event: AnimationEvent<HTMLDivElement>) {
    if (event.target !== event.currentTarget || event.animationName !== 'collapsible-down') return
    sectionRef.current?.scrollIntoView({ behavior: 'smooth', block: 'start' })
  }

  function saveTitle() {
    if (draft !== null) rename(draft)
    setDraft(null)
  }

  function handleTitleKeyDown(event: KeyboardEvent<HTMLInputElement>) {
    if (event.key === 'Enter') {
      event.preventDefault()
      saveTitle()
    }
    if (event.key === 'Escape') setDraft(null)
  }

  return (
    <Collapsible.Root
      ref={sectionRef}
      defaultOpen
      className="group border-border-ui bg-surface shrink-0 overflow-hidden rounded-2xl border shadow-sm"
    >
      <div className="hover:bg-soft/40 flex items-center gap-1 pr-2 transition-colors duration-150 motion-reduce:transition-none">
        {draft === null ? (
          <Collapsible.Trigger className="focus-visible:outline-gold-ink flex min-w-0 flex-1 cursor-pointer items-center gap-3 py-3 pl-4 text-left font-semibold outline-none focus-visible:outline-2 focus-visible:-outline-offset-2">
            <IconChip icon={icon} />
            <span className="min-w-0 flex-1">{title}</span>
            {count !== undefined && count > 0 && (
              <span className="bg-soft text-soft-ink rounded-full px-2 py-0.5 text-xs font-medium tabular-nums">
                {count}
              </span>
            )}
          </Collapsible.Trigger>
        ) : (
          <div className="flex min-w-0 flex-1 items-center gap-3 py-3 pl-4">
            <IconChip icon={icon} />
            <Input
              autoFocus
              size="sm"
              value={draft}
              aria-label={t('cv.editor.sectionTitle')}
              onChange={(event) => setDraft(event.target.value)}
              onKeyDown={handleTitleKeyDown}
              className="font-semibold"
            />
            <Button
              type="button"
              variant="ghost"
              size="icon-sm"
              icon={Check}
              aria-label={t('cv.editor.saveSectionTitle')}
              title={t('cv.editor.saveSectionTitle')}
              className="text-success hover:bg-success/10 hover:text-success shrink-0"
              onClick={saveTitle}
            />
          </div>
        )}
        {isRenamable && draft === null && (
          <Button
            type="button"
            variant="ghost"
            size="icon-sm"
            icon={Pencil}
            aria-label={t('cv.editor.renameSection', { section: title })}
            title={t('cv.editor.renameSection', { section: title })}
            className="text-text-muted shrink-0"
            onClick={() => setDraft(title)}
          />
        )}
        <Collapsible.Trigger
          tabIndex={-1}
          aria-hidden="true"
          className="flex size-8 shrink-0 cursor-pointer items-center justify-center"
        >
          <ChevronDown className="text-text-muted size-4 transition-transform duration-200 group-data-[state=open]:rotate-180 motion-reduce:transition-none" />
        </Collapsible.Trigger>
      </div>
      <Collapsible.Content
        className="overflow-hidden data-[state=open]:animate-collapsible-down
        data-[state=closed]:animate-collapsible-up motion-reduce:animate-none "
        onAnimationEnd={handleAnimationEnd}>
        <div className="border-border-ui flex flex-col gap-4 border-t p-2.5 md:p-4">
          {children}
        </div>
      </Collapsible.Content>
    </Collapsible.Root>
  )
}

export { EditorSection }
