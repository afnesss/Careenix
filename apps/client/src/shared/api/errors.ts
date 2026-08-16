import type { AxiosError } from 'axios'

export type ApiProblem = {
  title?: string
  detail?: string
  code?: string
}
export const getApiProblem = (error: unknown) =>
  (error as AxiosError<ApiProblem> | null | undefined)?.response?.data

export const getErrorMessage = (error: unknown) => {
  const problem = getApiProblem(error)
  return problem?.detail ?? problem?.title ?? 'Something went wrong. Please try again.'
}
