import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { toast } from 'sonner'

import { useSession } from '@/features/auth/session'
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

export const usePreferences = () => {
  const { data: user } = useSession()

  return useQuery({
    queryKey: ['preferences', user?.id],
    queryFn: getPreferences,
    enabled: !!user,
    staleTime: Infinity,
  })
}

export const useSavePreferences = () => {
  const queryClient = useQueryClient()
  const { data: user } = useSession()

  return useMutation({
    mutationFn: savePreferences,
    onSuccess: (body) => {
      queryClient.setQueryData(['preferences', user?.id], body)
      queryClient.invalidateQueries({ queryKey: ['vacancies', 'match'] })
    },
    onError: (error) => {
      toast.error(getErrorMessage(error))
    },
  })
}
