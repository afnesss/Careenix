import {
  FileText,
  Layers,
  ListChecks,
  MessageSquareText,
  Sparkles,
  Wand2,
  type LucideIcon,
} from 'lucide-react'

import { Container } from '@/components/layout/Container'
import { SectionHeading } from './SectionHeading'

const FEATURES: { icon: LucideIcon; title: string; description: string }[] = [
  {
    icon: Layers,
    title: 'One shared vacancy pool',
    description: 'Every board in one database. Duplicates merged, apply links kept.',
  },
  {
    icon: Sparkles,
    title: 'AI ranking with reasons',
    description: 'Scored against your CV and preferences, each with a one-line reason.',
  },
  {
    icon: FileText,
    title: 'CV parsed into structure',
    description: 'PDF or DOCX becomes an editable profile. Every edit is a new version.',
  },
  {
    icon: Wand2,
    title: 'Tailor a CV to a vacancy',
    description: 'Line-level suggestions with score impact. Accept or reject each one.',
  },
  {
    icon: MessageSquareText,
    title: 'Interest messages',
    description: 'A personalised message per vacancy, in your language, editable.',
  },
  {
    icon: ListChecks,
    title: 'Application dashboard',
    description: 'Saved, viewed and applied jobs in one view, with status and expiry flags.',
  },
]

function Features() {
  return (
    <section
      id="features"
      aria-labelledby="features-heading"
      className="-scroll-mt-10 border-y border-border-ui bg-soft py-16 sm:py-20 lg:py-24"
    >
      <Container>
        <SectionHeading
          id="features-heading"
          eyebrow="Features"
          title="Everything the search needs, in one place"
          description="Careenix covers the whole path from finding a vacancy to sending an application."
        />

        <ul className="mt-10 grid gap-4 sm:grid-cols-2 lg:grid-cols-3 lg:gap-6">
          {FEATURES.map((feature) => (
            <li
              key={feature.title}
              className="rounded-2xl bg-surface p-6 shadow-md transition-[transform,box-shadow] duration-200 ease-out  hover:shadow-xl motion-reduce:transition-none motion-reduce:hover:translate-y-0"
            >
              <div className='flex gap-4 items-center'>
              <span className="flex size-8 items-center justify-center rounded-lg bg-gold-ink/20 text-gold-ink">
                <feature.icon aria-hidden="true" className="size-4" />
              </span>
              <h3 className="text-base font-semibold">{feature.title}</h3>
              </div>
              <p className="mt-2 text-sm text-text-muted">{feature.description}</p>
            </li>
          ))}
        </ul>
      </Container>
    </section>
  )
}

export { Features }
