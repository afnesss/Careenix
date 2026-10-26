import { SENIORITY_LABELS, SENIORITY_LEVELS, SENIORITY_SEGMENTS } from '../constants'
import type { MatchedVacancy, Seniority } from '../types'

type SeniorityMeter = {
  from: number
  to: number
  segments: number
  label: string
}

function titleStatesSeniority(title: string, seniority: Seniority) {
  const escaped = seniority.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')

  return new RegExp(`\\b${escaped}\\b`, 'i').test(title)
}

function seniorityBadges(vacancy: MatchedVacancy): string[] {
  return vacancy.seniority
    .filter((value) => !titleStatesSeniority(vacancy.title, value))
    .map((value) => SENIORITY_LABELS[value])
}

function seniorityMeter(vacancy: MatchedVacancy): SeniorityMeter | null {
  const ranked = vacancy.seniority
    .map((value) => ({ value, level: SENIORITY_LEVELS[value] }))
    .sort((a, b) => a.level - b.level)

  if (ranked.length === 0) return null

  const lowest = ranked[0]
  const highest = ranked[ranked.length - 1]
  const lowestLabel = SENIORITY_LABELS[lowest.value]
  const highestLabel = SENIORITY_LABELS[highest.value]
  const label = lowest.value === highest.value ? lowestLabel : `${lowestLabel}–${highestLabel}`

  return {
    from: lowest.level,
    to: highest.level,
    segments: SENIORITY_SEGMENTS,
    label: label.toUpperCase(),
  }
}

export type { SeniorityMeter }

export { seniorityBadges, seniorityMeter }
