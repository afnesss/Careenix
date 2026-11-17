import {
  Briefcase,
  Building2,
  Clock,
  FilePlus2,
  FileText,
  Loader2,
  Sparkles,
  Target,
  Upload,
  type LucideIcon,
} from 'lucide-react'
import { useState, type ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { Link, useNavigate } from 'react-router'

import { useSession } from '@/features/auth/session'
import { useBaseCvs, useCreateCv, useOptimizedCvs } from '@/features/cv/cv'
import { formatCvDate } from '@/features/cv/lib/format'
import type { BaseCvSummary, OptimizedCvSummary } from '@/features/cv/types'
import { Chip } from '@/features/vacancies/components'
import { formatPostedAt } from '@/features/vacancies/lib/format'
import { matchTone } from '@/features/vacancies/lib/match'
import { cn } from '@/shared/lib/cn'
import { useFuzzyItems } from '@/shared/lib/useFuzzyItems'
import { Button } from '@/shared/ui/button'
import { Container } from '@/shared/ui/container'
import { SearchInput } from '@/shared/ui/search-input'
import { Footer } from '@/widgets/Footer'
import { CvCard } from './components/CvCard'
import { DeleteCvDialog, type DeleteTarget } from './components/DeleteCvDialog'

function CvSection({
  title,
  count,
  search,
  action,
  children,
}: {
  title: string
  icon: LucideIcon
  count: number
  search?: ReactNode
  action?: ReactNode
  children: ReactNode
}) {
  return (
    <section className="flex flex-col gap-4">
      <div className="flex flex-wrap items-center gap-4 lg:flex-nowrap">
        <div className="flex min-w-0 flex-1 items-center gap-3">
          <h2 className="flex items-center gap-2 text-xl font-semibold tracking-tight">
            {title}
            <span className="bg-soft text-soft-ink rounded-full px-2 py-0.5 text-xs font-medium tabular-nums">
              {count}
            </span>
          </h2>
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

function SectionEmpty({ children }: { children: ReactNode }) {
  return (
    <div className="border-border-ui text-text-muted flex flex-col gap-3 rounded-2xl border border-dashed p-5 text-sm sm:flex-row sm:items-center sm:justify-between">
      {children}
    </div>
  )
}

const CvListPage = () => {
  const { t, i18n } = useTranslation()
  const navigate = useNavigate()
  const { data: user } = useSession()

  const baseCvs = useBaseCvs()
  const optimizedCvs = useOptimizedCvs()
  const createCv = useCreateCv()

  const [deleteTarget, setDeleteTarget] = useState<DeleteTarget | null>(null)
  const [isDeleteOpen, setIsDeleteOpen] = useState(false)
  const [query, setQuery] = useState('')

  const language = i18n.resolvedLanguage
  const bases = baseCvs.data ?? []
  const optimized = optimizedCvs.data ?? []
  const isLoading = baseCvs.isPending || optimizedCvs.isPending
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

  const edited = (iso: string) => t('cv.card.edited', { when: formatPostedAt(iso, t) ?? '—' })

  const baseName = (cv: BaseCvSummary) => cv.name || formatCvDate(cv.createdAt, language)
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
  const isSearching = query.trim() !== ''
  const noMatches = (
    <SectionEmpty>
      <span>{t('cv.list.noMatches', { query: query.trim() })}</span>
    </SectionEmpty>
  )

  const actions = (
    <div className="flex flex-col gap-3 sm:flex-row">
      <Button
        variant="secondary"
        size="lg"
        icon={FilePlus2}
        loading={createCv.isPending}
        disabled={!user}
        onClick={handleCreate}
      >
        {t('cv.list.createManually')}
      </Button>
      <Button size="lg" icon={Upload}>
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
        disabled={!user}
        aria-label={t('cv.list.createManually')}
        className="max-sm:w-11 max-sm:px-0"
        onClick={handleCreate}
      >
        <span className="hidden sm:inline">{t('cv.list.createManually')}</span>
      </Button>
      <Button
        size="lg"
        icon={Upload}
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
          {isLoading ? (
            <div className="text-text-muted flex items-center justify-center gap-3 py-24">
              <Loader2
                aria-hidden="true"
                className="size-6 animate-spin motion-reduce:animate-none"
              />
              <p>{t('common.loading')}</p>
            </div>
          ) : isError ? (
            <p className="text-text-muted py-24 text-center">{t('common.somethingWentWrong')}</p>
          ) : isEmpty ? (
            <div className="mx-auto flex max-w-md flex-col items-center py-16 text-center">
              <span
                aria-hidden="true"
                className="bg-gold-ink/20 text-gold-ink flex size-14 items-center justify-center rounded-2xl"
              >
                <FileText className="size-7" />
              </span>
              <h2 className="mt-6 text-2xl font-semibold tracking-tight">
                {t('cv.list.emptyTitle')}
              </h2>
              <p className="text-text-muted mt-3 text-sm">{t('cv.list.emptyDescription')}</p>
              <div className="mt-8">{actions}</div>
            </div>
          ) : (
            <>

              <CvSection
                title={t('cv.list.baseTitle')}
                icon={FileText}
                count={visibleBases.length}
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
                {visibleBases.length > 0 ? (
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
                  noMatches
                ) : (
                  <SectionEmpty>
                    <span>{t('cv.list.baseEmpty')}</span>
                  </SectionEmpty>
                )}
              </CvSection>

              <CvSection title={t('cv.list.optimizedTitle')} icon={Target} count={visibleOptimized.length}>
                {visibleOptimized.length > 0 ? (
                  <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
                    {visibleOptimized.map((cv) => (
                      <CvCard
                        key={cv.id}
                        id={cv.id}
                        name={cv.name}
                        displayName={optimizedName(cv)}
                        preview={cv}
                        accent
                        onDelete={() =>
                          openDelete({ id: cv.id, name: optimizedName(cv), optimizedCount: 0 })
                        }
                      >
                        <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-sm">
                          {cv.vacancyTitle || cv.company ? (
                            <>
                              {cv.vacancyTitle && (
                                <MetaItem icon={Briefcase}>{cv.vacancyTitle}</MetaItem>
                              )}
                              {cv.company && (
                                <span className="text-text-muted">
                                  <MetaItem icon={Building2}>{cv.company}</MetaItem>
                                </span>
                              )}
                            </>
                          ) : (
                            <span className="text-text-muted">
                              <MetaItem icon={Briefcase}>{t('cv.card.vacancyRemoved')}</MetaItem>
                            </span>
                          )}
                          {cv.matchPercent !== null && (
                            <Chip className={cn('font-medium', matchTone(cv.matchPercent))}>
                              {t('cv.card.match', { percent: cv.matchPercent })}
                            </Chip>
                          )}
                        </div>
                        <div className="text-text-muted flex flex-wrap items-center gap-x-3 gap-y-1 text-sm">
                          <MetaItem icon={FileText}>
                            {cv.baseCv
                              ? t('cv.card.from', {
                                name:
                                  cv.baseCv.name || formatCvDate(cv.baseCv.createdAt, language),
                              })
                              : t('cv.card.baseDeleted')}
                          </MetaItem>
                          <MetaItem icon={Clock}>{edited(cv.lastModifiedAt)}</MetaItem>
                        </div>
                      </CvCard>
                    ))}
                  </div>
                ) : isSearching ? (
                  noMatches
                ) : (
                  <SectionEmpty>
                    <span>{t('cv.list.optimizedEmpty')}</span>
                    <Button
                      variant="secondary"
                      size="sm"
                      asChild
                      className="self-start sm:self-auto"
                    >
                      <Link to="/search">{t('cv.list.goToSearch')}</Link>
                    </Button>
                  </SectionEmpty>
                )}
              </CvSection>
            </>
          )}
        </Container>
      </main>

      <Footer />

      <DeleteCvDialog target={deleteTarget} open={isDeleteOpen} onOpenChange={setIsDeleteOpen} />
    </div>
  )
}

export default CvListPage
