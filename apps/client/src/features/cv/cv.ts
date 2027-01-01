import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { isAxiosError } from 'axios'
import { toast } from 'sonner'

import { http } from '@/shared/api/client'
import { getApiProblem } from '@/shared/api/errors'
import { i18n } from '@/shared/i18n'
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

const renameCv = async ({ id, name }: { id: string; name: string | null }) => {
  await http.patch(`/cv/${id}`, { name })
}

const deleteCv = async (id: string) => {
  await http.delete(`/cv/${id}`)
}

const duplicateCv = async (id: string) => {
  const res = await http.post<SavedCv>(`/cv/${id}/duplicate`, null, {
    params: { language: i18n.resolvedLanguage },
  })
  return res.data
}

const optimizeCv = async ({
  id,
  vacancyId,
  matchPercent,
  cv,
}: {
  id: string
  vacancyId: string
  matchPercent: number
  cv: Cv
}) => {
  const res = await http.post<SavedCv>(`/cv/${id}/optimize`, cv, {
    params: { vacancyId, matchPercent },
  })
  return res.data
}

const importCv = async (file: File) => {
  const form = new FormData()
  form.append("File", file)
  const res = await http.post<SavedCv>(`/cv/import`, form)
  return res.data
}

const setCvAsBase = async (id: string) => {
  await http.post(`/cv/${id}/set-as-base`)
}

export const useBaseCvs = (enabled = true) =>
  useQuery({
    queryKey: cvKeys.base,
    queryFn: getBaseCvs,
    enabled,
  })

export const useOptimizedCvs = (enabled = true) =>
  useQuery({
    queryKey: cvKeys.optimized,
    queryFn: getOptimizedCvs,
    enabled,
  })

export const useCv = (id: string, enabled = true) =>
  useQuery({
    queryKey: cvKeys.detail(id),
    queryFn: () => getCv(id),
    staleTime: Infinity,
    enabled,
  })

export const useImportCv = () => {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: importCv,
    onSuccess: (cv) => {
      toast.success(i18n.t('cv.import.success'))
      queryClient.setQueryData(cvKeys.detail(cv.id), cv)
      queryClient.invalidateQueries({ queryKey: cvKeys.base })
    },
    onError: (error) => {
      const code = getApiProblem(error)?.code
      toast.error(i18n.t(`cv.import.errors.${code}`, { defaultValue: i18n.t('cv.import.error') }))
    },
  })
}

export const useCreateCv = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: createCv,
    onSuccess: (cv) => {
      toast.success(i18n.t('cv.save.success'))
      queryClient.setQueryData(cvKeys.detail(cv.id), cv)
      queryClient.invalidateQueries({ queryKey: cvKeys.base })
    },
  })
}

export const useOptimizeCv = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: optimizeCv,
    onSuccess: (cv) => {
      toast.success(i18n.t('cv.save.success'))
      queryClient.setQueryData(cvKeys.detail(cv.id), cv)
      queryClient.invalidateQueries({ queryKey: cvKeys.base })
      queryClient.invalidateQueries({ queryKey: cvKeys.optimized })
    },
  })
}

export const useSaveCv = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: saveCv,
    onSuccess: (cv) => {
      toast.success(i18n.t('cv.save.success'))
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
    onError: () => {
      toast.error(i18n.t('cv.delete.error'))
    },
  })
}

export const useRenameCv = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: renameCv,
    onSuccess: (_, { id }) => {
      toast.success(i18n.t('cv.rename.success'))
      queryClient.invalidateQueries({ queryKey: cvKeys.base })
      queryClient.invalidateQueries({ queryKey: cvKeys.optimized })
      return queryClient.invalidateQueries({ queryKey: cvKeys.detail(id) })
    },
    onError: () => {
      toast.error(i18n.t('cv.rename.error'))
    },
  })
}

export const useDuplicateCv = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: duplicateCv,
    onSuccess: (cv) => {
      toast.success(i18n.t('cv.duplicate.success'))
      queryClient.setQueryData(cvKeys.detail(cv.id), cv)
      queryClient.invalidateQueries({ queryKey: cvKeys.optimized })
      return queryClient.invalidateQueries({ queryKey: cvKeys.base })
    },
    onError: () => {
      toast.error(i18n.t('cv.duplicate.error'))
    },
  })
}

export const useSetCvAsBase = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: setCvAsBase,
    onSuccess: () => {
      toast.success(i18n.t('cv.setAsBase.success'))
      queryClient.invalidateQueries({ queryKey: cvKeys.base })
      return queryClient.invalidateQueries({ queryKey: cvKeys.optimized })
    },
    onError: () => {
      toast.error(i18n.t('cv.setAsBase.error'))
    },
  })
}
