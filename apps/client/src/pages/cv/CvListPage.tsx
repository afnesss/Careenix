import {
  ArrowRight,
  Clock,
  FilePlus2,
  FileText,
  Sparkles,
  Target,
  Upload,
  type LucideIcon,
} from 'lucide-react'
import { useRef, useState, type ChangeEvent, type ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { Link, useNavigate } from 'react-router'
import { BeatLoader } from 'react-spinners'

import { useSession } from '@/features/auth/session'
import { useBaseCvs, useCreateCv, useImportCv, useOptimizedCvs } from '@/features/cv/cv'
import { formatCvDate } from '@/features/cv/lib/format'
import type { BaseCvSummary, CvReference, OptimizedCvSummary } from '@/features/cv/types'
import { formatPostedAt } from '@/features/vacancies/lib/format'
import { useFuzzyItems } from '@/shared/lib/useFuzzyItems'
import { Button } from '@/shared/ui/button'
import { Container } from '@/shared/ui/container'
import { Dialog, DialogContent, DialogDescription, DialogTitle } from '@/shared/ui/dialog'
import { SearchInput } from '@/shared/ui/search-input'
import { Skeleton } from '@/shared/ui/skeletons/skeleton'
import { Tooltip } from '@/shared/ui/tooltip'
import { Footer } from '@/widgets/Footer'
import { CvCard } from './components/CvCard'
import { CvCardSkeleton } from '@/shared/ui/skeletons/CvCardSkeleton'
import {
  BaseCvsEmpty,
  CvListEmpty,
  NoMatchesEmpty,
  TailoredCvsEmpty,
} from './components/CvListEmpty'
import { CvPreview } from './components/CvPreview'
import { DeleteCvDialog, type DeleteTarget } from './components/DeleteCvDialog'
import { FullPreviewDialog } from './components/FullPreviewDialog'
import { TailoredCvCard } from './components/TailoredCvCard'
import { TailoredCvCardSkeleton } from '@/shared/ui/skeletons/TailoredCvCardSkeleton'

function CvSection({
  title,
  subtitle,
  count,
  search,
  action,
  children,
}: {
  title: string
  subtitle: string
  icon: LucideIcon
  count: number | null
  search?: ReactNode
  action?: ReactNode
  children: ReactNode
}) {
  return (
    <section className="flex flex-col gap-4">
      <div className="flex flex-wrap items-center gap-4 lg:flex-nowrap">
        <div className="flex min-w-0 flex-1 flex-col gap-1">
          <h2 className="flex items-center gap-2 text-xl font-semibold tracking-tight">
            {title}
            {count === null ? (
              <Skeleton className="h-5 w-7 rounded-full" />
            ) : (
              <span className="bg-soft text-soft-ink rounded-full px-2 py-0.5 text-xs font-medium tabular-nums">
                {count}
              </span>
            )}
          </h2>
          <p className="text-text-muted text-sm">{subtitle}</p>
        </div>
        {search && <div className="order-last w-full lg:order-0 lg:w-90 xl:w-100">{search}</div>}
        {action && <div className="flex justify-end lg:flex-1">{action}</div>}
      </div>
      {children}
    </section>
  )
}

function MetaItem({ icon: Icon, children }: { icon: LucideIcon; children: ReactNode }) {
  return (
    <span className="flex min-w-0 items-center gap-1.5">
      <Icon aria-hidden="true" className="size-4 shrink-0" />
      <span className="min-w-0 wrap-break-word">{children}</span>
    </span>
  )
}

const CvListPage = () => {
  const { t, i18n } = useTranslation()
  const navigate = useNavigate()
  const { data: user } = useSession()
  const fileInputRef = useRef<HTMLInputElement>(null)

  const baseCvs = useBaseCvs()
  const optimizedCvs = useOptimizedCvs()
  const createCv = useCreateCv()
  const importCv = useImportCv()

  const [deleteTarget, setDeleteTarget] = useState<DeleteTarget | null>(null)
  const [isDeleteOpen, setIsDeleteOpen] = useState(false)
  const [previewBase, setPreviewBase] = useState<BaseCvSummary | null>(null)
  const [isPreviewOpen, setIsPreviewOpen] = useState(false)
  const [query, setQuery] = useState('')

  const language = i18n.resolvedLanguage
  const bases = [...(baseCvs.data ?? [])]
  const optimized = [...(optimizedCvs.data ?? [])]
  const isBasesLoading = baseCvs.isPending
  const isOptimizedLoading = optimizedCvs.isPending
  const isLoading = isBasesLoading || isOptimizedLoading
  const isError = baseCvs.isError || optimizedCvs.isError
  const isEmpty = bases.length === 0 && optimized.length === 0

  const handleCreate = () => {
    if (!user) return
    navigate(`/cv/draft`)
  }

  const openDelete = (target: DeleteTarget) => {
    setDeleteTarget(target)
    setIsDeleteOpen(true)
  }

  const handleFileChange = async (event: ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0]
    event.target.value = ""
    if (!file) return
    await importCv.mutateAsync(file, { onSuccess: (cv) => navigate(`/cv/${cv.id}`) })
  }

  const edited = (iso: string) => t('cv.card.edited', { when: formatPostedAt(iso, t) ?? '—' })

  const baseName = (cv: CvReference) => cv.name || formatCvDate(cv.createdAt, language)
  const optimizedName = (cv: OptimizedCvSummary) =>
    cv.name || cv.vacancyTitle || t('cv.card.untitled')

  const matchedIds = new Set(
    useFuzzyItems(
      [
        ...bases.map((cv) => ({ value: cv.id, searchTexts: [baseName(cv)] })),
        ...optimized.map((cv) => ({ value: cv.id, searchTexts: [optimizedName(cv)] })),
      ],
      query,
    ),
  )
  const visibleBases = bases.filter((cv) => matchedIds.has(cv.id))
  const visibleOptimized = optimized.filter((cv) => matchedIds.has(cv.id))
  const tailoredGroups = [
    ...visibleOptimized
      .reduce(
        (groups, cv) => groups.set(cv.baseCv?.id, [...(groups.get(cv.baseCv?.id) ?? []), cv]),
        new Map<string | undefined, OptimizedCvSummary[]>(),
      )
      .values(),
  ]
  const isSearching = query.trim() !== ''

  const latest = [bases[0], optimized[0]]
    .filter(Boolean)
    .reduce<BaseCvSummary | OptimizedCvSummary | null>(
      (newest, cv) =>
        !newest || Date.parse(cv.lastModifiedAt) > Date.parse(newest.lastModifiedAt) ? cv : newest,
      null,
    )
  const showContinue = !isLoading && !isSearching && bases.length + optimized.length > 1 && latest

  const actions = (
    <div className="flex flex-col gap-3 sm:flex-row">
      <Button
        variant="secondary"
        size="lg"
        icon={FilePlus2}
        loading={createCv.isPending}
        disabled={!user || importCv.isPending}
        onClick={handleCreate}
      >
        {t('cv.list.createManually')}
      </Button>
      <Button
        size="lg"
        icon={Upload}
        loading={importCv.isPending}
        onClick={() => fileInputRef.current?.click()}
      >
        {t('cv.list.upload')}
      </Button>
    </div>
  )

  const headerActions = (
    <div className="flex gap-3">
      <Button
        variant="secondary"
        size="lg"
        icon={FilePlus2}
        loading={createCv.isPending}
        disabled={!user || importCv.isPending}
        aria-label={t('cv.list.createManually')}
        className="max-sm:w-11 max-sm:px-0"
        onClick={handleCreate}
      >
        <span className="hidden sm:inline">{t('cv.list.createManually')}</span>
      </Button>
      <Button
        size="lg"
        icon={Upload}
        loading={importCv.isPending}
        onClick={() => fileInputRef.current?.click()}
        aria-label={t('cv.list.upload')}
      >
        {t('cv.list.upload')}
      </Button>
    </div>
  )

  return (
    <div className="bg-bg text-text-body flex min-h-dvh flex-col">
      <main id="main" className="flex-1 pt-14">

        <Container className="flex flex-col gap-12 pb-10  pt-7">
          {isError ? (
            <p className="text-text-muted py-24 text-center">{t('common.somethingWentWrong')}</p>
          ) : !isLoading && isEmpty ? (
            <CvListEmpty actions={actions} />
          ) : (
            <>
              {isLoading && (
                <p role="status" className="sr-only">
                  {t('common.loading')}
                </p>
              )}

              {showContinue && (
                <Link
                  to={`/cv/${latest.id}`}
                  className="border-border-ui bg-surface hover:bg-surface-tint flex items-center gap-3 rounded-2xl border px-4 py-2 shadow-sm transition-colors outline-none focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-gold-ink"
                >
                  <span className="bg-soft text-soft-ink flex size-10 shrink-0 items-center justify-center rounded-xl">
                    <Clock aria-hidden="true" className="size-5" />
                  </span>
                  <span className="flex min-w-0 flex-1 flex-col">
                    <span className="text-text-muted text-sm">{t('cv.list.continueEditing')}</span>
                    <span className="truncate font-semibold">
                      {'baseCv' in latest ? optimizedName(latest) : baseName(latest)}
                    </span>
                  </span>
                  <span className="text-text-muted hidden text-sm sm:inline">{edited(latest.lastModifiedAt)}</span>
                  <ArrowRight aria-hidden="true" className="text-text-muted size-5 shrink-0" />
                </Link>
              )}

              <CvSection
                title={t('cv.list.baseTitle')}
                subtitle={t('cv.list.baseHint')}
                icon={FileText}
                count={isBasesLoading ? null : visibleBases.length}
                search={
                  <SearchInput
                    size="lg"
                    className="px-1.5"
                    value={query}
                    aria-label={t('cv.list.searchLabel')}
                    placeholder={t('cv.list.searchPlaceholder')}
                    onChange={(event) => setQuery(event.target.value)}
                    onClear={() => setQuery('')}
                  />
                }
                action={headerActions}
              >
                {isBasesLoading ? (
                  <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
                    <CvCardSkeleton />
                    <CvCardSkeleton />
                    <CvCardSkeleton />
                  </div>
                ) : visibleBases.length > 0 ? (
                  <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
                    {visibleBases.map((cv) => (
                      <CvCard
                        key={cv.id}
                        id={cv.id}
                        name={cv.name}
                        displayName={baseName(cv)}
                        preview={cv}
                        onDelete={() =>
                          openDelete({
                            id: cv.id,
                            name: baseName(cv),
                            optimizedCount: cv.optimizedCount,
                          })
                        }
                      >
                        <div className="text-text-muted flex flex-wrap items-center gap-x-3 gap-y-1 text-sm">
                          <MetaItem icon={Clock}>{edited(cv.lastModifiedAt)}</MetaItem>
                          {cv.optimizedCount > 0 ? (
                            <span className="text-gold-ink flex items-center gap-1.5 font-medium">
                              <Sparkles aria-hidden="true" className="size-4" />
                              {t('cv.card.optimizedCount', { count: cv.optimizedCount })}
                            </span>
                          ) : (
                            <MetaItem icon={Sparkles}>{t('cv.card.notOptimized')}</MetaItem>
                          )}
                        </div>
                      </CvCard>
                    ))}
                  </div>
                ) : isSearching ? (
                  <NoMatchesEmpty query={query.trim()} />
                ) : (
                  <BaseCvsEmpty />
                )}
              </CvSection>

              <CvSection
                title={t('cv.list.optimizedTitle')}
                subtitle={t('cv.list.optimizedHint')}
                icon={Target}
                count={isOptimizedLoading ? null : visibleOptimized.length}
              >
                {isOptimizedLoading ? (
                  <div className="border-border-ui flex flex-col gap-4 rounded-xl md:rounded-3xl border p-3 md:p-5">
                    <div className="flex items-center gap-3">
                      <Skeleton className="h-14 w-10 rounded-sm" />
                      <div className="flex flex-col gap-1">
                        <span className="text-text-muted text-xs tracking-widest uppercase">
                          {t('cv.card.baseLabel')}
                        </span>
                        <Skeleton className="h-5 w-40" />
                      </div>
                    </div>
                    <div className="border-border-ui isolate ml-5 grid gap-5 border-l pl-5 lg:grid-cols-3">
                      <TailoredCvCardSkeleton />
                      <TailoredCvCardSkeleton />
                      <TailoredCvCardSkeleton />
                    </div>
                  </div>
                ) : visibleOptimized.length > 0 ? (
                  <div className="flex flex-col gap-4">
                    {tailoredGroups.map((group) => {
                      const base = group[0].baseCv
                      const basePreview = bases.find((cv) => cv.id === base?.id)
                      return (
                        <div
                          key={base?.id ?? 'none'}
                          className="border-border-ui flex flex-col gap-4 rounded-xl md:rounded-3xl border p-3 md:p-5"
                        >
                          <div className="flex items-center gap-3">
                            {basePreview ? (
                              <Tooltip content={t('cv.card.previewShort')}>
                                <button
                                  type="button"
                                  aria-label={t('cv.card.preview', { name: baseName(basePreview) })}
                                  className="focus-visible:outline-gold-ink h-14 w-10 shrink-0 cursor-pointer overflow-hidden rounded-sm outline-none transition duration-150 ease-out hover:scale-105 focus-visible:outline-2 focus-visible:outline-offset-2 motion-reduce:transition-none motion-reduce:hover:scale-100"
                                  onClick={() => {
                                    setPreviewBase(basePreview)
                                    setIsPreviewOpen(true)
                                  }}
                                >
                                  <div inert aria-hidden="true">
                                    <CvPreview cv={basePreview} />
                                  </div>
                                </button>
                              </Tooltip>
                            ) : (
                              <span
                                aria-hidden="true"
                                className="bg-soft text-soft-ink flex size-10 shrink-0 items-center justify-center rounded-xl"
                              >
                                <FileText className="size-5" />
                              </span>
                            )}
                            <div className="flex min-w-0 flex-col">
                              <span className="text-text-muted text-xs tracking-widest uppercase">
                                {t('cv.card.baseLabel')}
                              </span>
                              <span className="font-display truncate text-lg font-semibold">
                                {base ? baseName(base) : t('cv.card.baseDeleted')}
                              </span>
                            </div>
                          </div>
                          <div className="border-border-ui isolate ml-5 grid gap-5 border-l pl-5 lg:grid-cols-3">
                            {group.map((cv) => (
                              <TailoredCvCard
                                key={cv.id}
                                cv={cv}
                                displayName={optimizedName(cv)}
                                meta={edited(cv.lastModifiedAt)}
                                onDelete={() =>
                                  openDelete({
                                    id: cv.id,
                                    name: optimizedName(cv),
                                    optimizedCount: 0,
                                  })
                                }
                              />
                            ))}
                          </div>
                        </div>
                      )
                    })}
                  </div>
                ) : isSearching ? (
                  <NoMatchesEmpty query={query.trim()} />
                ) : (
                  <TailoredCvsEmpty />
                )}
              </CvSection>
            </>
          )}
        </Container>
      </main>

      <Footer />
      <input
        ref={fileInputRef}
        type='file'
        accept="application/pdf"
        hidden
        onChange={handleFileChange} />

      <Dialog open={importCv.isPending}>
        <DialogContent closeClassName="hidden" className="flex max-w-sm flex-col items-center gap-4 text-center">
          <BeatLoader color="var(--color-gold)" size={12} />
          <DialogTitle>{t('cv.import.progressTitle')}</DialogTitle>
          <DialogDescription>{t('cv.import.progressDescription')}</DialogDescription>
        </DialogContent>
      </Dialog>

      <DeleteCvDialog target={deleteTarget} open={isDeleteOpen} onOpenChange={setIsDeleteOpen} />
      {previewBase && (
        <FullPreviewDialog
          cv={previewBase}
          open={isPreviewOpen}
          onOpenChange={setIsPreviewOpen}
        />
      )}
    </div>
  )
}

export default CvListPage
