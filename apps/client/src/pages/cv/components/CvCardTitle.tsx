import { Pencil } from 'lucide-react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router'

import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { Tooltip } from '@/shared/ui/tooltip'
import { CvNameForm } from './CvNameForm'

type CvCardTitleProps = {
  id: string
  name: string | null
  displayName: string
  isRenaming: boolean
  onRenamingChange: (isRenaming: boolean) => void
  titleClassName?: string
}

function CvCardTitle({
  id,
  name,
  displayName,
  isRenaming,
  onRenamingChange,
  titleClassName,
}: CvCardTitleProps) {
  const { t } = useTranslation()

  if (isRenaming) {
    return (
      <div className="relative z-10 min-w-0 flex-1">
        <CvNameForm id={id} name={name} onDone={() => onRenamingChange(false)} />
      </div>
    )
  }

  return (
    <div className="flex min-w-0 flex-1 items-center gap-1">
      <h3
        className={cn(
          'font-display min-w-0 truncate text-lg leading-tight font-semibold',
          titleClassName,
        )}
      >
        <Link
          to={`/cv/${id}`}
          className="focus-visible:after:outline-gold-ink outline-none after:absolute after:inset-0 after:rounded-2xl focus-visible:after:outline-2 focus-visible:after:outline-offset-2"
        >
          {displayName}
        </Link>
      </h3>
      <Tooltip content={t('cv.card.renameShort')}>
        <Button
          type="button"
          variant="ghost"
          size="icon-sm"
          aria-label={t('cv.card.rename', { name: displayName })}
          className="text-accent hover:text-accent hover:bg-accent/5 relative z-10 hidden shrink-0 sm:inline-flex"
          onClick={() => onRenamingChange(true)}
        >
          <Pencil aria-hidden="true" className="size-3.5" />
        </Button>
      </Tooltip>
    </div>
  )
}

export { CvCardTitle }
