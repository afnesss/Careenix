import type { TFunction } from 'i18next'

import { formatMonthYear } from '@/shared/lib/date'

import {
  CUSTOM_SECTION_PREFIX,
  isSectionFilled,
  SKILL_CATEGORIES,
  type CvContent,
  type CvSkill,
} from '../types'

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

function getPreviewSections(content: CvContent) {
  return content.sectionOrder.filter((key) => isSectionFilled(content, key))
}

function sectionTitle(content: CvContent, key: string, t: TFunction) {
  return (
    content.sectionTitles.find((item) => item.section === key)?.title ||
    findCustomSection(content, key)?.title ||
    t(`cv.editor.sections.${key}`)
  )
}

function skillGroups(skills: CvSkill[]) {
  return SKILL_CATEGORIES.map((category) => ({
    category,
    names: skills.filter((skill) => skill.category === category).map((skill) => skill.name),
  })).filter((group) => group.names.length > 0)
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
  skillGroups,
  splitSections,
}
