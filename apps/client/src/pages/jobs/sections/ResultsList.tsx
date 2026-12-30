import { SearchX } from 'lucide-react'
import { useEffect, useRef } from 'react'
import { useTranslation } from 'react-i18next'

import { useAuthDialog } from '@/features/auth/hooks/useAuthDialog'
import { useSession } from '@/features/auth/session'
import { VacancyCard } from '@/features/vacancies/components'
import type { MatchedVacancy } from '@/features/vacancies/types'
import { Button } from '@/shared/ui/button'
import { StateCard } from '@/shared/ui/state-card'
import { VacancyCardSkeleton } from '@/shared/ui/skeletons/VacancyCardSkeleton'

type ResultsListProps = {
  isLoading: boolean
  vacancies: MatchedVacancy[]
  total: number
  hasMore: boolean
  isLoadingMore: boolean
  onLoadMore: () => void
  excludedSourcesCount: number
  hasFilters: boolean
  onClearFilters: () => void
  onIncludeAllSources: () => void
}

function ResultsList({
  isLoading,
  vacancies,
  total,
  hasMore,
  isLoadingMore,
  onLoadMore,
  excludedSourcesCount,
  hasFilters,
  onClearFilters,
  onIncludeAllSources,
}: ResultsListProps) {
  const { t } = useTranslation()
  const { data: user, isPending: isSessionPending } = useSession()
  const { openAuth } = useAuthDialog()
  const openLogin = !isSessionPending && !user ? () => openAuth('login') : undefined
  const sentinelRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    const sentinel = sentinelRef.current
    if (!sentinel || !hasMore) return
    const observer = new IntersectionObserver(
      ([entry]) => {
        if (entry.isIntersecting) onLoadMore()
      },
      { rootMargin: '400px' },
    )
    observer.observe(sentinel)
    return () => observer.disconnect()
  }, [hasMore, onLoadMore, vacancies.length])

  if (isLoading) {
    return (
      <div role="status" className="flex flex-col gap-4">
        <span className="sr-only">{t('common.loading')}</span>
        <VacancyCardSkeleton />
        <VacancyCardSkeleton />
        <VacancyCardSkeleton />
        <VacancyCardSkeleton />
      </div>
    )
  }

  if (vacancies.length === 0) {
    return (
      <StateCard
        icon={<SearchX />}
        title={t('search.noMatches.title')}
        description={t('search.noMatches.description')}
      >
        {excludedSourcesCount > 0 && (
          <Button type="button" variant="secondary" onClick={onIncludeAllSources}>
            {t('search.noMatches.includeAllSources')}
          </Button>
        )}
        {hasFilters && (
          <Button type="button" variant="secondary" onClick={onClearFilters}>
            {t('search.noMatches.clearFilters')}
          </Button>
        )}
      </StateCard>
    )
  }

  return (
    <div className="flex flex-col gap-4">
      <ol className="flex flex-col gap-4">
        {vacancies.map((vacancy) => (
          <li key={vacancy.id}>
            <VacancyCard vacancy={vacancy} onOpen={openLogin} />
          </li>
        ))}
      </ol>
      {hasMore ? (
        <div ref={sentinelRef}>{isLoadingMore && <VacancyCardSkeleton />}</div>
      ) : (
        <p className="py-4 text-center text-sm text-text-muted">
          {t('search.seenAll', { count: total })}
        </p>
      )}
    </div>
  )
}

export { ResultsList }
