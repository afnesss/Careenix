import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { isAxiosError } from 'axios'

import { http } from '@/shared/api/client'
import type { BaseCvSummary, Cv, OptimizedCvSummary, SavedCv } from './types'

const cvKeys = {
  base: ['cv', 'base'],
  optimized: ['cv', 'optimized'],
  detail: (id: string) => ['cv', 'detail', id],
}

const getBaseCvs = async () => {
  const res = await http.get<BaseCvSummary[]>('/cv/base')
  return res.data
}

const getOptimizedCvs = async () => {
  const res = await http.get<OptimizedCvSummary[]>('/cv/optimized')
  return res.data
}

const getCv = async (id: string) => {
  try {
    const res = await http.get<SavedCv>(`/cv/${id}`)
    return res.data
  } catch (error) {
    if (isAxiosError(error) && error.response?.status === 404) return null
    throw error
  }
}

const createCv = async (body: Cv) => {
  const res = await http.post<SavedCv>('/cv', body)
  return res.data
}

const saveCv = async ({ id, ...body }: SavedCv) => {
  const res = await http.put<SavedCv>(`/cv/${id}`, body)
  return res.data
}

const deleteCv = async (id: string) => {
  await http.delete(`/cv/${id}`)
}

export const useBaseCvs = () =>
  useQuery({
    queryKey: cvKeys.base,
    queryFn: getBaseCvs,
  })

export const useOptimizedCvs = () =>
  useQuery({
    queryKey: cvKeys.optimized,
    queryFn: getOptimizedCvs,
  })

export const useCv = (id: string) =>
  useQuery({
    queryKey: cvKeys.detail(id),
    queryFn: () => getCv(id),
    staleTime: Infinity,
  })

export const useCreateCv = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: createCv,
    onSuccess: (cv) => {
      queryClient.setQueryData(cvKeys.detail(cv.id), cv)
      queryClient.invalidateQueries({ queryKey: cvKeys.base })
    },
  })
}

export const useSaveCv = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: saveCv,
    onSuccess: (cv) => {
      queryClient.setQueryData(cvKeys.detail(cv.id), cv)
      queryClient.invalidateQueries({ queryKey: cvKeys.base })
      queryClient.invalidateQueries({ queryKey: cvKeys.optimized })
    },
  })
}

export const useDeleteCv = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: deleteCv,
    onSuccess: (_, id) => {
      queryClient.removeQueries({ queryKey: cvKeys.detail(id) })
      queryClient.invalidateQueries({ queryKey: cvKeys.base })
      queryClient.invalidateQueries({ queryKey: cvKeys.optimized })
    },
  })
}
