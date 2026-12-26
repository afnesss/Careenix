import type { TFunction } from 'i18next'

import { SOURCE_OPTIONS } from '@/features/preferences/mockOptions'
import type { PreferencesForm } from '@/features/preferences/types'
import type { MatchedVacancy } from '@/features/vacancies/types'

type UpdatePreference = <K extends keyof PreferencesForm>(key: K, next: PreferencesForm[K]) => void

type SortKey = 'match' | 'newest'

type ActiveFilter = {
  id: string
  label: string
  remove: (form: PreferencesForm) => PreferencesForm
}

function without<T>(list: T[], item: T) {
  return list.filter((entry) => entry !== item)
}

function listFilters<K extends keyof PreferencesForm>(
  form: PreferencesForm,
  key: K,
  getLabel: (item: string) => string,
): ActiveFilter[] {
  const list = form[key] as string[]

  return list.map((item) => ({
    id: `${key}:${item}`,
    label: getLabel(item),
    remove: (current) => ({ ...current, [key]: without(current[key] as string[], item) }),
  }))
}

function getActiveFilters(form: PreferencesForm, t: TFunction): ActiveFilter[] {
  const filters: ActiveFilter[] = [
    ...listFilters(form, 'remoteType', (item) => t(`vacancy.remote.${item}`, { defaultValue: item })),
    ...listFilters(form, 'city', (item) => item),
    ...listFilters(form, 'seniority', (item) => t(`vacancy.seniority.${item}`, { defaultValue: item })),
    ...listFilters(form, 'employmentType', (item) => t(`vacancy.employment.${item}`, { defaultValue: item })),
  ]

  if (form.salaryMin != null) {
    filters.push({
      id: 'salaryMin',
      label: t('search.active.salaryFrom', { amount: form.salaryMin, currency: form.currency }),
      remove: (current) => ({ ...current, salaryMin: null }),
    })
  }

  filters.push(...listFilters(form, 'industryGroup', (code) => t(`industry.${code}`, { defaultValue: code })))

  form.language.forEach((row) => {
    if (!row.code) return
    const level = row.level ? ` ${t(`languageLevel.${row.level}`)}` : ''

    filters.push({
      id: `language:${row.code}`,
      label: `${t(`languageName.${row.code}`, { defaultValue: row.code })}${level}`,
      remove: (current) => ({
        ...current,
        language: current.language.filter((other) => other.code !== row.code),
      }),
    })
  })

  if (form.education) {
    filters.push({
      id: 'education',
      label: t(`education.${form.education}`),
      remove: (current) => ({ ...current, education: null }),
    })
  }

  filters.push(
    ...listFilters(form, 'excludedSources', (key) =>
      t('search.active.withoutSource', { name: SOURCE_OPTIONS.find((source) => source.key === key)?.name ?? key }),
    ),
  )

  return filters
}

function countLanguages(form: PreferencesForm) {
  return form.language.filter((row) => row.code).length
}

function sectionCounts(form: PreferencesForm) {
  return {
    workSetup: form.countryCode.length + form.city.length + form.remoteType.length,
    experience: form.seniority.length,
    contract: form.employmentType.length + (form.salaryMin != null ? 1 : 0),
    more: form.industryGroup.length + countLanguages(form) + (form.education ? 1 : 0),
    sources: form.excludedSources.length,
  }
}

function postedTime(vacancy: MatchedVacancy) {
  return vacancy.postedAt ? Date.parse(vacancy.postedAt) : 0
}

function sortVacancies(vacancies: MatchedVacancy[], sort: SortKey) {
  return [...vacancies].sort((a, b) =>
    sort === 'match'
      ? (b.match?.percent ?? -1) - (a.match?.percent ?? -1)
      : postedTime(b) - postedTime(a),
  )
}

export type { ActiveFilter, SortKey, UpdatePreference }
export { getActiveFilters, sectionCounts, sortVacancies }
