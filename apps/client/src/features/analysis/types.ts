export type RequirementStatus = 'met' | 'mostly' | 'partial' | 'weak' | 'missing'

export type Requirement = {
  id: string
  text: string
  importance: 'must' | 'nice'
  minYears: number | null
  cvYears: number | null
  evidence: string | null
  score: number
  status: RequirementStatus
}

export type Improvement = {
  kind: 'learn' | 'add-to-cv'
  impact: 'high' | 'medium' | 'low'
  text: string
}

export type VacancyAnalysis = {
  roleSummary: string
  responsibilities: string[]
  benefits: string[]
  requirements: Requirement[]
  strengths: string[]
  improvements: Improvement[]
  summaryTitle: string
  summary: string
  cvFitPercent: number
  cvId: string
  cvName: string | null
  language: string
  analyzedAt: string
  isStale: boolean
}

export type AnalysisErrorKind = 'failed' | 'rate-limit' | 'no-credits'
