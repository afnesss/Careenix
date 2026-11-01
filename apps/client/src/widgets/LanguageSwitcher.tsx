import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'

const LANGUAGES = [
  { code: 'cs', label: 'CS', name: 'Čeština' },
  { code: 'en', label: 'EN', name: 'English' },
] as const

function LanguageSwitcher({ className }: { className?: string }) {
  const { t, i18n } = useTranslation()

  return (
    <div
      role="group"
      aria-label={t('language.label')}
      className={cn(
        'inline-flex h-8 items-center gap-0.5 rounded-xl border border-border-ui bg-bg p-0.5',
        className,
      )}
    >
      {LANGUAGES.map((language) => {
        const isActive = language.code === i18n.resolvedLanguage

        return (
          <button
            key={language.code}
            type="button"
            lang={language.code}
            aria-pressed={isActive}
            title={language.name}
            onClick={() => i18n.changeLanguage(language.code)}
            className={cn(
              'inline-flex h-full items-center rounded-lg px-2.5 text-sm font-medium transition-colors duration-150',
              'outline-none focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-gold-ink',
              'motion-reduce:transition-none hover:cursor-pointer',
              isActive
                ? 'bg-gold/10 text-gold-ink'
                : 'text-text-muted hover:bg-surface-tint hover:text-text-body ',
            )}
          >
            {language.label}
            <span className="sr-only"> — {language.name}</span>
          </button>
        )
      })}
    </div>
  )
}

export { LanguageSwitcher }
