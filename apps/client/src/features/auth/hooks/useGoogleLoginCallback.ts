import { useEffect, useRef } from 'react'
import { useSearchParams } from 'react-router'
import { toast } from 'sonner'

import { i18n } from '@/shared/i18n'

const GOOGLE_LOGIN = 'googleLogin'

export const useGoogleLoginCallback = () => {
  const [searchParams, setSearchParams] = useSearchParams()
  const handledRef = useRef(false)

  const googleResult = searchParams.get(GOOGLE_LOGIN)
  const hasGoogleResult = searchParams.has(GOOGLE_LOGIN)

  useEffect(() => {
    if (!hasGoogleResult || handledRef.current) return

    handledRef.current = true

    if (googleResult === 'success') {
      toast.success(i18n.t('auth.toast.signedIn'))
    } else {
      toast.error(i18n.t('auth.toast.googleFailed'))
    }

    setSearchParams((current) => {
      const next = new URLSearchParams(current)
      next.delete(GOOGLE_LOGIN)
      return next
    }, { replace: true })
  }, [googleResult, hasGoogleResult, setSearchParams])
}
