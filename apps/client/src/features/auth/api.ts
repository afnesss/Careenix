
import { http } from '@/shared/api/client'
import type { AuthResponse, ConfirmEmailRequest, LoginRequest, MessageResponse, RegisterRequest, ResendEmailRequest, ResetPasswordRequest } from './types'

export const login = async (body: LoginRequest) => {
  const res = await http.post<AuthResponse>('/auth/login', body)
  return res.data
}

export const register = async (body: RegisterRequest) => {
  const res = await http.post<MessageResponse>('/auth/register', body)
  return res.data
}

export const confirmEmail = async (body: ConfirmEmailRequest) => {
  const res = await http.post<MessageResponse>('/auth/confirm-email', body)
  return res.data
}

export const resendConfirmation = async (body: ResendEmailRequest) => {
  const res = await http.post<MessageResponse>('/auth/resend-confirmation', body)
  return res.data
}

export const forgotPassword = async (body: ResendEmailRequest) => {
  const res = await http.post<MessageResponse>('/auth/forgot-password', body)
  return res.data
}

export const resetPassword = async (body: ResetPasswordRequest) => {
  const res = await http.post<MessageResponse>('/auth/reset-password', body)
  return res.data
}