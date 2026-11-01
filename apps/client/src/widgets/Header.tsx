import { Menu, X } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router'

import { useAuthDialog } from '@/features/auth/hooks/useAuthDialog'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { Container } from '@/shared/ui/container'
import { LanguageSwitcher } from './LanguageSwitcher'
import { ThemeToggle } from './ThemeToggle'

const navLinkClasses = cn(
  'rounded-lg text-sm text-text-body transition-colors duration-150',
  'outline-none focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:underline-gold-ink',
  'motion-reduce:transition-none',
  ' hover:text-soft-ink active:text-soft-ink',
)

const NAV_LINKS = [
  { labelKey: 'header.nav.features', href: '#features' },
  { labelKey: 'header.nav.howItHelps', href: '#how-it-helps' },
  { labelKey: 'header.nav.components', href: '/ui-preview' },
  { labelKey: 'header.nav.search', href: '/dashboard' },
  { labelKey: 'header.nav.redesign', href: '/search-redesign' },
]

const logoClasses = cn(
  'rounded-lg text-lg font-semibold tracking-tight text-text-body',
  'outline-none focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-gold-ink',
)

function Header({ minimal = false }: { minimal?: boolean }) {
  const [isMenuOpen, setIsMenuOpen] = useState(false)
  const { t } = useTranslation()
  const { openAuth } = useAuthDialog()

  return (
    <>
      <header className="fixed inset-x-0 top-0 z-50 border-b border-border-ui bg-chrome/90 backdrop-blur">
        <Container>
          <div className="flex h-14 items-center justify-between gap-3">
            {minimal ? (
              <Link to="/" className={logoClasses}>
                Careenix
              </Link>
            ) : (
              <a href="#main" className={logoClasses}>
                Careenix
              </a>
            )}

            {!minimal && (
              <nav aria-label={t('header.sectionNav')} className="hidden items-center gap-8 md:flex">
                {NAV_LINKS.map((link) => (
                  <a key={link.href} href={link.href} className={navLinkClasses}>
                    {t(link.labelKey)}
                  </a>
                ))}
              </nav>
            )}

            <div className="flex items-center gap-2">
              <LanguageSwitcher className={minimal ? undefined : 'hidden sm:inline-flex'} />
              <ThemeToggle />

              {!minimal && (
                <>
                  <span aria-hidden="true" className="mx-1 hidden h-5 w-px bg-border-ui md:block" />

                  <div className="hidden items-center gap-2 md:flex">
                    <Button variant="ghost" size="sm" onClick={() => openAuth('login')}>
                      {t('common.logIn')}
                    </Button>
                    <Button size="sm" onClick={() => openAuth('register')}>
                      {t('common.getStarted')}
                    </Button>
                  </div>

                  <Button
                    type="button"
                    variant="ghost"
                    size="icon-sm"
                    icon={isMenuOpen ? X : Menu}
                    className="md:hidden"
                    aria-label={isMenuOpen ? t('header.closeMenu') : t('header.openMenu')}
                    aria-expanded={isMenuOpen}
                    aria-controls="header-menu"
                    onClick={() => setIsMenuOpen((open) => !open)}
                  />
                </>
              )}
            </div>
          </div>
        </Container>

        {!minimal && (
          <div
            id="header-menu"
            aria-hidden={!isMenuOpen}
            className={cn(
              'grid transition-[grid-template-rows,opacity] duration-300 ease-out md:hidden motion-reduce:transition-none',
              isMenuOpen
                ? 'grid-rows-[1fr] opacity-100'
                : 'pointer-events-none grid-rows-[0fr] opacity-0',
            )}
            onClick={() => setIsMenuOpen(false)}
          >
            <div className="overflow-hidden">
              <div className="border-t border-border-ui bg-chrome shadow-xl">
                <Container className="flex flex-col gap-3 py-4">
                  <nav aria-label={t('header.sectionNav')} className="flex flex-col gap-3">
                    {NAV_LINKS.map((link) => (
                      <a key={link.href} href={link.href} className={navLinkClasses}>
                        {t(link.labelKey)}
                      </a>
                    ))}
                  </nav>

                  {/* <div className="flex items-center justify-between gap-3 border-t border-border-ui pt-3 sm:hidden">
                    <span className="text-sm text-text-muted">{t('language.label')}</span>
                    <LanguageSwitcher />
                  </div> */}
                  <div className='grid grid-cols-2 gap-5'>
                    <Button variant="secondary" size="lg" onClick={() => openAuth('login')}>
                      {t('common.logIn')}
                    </Button>
                    <Button size="lg" onClick={() => openAuth('register')}>
                      {t('common.getStarted')}
                    </Button>
                  </div>
                </Container>
              </div>
            </div>
          </div>
        )}
      </header>

      {!minimal && (
        <button
          type="button"
          aria-label={t('header.closeMenu')}
          tabIndex={isMenuOpen ? 0 : -1}
          className={cn(
            'fixed inset-x-0 top-14 bottom-0 z-40 bg-black/40 transition-opacity duration-300 md:hidden motion-reduce:transition-none',
            isMenuOpen ? 'opacity-100' : 'pointer-events-none opacity-0',
          )}
          onClick={() => setIsMenuOpen(false)}
        />
      )}
    </>
  )
}

export { Header }
