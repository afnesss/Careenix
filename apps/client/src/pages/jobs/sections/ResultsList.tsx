import { SearchX } from 'lucide-react'
import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'

import { VacancyCard } from '@/features/vacancies/components'
import type { MatchedVacancy } from '@/features/vacancies/types'
import { Button } from '@/shared/ui/button'
import { VacancyCardSkeleton } from '@/shared/ui/skeletons/VacancyCardSkeleton'

type ResultsListProps = {
  isLoading: boolean
  vacancies: MatchedVacancy[]
  excludedSourcesCount: number
  hasFilters: boolean
  onClearFilters: () => void
  onIncludeAllSources: () => void
}

type StateCardProps = {
  icon: ReactNode
  title: string
  description: string
  children: ReactNode
}

function StateCard({ icon, title, description, children }: StateCardProps) {
  return (
    <div className="flex flex-col items-center gap-4 rounded-2xl border border-border-ui bg-surface px-6 py-12 text-center shadow-sm">
      <span
        aria-hidden="true"
        className="flex size-12 items-center justify-center rounded-2xl bg-soft text-soft-ink [&_svg]:size-6"
      >
        {icon}
      </span>
      <div className="flex max-w-md flex-col gap-1.5">
        <h2 className="text-lg font-semibold">{title}</h2>
        <p className="text-sm text-text-muted">{description}</p>
      </div>
      <div className="flex flex-wrap justify-center gap-2">{children}</div>
    </div>
  )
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

  if (isLoading && vacancies.length === 0) {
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
