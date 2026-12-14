export type RequirementStatus = 'met' | 'partial' | 'missing'

export type Requirement = {
  id: string
  text: string
  importance: 'must' | 'nice'
  status: RequirementStatus
  evidence: string | null
}

export type Improvement = {
  kind: 'learn' | 'add-to-cv'
  impact: 'high' | 'medium' | 'low'
  text: string
}

export type VacancyAnalysis = {
  roleSummary: string
  responsibilities: string[]
  requirements: Requirement[]
  strengths: string[]
  improvements: Improvement[]
  summaryTitle: string
  summary: string
  cvId: string
  cvName: string
  analyzedAt: string
  isStale: boolean
}

export type AnalysisErrorKind = 'failed' | 'rate-limit'
