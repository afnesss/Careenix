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

export type LoginRequest = {
  email: string
  password: string
}

export type RegisterRequest = LoginRequest & {
  displayName?: string
}

export type ConfirmEmailRequest = {
  userId: string,
  code: string
}