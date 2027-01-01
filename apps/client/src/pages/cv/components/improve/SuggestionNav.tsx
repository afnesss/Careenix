import { ChevronLeft, ChevronRight } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Button } from '@/shared/ui/button'

type SuggestionNavProps = {
  position: number
  count: number
  where: string
  onPrevious: () => void
  onNext: () => void
}

function SuggestionNav({ position, count, where, onPrevious, onNext }: SuggestionNavProps) {
  const { t } = useTranslation()

  return (
    <div className="flex items-center justify-between gap-2">
      <Button
        variant="ghost"
        size="icon-sm"
        icon={ChevronLeft}
        disabled={count < 2}
        aria-label={t('cvImprove.bar.previous')}
        onClick={onPrevious}
      />
      <div className="flex min-w-0 flex-col items-center text-center">
        <span className="text-sm font-semibold">
          {t('cvImprove.bar.position', { position, count })}
        </span>
        <span className="text-text-muted max-w-full truncate text-xs">{where}</span>
      </div>
      <Button
        variant="ghost"
        size="icon-sm"
        icon={ChevronRight}
        disabled={count < 2}
        aria-label={t('cvImprove.bar.next')}
        onClick={onNext}
      />
    </div>
  )
}

export { SuggestionNav }
