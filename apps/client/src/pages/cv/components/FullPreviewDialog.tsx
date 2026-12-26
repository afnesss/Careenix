import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { Dialog, DialogContent, DialogTitle } from '@/shared/ui/dialog'
import { CvPreview } from './CvPreview'

const A4_FIT_WIDTH = 'min(100vw - 4rem, (100dvh - 4rem) * 210 / 297)'

function FullPreviewDialog({
  cv,
  open,
  onOpenChange,
}: {
  cv: Cv
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const { t } = useTranslation()

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent
        aria-describedby={undefined}
        wrapperClassName="sm:p-8"
        className="w-auto max-w-none rounded-none border-0 bg-transparent p-0 shadow-none sm:p-0"
        closeClassName="top-3 right-3 text-neutral-500 hover:bg-neutral-100 hover:text-neutral-900 active:bg-neutral-100 active:text-neutral-900"
      >
        <DialogTitle className="sr-only">{t('cv.editor.fullPreview')}</DialogTitle>
        <div style={{ width: A4_FIT_WIDTH }}>
          <CvPreview cv={cv} fitPage />
        </div>
      </DialogContent>
    </Dialog>
  )
}

export { FullPreviewDialog }
