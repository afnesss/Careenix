import { FileText, PanelLeftClose, SearchIcon, XIcon } from 'lucide-react'
import { useEffect, useMemo, useRef } from 'react'
import { useTranslation } from 'react-i18next'

import { useBaseCvs } from '@/features/cv/cv'
import { formatCvDate } from '@/features/cv/lib/format'
import { CvCardMenu, MenuItem } from '@/pages/cv/components/CvCardMenu'
import { LanguagesField } from '@/features/preferences/components/LanguagesField'
import { PreferenceField } from '@/features/preferences/components/PreferenceField'
import { SingleCombobox } from '@/shared/ui/single-combobox'
import {
  CURRENCY_OPTIONS,
  EDUCATION_LEVELS,
  EMPLOYMENT_EXTRA,
  EMPLOYMENT_MAIN,
  SENIORITY_EXTRA,
  SENIORITY_MAIN,
  SOURCE_OPTIONS,
} from '@/features/preferences/mockOptions'
import { preferencesFormSchema, type Currency, type Education, type PreferencesForm } from '@/features/preferences/types'
import { REMOTE_TYPES } from '@/features/vacancies/constants'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { Input } from '@/shared/ui/input'
import { MultiSelect } from '@/shared/ui/multi-select'
import { Tooltip } from '@/shared/ui/tooltip'
import { ChipToggleGroup } from '../components/ChipToggleGroup'
import { FilterSection } from '../components/FilterSection'
import { SourcesList } from '../components/SourcesList'
import { sectionCounts, type UpdatePreference } from '../lib/filters'
import { useCityOptions, useFilterOptions } from '@/features/vacancies/filterOptions'

type FiltersPanelProps = {
  selectedFilters: PreferencesForm
  onUpdate: UpdatePreference
  activeCount: number
  onClearAll: () => void
  isOpen: boolean
  onClose: () => void
  isCollapsed: boolean
  onCollapse: () => void
  onApply: () => void
  applyLabel: string
  onFillFromCv?: (cvId: string) => void
}

const DESKTOP_QUERY = '(min-width: 64rem)'

