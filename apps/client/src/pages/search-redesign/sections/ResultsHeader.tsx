import { PanelLeftClose, PanelLeftOpen, SearchIcon, SlidersHorizontal } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Button } from '@/shared/ui/button'

type ResultsHeaderProps = {
  hasSearched: boolean
  count: number
  filtersCount: number
  onOpenFilters: () => void
  isFiltersCollapsed: boolean
  onToggleFilters: () => void
  onSearch: () => void
}

function ResultsHeader({
  hasSearched,
  count,
  filtersCount,
  onOpenFilters,
  isFiltersCollapsed,
  onToggleFilters,
  onSearch,
}: ResultsHeaderProps) {
  const { t } = useTranslation()

  return (
    <div className="flex shrink-0 flex-wrap items-center justify-between gap-3">
      <div className="flex items-center gap-2">
        <h2 className="text-xl font-semibold" aria-live="polite">
          {hasSearched ? t('search.vacancyCount', { count }) : t('search.vacancies')}
        </h2>
      </div>

      <div className="flex items-center gap-2">
        <Button type="button" variant="secondary" className="lg:hidden" icon={SlidersHorizontal} onClick={onOpenFilters}>
          {t('search.filters')}
          {filtersCount > 0 && (
            <span className="grid size-5 shrink-0 place-items-center rounded-full bg-soft text-xs text-soft-ink tabular-nums">
              {filtersCount}
            </span>
          )}
        </Button>

        <Button type="button" onClick={onSearch} className='lg:w-50' icon={SearchIcon}>
          {t('search.search')}
        </Button>
      </div>
    </div>
  )
}

export { ResultsHeader }
