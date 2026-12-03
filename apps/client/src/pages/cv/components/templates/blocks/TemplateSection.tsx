import type { TFunction } from 'i18next'

import { sectionTitle } from '@/features/cv/lib/preview'
import type { Cv } from '@/features/cv/types'
import { SectionBody } from './SectionBody'

function TemplateSection({
  cv,
  t,
  sectionKey,
  titleClassName,
  compact = false,
}: {
  cv: Cv
  t: TFunction
  sectionKey: string
  titleClassName: string
  compact?: boolean
}) {
  return (
    <section>
      <h3 className={titleClassName}>{sectionTitle(cv.content, sectionKey, t)}</h3>
      <div className="flex flex-col gap-[0.6em] text-[0.8em]">
        <SectionBody cv={cv} t={t} sectionKey={sectionKey} compact={compact} />
      </div>
    </section>
  )
}

export { TemplateSection }
