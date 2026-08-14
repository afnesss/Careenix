import { Features } from '@/components/home/Features'
import { FinalCta } from '@/components/home/FinalCta'
import { Hero } from '@/components/home/Hero'
import { HowItHelps } from '@/components/home/HowItHelps'
import { Footer } from '@/components/layout/Footer'
import { Header } from '@/components/layout/Header'

const HomePage = () => {
  return (
    <div className="flex min-h-dvh flex-col bg-bg text-text-body">
      {/* <a
        href="#main"
        className="sr-only rounded-lg bg-gold px-4 py-2 text-sm font-medium text-on-gold focus:not-sr-only focus:absolute focus:top-3 focus:left-3 focus:z-60"
      >
        Skip to content
      </a> */}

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
