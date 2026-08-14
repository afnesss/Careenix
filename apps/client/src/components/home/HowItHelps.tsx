import { FileUp, Search, SlidersHorizontal, ClipboardList, type LucideIcon } from 'lucide-react'

import { Container } from '@/components/layout/Container'
import { SectionHeading } from './SectionHeading'

const STEPS: { icon: LucideIcon; title: string; description: string }[] = [
    {
    icon: SlidersHorizontal,
    title: 'Set your preferences',
    description: 'Titles, locations, remote and employment type, salary floor, technologies.',
  },
  {
    icon: FileUp,
    title: 'Add your CV',
    description: 'PDF or DOCX is parsed into a structured profile you can edit.',
  },
  {
    icon: Search,
    title: 'Run one search',
    description: 'Every connected source is filtered and ranked in a single run.',
  },
  {
    icon: ClipboardList,
    title: 'Compare and apply',
    description: 'Open the analysis, tailor your CV, then track the application status.',
  },
]

function HowItHelps() {
  return (
    <section
      id="how-it-helps"
      aria-labelledby="how-it-helps-heading"
      className="-scroll-mt-10 py-16 sm:py-20 lg:py-24"
    >
      <Container>
        <SectionHeading
          id="how-it-helps-heading"
          eyebrow="How it helps"
          title="The same search, without repeating it five times"
          description="Vacancies are spread across boards, aggregators and feeds. Checking each one, re-running the same filters and keeping track of what you already looked at is the part that takes the time — not the applying. Careenix turns it into four steps."
        />

        <ol className="mt-12 grid gap-6 sm:grid-cols-2 lg:grid-cols-4 lg:gap-8">
          {STEPS.map((step, index) => (
            <li key={step.title} className="relative">
              {/* Connector between step markers, wide screens only. */}
              {index < STEPS.length - 1 && (
                <span
                  aria-hidden="true"
                  className="absolute top-5 -right-8 left-14 hidden border-t border-dashed border-border-ui lg:block"
                />
              )}
              <span className="mb-4 flex size-10 items-center justify-center rounded-full bg-gold text-on-gold shadow-md">
                {index + 1}
              </span>
              <h3 className="mt-1 text-base font-semibold">{step.title}</h3>
              <p className="mt-2 text-sm text-text-muted">{step.description}</p>
            </li>
          ))}
        </ol>
      </Container>
    </section>
  )
}

export { HowItHelps }
