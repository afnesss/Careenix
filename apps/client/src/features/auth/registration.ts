import { useMutation, useQuery } from '@tanstack/react-query'
import { toast } from 'sonner'

import { http } from '@/shared/api/client'
import { i18n } from '@/shared/i18n'
import type {
  ConfirmEmailRequest,
  MessageResponse,
  RegisterRequest,
  ResendEmailRequest,
} from './types'

const register = async (body: RegisterRequest) => {
  const res = await http.post<MessageResponse>('/auth/register', body)
  return res.data
}

const confirmEmail = async (body: ConfirmEmailRequest) => {
  const res = await http.post<MessageResponse>('/auth/confirm-email', body)
  return res.data
}

const resendConfirmation = async (body: ResendEmailRequest) => {
  const res = await http.post<MessageResponse>('/auth/resend-confirmation', body)
  return res.data
}

export const useRegister = () =>
  useMutation({
    mutationFn: register,
    onSuccess: (data) => {
      toast.success(data.message)
    },
  })

export const useResendConfirmation = () =>
  useMutation({
    mutationFn: resendConfirmation,
    onSuccess: () => {
      toast.success(i18n.t('auth.checkEmail.onItsWay'))
    },
  })

export const useConfirmEmail = (userId: string | null, code: string | null) =>
  useQuery({
    queryKey: ['confirm-email', userId, code],
    queryFn: () => confirmEmail({ userId: userId!, code: code! }),
    enabled: Boolean(userId && code),
    retry: false,
    staleTime: Infinity,
  })
