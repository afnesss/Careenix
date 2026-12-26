import { Check } from 'lucide-react'
import { useState, type FormEvent, type KeyboardEvent } from 'react'
import { useTranslation } from 'react-i18next'

import { useRenameCv } from '@/features/cv/cv'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'

type CvNameFormProps = {
  id: string | null
  name: string | null
  className?: string
  onDone: () => void
  onDraftRename?: (name: string | null) => void
}

function CvNameForm({ id, name, className, onDone, onDraftRename }: CvNameFormProps) {
  const { t } = useTranslation()
  const renameCv = useRenameCv()
  const [draft, setDraft] = useState(name ?? '')

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    const next = draft.trim()

    if (next === (name ?? '')) {
      onDone()
      return
    }

    if (id === null) {
      onDraftRename?.(next || null)
      onDone()
      return
    }

    renameCv.mutate({ id, name: next }, { onSuccess: onDone })
  }

  const handleKeyDown = (event: KeyboardEvent<HTMLInputElement>) => {
    if (event.key === 'Escape') onDone()
  }

  const textClasses = cn('font-display text-lg font-semibold tracking-tight', className)

  return (
    <form className="relative z-10 -ml-2 flex min-w-0 items-center gap-1" onSubmit={handleSubmit}>
      <div className="grid min-w-0">
        <span
          aria-hidden="true"
          className={cn(
            'invisible col-start-1 row-start-1 overflow-hidden rounded-lg border px-2 py-0.5 whitespace-pre',
            textClasses,
          )}
        >
          {draft || t('cv.card.namePlaceholder')}
        </span>
        <input
          autoFocus
          value={draft}
          disabled={renameCv.isPending}
          aria-label={t('cv.card.nameLabel')}
          placeholder={t('cv.card.namePlaceholder')}
          onChange={(event) => setDraft(event.target.value)}
          onKeyDown={handleKeyDown}
          className={cn(
            'border-border-ui bg-bg placeholder:text-text-muted/70 focus-visible:border-gold focus-visible:ring-gold/25 col-start-1 row-start-1 w-full min-w-0 rounded-lg border px-2 py-0.5 outline-none placeholder:text-sm placeholder:font-normal focus-visible:ring-3 disabled:opacity-50',
            textClasses,
          )}
        />
      </div>
      <Button
        type="submit"
        variant="ghost"
        size="icon-sm"
        icon={Check}
        loading={renameCv.isPending}
        aria-label={t('cv.card.saveName')}
        title={t('cv.card.saveName')}
        className="text-success hover:bg-success/10 hover:text-success shrink-0"
      />
    </form>
  )
}

export { CvNameForm }
