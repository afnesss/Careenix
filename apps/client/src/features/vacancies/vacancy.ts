import { type InfiniteData, useQuery, useQueryClient } from '@tanstack/react-query'
import { isAxiosError } from 'axios'

import { http } from '@/shared/api/client'
import type { MatchedVacancy, VacancyPage } from './types'

const getVacancy = async (id: string) => {
  try {
    const res = await http.get<MatchedVacancy>(`/vacancies/${id}`)
    return res.data
  } catch (error) {
    if (isAxiosError(error) && error.response?.status === 404) return null
    throw error
  }
}

export const useVacancy = (id: string) => {
  const queryClient = useQueryClient()

  return useQuery({
    queryKey: ['vacancy', id],
    queryFn: () => getVacancy(id),
    initialData: () =>
      queryClient
        .getQueryData<InfiniteData<VacancyPage>>(['vacancies', 'match'])
        ?.pages.flatMap((page) => page.items)
        .find((vacancy) => vacancy.id === id),
    staleTime: Infinity,
  })
}
