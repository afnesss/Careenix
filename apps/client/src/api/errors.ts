import type { AxiosError } from 'axios'

export type ApiProblem = {
  title?: string
  detail?: string
  code?: string
}
export const getApiProblem = (error: unknown) =>
  (error as AxiosError<ApiProblem>).response?.data

export const getErrorMessage = (error: unknown) => {
  const problem = (error as AxiosError<ApiProblem>).response?.data
  return problem?.detail ?? problem?.title ?? 'Something went wrong. Please try again.'
}
