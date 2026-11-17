import { Copy, Download, Eye, Pencil, Trash2 } from 'lucide-react'
import { useState, type ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router'

import type { CvPreviewData } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { Tooltip } from '@/shared/ui/tooltip'
import { CvCardMenu } from './CvCardMenu'
import { CvNameForm } from './CvNameForm'
import { CvPreview } from './CvPreview'
import { FullPreviewDialog } from './FullPreviewDialog'

type CvCardProps = {
  id: string
  name: string | null
  displayName: string
  preview: CvPreviewData
  accent?: boolean
  onDelete: () => void
  children: ReactNode
}

function CvCard({
  id,
  name,
  displayName,
  preview,
  accent = false,
  onDelete,
  children,
}: CvCardProps) {
  const { t } = useTranslation()
  const [isPreviewOpen, setIsPreviewOpen] = useState(false)
  const [isRenaming, setIsRenaming] = useState(false)

  const cv = { name, ...preview }

  return (
    <article
      className={cn(
        'bg-surface border-border-ui relative flex flex-col overflow-hidden rounded-2xl border group shadow-md',
        accent && 'border-gold/40',
      )}
    >
      <div className="relative">
        <div
          inert
          aria-hidden="true"
          className="bg-soft border-border-ui relative h-48 overflow-hidden border-b"
        >
          <span className="bg-surface-tint absolute top-8 left-1/2 h-full w-[60%] translate-x-[-42%] rotate-3 rounded-sm shadow-md transition duration-300 ease-out group-hover:-translate-y-1 group-hover:rotate-5 motion-reduce:transition-none" />
          <div className="relative mx-auto mt-6 w-[60%] transition duration-300 ease-out group-hover:-translate-y-2 motion-reduce:transition-none">
            <CvPreview cv={cv} />
          </div>
        </div>

        <Tooltip content={t('cv.card.previewShort')}>
          <Button
            type="button"
            variant="secondary"
            size="icon-sm"
            icon={Eye}
            aria-label={t('cv.card.preview', { name: displayName })}
            className="absolute top-3 right-3 z-10 border-transparent"
            onClick={() => setIsPreviewOpen(true)}
          />
        </Tooltip>
      </div>

      <div className="flex flex-col gap-3 p-4">
        <div className="flex items-start gap-3">
          {isRenaming ? (
            <div className="min-w-0 flex-1">
              <CvNameForm id={id} name={name} onDone={() => setIsRenaming(false)} />
            </div>
          ) : (
            <div className="flex min-w-0 flex-1 items-center gap-1 pt-1">
              <h3 className="font-display min-w-0 truncate text-lg leading-tight font-semibold">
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
                  className="text-accent hover:text-accent hover:bg-accent/5 relative z-10 hidden size-6 shrink-0 sm:inline-flex"
                  onClick={() => setIsRenaming(true)}
                >
                  <Pencil aria-hidden="true" className="size-3.5" />
                </Button>
              </Tooltip>
            </div>
          )}

          <div className="relative z-10 -mt-1 -mr-1 flex shrink-0 gap-0.5">
            <Tooltip content={t('cv.card.duplicateShort')}>
              <Button
                type="button"
                variant="ghost"
                size="icon-sm"
                icon={Copy}
                aria-label={t('cv.card.duplicate', { name: displayName })}
                className=" hidden sm:inline-flex"
              />
            </Tooltip>
            <Tooltip content={t('cv.card.downloadShort')}>
              <Button
                type="button"
                variant="ghost"
                size="icon-sm"
                icon={Download}
                aria-label={t('cv.card.download', { name: displayName })}
                className=" hidden sm:inline-flex"
              />
            </Tooltip>
            <Tooltip content={t('cv.card.deleteShort')}>
              <Button
                type="button"
                variant="ghost"
                size="icon-sm"
                icon={Trash2}
                aria-label={t('cv.card.delete', { name: displayName })}
                className="text-error hover:text-error hover:bg-error/5 hidden sm:inline-flex"
                onClick={onDelete}
              />
            </Tooltip>
            <CvCardMenu
              displayName={displayName}
              onRename={() => setIsRenaming(true)}
              onDelete={onDelete}
              className="sm:hidden"
            />
          </div>
        </div>

        {children}
      </div>

      <FullPreviewDialog cv={cv} open={isPreviewOpen} onOpenChange={setIsPreviewOpen} />
    </article>
  )
}

export { CvCard }
