import { z } from 'zod'


export const loginSchema = z.object({
  email: z.email('auth.validation.emailInvalid'),
  password: z.string().min(1, 'auth.validation.passwordRequired'),
})

export const registerSchema = z.object({
  displayName: z.string().optional(),
  email: z.email('auth.validation.emailInvalid'),
  password: z
    .string()
    .min(8, 'auth.validation.passwordTooShort')
    .regex(
      /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$/,
      'auth.validation.passwordWeak',
    ),
})

export const resendEmailSchema = z.object({
  email: z.email('auth.validation.emailInvalid'),
})

export const resetPasswordFormSchema = z
  .object({
    newPassword: registerSchema.shape.password,
    confirmPassword: z.string().min(1, 'auth.validation.confirmPasswordRequired'),
  })
  .refine((values) => values.newPassword === values.confirmPassword, {
    message: 'auth.validation.passwordsMismatch',
    path: ['confirmPassword'],
  })

export type LoginRequest = z.infer<typeof loginSchema>
export type RegisterRequest = z.infer<typeof registerSchema>
export type ResendEmailRequest = z.infer<typeof resendEmailSchema>
export type ResetPasswordFormValues = z.infer<typeof resetPasswordFormSchema>

export type ResetPasswordRequest = {
  userId: string
  code: string
  newPassword: string
}

export type AuthUser = {
  id: string
  email: string
  displayName: string | null
  emailConfirmed: boolean
  creditBalance: number
}

export type AuthResponse = {
  accessToken: string
  expiresIn: number
  user: AuthUser
}

export type RefreshTokenResponse = {
  accessToken: string
  expiresIn: number
}

export type MessageResponse = {
  message: string
}

export type ConfirmEmailRequest = {
  userId: string
  code: string
}
