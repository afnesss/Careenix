import type { RemoteType, Seniority } from './types'

const NBSP = ' '

const MINUTE_MS = 60_000
const HOUR_MS = 3_600_000
const DAY_MS = 86_400_000

const REMOTE_TYPES: RemoteType[] = ['on-site', 'hybrid', 'remote']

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
  HOUR_MS,
  MINUTE_MS,
  MATCH_LIMIT,
  NBSP,
  REMOTE_TYPES,
  SENIORITY_LEVELS,
  SENIORITY_SEGMENTS,
  TECH_LIMIT,
}
