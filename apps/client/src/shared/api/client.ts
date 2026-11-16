import axios from 'axios'

import { getAccessToken, setAccessToken } from './tokenStorage'
import { queryClient } from './queryClient'
import type { RefreshTokenResponse } from '@/features/auth/types'

export const http = axios.create({
  baseURL: '/api',
  withCredentials: true,
})

http.interceptors.request.use((config) => {
  const token = getAccessToken()
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

http.interceptors.response.use(response => {
  return response;
}, async error => {
  if (error.response.status === 401 && error.config.url !== "/auth/refresh") {
    setAccessToken(null)
    queryClient.setQueryData(['me'], null)
    const res: RefreshTokenResponse = await http.post('/auth/refresh');
    setAccessToken(res.accessToken);
  }
  return Promise.reject(error);
});