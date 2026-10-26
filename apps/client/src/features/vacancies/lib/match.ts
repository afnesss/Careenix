import { EMPLOYMENT_LABELS, REMOTE_LABELS, SENIORITY_LABELS } from '../constants'
import type { EmploymentType, MatchedCriterion, RemoteType, Seniority } from '../types'

function criterionLabel(criterion: MatchedCriterion): string {
  const { type, value } = criterion
  if (!value) return type

  if (type === 'seniority') return SENIORITY_LABELS[value as Seniority] ?? value
  if (type === 'employment-type') return EMPLOYMENT_LABELS[value as EmploymentType] ?? value
  if (type === 'remote-type') return REMOTE_LABELS[value as RemoteType] ?? value

  return value
}

function matchTone(percent: number | null) {
  if (percent === null) return 'bg-surface-tint text-text-muted'
  if (percent >= 80) return 'bg-success/10 text-success'
  if (percent >= 50) return 'bg-gold/20 dark:bg-gold/10 text-gold-hover'

  return 'bg-orange/15 text-orange'
}

export { criterionLabel, matchTone }
