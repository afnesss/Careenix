import { z } from 'zod'

export type SalaryUnit = 'month' | 'hour' | 'year' | 'week' | 'fortnight' | 'day'

export const remoteTypeSchema = z.enum(['on-site', 'hybrid', 'remote'])

export const employmentTypeSchema = z.enum([
  'full-time',
  'part-time',
  'part-time-dpp',
  'part-time-dpc',
  'contract',
  'internship',
  'freelance',
  'temporary',
  'civil-service',
  'volunteer',
])

export const senioritySchema = z.enum([
  'no-experience',
  'trainee',
  'junior',
  'middle',
  'senior',
  'staff',
  'principal',
  'lead',
  'head',
])

export type RemoteType = z.infer<typeof remoteTypeSchema>
export type EmploymentType = z.infer<typeof employmentTypeSchema>
export type Seniority = z.infer<typeof senioritySchema>

export type MatchCriterionType =
  | 'city'
  | 'industry'
  | 'seniority'
  | 'employment-type'
  | 'remote-type'
  | 'technology'
  | 'language'
  | 'education'
  | 'desired-role'

export type CompanyInfo = {
  name: string | null
  logoUrl: string | null
}

export type SourceInfo = {
  name: string
  logoUrl: string | null
  url: string | null
}

export type LocationInfo = {
  city: string[]
  countryCode: string[]
  remoteType: RemoteType[]
}

export type SalaryInfo = {
  min: number | null
  max: number | null
  currency: string | null
  unit: SalaryUnit | null
}

export type MatchedCriterion = {
  type: MatchCriterionType
  value: string | null
}

export type MatchInfo = {
  percent: number
  criteria: MatchedCriterion[]
}

export type MatchedVacancy = {
  id: string
  title: string
  company: CompanyInfo
  source: SourceInfo
  location: LocationInfo
  salary: SalaryInfo | null
  employmentType: EmploymentType[]
  seniority: Seniority[]
  technologies: string[]
  language: string[]
  education: string | null
  industryGroup: string[]
  postedAt: string | null
  match: MatchInfo | null
}

export type VacancyPage = {
  items: MatchedVacancy[]
  total: number
}

export type VacancyCardProps = {
  vacancy: MatchedVacancy
  salaryLabel?: string
  seniorityLabel?: string
  onOpen?: () => void
}

export type ValueCount = {
  code: string
  count: number
}

export type CityOption = {
  name: string
  label: string
  country: string | null
  aliases: string[]
  vacancyCount: number
}

export type FilterOptions = {
  technologies: ValueCount[]
  industryCodes: ValueCount[]
  countryCodes: ValueCount[]
}
