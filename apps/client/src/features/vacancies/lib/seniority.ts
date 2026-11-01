import type { TFunction } from 'i18next'

import { SENIORITY_LEVELS, SENIORITY_SEGMENTS } from '../constants'
import type { MatchedVacancy } from '../types'

type SeniorityMeter = {
  from: number
  to: number
  segments: number
  label: string
}

function seniorityMeter(vacancy: MatchedVacancy, t: TFunction): SeniorityMeter | null {
  const ranked = vacancy.seniority
    .map((value) => ({ value, level: SENIORITY_LEVELS[value] }))
    .sort((a, b) => a.level - b.level)

  if (ranked.length === 0) return null

  const lowest = ranked[0]
  const highest = ranked[ranked.length - 1]
  const lowestLabel = t(`vacancy.seniority.${lowest.value}`)
  const highestLabel = t(`vacancy.seniority.${highest.value}`)
  const label = lowest.value === highest.value ? lowestLabel : `${lowestLabel}–${highestLabel}`

  return {
    from: lowest.level,
    to: highest.level,
    segments: SENIORITY_SEGMENTS,
    label: label.toUpperCase(),
  }
}

export type { SeniorityMeter }

export { seniorityMeter }
