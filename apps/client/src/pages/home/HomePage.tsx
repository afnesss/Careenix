import { Features } from './sections/Features'
import { FinalCta } from './sections/FinalCta'
import { Hero } from './sections/Hero'
import { HowItHelps } from './sections/HowItHelps'
import { Footer } from '@/widgets/Footer'
import { Header } from '@/widgets/Header'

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
