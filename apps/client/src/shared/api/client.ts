import axios, { type InternalAxiosRequestConfig } from 'axios'

import { getAccessToken, setAccessToken } from './tokenStorage'
import { queryClient } from './queryClient'

export type RefreshTokenResponse = {
  accessToken: string
  expiresIn: number
}

export const http = axios.create({
  baseURL: '/api',
  withCredentials: true,
})

http.interceptors.request.use((config) => {
  const token = getAccessToken()
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

http.interceptors.response.use(
  (response) => response,
  async (error) => {
    const config = error.config as (InternalAxiosRequestConfig & { _retry?: boolean }) | undefined

    if (error.response?.status !== 401 || !config || config.url === '/auth/refresh' || config._retry) {
      return Promise.reject(error)
    }

    config._retry = true

    try {
      await refreshAccessToken()
    } catch {
      setAccessToken(null)
      queryClient.setQueryData(['me'], null)
      return Promise.reject(error)
    }

    return http(config)
  },
)

let refreshPromise: Promise<string> | null = null

export function refreshAccessToken() {
  if (!refreshPromise) {
    refreshPromise = http
      .post<RefreshTokenResponse>('/auth/refresh')
      .then((res) => {
        setAccessToken(res.data.accessToken)
        return res.data.accessToken
      })
      .finally(() => {
        refreshPromise = null
      })
  }

  return refreshPromise
}