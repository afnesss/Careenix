import { zodResolver } from '@hookform/resolvers/zod'
import { ArrowLeft, Download, Maximize2, Pencil } from 'lucide-react'
import { Fragment, useEffect, useRef, useState, type JSX } from 'react'
import { createPortal } from 'react-dom'
import { FormProvider, useForm, useWatch, type FieldPath } from 'react-hook-form'
import { useTranslation } from 'react-i18next'
import { Link, useNavigate } from 'react-router'
import {
  DndContext,
  DragOverlay,
  KeyboardSensor,
  PointerSensor,
  useSensor,
  useSensors,
  type DragEndEvent,
  type DragStartEvent,
} from '@dnd-kit/core'
import {
  arrayMove,
  SortableContext,
  sortableKeyboardCoordinates,
  verticalListSortingStrategy,
} from '@dnd-kit/sortable'

import { useCreateCv, useSaveCv } from '@/features/cv/cv'
import { summaryFirst } from '@/features/cv/lib/preview'
import {
  CUSTOM_SECTION_PREFIX,
  cvSchema,
  isSectionFilled,
  SKILL_CATEGORIES,
  type Cv,
  type CvSectionKey,
  type SavedCv,
} from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { SegmentedControl } from '@/shared/ui/segmented-control'
import { AddSectionMenu } from './AddSectionMenu'
import { CvNameForm } from './CvNameForm'
import { CvPreview } from './CvPreview'
import { SectionHeader, type SectionHeaderData } from './SectionHeader'
import { NewSectionContext } from './EditorSection'
import { newId } from './fields'
import { FullPreviewDialog } from './FullPreviewDialog'
import { CustomSection } from './sections/CustomSection'
import { EducationSection } from './sections/EducationSection'
import { emptyExperience, ExperienceSection } from './sections/ExperienceSection'
import { InterestsSection } from './sections/InterestsSection'
import { LanguagesSection } from './sections/LanguagesSection'
import { PersonalSection } from './sections/PersonalSection'
import { emptyProject, ProjectsSection } from './sections/ProjectsSection'
import { SkillsSection } from './sections/SkillsSection'
import { SummarySection } from './sections/SummarySection'
import { emptyTitledItem, TitledItemsSection } from './sections/TitledItemsSection'
import { TemplatePicker } from './TemplatePicker'

type Tab = 'edit' | 'preview'

const sections: Record<CvSectionKey, JSX.Element> = {
  summary: <SummarySection />,
  experience: <ExperienceSection section="experience" />,
  volunteer: <ExperienceSection section="volunteer" />,
  education: <EducationSection />,
  skills: <SkillsSection />,
  languages: <LanguagesSection />,
  projects: <ProjectsSection />,
  certificates: <TitledItemsSection section="certificates" />,
  awards: <TitledItemsSection section="awards" />,
  publications: <TitledItemsSection section="publications" />,
  interests: <InterestsSection />,
}

function isSectionKey(key: string): key is CvSectionKey {
  return key in sections
}

function toFormValues({ name, personal, content, templateId }: SavedCv): Cv {
  return { name, personal, content, templateId }
}

