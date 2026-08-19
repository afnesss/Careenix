import { Mail } from 'lucide-react'

import { cn } from '@/shared/lib/cn'
import { Container } from '@/shared/ui/container'

const linkClasses = cn(
  'rounded-lg text-sm text-text-muted transition-colors duration-150 hover:text-text-body',
  'outline-none focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-gold-ink',
  'motion-reduce:transition-none',
)

function Footer() {
  return (
    <footer className="border-t border-border-ui bg-chrome">
      <Container className="py-10">
        <div className="flex flex-col gap-8 md:flex-row md:items-start md:justify-between">
          <div className="max-w-sm">
            <p className="text-lg font-semibold tracking-tight">Careenix</p>
            <p className="mt-2 text-sm text-text-muted">
              An AI job-search assistant for the Czech IT market. Vacancies from several sources,
              ranked against your CV.
            </p>
          </div>

          <div className="flex flex-col gap-8 sm:flex-row sm:gap-16">
            <div>
              <h2 className="text-sm font-semibold text-text-body">Contact</h2>
              <ul className="mt-3 space-y-2">
                <li>
                  <a href="mailto:hello@careenix.com" className={cn(linkClasses, 'inline-flex items-center gap-2')}>
                    <Mail aria-hidden="true" className="size-4" />
                    support@careenix.com
                  </a>
                </li>
              </ul>
            </div>

            <div>
              <h2 className="text-sm font-semibold text-text-body">Legal</h2>
              <ul className="mt-3 space-y-2">
                <li>
                  <button type="button" className={linkClasses}>
                    Privacy policy
                  </button>
                </li>
                <li>
                  <button type="button" className={linkClasses}>
                    GDPR
                  </button>
                </li>
              </ul>
            </div>
          </div>
        </div>

        <div className="mt-4 border-t border-border-ui pt-6">
          <p className="text-sm text-text-muted">
            © {new Date().getFullYear()} Careenix. All rights reserved.
          </p>
        </div>
      </Container>
    </footer>
  )
}

export { Footer }
