import { useSortable } from '@dnd-kit/sortable'
import { CSS } from '@dnd-kit/utilities'
import { Check, Pencil, Trash2, type LucideIcon } from 'lucide-react'
import { Collapsible } from 'radix-ui'
import {
  createContext,
  useContext,
  useRef,
  useState,
  type AnimationEvent,
  type KeyboardEvent,
  type ReactNode,
} from 'react'
import { useFormContext, useWatch, type FieldPath } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import { isSectionFilled, type Cv, type CvSectionKey } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { Input } from '@/shared/ui/input'
import { Tooltip } from '@/shared/ui/tooltip'
import { CvCardMenu, MenuItem } from './CvCardMenu'
import { SectionHeader } from './SectionHeader'

type EditorSectionKey = CvSectionKey | 'personal'

const NewSectionContext = createContext<string | null>(null) //context instead of props drilling

function useSectionTitle(section: EditorSectionKey) {
  const { i18n } = useTranslation()
  const { control, getValues, setValue } = useFormContext<Cv>()
  const sectionTitles = useWatch({ control, name: 'content.sectionTitles' })
  const language = useWatch({ control, name: 'content.language' })
  const cvT = i18n.getFixedT(language || i18n.resolvedLanguage || 'en')
  const fallback = cvT(`cv.editor.sections.${section}`)
  const title = sectionTitles.find((item) => item.section === section)?.title || fallback

  const rename = (next: string) => {
    const trimmed = next.trim()
    if (trimmed === title) return

    const others = getValues('content.sectionTitles').filter((item) => item.section !== section)
    setValue(
      'content.sectionTitles',
      trimmed ? [...others, { section, title: trimmed }] : others,
      { shouldDirty: true },
    )
  }

  return { title, rename }
}

function isRemovable(section: EditorSectionKey): section is CvSectionKey {
  return section !== 'personal'
}
function useRemoveSection() {
  const { getValues, setValue } = useFormContext<Cv>()

  return (section: CvSectionKey) => {
    if (section === 'summary') setValue('content.summary', null, { shouldDirty: true })
    else setValue(`content.${section}`, [], { shouldDirty: true })
    setValue(
      'content.sectionOrder',
      getValues('content.sectionOrder').filter((key) => key !== section),
      { shouldDirty: true },
    )
    setValue(
      'content.sectionTitles',
      getValues('content.sectionTitles').filter((item) => item.section !== section),
      { shouldDirty: true },
    )
  }
}

type EditorSectionCardProps = {
  icon: LucideIcon
  count?: number
  defaultOpen?: boolean
  children: ReactNode
}

function EditorSection({
  section,
  ...props
}: EditorSectionCardProps & { section: EditorSectionKey }) {
  const { title, rename } = useSectionTitle(section)
  const removeSection = useRemoveSection()

  return (
    <EditorSectionCard
      title={title}
      onRename={section === 'personal' ? undefined : rename}
      onRemove={isRemovable(section) ? () => removeSection(section) : undefined}
      sectionKey={section}
      errorPath={(section === 'personal' ? 'personal' : `content.${section}`) as FieldPath<Cv>}
      {...props}
    />
  )
}

function EditorSectionCard({
  title,
  onRename,
  onRemove,
  icon,
  count,
  defaultOpen = false,
  sectionKey,
  errorPath,
  children,
}: EditorSectionCardProps & {
  sectionKey: string
  errorPath: FieldPath<Cv>
  title: string
  onRename?: (next: string) => void
  onRemove?: () => void
}) {
  const { t } = useTranslation()
  const [draft, setDraft] = useState<string | null>(null)


  const sectionRef = useRef<HTMLDivElement>(null)
  const isNew = useContext(NewSectionContext) === sectionKey
  const [open, setOpen] = useState(defaultOpen || isNew)
  const isSortable = sectionKey !== 'personal' && sectionKey !== 'summary'
  const { setNodeRef, transform, transition, attributes, listeners, isDragging } = useSortable({
    id: sectionKey,
    data: { icon, title, count },
    disabled: { draggable: !isSortable || open, droppable: !isSortable },
  })
  const { getFieldState, formState } = useFormContext<Cv>()
  const hasError = getFieldState(errorPath, formState).invalid

  const {
    control,
    formState: { submitCount },
  } = useFormContext<Cv>()
  const content = useWatch({ control, name: 'content' })
  const isEmpty =
    submitCount > 0 &&
    sectionKey !== undefined &&
    content.sectionOrder.includes(sectionKey) &&
    !isSectionFilled(content, sectionKey)//empty section is not allowed


  //pocet toho kolikrat clicked submit vs jeslti uz byla kontrola, kdyz ne - otevrit, kdyz ano a rucne zavreli - nechat,
  //kdyz bude pristi kontrola tak otevrit zase
  const [checkedSubmit, setCheckedSubmit] = useState(submitCount)
  if (submitCount !== checkedSubmit) {
    setCheckedSubmit(submitCount)
    if (hasError || isEmpty) setOpen(true)
  }

  function handleAnimationEnd(event: AnimationEvent<HTMLDivElement>) {
    if (event.target !== event.currentTarget || event.animationName !== 'collapsible-down') return
    sectionRef.current?.scrollIntoView({ behavior: 'smooth', block: 'start' })
  }

  function saveTitle() {
    if (draft !== null) onRename?.(draft)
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
      ref={(node) => {
        sectionRef.current = node
        setNodeRef(node)
      }}
      open={open}
      onOpenChange={setOpen}
      style={{ transform: CSS.Translate.toString(transform), transition }}
      className={cn(
        'group border-border-ui bg-surface animate-in fade-in-0 slide-in-from-bottom-2 shrink-0 overflow-hidden rounded-2xl border shadow-sm duration-300 motion-reduce:animate-none',
        isDragging && 'opacity-0',
      )}
    >
      <SectionHeader
        icon={icon}
        title={title}
        count={count}
        hasHandle={isSortable}
        handleProps={{ ...attributes, ...listeners, disabled: open }}
        trigger={Collapsible.Trigger}
        actions={
          (onRename || onRemove) &&
          draft === null && (
            <CvCardMenu displayName={title} className="text-text-muted shrink-0">
              {onRename && (
                <MenuItem icon={Pencil} label={t('cv.card.renameShort')} onSelect={() => setDraft(title)} />
              )}
              {onRemove && (
                <MenuItem icon={Trash2} label={t('cv.editor.removeSection')} onSelect={onRemove} danger />
              )}
            </CvCardMenu>
          )
        }
        editor={
          draft !== null && (
            <>
              <Input
                autoFocus
                size="sm"
                value={draft}
                aria-label={t('cv.editor.sectionTitle')}
                onChange={(event) => setDraft(event.target.value)}
                onKeyDown={handleTitleKeyDown}
                className="font-semibold"
              />
              <Tooltip content={t('cv.editor.saveSectionTitle')}>
                <Button
                  type="button"
                  variant="ghost"
                  size="icon-sm"
                  icon={Check}
                  aria-label={t('cv.editor.saveSectionTitle')}
                  className="text-success hover:bg-success/10 hover:text-success shrink-0"
                  onClick={saveTitle}
                />
              </Tooltip>
            </>
          )
        }
      />
      {isEmpty && <p className="text-error px-4 pb-3 text-xs">{t('cv.validation.emptySection')}</p>}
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

export { EditorSection, EditorSectionCard, NewSectionContext }