function CvEditor({ id, cv }: { id: string | null; cv: Cv }) {
  const { t } = useTranslation()
  const navigate = useNavigate()
  const [tab, setTab] = useState<Tab>('edit')
  const [isPreviewOpen, setIsPreviewOpen] = useState(false)
  const [isRenaming, setIsRenaming] = useState(false)
  const [addedSection, setAddedSection] = useState<string | null>(null)
  const [hasSaved, setHasSaved] = useState(false)
  const saveCv = useSaveCv()
  const createCv = useCreateCv()
  const isDraft = id === null

  const form = useForm<Cv>({
    resolver: zodResolver(cvSchema),
    defaultValues: cv,
    mode: 'onTouched',
  })
  const {
    control,
    handleSubmit,
    reset,
    getValues,
    setValue,
    formState: { isDirty, errors, submitCount },
  } = form
  const pendingFocus = useRef<FieldPath<Cv> | null>(null) //FieldPath jaka koliv spravna cesta v CV

  const values = useWatch({ control }) as Cv
  const hasErrors = submitCount > 0 && Object.keys(errors).length > 0
  const filledSections = Object.keys(sections)
    .filter(isSectionKey)
    .filter((key) => isSectionFilled(values.content, key))

  const visibleSections = summaryFirst([
    ...new Set([...values.content.sectionOrder, ...filledSections]),
  ])
  const sortableSections = visibleSections.filter((key) => key !== 'summary')
  const missingSections = Object.keys(sections)
    .filter(isSectionKey)
    .filter((key) => !visibleSections.includes(key))

  const appendToOrder = (key: string) => {
    setValue('content.sectionOrder', [...visibleSections, key], { shouldDirty: true })
    setAddedSection(key)
  }

  const addSection = (key: CvSectionKey) => {
    appendToOrder(key)

    switch (key) {
      case 'experience':
      case 'volunteer':
        setValue(`content.${key}`, [emptyExperience()], { shouldDirty: true })
        pendingFocus.current = `content.${key}.0.title`
        break
      case 'projects':
        setValue('content.projects', [emptyProject()], { shouldDirty: true })
        pendingFocus.current = 'content.projects.0.name'
        break
      case 'certificates':
      case 'awards':
      case 'publications':
        setValue(`content.${key}`, [emptyTitledItem()], { shouldDirty: true })
        pendingFocus.current = `content.${key}.0.name`
        break
      case 'skills':
        setValue(
          'content.skills',
          SKILL_CATEGORIES.map((category) => ({
            id: newId(),
            title: t(`cv.skillCategories.${category}`),
            skills: [],
          })),
          { shouldDirty: true },
        )
        break
      case 'interests':
        setValue('content.interests', [{ id: newId(), text: '' }], { shouldDirty: true })
        pendingFocus.current = 'content.interests.0.text'
        break
    }
  }

  const addCustomSection = () => {
    const id = newId()
    const customSections = getValues('content.customSections')
    setValue(
      'content.customSections',
      [
        ...customSections,
        { id, title: t('cv.editor.newSection'), items: [{ id: newId(), text: '' }] },
      ],
      { shouldDirty: true },
    )
    appendToOrder(CUSTOM_SECTION_PREFIX + id)
    pendingFocus.current = `content.customSections.${customSections.length}.items.0.text`
  }

  useEffect(() => {
    if (!pendingFocus.current) return
    const fieldPath = pendingFocus.current

    const behavior = window.matchMedia('(prefers-reduced-motion: reduce)').matches
      ? 'auto'
      : 'smooth'
    const field = document.getElementsByName(fieldPath)[0]
    field?.scrollIntoView({ behavior, block: 'center' })
    field?.focus({ preventScroll: true })
    pendingFocus.current = null
  })

  const renderSection = (key: string) => {
    if (isSectionKey(key)) return <Fragment key={key}>{sections[key]}</Fragment>

    const index = values.content.customSections.findIndex(
      (section) => CUSTOM_SECTION_PREFIX + section.id === key, //vraci -1 kdyz nic nenasla
    )
    return index === -1 ? null : <CustomSection key={key} index={index} />
  }

  const name = isDraft ? values.name : cv.name
  const displayName = name || (isDraft ? t('cv.editor.newCv') : t('cv.card.untitled'))

  const onSubmit = (data: Cv) => {
    if (id === null) {
      createCv.mutate(data, {
        onSuccess: (created) => navigate(`/cv/${created.id}`, { replace: true }),
      })
      return
    }

    saveCv.mutate(
      { id, ...data, name: cv.name },
      {
        onSuccess: (saved) => {
          reset(toFormValues(saved))
          setHasSaved(true)
        },
      },
    )
  }

  const status = hasErrors
    ? t('cv.editor.status.invalid')
    : isDirty || isDraft
      ? t('cv.editor.status.unsaved')
      : hasSaved
        ? t('cv.editor.status.saved')
        : t('cv.editor.status.upToDate')

  const sensors = useSensors(
    useSensor(PointerSensor, { activationConstraint: { distance: 5 } }),
    useSensor(KeyboardSensor, { coordinateGetter: sortableKeyboardCoordinates }),
  )

  const [draggedSection, setDraggedSection] = useState<SectionHeaderData | null>(null)

  const dragStart = (event: DragStartEvent) => {
    setDraggedSection(event.active.data.current as SectionHeaderData)
  }

  const dragEnd = (event: DragEndEvent) => {
    setDraggedSection(null)
    const draggedId = event.active.id
    const destinationId = event.over?.id
    if (!destinationId || destinationId === draggedId) return
    const oldIndex = visibleSections.indexOf(String(draggedId))
    const newIndex = visibleSections.indexOf(String(destinationId))
    const result = arrayMove(visibleSections, oldIndex, newIndex)
    setValue('content.sectionOrder', result, { shouldDirty: true })
  }

  return (
    <DndContext
      sensors={sensors}
      onDragStart={dragStart}
      onDragEnd={dragEnd}
      onDragCancel={() => setDraggedSection(null)}
    >
      <FormProvider {...form}>
        <div className="flex flex-1 flex-col gap-4 lg:min-h-0">
          <div className="flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
            <div className="flex min-w-0 flex-1 flex-wrap items-center gap-x-5 gap-y-2">
              <Link
                to="/cv"
                className="text-text-muted hover:text-text-body focus-visible:outline-gold-ink flex w-fit shrink-0 items-center gap-1.5 rounded-lg text-sm whitespace-nowrap transition-colors focus-visible:outline-2 focus-visible:outline-offset-2"
              >
                <ArrowLeft aria-hidden="true" className="size-4" />
                {t('cv.editor.back')}
              </Link>
              <Button type="button" size="sm" icon={Download} className="ml-auto lg:hidden">
                {t('cv.editor.export')}
              </Button>
              {isRenaming ? (
                <div className="flex min-w-0 max-lg:order-last max-lg:basis-full lg:flex-1">
                  <CvNameForm
                    id={id}
                    name={name}
                    className="text-xl sm:text-2xl"
                    onDone={() => setIsRenaming(false)}
                    onDraftRename={(next) => setValue('name', next, { shouldDirty: true })}
                  />
                </div>
              ) : (
                <div className="flex min-w-0 items-center gap-2 max-lg:order-last max-lg:basis-full lg:flex-1">
                  <h1 className="font-display min-w-0 truncate border border-transparent text-xl font-semibold tracking-tight sm:text-2xl">
                    {displayName}
                  </h1>
                  <Button
                    type="button"
                    variant="ghost"
                    size="icon-sm"
                    icon={Pencil}
                    aria-label={t('cv.card.rename', { name: displayName })}
                    title={t('cv.card.renameShort')}
                    className="text-accent hover:text-accent shrink-0"
                    onClick={() => setIsRenaming(true)}
                  />
                </div>
              )}
            </div>

            <div className="hidden gap-2 lg:flex">
              <Button
                type="button"
                variant="secondary"
                icon={Maximize2}
                onClick={() => setIsPreviewOpen(true)}
              >
                {t('cv.editor.fullPreview')}
              </Button>
              <Button type="button" icon={Download}>
                {t('cv.editor.export')}
              </Button>
            </div>
          </div>

          <form
            noValidate
            onSubmit={handleSubmit(onSubmit)}
            className="flex flex-1 flex-col gap-4 lg:min-h-0"
          >
            <SegmentedControl
              value={tab}
              onValueChange={setTab}
              options={[
                { value: 'edit', label: t('cv.editor.tabs.edit') },
                { value: 'preview', label: t('cv.editor.tabs.preview') },
              ]}
              aria-label={t('cv.editor.view')}
              className="lg:hidden"
            />

            <div className="flex flex-1 flex-col gap-5 lg:@container-size lg:min-h-0 lg:flex-row">
              <TemplatePicker
                value={values.templateId}
                onChange={(id) => setValue('templateId', id, { shouldDirty: true })}
                className="lg:w-44 lg:shrink-0 lg:overflow-y-auto"
              />

              <div
                className={cn(
                  'flex min-w-0 flex-1 flex-col lg:min-h-0',
                  tab === 'preview' && 'max-lg:hidden',
                )}
              >
                <div className="relative flex flex-col gap-3 pb-3 lg:min-h-0 lg:flex-1 lg:overflow-y-auto lg:overscroll-contain">
                  <PersonalSection />
                  {visibleSections.includes('summary') && sections.summary}
                  <SortableContext items={sortableSections} strategy={verticalListSortingStrategy}>
                    <NewSectionContext value={addedSection}>
                      {sortableSections.map(renderSection)}
                    </NewSectionContext>
                  </SortableContext>
                </div>

                <div className="border-border-ui bg-bg sticky bottom-0 z-20 flex items-center justify-between border-t py-3">
                  <AddSectionMenu
                    missingSections={missingSections}
                    onAddSection={addSection}
                    onAddCustomSection={addCustomSection}
                  />
                  <div className="flex items-center gap-3">
                    <p
                      role="status"
                      className={cn('text-sm', hasErrors ? 'text-error' : 'text-text-muted')}
                    >
                      {status}
                    </p>
                    <Button
                      type="submit"
                      size="lg"
                      loading={saveCv.isPending || createCv.isPending}
                      disabled={!isDirty && !isDraft}
                    >
                      {t('common.save')}
                    </Button>
                  </div>
                </div>
              </div>

              <div
                className={cn(
                  'g:@container-size min-w-0 flex-1 lg:min-h-0 lg:w-[calc(100cqh*210/297)] lg:max-w-1/2 lg:flex-none lg:overflow-y-auto lg:overscroll-contain',
                  tab === 'edit' && 'max-lg:hidden',
                )}
              >
                <div className="bg-soft relative overflow-hidden rounded-2xl">
                  <span
                    aria-hidden="true"
                    className="glow-top pointer-events-none absolute inset-0 hidden dark:block"
                  />
                  <span
                    aria-hidden="true"
                    className="via-accent/40 pointer-events-none absolute inset-x-0 top-0 h-px bg-linear-to-r from-transparent to-transparent"
                  />
                  <button
                    type="button"
                    aria-label={t('cv.editor.fullPreview')}
                    onClick={() => setIsPreviewOpen(true)}
                    className="focus-visible:outline-gold-ink relative block w-full cursor-zoom-in rounded-sm text-left outline-none focus-visible:outline-2 focus-visible:outline-offset-4 lg:mx-auto lg:w-[min(100cqw,100cqh*210/297)]"
                  >
                    <CvPreview cv={values} />
                  </button>
                </div>
              </div>
            </div>
          </form>
        </div>

        <FullPreviewDialog cv={values} open={isPreviewOpen} onOpenChange={setIsPreviewOpen} />
        {createPortal(
          <DragOverlay>
            {draggedSection && (
              <div
                inert
                className="border-border-ui bg-surface overflow-hidden rounded-2xl border shadow-lg"
              >
                <SectionHeader {...draggedSection} hasHandle />
              </div>
            )}
          </DragOverlay>,
          document.body,
        )}
      </FormProvider>
    </DndContext>
  )
}

export { CvEditor, toFormValues }
