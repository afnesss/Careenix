import { ChevronDown } from 'lucide-react'
import { useEffect, useId, useRef, useState, type ReactNode, type TransitionEvent } from 'react'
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
  const sectionRef = useRef<HTMLElement>(null)
  const shouldScrollRef = useRef(false)

  function scrollToSection(behavior: ScrollBehavior) {
    shouldScrollRef.current = false
    sectionRef.current?.scrollIntoView({ behavior, block: 'nearest' })
  }

  useEffect(() => {
    if (!isOpen || !shouldScrollRef.current) return
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) scrollToSection('auto')
  }, [isOpen])

  function handleTransitionEnd(event: TransitionEvent<HTMLDivElement>) {
    if (event.target !== event.currentTarget || event.propertyName !== 'grid-template-rows') return
    if (isOpen && shouldScrollRef.current) scrollToSection('smooth')
  }

  function toggle() {
    shouldScrollRef.current = !isOpen
    setIsOpen((open) => !open)
  }

  return (
    <section ref={sectionRef} className="group">
      <div className="relative flex items-center gap-3 pt-4 pb-3">
        <h3 className="flex-1">
          <button
            type="button"
            aria-expanded={isOpen}
            aria-controls={contentId}
            onClick={toggle}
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

      <div
        id={contentId}
        inert={!isOpen}
        onTransitionEnd={handleTransitionEnd}
        className={cn(
          'grid transition-[grid-template-rows,opacity] duration-200 ease-out motion-reduce:transition-none',
          isOpen ? 'grid-rows-[1fr] opacity-100' : 'grid-rows-[0fr] opacity-0',
        )}
      >
        <div className="-mx-1 -mb-1 overflow-hidden px-1 pb-1">
          <div className="flex flex-col gap-4 pb-4 group-last:pb-0">{children}</div>
        </div>
      </div>
    </section>
  )
}

export { FilterSection }
