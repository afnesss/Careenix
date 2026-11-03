import type { EmploymentType, RemoteType, Seniority } from '@/features/vacancies/types'

type Currency = 'CZK' | 'EUR' | 'USD'

type Education =
  | 'none'
  | 'basic'
  | 'secondary'
  | 'secondary-with-exam'
  | 'higher-vocational'
  | 'bachelor'
  | 'master'
  | 'doctorate'

type LanguageLevel = 'a1' | 'a2' | 'b1' | 'b2' | 'c1' | 'c2' | 'native'

type LanguagePreference = {
  code: string
  level: LanguageLevel | ''
}

type PreferencesForm = {
  desiredRoles: string[]
  countryCode: string[]
  city: string[]
  remoteType: RemoteType[]
  seniority: Seniority[]
  employmentType: EmploymentType[]
  technologies: string[]
  industryGroup: string[]
  language: LanguagePreference[]
  education: Education | null
  salaryMin: number | null
  currency: Currency
  excludedSources: string[]
}

type PreferencesDto = {
  desiredRoles: string[]
  countryCode: string[]
  city: string[]
  remoteType: RemoteType[]
  seniority: Seniority[]
  employmentType: EmploymentType[]
  technologies: string[]
  industryGroup: string[]
  language: string[]
  education: Education | null
  salaryMin: number | null
  currency: Currency | null
  excludedSources: string[]
}

const EMPTY_PREFERENCES: PreferencesForm = {
  desiredRoles: [],
  countryCode: [],
  city: [],
  remoteType: [],
  seniority: [],
  employmentType: [],
  technologies: [],
  industryGroup: [],
  language: [],
  education: null,
  salaryMin: null,
  currency: 'CZK',
  excludedSources: [],
}

export type { Currency, Education, LanguageLevel, LanguagePreference, PreferencesDto, PreferencesForm }
export { EMPTY_PREFERENCES }
