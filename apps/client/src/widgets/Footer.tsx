import { Mail } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { Container } from '@/shared/ui/container'

const linkClasses = cn(
  'rounded-lg text-sm text-text-muted transition-colors duration-150 hover:text-text-body',
  'outline-none focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-gold-ink',
  'motion-reduce:transition-none',
)

function Footer() {
  const { t } = useTranslation()

  return (
    <footer className="border-t border-border-ui bg-chrome">
      <Container className="py-10">
        <div className="flex flex-col gap-8 md:flex-row md:items-start md:justify-between">
          <div className="max-w-sm">
            <p className="text-lg font-semibold tracking-tight">Careenix</p>
            <p className="mt-2 text-sm text-text-muted">{t('footer.tagline')}</p>
          </div>

          <div className="flex flex-col gap-8 sm:flex-row sm:gap-16">
            <div>
              <h2 className="text-sm font-semibold text-text-body">{t('footer.contact')}</h2>
              <ul className="mt-3 space-y-2">
                <li>
                  <a href="mailto:support@careenix.com" className={cn(linkClasses, 'inline-flex items-center gap-2')}>
                    <Mail aria-hidden="true" className="size-4" />
                    support@careenix.com
                  </a>
                </li>
              </ul>
            </div>

            <div>
              <h2 className="text-sm font-semibold text-text-body">{t('footer.legal')}</h2>
              <ul className="mt-3 space-y-2">
                <li>
                  <button type="button" className={linkClasses}>
                    {t('footer.privacy')}
                  </button>
                </li>
                <li>
                  <button type="button" className={linkClasses}>
                    {t('footer.gdpr')}
                  </button>
                </li>
              </ul>
            </div>
          </div>
        </div>

        <div className="mt-4 border-t border-border-ui pt-6">
          <p className="text-sm text-text-muted">
            {t('footer.rights', { year: new Date().getFullYear() })}
          </p>
        </div>
      </Container>
    </footer>
  )
}

export { Footer }
