import { Features } from '@/components/home/Features'
import { FinalCta } from '@/components/home/FinalCta'
import { Hero } from '@/components/home/Hero'
import { HowItHelps } from '@/components/home/HowItHelps'
import { Footer } from '@/components/layout/Footer'
import { Header } from '@/components/layout/Header'

const HomePage = () => {
  return (
    <div className="flex min-h-dvh flex-col bg-bg text-text-body">
      <Header />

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
