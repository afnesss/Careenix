import type { Requirement } from '../types'

const STATUS_SCORE = { met: 1, partial: 0.5, missing: 0 } as const

function cvFitPercent(requirements: Requirement[]) {
  const weight = (requirement: Requirement) => (requirement.importance === 'must' ? 2 : 1)
  const total = requirements.reduce((sum, requirement) => sum + weight(requirement), 0)
  if (total === 0) return 0

  const earned = requirements.reduce(
    (sum, requirement) => sum + weight(requirement) * STATUS_SCORE[requirement.status],
    0,
  )

  return Math.round((earned / total) * 100)
}

export { cvFitPercent }
