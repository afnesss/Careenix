import { ChevronDown } from 'lucide-react'
import { useId, useState, type ReactNode } from 'react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'

type FilterSectionProps = {
  title: string
  count?: number
  badge?: ReactNode
  action?: ReactNode
  defaultOpen?: boolean
  children: ReactNode
}

function FilterSection({ title, count = 0, badge, action, defaultOpen = true, children }: FilterSectionProps) {
  const { t } = useTranslation()
  const [isOpen, setIsOpen] = useState(defaultOpen)
  const contentId = useId()

  return (
    <section className="py-4 first:pt-0 last:pb-0">
      <div className="relative flex items-center gap-3">
        <h3 className="flex-1">
          <button
            type="button"
            aria-expanded={isOpen}
            aria-controls={contentId}
            onClick={() => setIsOpen((open) => !open)}
            className={cn(
              'flex w-full cursor-pointer items-center gap-2 rounded-lg py-1 text-left after:absolute after:inset-0',
              'text-sm font-semibold text-text-body transition-colors duration-150 hover:text-soft-ink',
              'outline-none focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-gold-ink',
            )}
          >
            {title}
            {badge !== undefined ? (
              <span className="flex h-5 shrink-0 items-center rounded-full bg-soft px-2 text-xs font-medium text-soft-ink tabular-nums">
                {badge}
              </span>
            ) : (
              count > 0 && (
                <span className="grid size-5 shrink-0 place-items-center rounded-full bg-soft text-xs font-medium text-soft-ink tabular-nums ">
                  {count}
                  <span className="sr-only"> {t('search.panel.selected')}</span>
                </span>
              )
            )}
          </button>
        </h3>
        {action && <div className="relative z-10">{action}</div>}
        <ChevronDown
          aria-hidden="true"
          className={cn(
            'pointer-events-none size-4 shrink-0 text-text-muted transition-[rotate] duration-200 motion-reduce:transition-none',
            isOpen && 'rotate-180',
          )}
        />
      </div>

      <div id={contentId} hidden={!isOpen} className="mt-3 flex flex-col gap-4">
        {children}
      </div>
    </section>
  )
}

export { FilterSection }