function FiltersPanel({
  selectedFilters,
  onUpdate,
  activeCount,
  onClearAll,
  isOpen,
  onClose,
  isCollapsed,
  onCollapse,
  onApply,
  applyLabel,
  onFillFromCv,
}: FiltersPanelProps) {
  const { t, i18n } = useTranslation()
  const { data: baseCvs = [] } = useBaseCvs(!!onFillFromCv)
  const panelRef = useRef<HTMLElement>(null)
  const counts = sectionCounts(selectedFilters)
  const { data: cities = [] } = useCityOptions(i18n.resolvedLanguage);
  const { data: filterOptions } = useFilterOptions();
  const regionNames = useMemo(
    () => new Intl.DisplayNames([i18n.resolvedLanguage ?? 'en'], { type: 'region' }),
    [i18n.resolvedLanguage],
  )

  useEffect(() => {
    if (!isOpen) return

    const previousOverflow = document.body.style.overflow
    const desktop = window.matchMedia(DESKTOP_QUERY)

    function handleKeyDown(event: KeyboardEvent) {
      if (event.key === 'Escape') onClose()
    }

    function handleViewportChange(event: MediaQueryListEvent) {
      if (event.matches) onClose()
    }

    document.body.style.overflow = 'hidden'
    panelRef.current?.focus()
    document.addEventListener('keydown', handleKeyDown)
    desktop.addEventListener('change', handleViewportChange)

    return () => {
      document.body.style.overflow = previousOverflow
      document.removeEventListener('keydown', handleKeyDown)
      desktop.removeEventListener('change', handleViewportChange)
    }
  }, [isOpen, onClose])

  return (
    <aside
      id="filters-panel"
      ref={panelRef}
      tabIndex={-1}
      aria-label={t('search.filters')}
      role={isOpen ? 'dialog' : undefined}
      aria-modal={isOpen || undefined}
      className={cn(
        'flex-col bg-surface outline-none',
        'lg:flex lg:h-full lg:min-h-0 lg:overflow-hidden lg:rounded-2xl lg:border lg:border-border-ui lg:shadow-sm',
        isOpen ? 'flex max-lg:fixed max-lg:inset-0 max-lg:z-50' : 'max-lg:hidden',
        'lg:transition-[opacity,visibility] lg:duration-300 motion-reduce:transition-none',
        isCollapsed && 'lg:invisible lg:opacity-0',
      )}
    >
      <div className="flex items-center justify-between gap-3 border-b border-border-ui px-4 py-3 lg:px-5">
        <div className="flex items-center gap-2">
          <h2 className="text-base font-semibold">{t('search.filters')}</h2>
          {activeCount > 0 && (
            <Tooltip content={t('search.panel.clearAll')}>
              <button
                type="button"
                aria-label={`${t('search.panel.clearAll')} (${activeCount} ${t('search.panel.active')})`}
                className="bg-soft text-soft-ink hover:bg-selected-bg-hover focus-visible:outline-gold-ink flex h-6 cursor-pointer items-center gap-1 rounded-full px-2 text-xs font-medium tabular-nums transition-colors outline-none focus-visible:outline-2 focus-visible:outline-offset-2"
                onClick={onClearAll}
              >
                {activeCount}
                <XIcon aria-hidden="true" className="size-3" />
              </button>
            </Tooltip>
          )}
        </div>

        <div className="flex items-center gap-3">
          {onFillFromCv && baseCvs.length > 0 && (
            <CvCardMenu
              trigger={
                <Button type="button" variant="underlined" size="sm" icon={FileText} className="h-6 px-0">
                  {t('search.panel.fillFromCv')}
                </Button>
              }
            >
              {baseCvs.map((cv) => (
                <MenuItem
                  key={cv.id}
                  icon={FileText}
                  label={cv.name || formatCvDate(cv.createdAt, i18n.resolvedLanguage)}
                  onSelect={() => onFillFromCv(cv.id)}
                />
              ))}
            </CvCardMenu>
          )}
          <Tooltip content={t('search.panel.collapse')}>
            <Button
              type="button"
              variant="ghost"
              size="icon-sm"
              icon={PanelLeftClose}
              aria-label={t('search.panel.collapse')}
              aria-controls="filters-panel"
              aria-expanded
              className="text-text-muted hidden lg:inline-flex"
              onClick={onCollapse}
            />
          </Tooltip>
          <Button
            type="button"
            variant="ghost"
            size="icon-sm"
            icon={XIcon}
            aria-label={t('search.panel.close')}
            className="lg:hidden"
            onClick={onClose}
          />
        </div>
      </div>

      <div className="flex-1 divide-y divide-border-ui overflow-y-auto overscroll-contain px-4 py-4 lg:px-5">
        <div className="flex flex-col gap-4 pb-4">
          <PreferenceField label={t('search.panel.desiredRole')} htmlFor="rd-roles">
            <MultiSelect
              id="rd-roles"
              freeText
              options={[]}
              value={selectedFilters.desiredRoles}
              onChange={(next) => onUpdate('desiredRoles', next)}
              placeholder={t('search.panel.desiredRolePlaceholder')}
            />
          </PreferenceField>

          <PreferenceField label={t('search.panel.technologies')} htmlFor="rd-technologies">
            <MultiSelect
              id="rd-technologies"
              options={filterOptions?.technologies.map((c) => ({ value: c.code, label: c.code, count: c.count })) ?? []}
              value={selectedFilters.technologies}
              onChange={(next) => onUpdate('technologies', next)}
              placeholder={t('search.panel.technologiesPlaceholder')}
            />
          </PreferenceField>
        </div>

        <FilterSection title={t('search.panel.workSetup')} count={counts.workSetup}>

          <PreferenceField label={t('search.panel.remoteType')}>
            <ChipToggleGroup
              aria-label={t('search.panel.remoteType')}
              main={REMOTE_TYPES}
              getLabel={(item) => t(`vacancy.remote.${item}`)}
              value={selectedFilters.remoteType}
              onChange={(next) => onUpdate('remoteType', next)}
            />
          </PreferenceField>

          <div className='grid grid-cols-2 gap-3'>
            <PreferenceField label={t('search.panel.countries')} htmlFor="rd-countries">
              <MultiSelect
                id="rd-countries"
                options={filterOptions?.countryCodes.map((c) => ({ value: c.code, label: regionNames.of(c.code) ?? c.code, count: c.count })) ?? []}
                value={selectedFilters.countryCode}
                onChange={(next) => onUpdate('countryCode', next)}
                placeholder={t('search.panel.anyCountry')}
              />
            </PreferenceField>
            <PreferenceField label={t('search.panel.cities')} htmlFor="rd-cities">
              <MultiSelect
                id="rd-cities"
                options={cities.map((c) => ({ value: c.name, label: c.label, count: c.vacancyCount, aliases: c.aliases }))}
                value={selectedFilters.city}
                onChange={(next) => onUpdate('city', next)}
                placeholder={t('search.panel.anyCity')}
              />
            </PreferenceField>
          </div>
        </FilterSection>

        <FilterSection title={t('search.panel.experience')} count={counts.experience}>
          <PreferenceField label={t('search.panel.industries')} htmlFor="rd-industries">
            <MultiSelect
              id="rd-industries"
              options={filterOptions?.industryCodes.map((c) => ({ value: c.code, label: t(`industry.${c.code}`, { defaultValue: c.code }), count: c.count })) ?? []}
              value={selectedFilters.industryGroup}
              onChange={(next) => onUpdate('industryGroup', next)}
              placeholder={t('search.panel.anyIndustry')}
            />
          </PreferenceField>
          <PreferenceField label={t('search.panel.seniority')}>
            <ChipToggleGroup
              aria-label={t('search.panel.seniority')}
              main={SENIORITY_MAIN}
              extra={SENIORITY_EXTRA}
              getLabel={(item) => t(`vacancy.seniority.${item}`)}
              value={selectedFilters.seniority}
              onChange={(next) => onUpdate('seniority', next)}
            />
          </PreferenceField>
        </FilterSection>

        <FilterSection title={t('search.panel.contractAndPay')} count={counts.contract}>
          <PreferenceField label={t('search.panel.employmentType')}>
            <ChipToggleGroup
              aria-label={t('search.panel.employmentType')}
              main={EMPLOYMENT_MAIN}
              extra={EMPLOYMENT_EXTRA}
              getLabel={(item) => t(`vacancy.employment.${item}`)}
              value={selectedFilters.employmentType}
              onChange={(next) => onUpdate('employmentType', next)}
            />
          </PreferenceField>

          <PreferenceField label={t('search.panel.minSalary')} htmlFor="rd-salary">
            <div className="grid grid-cols-[minmax(0,1fr)_6.5rem] gap-2">
              <Input
                id="rd-salary"
                inputMode="numeric"
                placeholder={t('search.panel.salaryPlaceholder')}
                value={selectedFilters.salaryMin ?? ''}
                onChange={(event) => {
                  const digits = event.target.value.replace(/\D/g, '')
                  const salary = preferencesFormSchema.shape.salaryMin.safeParse(digits ? Number(digits) : null)
                  onUpdate('salaryMin', salary.success ? salary.data : null)
                }}
              />
              <SingleCombobox
                aria-label={t('search.panel.currency')}
                items={CURRENCY_OPTIONS}
                value={selectedFilters.currency}
                onChange={(next) => {
                  if (next) onUpdate('currency', next as Currency)
                }}
              />
            </div>
          </PreferenceField>
        </FilterSection>

        <FilterSection title={t('search.panel.moreFilters')} count={counts.more} defaultOpen={false}>

          <PreferenceField label={t('search.panel.languages')}>
            <LanguagesField value={selectedFilters.language} onChange={(next) => onUpdate('language', next)} />
          </PreferenceField>

          <PreferenceField label={t('search.panel.education')} htmlFor="rd-education">
            <SingleCombobox
              id="rd-education"
              items={EDUCATION_LEVELS}
              value={selectedFilters.education}
              onChange={(next) => onUpdate('education', next as Education | null)}
              getLabel={(code) => t(`education.${code}`)}
              placeholder={t('search.panel.anyEducation')}
              clearable
            />
          </PreferenceField>
        </FilterSection>

        <FilterSection
          title={t('search.panel.sources')}
          defaultOpen={false}
          badge={
            <>
              {SOURCE_OPTIONS.length - selectedFilters.excludedSources.length}/{SOURCE_OPTIONS.length}
              <span className="sr-only"> {t('search.panel.sourcesOn')}</span>
            </>
          }
          action={
            selectedFilters.excludedSources.length > 0 && (
              <Button type="button" variant="underlined" size="sm" className='px-0 h-6' onClick={() => onUpdate('excludedSources', [])}>
                {t('search.panel.turnAllOn')}
              </Button>
            )
          }
        >
          <SourcesList
            excludedSources={selectedFilters.excludedSources}
            onChange={(next) => onUpdate('excludedSources', next)}
          />
        </FilterSection>
      </div>

      <div className="border-t border-border-ui bg-surface p-4 lg:hidden">
        <Button type="button" size="lg" className="w-full" icon={SearchIcon} onClick={onApply}>
          {applyLabel}
        </Button>
      </div>
    </aside>
  )
}

export { FiltersPanel }
