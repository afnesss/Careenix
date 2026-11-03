import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { toast } from 'sonner'

import { http } from '@/shared/api/client'
import { getErrorMessage } from '@/shared/api/errors'
import type { PreferencesDto } from './types'

const getPreferences = async () => {
  const res = await http.get<PreferencesDto>('/preferences')
  return res.data
}

const savePreferences = async (body: PreferencesDto) => {
  await http.put('/preferences', body)
  return body
}

export const usePreferences = () =>
  useQuery({
    queryKey: ['preferences'],
    queryFn: getPreferences,
    staleTime: Infinity,
  })

export const useSavePreferences = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: savePreferences,
    onSuccess: (body) => {
      queryClient.setQueryData(['preferences'], body)
      queryClient.invalidateQueries({ queryKey: ['vacancies', 'match'] })
    },
    onError: (error) => {
      toast.error(getErrorMessage(error))
    },
  })
}
