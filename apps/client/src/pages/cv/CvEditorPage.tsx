import { zodResolver } from '@hookform/resolvers/zod'
import { ArrowLeft, Download, FileX2, Loader2, Maximize2, Pencil } from 'lucide-react'
import { useState } from 'react'
import { FormProvider, useForm, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'
import { Link, useNavigate, useParams } from 'react-router'

import { useSession } from '@/features/auth/session'
import { useCreateCv, useCv, useSaveCv } from '@/features/cv/cv'
import { emptyCv } from '@/features/cv/lib/emptyCv'
import { cvSchema, type Cv, type SavedCv } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { Container } from '@/shared/ui/container'
import { SegmentedControl } from '@/shared/ui/segmented-control'
import { StatusCard } from '@/shared/ui/status-card'
import { CvPreview } from './components/CvPreview'
import { CvNameForm } from './components/CvNameForm'
import { FullPreviewDialog } from './components/FullPreviewDialog'
import { EducationSection } from './components/sections/EducationSection'
import { ExperienceSection } from './components/sections/ExperienceSection'
import { LanguagesSection } from './components/sections/LanguagesSection'
import { PersonalSection } from './components/sections/PersonalSection'
import { ProjectsSection } from './components/sections/ProjectsSection'
import { SkillsSection } from './components/sections/SkillsSection'
import { SummarySection } from './components/sections/SummarySection'
import { TemplatePicker } from './components/TemplatePicker'

type Tab = 'edit' | 'preview'

function toFormValues({ name, personal, content, templateId }: SavedCv): Cv {
  return { name, personal, content, templateId }
}

function CvEditor({ id, cv }: { id: string | null; cv: Cv }) {
  const { t } = useTranslation()
  const navigate = useNavigate()
  const [tab, setTab] = useState<Tab>('edit')
  const [isPreviewOpen, setIsPreviewOpen] = useState(false)
  const [isRenaming, setIsRenaming] = useState(false)
  const [hasSaved, setHasSaved] = useState(false)
  const saveCv = useSaveCv()
  const createCv = useCreateCv()
  const isDraft = id === null

  const form = useForm<Cv>({
    resolver: zodResolver(cvSchema),
    defaultValues: cv,
  })
  const {
    control,
    handleSubmit,
    reset,
    setValue,
    formState: { isDirty, errors, submitCount },
  } = form

  const values = useWatch({ control }) as Cv
  const hasErrors = submitCount > 0 && Object.keys(errors).length > 0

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

  return (
    <FormProvider {...form}>
      <div className="flex flex-1 flex-col gap-4 lg:min-h-0">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
          <div className="flex min-w-0 flex-1 flex-col gap-1">
            <div className="flex items-center justify-between gap-3">
              <Link
                to="/cv"
                className="text-text-muted hover:text-text-body focus-visible:outline-gold-ink flex w-fit items-center gap-1.5 rounded-lg text-sm transition-colors focus-visible:outline-2 focus-visible:outline-offset-2"
              >
                <ArrowLeft aria-hidden="true" className="size-4" />
                {t('cv.editor.back')}
              </Link>
              <Button type="button" size="sm" icon={Download} className="lg:hidden">
                {t('cv.editor.export')}
              </Button>
            </div>
            {isRenaming ? (
              <CvNameForm
                id={id}
                name={name}
                className="text-2xl"
                onDone={() => setIsRenaming(false)}
                onDraftRename={(next) => setValue('name', next, { shouldDirty: true })}
              />
            ) : (
              <div className="flex min-w-0 items-center gap-2">
                <h1 className="font-display min-w-0 border border-transparent py-0.5 text-2xl font-semibold tracking-tight max-sm:wrap-break-word sm:truncate">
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

          <div className="flex flex-1 flex-col gap-5 lg:min-h-0 lg:flex-row">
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
              <div className="relative flex flex-col gap-3 lg:min-h-0 lg:flex-1 lg:overflow-y-auto lg:overscroll-contain lg:pr-1 lg:pb-4">
                <PersonalSection />
                <SummarySection />
                <ExperienceSection />
                <EducationSection />
                <SkillsSection />
                <LanguagesSection />
                <ProjectsSection />
              </div>

              <div className="border-border-ui bg-bg sticky bottom-0 z-20 flex items-center justify-end gap-3 border-t py-3">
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

            <div
              className={cn(
                'min-w-0 flex-1 lg:min-h-0 lg:overflow-y-auto lg:overscroll-contain lg:pb-4',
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
                  className="focus-visible:outline-gold-ink relative block text-left w-full cursor-zoom-in rounded-sm outline-none focus-visible:outline-2 focus-visible:outline-offset-4"
                >
                  <CvPreview cv={values} />
                </button>
              </div>
            </div>
          </div>
        </form>
      </div>

      <FullPreviewDialog cv={values} open={isPreviewOpen} onOpenChange={setIsPreviewOpen} />
    </FormProvider>
  )
}

const CvEditorPage = () => {
  const { t, i18n } = useTranslation()
  const { id = '' } = useParams()
  const { data: user } = useSession()
  const isDraft = id === 'draft'
  const { data: cv, isPending, isError } = useCv(id, !isDraft)

  return (
    <div className="bg-bg text-text-body flex min-h-dvh flex-col lg:h-dvh lg:overflow-clip">
      <main id="main" className="flex flex-1 flex-col pt-14 lg:min-h-0">
        <Container className="flex max-w-[1920px] flex-1 flex-col py-4 lg:min-h-0">
          {isDraft ? (
            user && <CvEditor id={null} cv={emptyCv(user, i18n.resolvedLanguage ?? 'en')} />
          ) : isPending ? (
            <div className="text-text-muted flex flex-1 items-center justify-center gap-3">
              <Loader2
                aria-hidden="true"
                className="size-6 animate-spin motion-reduce:animate-none"
              />
              <p>{t('common.loading')}</p>
            </div>
          ) : isError || !cv ? (
            <div className="flex flex-1 items-center justify-center py-16">
              <div className="border-border-ui bg-surface w-full max-w-md rounded-3xl border p-8 shadow-md">
                <StatusCard
                  icon={FileX2}
                  tone={isError ? 'error' : 'neutral'}
                  title={isError ? t('common.somethingWentWrong') : t('cv.editor.notFound.title')}
                  description={t('cv.editor.notFound.description')}
                >
                  <Button size="lg" asChild className="w-full">
                    <Link to="/cv">{t('cv.editor.back')}</Link>
                  </Button>
                </StatusCard>
              </div>
            </div>
          ) : (
            <CvEditor key={cv.id} id={cv.id} cv={toFormValues(cv)} />
          )}
        </Container>
      </main>
    </div>
  )
}

export default CvEditorPage
