import { useCallback } from 'react'
import { useSearchParams } from 'react-router'

export const AUTH_PARAM = 'auth'

const AUTH_MODES = ['login', 'register', 'forgot-password', 'check-email'] as const

export type AuthMode = (typeof AUTH_MODES)[number]

function isAuthMode(value: string | null): value is AuthMode {
  return value !== null && AUTH_MODES.includes(value as AuthMode)
}

export function useAuthDialog() {
  const [searchParams, setSearchParams] = useSearchParams()

  const param = searchParams.get(AUTH_PARAM)
  const mode = isAuthMode(param) ? param : null

  const openAuth = useCallback(
    (next: AuthMode) => {
      setSearchParams(
        (current) => {
          const params = new URLSearchParams(current)
          params.set(AUTH_PARAM, next)
          return params
        },
        { preventScrollReset: true },
      )
    },
    [setSearchParams],
  )

  const closeAuth = useCallback(() => {
    setSearchParams(
      (current) => {
        const params = new URLSearchParams(current)
        params.delete(AUTH_PARAM)
        return params
      },
      { replace: true, preventScrollReset: true },
    )
  }, [setSearchParams])

  return { mode, isOpen: mode !== null, openAuth, closeAuth }
}
