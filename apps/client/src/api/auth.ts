import { useMutation, useQueryClient } from "@tanstack/react-query";
import { http } from '@/shared/api/client';
import { setAccessToken } from '@/shared/api/tokenStorage';
import { toast } from "sonner";
import { getApiProblem, getErrorMessage } from '@/shared/api/errors';
import type { AuthResponse, ConfirmEmailRequest, LoginRequest, RegisterRequest } from "@/types/auth";

export const login = async (body: LoginRequest) => {
  const res = await http.post<AuthResponse>('/auth/login', body)
  return res.data
}

export const register = async (body: RegisterRequest) => {
  const res = await http.post<{ message: string }>('/auth/register', body)
  return res.data
}

export const confirmEmail = async (body: ConfirmEmailRequest) => {
  const res = await http.post<{ message: string }>('/auth/confirm-email', body)
  return res.data
}

export const resendConfirmation = async (body: { email: string }) => {
  const res = await http.post<{ message: string }>('/auth/resend-confirmation', body)
  return res.data
}

export const useLogin = (options?: { onEmailNotConfirmed?: (email: string) => void }) => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: login,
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
      toast.success('If the account exists, a new link is on its way.')
    },
  })

export const useConfirm = () =>
  useMutation({
    mutationFn: confirmEmail,
    onError: () => { },
  })
