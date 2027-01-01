import { type QueryClient, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { isAxiosError } from 'axios'
import { toast } from 'sonner'

import { http } from '@/shared/api/client'
import { getApiProblem, getErrorMessage } from '@/shared/api/errors'
import { i18n } from '@/shared/i18n'
import type { AnalysisErrorKind, CvSuggestion, VacancyAnalysis } from './types'

export class AnalysisError extends Error {
  kind: AnalysisErrorKind

  constructor(kind: AnalysisErrorKind) {
    super(kind)
    this.kind = kind
  }
}

export type AnalysisCv = {
  id: string
  name: string
}

const toErrorKind = (error: unknown): AnalysisErrorKind => {
  if (getApiProblem(error)?.code === 'CREDITS_NOT_ENOUGH') return 'no-credits'
  if (isAxiosError(error) && error.response?.status === 429) return 'rate-limit'
  return 'failed'
}

const getAnalysis = async (vacancyId: string) => {
  const res = await http.get<VacancyAnalysis>(`/vacancies/${vacancyId}/analysis`)
  return res.status === 204 ? null : res.data
}

const analyzeVacancy = async (vacancyId: string, cv: AnalysisCv) => {
  try {
    const res = await http.post<VacancyAnalysis>(`/vacancies/${vacancyId}/analysis`, null, {
      params: { cvId: cv.id, language: i18n.resolvedLanguage },
    })
    return res.data
  } catch (error) {
    throw new AnalysisError(toErrorKind(error))
  }
}

const generateSuggestions = async (vacancyId: string, analysis: VacancyAnalysis) => {
  const res = await http.post<CvSuggestion[]>(`/vacancies/${vacancyId}/analysis/suggestions`, null, {
    params: { cvId: analysis.cvId, language: analysis.language },
  })
  return res.data
}

const deleteSuggestions = async (vacancyId: string, ids: string[]) => {
  await http.delete(`/vacancies/${vacancyId}/analysis/suggestions`, { data: ids })
}

const setSuggestions = (
  queryClient: QueryClient,
  vacancyId: string,
  update: (suggestions: CvSuggestion[]) => CvSuggestion[],
) =>
  queryClient.setQueryData<VacancyAnalysis | null>(['analysis', vacancyId], (analysis) =>
    analysis ? { ...analysis, suggestions: update(analysis.suggestions) } : analysis,
  )

export const useVacancyAnalysis = (vacancyId: string, enabled: boolean) =>
  useQuery({
    queryKey: ['analysis', vacancyId],
    queryFn: () => getAnalysis(vacancyId),
    enabled,
    staleTime: Infinity,
  })

export const useAnalyzeVacancy = (vacancyId: string) => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (cv: AnalysisCv) => analyzeVacancy(vacancyId, cv),
    onSuccess: (analysis) => {
      queryClient.setQueryData(['analysis', vacancyId], analysis)
      queryClient.invalidateQueries({ queryKey: ['me'] })
    },
    onError: (error) => {
      const isOutOfCredits = error instanceof AnalysisError && error.kind === 'no-credits'
      toast.error(isOutOfCredits ? i18n.t('vacancyDetail.errors.noCreditsToast') : getErrorMessage(error))
    },
  })
}

export const useGenerateSuggestions = (vacancyId: string) => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (analysis: VacancyAnalysis) => generateSuggestions(vacancyId, analysis),
    onSuccess: (suggestions) => setSuggestions(queryClient, vacancyId, () => suggestions),
  })
}

export const useDeleteSuggestions = (vacancyId: string) => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (ids: string[]) => deleteSuggestions(vacancyId, ids),
    onSuccess: (_, ids) =>
      setSuggestions(queryClient, vacancyId, (suggestions) =>
        suggestions.filter((suggestion) => !ids.includes(suggestion.id)),
      ),
  })
}
