import { useTranslation } from 'react-i18next'

import { getPreviewSections } from '@/features/cv/lib/preview'
import type { Cv } from '@/features/cv/types'
import { cn } from '@/shared/lib/cn'
import { CvTemplate } from './templates'

function CvPreview({
  cv,
  readable = false,
}: {
  cv: Cv
  fitPage?: boolean
  readable?: boolean
}) {
  const { i18n, t: uiT } = useTranslation()
  const t = i18n.getFixedT(cv.content.language || i18n.resolvedLanguage || 'en')

  return (
    <div className="@container w-full">
      <article
        style={{ fontSize: readable ? 'max(2.1cqw, 15px)' : '2.1cqw' }}//container query width cqw
        className={cn(
          'flex aspect-210/297 w-full flex-col rounded-sm bg-white leading-snug text-neutral-900 shadow-md',
          !readable && 'overflow-y-auto',
        )}
      >
        <CvTemplate
          cv={cv}
          t={t}
          sections={getPreviewSections(cv.content)}
          name={cv.personal.fullName || uiT('cv.editor.fields.fullName')}
        />
      </article>
    </div>
  )
}

export { CvPreview }
