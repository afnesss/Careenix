import type { EmploymentType, Seniority } from '@/features/vacancies/types'
import type { Currency, Education, LanguageLevel } from './types'

type SourceOption = {
  key: string
  name: string
  url: string
  logoUrl: string
}

const LANGUAGE_CODES = ['en', 'cs', 'sk', 'de', 'pl', 'uk']

const LANGUAGE_LEVELS: LanguageLevel[] = ['a1', 'a2', 'b1', 'b2', 'c1', 'c2', 'native']

const EDUCATION_LEVELS: Education[] = [
  'none',
  'basic',
  'secondary',
  'secondary-with-exam',
  'higher-vocational',
  'bachelor',
  'master',
  'doctorate',
]

const CURRENCY_OPTIONS: Currency[] = ['CZK', 'EUR', 'USD']

const SOURCE_OPTIONS: SourceOption[] = [
  { key: 'startupjobscz', name: 'StartupJobs.cz', url: 'https://www.startupjobs.cz', logoUrl: '/sources/startupjobscz.png' },
  { key: 'jobspin', name: 'Jobspin', url: 'https://www.jobspin.cz', logoUrl: '/sources/jobspin.png' },
  { key: 'startup-jobs', name: 'Startup.Jobs', url: 'https://startup.jobs', logoUrl: '/sources/startup-jobs.svg' },
  { key: 'cooljobs', name: 'CoolJobs', url: 'https://www.cooljobs.eu/cz/', logoUrl: '/sources/cooljobs.png' },
  { key: 'himalayas', name: 'Himalayas', url: 'https://himalayas.app', logoUrl: '/sources/himalayas.png' },
  { key: 'mpsv', name: 'MPSV', url: 'https://data.mpsv.cz', logoUrl: '/sources/mpsv.png' },
]

const EMPLOYMENT_MAIN: EmploymentType[] = ['full-time', 'part-time', 'contract', 'internship', 'freelance']

const EMPLOYMENT_EXTRA: EmploymentType[] = [
  'part-time-dpp',
  'part-time-dpc',
  'temporary',
  'civil-service',
  'volunteer',
]

const SENIORITY_MAIN: Seniority[] = ['junior', 'middle', 'senior', 'lead']

const SENIORITY_EXTRA: Seniority[] = ['no-experience', 'trainee', 'staff', 'principal', 'head']

export type { SourceOption }
export {
  CURRENCY_OPTIONS,
  EDUCATION_LEVELS,
  EMPLOYMENT_EXTRA,
  EMPLOYMENT_MAIN,
  LANGUAGE_CODES,
  LANGUAGE_LEVELS,
  SENIORITY_EXTRA,
  SENIORITY_MAIN,
  SOURCE_OPTIONS,
}
