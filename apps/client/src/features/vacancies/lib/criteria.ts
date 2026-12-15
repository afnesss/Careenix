import type { TFunction } from 'i18next'

import { educationSchema, type Education, type PreferencesDto } from '@/features/preferences/types'
import type { MatchedVacancy } from '../types'
import { formatLocation, formatRemote, formatSalary } from './format'

type CriterionState = 'match' | 'mismatch' | 'unknown'

type CriterionKey = 'remote' | 'employment' | 'city' | 'seniority' | 'salary' | 'language' | 'education' | 'industry'

type CriterionRow = {
  key: CriterionKey
  vacancy: string | null
  yours: string | null
  state: CriterionState
}

const normalize = (value: string) => value.trim().toLowerCase()

const languageCode = (value: string) => normalize(value).split('-')[0]

function overlapState(vacancyValues: string[], preferred: string[]): CriterionState {
  if (vacancyValues.length === 0) return 'unknown'
  if (preferred.length === 0) return 'match'

  const wanted = preferred.map(normalize)
  return vacancyValues.some((value) => wanted.includes(normalize(value))) ? 'match' : 'mismatch'
}

function salaryState(vacancy: MatchedVacancy, preferences: PreferencesDto): CriterionState {
  const salary = vacancy.salary
  if (!salary || (salary.min === null && salary.max === null)) return 'unknown'
  if (preferences.salaryMin === null) return 'match'

  const sameCurrency = !salary.currency || !preferences.currency || salary.currency === preferences.currency
  if (!sameCurrency || (salary.unit && salary.unit !== 'month')) return 'unknown'

  return (salary.max ?? salary.min ?? 0) >= preferences.salaryMin ? 'match' : 'mismatch'
}

function languageState(vacancyLanguages: string[], preferred: string[]): CriterionState {
  if (vacancyLanguages.length === 0 || preferred.length === 0) return 'unknown'

  const known = preferred.map(languageCode)
  return vacancyLanguages.every((value) => known.includes(languageCode(value))) ? 'match' : 'mismatch'
}

const educationRank = (value: string) => (educationSchema.options as readonly string[]).indexOf(value)

function educationState(vacancyEducation: string | null, preferred: Education | null): CriterionState {
  if (vacancyEducation === null) return 'unknown'
  if (preferred === null) return 'match'

  return educationRank(preferred) >= educationRank(vacancyEducation) ? 'match' : 'mismatch'
}

function joinOrNull(values: string[]) {
  return values.length > 0 ? values.join(', ') : null
}

function compareCriteria(vacancy: MatchedVacancy, preferences: PreferencesDto, t: TFunction): CriterionRow[] {
  const remoteMatchesCity = vacancy.location.remoteType.includes('remote')
  const cityState = remoteMatchesCity ? 'match' : overlapState(vacancy.location.city, preferences.city)
  const languageLabel = (value: string) => t(`languageName.${languageCode(value)}`, { defaultValue: value })
  const industryLabel = (code: string) => t(`industry.${code}`, { defaultValue: code })

  return [
    {
      key: 'remote',
      vacancy: formatRemote(vacancy.location.remoteType, t),
      yours: formatRemote(preferences.remoteType, t),
      state: overlapState(vacancy.location.remoteType, preferences.remoteType),
    },
    {
      key: 'employment',
      vacancy: joinOrNull(vacancy.employmentType.map((value) => t(`vacancy.employment.${value}`))),
      yours: joinOrNull(preferences.employmentType.map((value) => t(`vacancy.employment.${value}`))),
      state: overlapState(vacancy.employmentType, preferences.employmentType),
    },
    {
      key: 'city',
      vacancy: formatLocation(vacancy),
      yours: joinOrNull(preferences.city),
      state: cityState,
    },
    {
      key: 'seniority',
      vacancy: joinOrNull(vacancy.seniority.map((value) => t(`vacancy.seniority.${value}`))),
      yours: joinOrNull(preferences.seniority.map((value) => t(`vacancy.seniority.${value}`))),
      state: overlapState(vacancy.seniority, preferences.seniority),
    },
    {
      key: 'salary',
      vacancy: formatSalary(vacancy, t),
      yours:
        preferences.salaryMin === null
          ? null
          : t('vacancy.salary.from', { amount: `${preferences.salaryMin} ${preferences.currency ?? ''}`.trim() }),
      state: salaryState(vacancy, preferences),
    },
    {
      key: 'language',
      vacancy: joinOrNull(vacancy.language.map(languageLabel)),
      yours: joinOrNull(preferences.language.map(languageLabel)),
      state: languageState(vacancy.language, preferences.language),
    },
    {
      key: 'education',
      vacancy: vacancy.education && t(`education.${vacancy.education}`),
      yours: preferences.education && t(`education.${preferences.education}`),
      state: educationState(vacancy.education, preferences.education),
    },
    {
      key: 'industry',
      vacancy: joinOrNull(vacancy.industryGroup.map(industryLabel)),
      yours: joinOrNull(preferences.industryGroup.map(industryLabel)),
      state: overlapState(vacancy.industryGroup, preferences.industryGroup),
    },
  ]
}

export type { CriterionKey, CriterionRow, CriterionState }

export { compareCriteria }
