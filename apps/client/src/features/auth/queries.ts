import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { toast } from 'sonner'

import { getApiProblem, getErrorMessage } from '@/shared/api/errors'
import { getAccessToken, setAccessToken } from '@/shared/api/tokenStorage'
import * as authApi from './api'

export const useLogin = (options?: { onEmailNotConfirmed?: (email: string) => void }) => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: authApi.login,
    onSuccess: (data) => {
      setAccessToken(data.accessToken)
      queryClient.setQueryData(['me'], data.user)
      toast.success('Logged in successfully')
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
        const { accessToken } = await authApi.refresh()
        setAccessToken(accessToken)
      }

      return authApi.getCurrentUser()
    },
    retry: false,
    staleTime: Infinity,
  })

export const useRegister = () =>
  useMutation({
    mutationFn: authApi.register,
    onSuccess: (data) => {
      toast.success(data.message)
    },
  })

export const useResendConfirmation = () =>
  useMutation({
    mutationFn: authApi.resendConfirmation,
    onSuccess: () => {
      toast.success('If the account exists, a new link is on its way.')
    },
  })

export const useConfirmEmail = () =>
  useMutation({
    mutationFn: authApi.confirmEmail,
    onError: () => { },
  })

export const useForgotPassword = () =>
  useMutation({
    mutationFn: authApi.forgotPassword,
    onSuccess: (data) => {
      toast.success(data.message)
    },
  })

export const useResetPassword = () =>
  useMutation({
    mutationFn: authApi.resetPassword,
    onError: () => { },
  })
