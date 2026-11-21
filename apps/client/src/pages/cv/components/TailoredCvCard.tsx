import { Copy, Download, Eye, FileCheck, Pencil, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'

import { useDuplicateCv, useSetCvAsBase } from '@/features/cv/cv'
import type { OptimizedCvSummary } from '@/features/cv/types'
import { CompanyAvatar } from '@/features/vacancies/components'
import { Button } from '@/shared/ui/button'
import { Tooltip } from '@/shared/ui/tooltip'
import { CvCardMenu, MenuItem, MenuSeparator } from './CvCardMenu'
import { CvCardTitle } from './CvCardTitle'
import { FullPreviewDialog } from './FullPreviewDialog'

type TailoredCvCardProps = {
  cv: OptimizedCvSummary
  displayName: string
  meta: string
  onDelete: () => void
}

function TailoredCvCard({ cv, displayName, meta, onDelete }: TailoredCvCardProps) {
  const { t } = useTranslation()
  const [isPreviewOpen, setIsPreviewOpen] = useState(false)
  const [isRenaming, setIsRenaming] = useState(false)
  const { mutate: duplicateCv } = useDuplicateCv()
  const { mutate: setCvAsBase } = useSetCvAsBase()

  const vacancy = [cv.vacancyTitle, cv.company].filter(Boolean).join(' · ')

  return (
    <article className="bg-surface border-border-ui relative flex flex-col gap-4 rounded-2xl border p-4 shadow-md">
      <span
        aria-hidden="true"
        className="bg-gold absolute top-6 -left-1.5 size-3 rounded-full"
      />
      <span
        aria-hidden="true"
        className="bg-border-ui absolute top-7.5 right-full -z-10 h-px w-5"
      />

      <div className="flex flex-col gap-2">
        <div className="flex items-start gap-3">
          <CvCardTitle
            id={cv.id}
            name={cv.name}
            displayName={displayName}
            isRenaming={isRenaming}
            onRenamingChange={setIsRenaming}
            titleClassName="max-sm:whitespace-normal wrap-break-word"
          />
          <CvCardMenu displayName={displayName} className="relative z-10 -mt-1 -mr-1">
            <MenuItem
              icon={Pencil}
              label={t('cv.card.renameShort')}
              onSelect={() => setIsRenaming(true)}
            />
            <MenuItem
              icon={FileCheck}
              label={t('cv.card.setAsBase')}
              onSelect={() => setCvAsBase(cv.id)}
            />
            <MenuItem
              icon={Copy}
              label={t('cv.card.duplicateShort')}
              onSelect={() => duplicateCv(cv.id)}
            />
            <MenuSeparator />
            <MenuItem icon={Trash2} label={t('cv.card.deleteShort')} onSelect={onDelete} danger />
          </CvCardMenu>
        </div>

        <div className="text-text-muted flex min-w-0 items-start gap-2 text-sm">
          <CompanyAvatar
            company={cv.company}
            logoUrl={cv.companyLogoUrl}
            className="size-6 rounded-md"
            labelClassName="text-xs"
          />
          <span className="min-w-0 wrap-break-word">
            {vacancy || t('cv.card.vacancyRemoved')}
          </span>
        </div>
      </div>

      <div className="flex items-center justify-between gap-3">
        <div className="flex flex-col items-start gap-1">
          <span className="text-text-muted text-sm">{meta}</span>
          {cv.vacancyUrl && (
            <Button variant="underlined" size="xs" asChild className="relative z-10 text-xs">
              <a href={cv.vacancyUrl} target="_blank" rel="noreferrer">
                {t('cv.card.openVacancy')}
              </a>
            </Button>
          )}
        </div>
        <div className="relative z-10 flex shrink-0 gap-2">
          <Tooltip content={t('cv.card.previewShort')}>
            <Button
              type="button"
              variant="secondary"
              size="icon"
              icon={Eye}
              aria-label={t('cv.card.preview', { name: displayName })}
              onClick={() => setIsPreviewOpen(true)}
            />
          </Tooltip>
          <Button type="button" icon={Download} disabled>
            {t('cv.card.downloadShort')}
          </Button>
        </div>
      </div>

      <FullPreviewDialog
        cv={{ name: cv.name, personal: cv.personal, content: cv.content, templateId: cv.templateId }}
        open={isPreviewOpen}
        onOpenChange={setIsPreviewOpen}
      />
    </article>
  )
}

export { TailoredCvCard }
