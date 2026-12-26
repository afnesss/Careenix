import { QueryClient } from '@tanstack/react-query'
import type { AxiosError } from 'axios'
import { toast } from 'sonner'

import { getErrorMessage } from './errors'

export const queryClient = new QueryClient({
  defaultOptions: {
    mutations: {
      onError: (error) => {
        toast.error(getErrorMessage(error))
      },
    },
    queries: {
      staleTime: 5 * 60_000,
      refetchOnWindowFocus: false,
      retry: (failureCount, error) => {
        const status = (error as AxiosError).response?.status
        if (status && (status < 500 || status === 401)) return false
        return failureCount < 2
      }
    }
  }
})