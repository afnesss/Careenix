import { z } from 'zod'


export const loginSchema = z.object({
  email: z.email('Enter a valid email'),
  password: z.string().min(1, 'Password is required'),
})

export const registerSchema = z.object({
  displayName: z.string().optional(),
  email: z.email('Enter a valid email'),
  password: z
    .string()
    .min(8, 'Password must be at least 8 characters')
    .regex(
      /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$/,
      'Include an uppercase letter, a lowercase letter and a number',
    ),
})

export const resendEmailSchema = z.object({
  email: z.email('Enter a valid email'),
})

export const resetPasswordFormSchema = z
  .object({
    newPassword: registerSchema.shape.password,
    confirmPassword: z.string().min(1, 'Please confirm your password'),
  })
  .refine((values) => values.newPassword === values.confirmPassword, {
    message: 'Passwords do not match',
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
