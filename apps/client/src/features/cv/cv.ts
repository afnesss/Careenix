import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { isAxiosError } from 'axios'

import { http } from '@/shared/api/client'
import type { Cv } from './types'

const CV_QUERY_KEY = ['cv']

const getCv = async () => {
  try {
    const res = await http.get<Cv>('/cv')
    return res.data
  } catch (error) {
    if (isAxiosError(error) && error.response?.status === 404) return null
    throw error
  }
}

const saveCv = async (body: Cv) => {
  const res = await http.put<Cv>('/cv', body)
  return res.data
}

const deleteCv = async () => {
  await http.delete('/cv')
}

export const useCv = () =>
  useQuery({
    queryKey: CV_QUERY_KEY,
    queryFn: getCv,
    staleTime: Infinity,
  })

export const useSaveCv = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: saveCv,
    onSuccess: (cv) => {
      queryClient.setQueryData(CV_QUERY_KEY, cv)
    },
  })
}

export const useDeleteCv = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: deleteCv,
    onSuccess: () => {
      queryClient.setQueryData(CV_QUERY_KEY, null)
    },
  })
}
