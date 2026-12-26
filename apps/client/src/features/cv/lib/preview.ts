import type { TFunction } from 'i18next'

import { formatMonthYear } from '@/shared/lib/date'

import { CUSTOM_SECTION_PREFIX, isSectionFilled, type CvContent } from '../types'

function joinParts(parts: (string | null | undefined)[], separator = ' · ') {
  return parts.filter(Boolean).join(separator)
}

function formatRange(
  start: string | null,
  end: string | null,
  isCurrent: boolean,
  t: TFunction,
  locale: string,
) {
  return joinParts(
    [
      start && formatMonthYear(start, locale),
      isCurrent ? t('cv.preview.present') : end && formatMonthYear(end, locale),
    ],
    ' – ',
  )
}

function findCustomSection(content: CvContent, key: string) {
  return content.customSections.find((section) => CUSTOM_SECTION_PREFIX + section.id === key)
}

function summaryFirst(keys: string[]) {
  return keys.includes('summary') ? ['summary', ...keys.filter((key) => key !== 'summary')] : keys
}

function getPreviewSections(content: CvContent) {
  return summaryFirst(content.sectionOrder.filter((key) => isSectionFilled(content, key)))
}

function sectionTitle(content: CvContent, key: string, t: TFunction) {
  return (
    content.sectionTitles.find((item) => item.section === key)?.title ||
    findCustomSection(content, key)?.title ||
    t(`cv.editor.sections.${key}`)
  )
}

function splitSections(sections: string[], sidebarKeys: string[]) {
  return {
    sidebar: sections.filter((key) => sidebarKeys.includes(key)),
    main: sections.filter((key) => !sidebarKeys.includes(key)),
  }
}

export {
  findCustomSection,
  formatRange,
  getPreviewSections,
  joinParts,
  sectionTitle,
  splitSections,
  summaryFirst,
}
