import { Coins, LogOut, Menu, X } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Link, NavLink, useLocation } from 'react-router'

import { useLogout } from '@/features/auth/session'
import type { AuthUser } from '@/features/auth/types'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { Container } from '@/shared/ui/container'
import { LanguageSwitcher } from './LanguageSwitcher'
import { NavIndicator, useNavIndicator } from './NavIndicator'
import { ThemeToggle } from './ThemeToggle'
import { UserMenu } from './UserMenu'

const APP_LINKS = [
  { to: '/search', labelKey: 'header.nav.search' },
  { to: '/cv', labelKey: 'header.nav.cv' },
]

const logoClasses = cn(
  'rounded-lg text-lg font-semibold tracking-tight text-text-body',
  'outline-none focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-gold-ink',
)

const linkBaseClasses = cn(
  'flex items-center gap-2 rounded-xl px-3 py-1.5 text-sm font-medium transition-colors duration-150',
  'outline-none focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-gold-ink',
  'motion-reduce:transition-none',
)

function navLinkClasses({ isActive }: { isActive: boolean }) {
  return cn(
    linkBaseClasses,
    isActive ? 'text-soft-ink' : 'text-text-body hover:text-soft-ink',
  )
}

function menuLinkClasses({ isActive }: { isActive: boolean }) {
  return cn(
    linkBaseClasses,
    isActive ? 'bg-soft text-soft-ink' : 'text-text-body hover:bg-surface-tint hover:text-soft-ink',
  )
}

function AppNav() {
  const { t } = useTranslation()
  const { pathname } = useLocation()
  const active = APP_LINKS.find(({ to }) => pathname === to || pathname.startsWith(`${to}/`))
  const { position, register } = useNavIndicator(active?.to ?? null)

  return (
    <nav aria-label={t('header.appNav')} className="relative hidden items-center gap-1 md:flex">
      {APP_LINKS.map(({ to, labelKey }) => (
        <NavLink key={to} to={to} ref={register(to)} className={navLinkClasses}>
          {t(labelKey)}
        </NavLink>
      ))}

      <NavIndicator position={position} />
    </nav>
  )
}

function CreditsBadge({ count, className }: { count: number; className?: string }) {
  const { t } = useTranslation()

  return (
    <span
      className={cn(
        'border-border-ui text-text-muted inline-flex h-8 items-center gap-1.5 rounded-xl border px-3 text-sm whitespace-nowrap',
        className,
      )}
    >
      <Coins aria-hidden="true" className="text-gold-ink size-4" />
      {t('header.credits', { count })}
    </span>
  )
}

function AppHeader({ user }: { user: AuthUser }) {
  const [isMenuOpen, setIsMenuOpen] = useState(false)
  const { t } = useTranslation()
  const { mutate: logout, isPending } = useLogout()

  return (
    <>
      <header className="border-border-ui bg-chrome/90 fixed inset-x-0 top-0 z-50 border-b backdrop-blur">
        <Container>
          <div className="flex h-14 items-center gap-3">
            <div className="flex flex-1 items-center">
              <Link to="/" className={logoClasses}>
                Careenix
              </Link>
            </div>

            <AppNav />

            <div className="flex flex-1 items-center justify-end gap-2">
              <ThemeToggle />
              <CreditsBadge count={user.creditBalance} className="hidden md:inline-flex" />
              <UserMenu user={user} className="hidden md:flex" />

              <Button
                type="button"
                variant="ghost"
                size="icon-sm"
                icon={isMenuOpen ? X : Menu}
                className="md:hidden"
                aria-label={isMenuOpen ? t('header.closeMenu') : t('header.openMenu')}
                aria-expanded={isMenuOpen}
                aria-controls="app-header-menu"
                onClick={() => setIsMenuOpen((open) => !open)}
              />
            </div>
          </div>
        </Container>

        <div
          id="app-header-menu"
          aria-hidden={!isMenuOpen}
          className={cn(
            'grid transition-[grid-template-rows,opacity] duration-300 ease-out motion-reduce:transition-none md:hidden',
            isMenuOpen
              ? 'grid-rows-[1fr] opacity-100'
              : 'pointer-events-none grid-rows-[0fr] opacity-0',
          )}
          onClick={() => setIsMenuOpen(false)}
        >
          <div className="overflow-hidden">
            <div className="border-border-ui bg-chrome border-t shadow-xl">
              <Container className="flex flex-col gap-3 py-4">
                <nav aria-label={t('header.appNav')} className="flex flex-col gap-1">
                  {APP_LINKS.map(({ to, labelKey }) => (
                    <NavLink key={to} to={to} className={menuLinkClasses}>
                      {t(labelKey)}
                    </NavLink>
                  ))}
                </nav>

                <div className="border-border-ui flex items-center justify-between gap-3 border-t pt-3">
                  <div className="min-w-0">
                    <p className="truncate text-sm font-semibold">
                      {user.displayName || user.email}
                    </p>
                    <p className="text-text-muted mt-0.5 flex items-center gap-1.5 text-sm">
                      <Coins aria-hidden="true" className="text-gold-ink size-4" />
                      {t('header.credits', { count: user.creditBalance })}
                    </p>
                  </div>
                  <LanguageSwitcher />
                </div>

                <Button
                  variant="secondary"
                  size="lg"
                  icon={LogOut}
                  loading={isPending}
                  onClick={() => logout()}
                >
                  {t('header.logout')}
                </Button>
              </Container>
            </div>
          </div>
        </div>
      </header>

      <button
        type="button"
        aria-label={t('header.closeMenu')}
        tabIndex={isMenuOpen ? 0 : -1}
        className={cn(
          'fixed inset-x-0 top-14 bottom-0 z-40 bg-black/40 transition-opacity duration-300 motion-reduce:transition-none md:hidden',
          isMenuOpen ? 'opacity-100' : 'pointer-events-none opacity-0',
        )}
        onClick={() => setIsMenuOpen(false)}
      />
    </>
  )
}

export { AppHeader }
