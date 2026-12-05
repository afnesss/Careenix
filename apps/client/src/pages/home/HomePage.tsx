import { Features } from './sections/Features'
import { FinalCta } from './sections/FinalCta'
import { Hero } from './sections/Hero'
import { HowItHelps } from './sections/HowItHelps'
import { Footer } from '@/widgets/Footer'
import { useEffect } from 'react'
import { useLocation } from 'react-router'

const HomePage = () => {
  const { hash, key } = useLocation()

  useEffect(() => {
    if (!hash) return
    document.getElementById(hash.slice(1))?.scrollIntoView()
  }, [hash, key])

  return (
    <div className="flex min-h-dvh flex-col bg-bg text-text-body">

      <main id="main" className="flex-1 pt-14">
        <Hero />
        <Features />
        <HowItHelps />
        <FinalCta />
      </main>

      <Footer />
    </div>
  )
}

export default HomePage
