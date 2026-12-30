import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useNavigate } from 'react-router'
import { toast } from 'sonner'

import { http, refreshAccessToken } from '@/shared/api/client'
import { i18n } from '@/shared/i18n'
import { getApiProblem, getErrorMessage } from '@/shared/api/errors'
import { getAccessToken, setAccessToken } from '@/shared/api/tokenStorage'
import type { AuthResponse, AuthUser, LoginRequest } from './types'

const login = async (body: LoginRequest) => {
  const res = await http.post<AuthResponse>('/auth/login', body)
  return res.data
}

const logout = async () => {
  await http.post('/auth/logout')
}

const getCurrentUser = async () => {
  const res = await http.get<AuthUser>('/auth/me')
  return res.data
}

export const useLogin = (options?: { onEmailNotConfirmed?: (email: string) => void }) => {
  const queryClient = useQueryClient()
  const navigate = useNavigate()

  return useMutation({
    mutationFn: login,
    onSuccess: (data) => {
      setAccessToken(data.accessToken)
      queryClient.setQueryData(['me'], data.user)
      queryClient.invalidateQueries({ queryKey: ["vacancies", "match"] })
      toast.success(i18n.t('auth.toast.loggedIn'))
      navigate('/jobs', { replace: true })
    },
    onError: (error, variables) => {
      if (getApiProblem(error)?.code === 'email_confirmation_required') {
        options?.onEmailNotConfirmed?.(variables.email)
        return
      }

      toast.error(getErrorMessage(error))
    },
  })
}

export const useSession = () =>
  useQuery({
    queryKey: ['me'],
    queryFn: async () => {
      if (!getAccessToken()) {
        await refreshAccessToken()
      }

      return getCurrentUser()
    },
    retry: false,
    staleTime: Infinity,
  })

export const useLogout = () => {
  const queryClient = useQueryClient()
  const navigate = useNavigate()

  return useMutation({
    mutationFn: logout,
    onSettled: () => {
      navigate('/', { replace: true })
      setAccessToken(null)
      queryClient.setQueryData(['me'], null)
      queryClient.removeQueries({ predicate: (query) => query.queryKey[0] !== 'me' })
    },
  })
}
