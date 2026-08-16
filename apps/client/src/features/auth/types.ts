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

export const resendConfirmationSchema = z.object({
  email: z.email('Enter a valid email'),
})

export type LoginRequest = z.infer<typeof loginSchema>
export type RegisterRequest = z.infer<typeof registerSchema>
export type ResendConfirmationRequest = z.infer<typeof resendConfirmationSchema>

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

export type MessageResponse = {
  message: string
}

export type ConfirmEmailRequest = {
  userId: string
  code: string
}
