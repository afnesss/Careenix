import { useMutation } from '@tanstack/react-query'
import { toast } from 'sonner'

import { http } from '@/shared/api/client'
import type { MessageResponse, ResendEmailRequest, ResetPasswordRequest } from './types'

const forgotPassword = async (body: ResendEmailRequest) => {
  const res = await http.post<MessageResponse>('/auth/forgot-password', body)
  return res.data
}

const resetPassword = async (body: ResetPasswordRequest) => {
  const res = await http.post<MessageResponse>('/auth/reset-password', body)
  return res.data
}

export const useForgotPassword = () =>
  useMutation({
    mutationFn: forgotPassword,
    onSuccess: (data) => {
      toast.success(data.message)
    },
  })

export const useResetPassword = () =>
  useMutation({
    mutationFn: resetPassword,
    onError: () => { },
  })
