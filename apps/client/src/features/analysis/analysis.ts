import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'

import { MOCK_STATE, mockAnalysis } from './mockAnalysis'
import type { AnalysisErrorKind, VacancyAnalysis } from './types'

const wait = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms))

const analysisKey = (vacancyId: string) => ['analysis', vacancyId]

export class AnalysisError extends Error {
  kind: AnalysisErrorKind

  constructor(kind: AnalysisErrorKind) {
    super(kind)
    this.kind = kind
  }
}

const getAnalysis = async (): Promise<VacancyAnalysis | null> => {
  await wait(800)
  if (MOCK_STATE === 'ready') return mockAnalysis
  if (MOCK_STATE === 'stale') return { ...mockAnalysis, isStale: true }
  return null
}

export type AnalysisCv = {
  id: string
  name: string
}

const analyzeVacancy = async (cv: AnalysisCv): Promise<VacancyAnalysis> => {
  await wait(2000)
  if (MOCK_STATE === 'failed' || MOCK_STATE === 'rate-limit') throw new AnalysisError(MOCK_STATE)
  return { ...mockAnalysis, cvId: cv.id, cvName: cv.name, analyzedAt: new Date().toISOString() }
}

export const useVacancyAnalysis = (vacancyId: string, enabled: boolean) =>
  useQuery({
    queryKey: analysisKey(vacancyId),
    queryFn: getAnalysis,
    enabled,
    staleTime: Infinity,
  })

export const useAnalyzeVacancy = (vacancyId: string) => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: analyzeVacancy,
    onSuccess: (analysis) => queryClient.setQueryData(analysisKey(vacancyId), analysis),
  })
}
