import { Coins, LogOut } from 'lucide-react'
import { DropdownMenu } from 'radix-ui'
import { useTranslation } from 'react-i18next'

import { useLogout } from '@/features/auth/session'
import type { AuthUser } from '@/features/auth/types'
import { cn } from '@/shared/lib/cn'
import { LanguageSwitcher } from './LanguageSwitcher'

function getInitials(user: AuthUser) {
  const source = user.displayName?.trim() || user.email
  const words = source.split(/[\s@._-]+/).filter(Boolean)

  return words
    .slice(0, 2)
    .map((word) => word[0])
    .join('')
    .toUpperCase()
}

function UserMenu({ user, className }: { user: AuthUser; className?: string }) {
  const { t } = useTranslation()
  const { mutate: logout, isPending } = useLogout()

  return (
    <DropdownMenu.Root>
      <DropdownMenu.Trigger asChild>
        <button
          type="button"
          aria-label={t('header.accountMenu')}
          className={cn(
            'bg-soft text-soft-ink flex size-9 shrink-0 cursor-pointer items-center justify-center rounded-full text-sm font-semibold',
            'transition-transform duration-150 ease-out hover:scale-105 active:scale-95 motion-reduce:transition-none',
            'focus-visible:outline-gold-ink outline-none focus-visible:outline-2 focus-visible:outline-offset-2',
            className,
          )}
        >
          {getInitials(user)}
        </button>
      </DropdownMenu.Trigger>

      <DropdownMenu.Portal>
        <DropdownMenu.Content
          align="end"
          sideOffset={8}
          className={cn(
            'border-border-ui bg-surface text-text-body z-50 w-64 rounded-2xl border p-1.5 shadow-xl duration-150 outline-none',
            'data-[state=open]:animate-in data-[state=open]:fade-in-0 data-[state=open]:zoom-in-95',
            'data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=closed]:zoom-out-95',
          )}
        >
          <div className="px-3 py-2.5">
            <p className="truncate font-semibold">{user.displayName || user.email}</p>
            {user.displayName && <p className="text-text-muted truncate text-sm">{user.email}</p>}
            <p className="text-text-muted mt-2 flex items-center gap-1.5 text-sm">
              <Coins aria-hidden="true" className="text-gold-ink size-4" />
              {t('header.credits', { count: user.creditBalance })}
            </p>
          </div>

          <DropdownMenu.Separator className="bg-border-ui my-1 h-px" />

          <div className="flex items-center justify-between gap-3 px-3 py-1.5">
            <span className="text-sm">{t('language.label')}</span>
            <LanguageSwitcher />
          </div>

          <DropdownMenu.Separator className="bg-border-ui my-1 h-px" />

          <DropdownMenu.Item
            disabled={isPending}
            onSelect={() => logout()}
            className="data-highlighted:bg-surface-tint flex cursor-pointer items-center gap-2 rounded-xl px-3 py-2 text-sm outline-none select-none data-disabled:opacity-50"
          >
            <LogOut aria-hidden="true" className="text-text-muted size-4" />
            {t('header.logout')}
          </DropdownMenu.Item>
        </DropdownMenu.Content>
      </DropdownMenu.Portal>
    </DropdownMenu.Root>
  )
}

export { UserMenu }
