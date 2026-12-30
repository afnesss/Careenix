import { useCallback, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { useLocation } from 'react-router'

import { fromDto, mergeFromCv, toDto } from '@/features/preferences/lib/mapping'
import {
  useFillPreferencesFromCv,
  usePreferences,
  useSavePreferences,
} from '@/features/preferences/preferences'
import { EMPTY_PREFERENCES, type PreferencesForm, type PreferencesFromCvDto } from '@/features/preferences/types'
import { useMatchedVacancies } from '@/features/vacancies/matches'
import { cn } from '@/shared/lib/cn'
import { Container } from '@/shared/ui/container'
import { getActiveFilters, type UpdatePreference } from './lib/filters'
import { FiltersPanel } from './sections/FiltersPanel'
import { ResultsHeader } from './sections/ResultsHeader'
import { ResultsList } from './sections/ResultsList'
import { useSession } from '@/features/auth/session'
import { useAuthDialog } from '@/features/auth/hooks/useAuthDialog'


function JobsPage() {
  const { t } = useTranslation()
  const [form, setForm] = useState<PreferencesForm>(EMPTY_PREFERENCES)
  const matches = useMatchedVacancies()
  const vacancies = matches.data?.pages.flatMap((page) => page.items) ?? []
  const total = matches.data?.pages[0]?.total ?? 0
  const isFreeBrowse = !vacancies[0]?.match

  const [isFiltersOpen, setIsFiltersOpen] = useState(false)
  const [isFiltersCollapsed, setIsFiltersCollapsed] = useState(false)
  const [isSeeded, setIsSeeded] = useState(false)

  const preferences = usePreferences()
  const savePreferences = useSavePreferences()
  const { mutate: fillPreferences } = useFillPreferencesFromCv()
  const location = useLocation()
  const preferencesFromCv: PreferencesFromCvDto | undefined = location.state?.preferencesFromCv
  const sourceCvId: string | undefined = location.state?.sourceCvId

  if (!isSeeded && preferences.data) {
    setIsSeeded(true)
    const saved = fromDto(preferences.data)
    setForm(preferencesFromCv && sourceCvId ? mergeFromCv(saved, preferencesFromCv, sourceCvId) : saved)
  }

  const update = useCallback<UpdatePreference>((key, next) => {
    setForm((prev) => ({ ...prev, [key]: next }))
  }, [])

  const closeFilters = useCallback(() => setIsFiltersOpen(false), [])


  const isLoading = savePreferences.isPending || (matches.isFetching && !matches.isFetchingNextPage)

  const { hasNextPage, isFetchingNextPage, fetchNextPage } = matches
  const loadMore = useCallback(() => {
    if (hasNextPage && !isFetchingNextPage) fetchNextPage()
  }, [hasNextPage, isFetchingNextPage, fetchNextPage])

  const activeFilters = getActiveFilters(form, t)

  const { data: user } = useSession()
  const { openAuth } = useAuthDialog()

  function handleSearch() {
    if (!user) {
      openAuth('login')
      return
    }
    setIsFiltersOpen(false)
    savePreferences.mutate(toDto(form))
  }

  function fillFromCv(cvId: string) {
    fillPreferences(cvId, {
      onSuccess: (preferencesFromCv) => setForm((prev) => mergeFromCv(prev, preferencesFromCv, cvId)),
    })
  }

  function clearPanelFilters() {
    setForm(() => ({
      ...EMPTY_PREFERENCES,
    }))
  }

  return (
    <div className="flex min-h-dvh flex-col bg-bg text-text-body lg:h-dvh lg:overflow-hidden">
      <main id="main" className="flex flex-1 flex-col pt-14 lg:min-h-0">
        <h1 className="sr-only">{t('search.title')}</h1>

        <Container className="flex max-w-[1920px] flex-1 flex-col gap-4 py-4 lg:min-h-0">

          <div
            className={cn(
              'grid gap-6 lg:min-h-0 lg:flex-1 lg:grid-rows-[minmax(0,1fr)]',
              'lg:transition-[grid-template-columns,column-gap] lg:duration-300 motion-reduce:transition-none',
              isFiltersCollapsed
                ? 'lg:grid-cols-[minmax(0,0px)_minmax(0,1fr)] lg:gap-x-0'
                : 'lg:grid-cols-[minmax(340px,28%)_minmax(0,1fr)]',
            )}
          >
            <FiltersPanel
              selectedFilters={form}
              onUpdate={update}
              activeCount={activeFilters.length}
              onClearAll={clearPanelFilters}
              isOpen={isFiltersOpen}
              onClose={closeFilters}
              isCollapsed={isFiltersCollapsed}
              onCollapse={() => setIsFiltersCollapsed(true)}
              onApply={handleSearch}
              applyLabel={t('search.showJobs', { count: total })}
              onFillFromCv={user ? fillFromCv : undefined}
            />

            <section
              aria-label={t('search.results')}
              className={cn(
                'flex min-w-0 flex-col gap-4 lg:mx-auto lg:min-h-0 lg:w-full',
                'lg:transition-[max-width] lg:duration-300 motion-reduce:transition-none',
                isFiltersCollapsed ? 'lg:max-w-304' : 'lg:max-w-[1920px]',
              )}
            >
              <ResultsHeader
                isFreeBrowse={isFreeBrowse}
                count={total}
                filtersCount={activeFilters.length}
                onOpenFilters={() => setIsFiltersOpen(true)}
                isFiltersCollapsed={isFiltersCollapsed}
                onExpandFilters={() => setIsFiltersCollapsed(false)}
                onSearch={handleSearch}
              />

              <div className="lg:-mx-2 lg:min-h-0 lg:flex-1 lg:overflow-y-auto lg:overscroll-contain lg:px-2 lg:py-1">
                <ResultsList
                  isLoading={isLoading}
                  vacancies={vacancies}
                  total={total}
                  hasMore={hasNextPage}
                  isLoadingMore={isFetchingNextPage}
                  onLoadMore={loadMore}
                  excludedSourcesCount={form.excludedSources.length}
                  hasFilters={activeFilters.length > 0}
                  // onOpenFilters={() => setIsFiltersOpen(true)}
                  onClearFilters={clearPanelFilters}
                  onIncludeAllSources={() => update('excludedSources', [])}
                />
              </div>
            </section>
          </div>
        </Container>
      </main>
    </div>
  )
}

export default JobsPage
