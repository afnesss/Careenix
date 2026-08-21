import { useEffect, useRef } from 'react'
import { useSearchParams } from 'react-router'
import { toast } from 'sonner'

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
      toast.success('Signed in successfully.')
    } else {
      toast.error('Google sign-in failed. Please try again.')
    }

    setSearchParams((current) => {
      const next = new URLSearchParams(current)
      next.delete(GOOGLE_LOGIN)
      return next
    }, { replace: true })
  }, [googleResult, hasGoogleResult, setSearchParams])
}
