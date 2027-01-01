import { CheckCheck, ChevronDown, ChevronUp, RotateCcw, Sparkles, Undo2 } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'

type ReviewBarProps = {
  position: number
  pendingCount: number
  undoTitle: string | null
  canRevertAll: boolean
  onPrevious: () => void
  onNext: () => void
  onUndo: () => void
  onRevertAll: () => void
  onAcceptAll: () => void
  onStartOver: () => void
  className?: string
}

function ReviewBar({
  position,
  pendingCount,
  undoTitle,
  canRevertAll,
  onPrevious,
  onNext,
  onUndo,
  onRevertAll,
  onAcceptAll,
  onStartOver,
  className,
}: ReviewBarProps) {
  const { t } = useTranslation()
  const allReviewed = pendingCount === 0

  return (
    <div
      data-keep-selection
      className={cn(
        'border-border-ui bg-surface flex flex-wrap items-center gap-2 rounded-2xl border py-2 pr-2 pl-4 lg:px-3',
        className,
      )}
    >
      <div className="flex min-w-0 flex-1 items-center gap-2 lg:flex-none">
        <span className="bg-accent/15 text-accent hidden size-7 shrink-0 items-center justify-center rounded-lg lg:flex">
          <Sparkles aria-hidden="true" className="size-4" />
        </span>
        <span className="text-sm font-medium whitespace-nowrap" aria-live="polite">
          {allReviewed
            ? t('cvImprove.bar.allReviewed')
            : position
              ? t('cvImprove.bar.position', { position, count: pendingCount })
              : t('cvImprove.bar.toReview', { count: pendingCount })}
        </span>
        {allReviewed ? (
          <Button variant="ghost" size="sm" className="text-accent" onClick={onStartOver}>
            {t('cvImprove.bar.startOver')}
          </Button>
        ) : (
          <>
            <Button
              variant="ghost"
              size="icon-sm"
              className="max-lg:hidden"
              aria-label={t('cvImprove.bar.previous')}
              onClick={onPrevious}
            >
              <ChevronUp />
            </Button>
            <Button
              variant="ghost"
              size="icon-sm"
              className="max-lg:hidden"
              aria-label={t('cvImprove.bar.next')}
              onClick={onNext}
            >
              <ChevronDown />
            </Button>
          </>
        )}
      </div>
      <Button
        variant="ghost"
        size="sm"
        icon={Undo2}
        className="lg:ml-auto"
        disabled={!undoTitle}
        title={undoTitle ?? t('cvImprove.undo.nothing')}
        onClick={onUndo}
      >
        <span className="max-lg:sr-only">{t('cvImprove.bar.undo')}</span>
      </Button>
      <div className="flex gap-2 max-lg:basis-full">
        <Button
          variant="secondary"
          size="sm"
          icon={RotateCcw}
          className="max-lg:flex-1"
          disabled={!canRevertAll}
          onClick={onRevertAll}
        >
          {t('cvImprove.bar.revertAll')}
        </Button>
        <Button
          size="sm"
          icon={CheckCheck}
          className="max-lg:flex-1"
          disabled={allReviewed}
          onClick={onAcceptAll}
        >
          {t('cvImprove.bar.acceptAll')}
        </Button>
      </div>
    </div>
  )
}

export { ReviewBar }
