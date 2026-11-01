import type { AxiosError } from 'axios'

import { i18n } from '@/shared/i18n'

export type ApiProblem = {
  title?: string
  detail?: string
  code?: string
}
export const getApiProblem = (error: unknown) =>
  (error as AxiosError<ApiProblem> | null | undefined)?.response?.data

export const getErrorMessage = (error: unknown) => {
  const problem = getApiProblem(error)
  return problem?.detail ?? problem?.title ?? i18n.t('common.somethingWentWrong')
}
