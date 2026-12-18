import type { Requirement, RequirementStatus } from '../types'

type StatusGroup = 'met' | 'partial' | 'missing'

const STATUS_GROUPS: Record<StatusGroup, RequirementStatus[]> = {
  met: ['met', 'mostly'],
  partial: ['partial', 'weak'],
  missing: ['missing'],
}

const STATUS_GROUP_ORDER: StatusGroup[] = ['met', 'partial', 'missing']

const inStatusGroup = (requirement: Requirement, group: StatusGroup) =>
  STATUS_GROUPS[group].includes(requirement.status)

export type { StatusGroup }

export { inStatusGroup, STATUS_GROUP_ORDER }
