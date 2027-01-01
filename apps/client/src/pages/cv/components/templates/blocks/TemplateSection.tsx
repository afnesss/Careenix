import type { TFunction } from 'i18next'

import { sectionTitle } from '@/features/cv/lib/preview'
import { cn } from '@/shared/lib/cn'
import type { Cv } from '@/features/cv/types'
import { SectionBody } from './SectionBody'

function TemplateSection({
  cv,
  t,
  sectionKey,
  titleClassName,
  compact = false,
  skillChips = false,
}: {
  cv: Cv
  t: TFunction
  sectionKey: string
  titleClassName: string
  compact?: boolean
  skillChips?: boolean
}) {
  return (
    <section>
      <h3 className={cn('font-(family-name:--cv-heading)', titleClassName)}>
        {sectionTitle(cv.content, sectionKey, t)}
      </h3>
      <div className="flex flex-col gap-[0.6em] text-[0.8em]">
        <SectionBody
          cv={cv}
          t={t}
          sectionKey={sectionKey}
          compact={compact}
          skillChips={skillChips}
        />
      </div>
    </section>
  )
}

export { TemplateSection }
