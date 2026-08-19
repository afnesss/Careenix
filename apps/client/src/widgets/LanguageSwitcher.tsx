import { cn } from '@/shared/lib/cn'

/* Czech and English are the launch locales. UI-only for now: the control is
   controlled by the header and does not translate anything yet. */
const LANGUAGES = [
  { code: 'cs', label: 'CS', name: 'Čeština' },
  { code: 'en', label: 'EN', name: 'English' },
] as const

export type LanguageCode = (typeof LANGUAGES)[number]['code']

function LanguageSwitcher({
  value,
  onChange,
  className,
}: {
  value: LanguageCode
  onChange: (code: LanguageCode) => void
  className?: string
}) {
  return (
    <div
      role="group"
      aria-label="Language"
      className={cn(
        'inline-flex h-8 items-center gap-0.5 rounded-xl border border-border-ui bg-bg p-0.5',
        className,
      )}
    >
      {LANGUAGES.map((language) => {
        const isActive = language.code === value

        return (
          <button
            key={language.code}
            type="button"
            lang={language.code}
            aria-pressed={isActive}
            title={language.name}
            onClick={() => onChange(language.code)}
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
