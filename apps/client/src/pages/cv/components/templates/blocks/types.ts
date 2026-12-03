import type { TFunction } from 'i18next'

import type { Cv } from '@/features/cv/types'

type TemplateProps = {
  cv: Cv
  t: TFunction
  sections: string[]
  name: string
}

export type { TemplateProps }
