import type { EmploymentType, RemoteType, SalaryUnit, Seniority } from './types'

const NBSP = ' '

const DAY_MS = 86_400_000

const FULL_TIME_TYPES: EmploymentType[] = ['full-time', 'full-time-hpp']

const REMOTE_LABELS: Record<RemoteType, string> = {
  'on-site': 'On-site',
  hybrid: 'Hybrid',
  remote: 'Remote',
}

const EMPLOYMENT_LABELS: Record<EmploymentType, string> = {
  'full-time': 'Full-time',
  'full-time-hpp': 'Full-time',
  'part-time': 'Part-time',
  'part-time-dpp': 'Part-time (DPP)',
  'part-time-dpc': 'Part-time (DPČ)',
  contract: 'Contract',
  internship: 'Internship',
  freelance: 'Freelance',
  temporary: 'Temporary',
  'civil-service': 'Civil service',
  volunteer: 'Volunteer',
}

const SENIORITY_LABELS: Record<Seniority, string> = {
  'no-experience': 'No experience',
  trainee: 'Trainee',
  junior: 'Junior',
  middle: 'Middle',
  senior: 'Senior',
  staff: 'Staff',
  principal: 'Principal',
  lead: 'Lead',
  head: 'Head',
}

const SALARY_UNIT_LABELS: Record<SalaryUnit, string> = {
  month: '/mo',
  hour: '/hr',
  year: '/yr',
  week: '/wk',
  fortnight: '/2wk',
  day: '/day',
}

const SENIORITY_LEVELS: Record<Seniority, number> = {
  'no-experience': 1,
  trainee: 1,
  junior: 2,
  middle: 3,
  senior: 4,
  lead: 5,
  staff: 5,
  principal: 5,
  head: 5,
}

const SENIORITY_SEGMENTS = 5

const TECH_LIMIT = 5

const MATCH_LIMIT = 3

export {
  DAY_MS,
  EMPLOYMENT_LABELS,
  FULL_TIME_TYPES,
  MATCH_LIMIT,
  NBSP,
  REMOTE_LABELS,
  SALARY_UNIT_LABELS,
  SENIORITY_LABELS,
  SENIORITY_LEVELS,
  SENIORITY_SEGMENTS,
  TECH_LIMIT,
}
