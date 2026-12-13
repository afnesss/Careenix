import { SearchX } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { VacancyCard } from '@/features/vacancies/components'
import type { MatchedVacancy } from '@/features/vacancies/types'
import { Button } from '@/shared/ui/button'
import { StateCard } from '@/shared/ui/state-card'
import { VacancyCardSkeleton } from '@/shared/ui/skeletons/VacancyCardSkeleton'

type ResultsListProps = {
  isLoading: boolean
  vacancies: MatchedVacancy[]
  excludedSourcesCount: number
  hasFilters: boolean
  onClearFilters: () => void
  onIncludeAllSources: () => void
}

function ResultsList({
  isLoading,
  vacancies,
  excludedSourcesCount,
  hasFilters,
  onClearFilters,
  onIncludeAllSources,
}: ResultsListProps) {
  const { t } = useTranslation()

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
            <VacancyCard vacancy={vacancy} />
          </li>
        ))}
      </ol>
      <p className="py-4 text-center text-sm text-text-muted">
        {t('search.seenAll', { count: vacancies.length })}
      </p>
    </div>
  )
}

export { ResultsList }
