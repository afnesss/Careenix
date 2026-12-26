import type { TFunction } from 'i18next'

import type { MatchedCriterion } from '../types'

function criterionLabel(criterion: MatchedCriterion, t: TFunction): string {
  const { type, value } = criterion
  if (!value) return type

  if (type === 'seniority') return t(`vacancy.seniority.${value}`, { defaultValue: value })
  if (type === 'employment-type') return t(`vacancy.employment.${value}`, { defaultValue: value })
  if (type === 'remote-type') return t(`vacancy.remote.${value}`, { defaultValue: value })
  if (type === 'industry') return t(`industry.${value}`, { defaultValue: value })

  return value
}

function matchTone(percent: number | null) {
  if (percent === null) return 'bg-surface-tint text-text-muted'
  if (percent >= 80) return 'bg-success/10 text-success'
  if (percent >= 50) return 'bg-gold/20 dark:bg-gold/10 text-gold-hover'

  return 'bg-orange/15 text-orange'
}

export { criterionLabel, matchTone }
