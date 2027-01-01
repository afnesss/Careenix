import { diffArrays } from 'diff'

import type { CvSuggestion } from '@/features/analysis/types'
import { languageLevelSchema } from '@/features/preferences/types'
import { splitLines } from '@/shared/lib/text'
import { type Cv, type CvContent, DATE_PATTERN } from '../types'

type TextTarget = Record<string, unknown>

const findTarget = (content: CvContent, itemId: string): TextTarget | undefined => {
  const entries = [...content.experience, ...content.volunteer, ...content.projects]
  const items: { id: string }[] = [
    ...entries,
    ...entries.flatMap((entry) => entry.highlights),
    ...content.education,
    ...content.certificates,
    ...content.awards,
    ...content.publications,
    ...content.interests,
    ...content.languages,
    ...content.skills,
    ...content.customSections.flatMap((section) => section.items),
  ]
  return items.find((item) => item.id === itemId)
}

const getTarget = (content: CvContent, { itemId }: CvSuggestion): TextTarget | undefined =>
  itemId ? findTarget(content, itemId) : (content as unknown as TextTarget)

const currentText = (content: CvContent, suggestion: CvSuggestion) => {
  const value = getTarget(content, suggestion)?.[suggestion.field]
  if (Array.isArray(value)) return value.join(', ')
  return typeof value === 'string' ? value : null
}

const NOTE_IN_TEXT = /<[^<>\n]{41,}>|Please check:|Fill in:/

export const isSuggestionCurrent = (content: CvContent, suggestion: CvSuggestion) =>
  getTarget(content, suggestion) !== undefined &&
  (currentText(content, suggestion) ?? '') === (suggestion.before ?? '') &&
  !NOTE_IN_TEXT.test(suggestion.after ?? '')

type LineRow = { before: string; after: string }

export type ReviewSuggestion = CvSuggestion & {
  line?: { parentId: string; index: number; rows: LineRow[] }
}

const lineRows = (before: string, after: string) => {
  const rows: LineRow[] = []
  const changes = diffArrays(splitLines(before), splitLines(after))
  changes.forEach((change, index) => {
    if (change.added && changes[index - 1]?.removed) return
    const next = changes[index + 1]
    const added = change.removed && next?.added ? next.value : []
    const count = Math.max(change.value.length, added.length)
    for (let line = 0; line < count; line++) {
      rows.push({
        before: change.added ? '' : (change.value[line] ?? ''),
        after: change.removed ? (added[line] ?? '') : (change.value[line] ?? ''),
      })
    }
  })
  return rows
}

export const splitByLines = (suggestions: CvSuggestion[]): ReviewSuggestion[] =>
  suggestions.flatMap((suggestion) => {
    const rows = lineRows(suggestion.before ?? '', suggestion.after ?? '')
    if (suggestion.field !== 'description' || rows.length < 2) return [suggestion]
    const changed = rows.flatMap((row, index) => (row.before === row.after ? [] : [index]))
    const added = changed.filter((index) => !rows[index].before)
    const reasonLines = added.length > 0 ? added : changed.slice(-1)
    return changed.map((index): ReviewSuggestion => ({
      ...suggestion,
      id: `${suggestion.id}~${index}`,
      before: rows[index].before || null,
      after: rows[index].after || null,
      reason: reasonLines.includes(index) ? suggestion.reason : null,
      line: { parentId: suggestion.id, index, rows },
    }))
  })

export const parentId = (suggestion: ReviewSuggestion) => suggestion.line?.parentId ?? suggestion.id

export const mergedLines = (rows: LineRow[], lineOf: (index: number) => string | null): string[] =>
  rows.map((row, index) => lineOf(index) ?? row.before).filter((line) => line.trim())

export const applySuggestions = (cv: Cv, suggestions: ReviewSuggestion[]): Cv => {
  const next = structuredClone(cv)
  const lineParents = new Set(suggestions.map((suggestion) => suggestion.line?.parentId))
  for (const lineParent of lineParents) {
    const group = suggestions.filter((suggestion) => suggestion.line?.parentId === lineParent)
    const first = group[0]
    const target = first?.line && getTarget(next.content, first)
    if (!target) continue
    target[first.field] = mergedLines(first.line!.rows, (index) => {
      const accepted = group.find((suggestion) => suggestion.line?.index === index)
      return accepted ? (accepted.after ?? '') : null
    }).join('\n')
  }
  for (const suggestion of suggestions.filter((item) => !item.line)) {
    const target = getTarget(next.content, suggestion)
    if (!target) continue
    const after = suggestion.after ?? ''
    target[suggestion.field] = Array.isArray(target[suggestion.field])
      ? after
          .split(',')
          .map((item) => item.trim())
          .filter(Boolean)
      : isLevelField(suggestion)
        ? after.toLowerCase() || null
        : after
  }
  return next
}

export const PLACEHOLDER_SOURCE = '<[^<>\\n]{1,40}>' //1 - 40 chars, cokoliv krome ^<> a \n

export const placeholderLabels = (text: string | null) =>
  [...(text ?? '').matchAll(new RegExp(PLACEHOLDER_SOURCE, 'g'))].map((match) =>
    match[0].slice(1, -1),
  )

export const fillPlaceholders = (text: string, values: string[] = []) => {
  let index = 0
  return text.replace(new RegExp(PLACEHOLDER_SOURCE, 'g'), (placeholder) => {
    const value = values[index++]?.trim()
    return value || placeholder
  })
}

export const isFilled = (suggestion: CvSuggestion, values: string[] = []) =>
  placeholderLabels(suggestion.after).every((_, index) => {
    const value = values[index]?.trim() ?? ''
    if (suggestion.field === 'startDate') return DATE_PATTERN.test(value)
    if (isLevelField(suggestion)) return languageLevelSchema.safeParse(value).success
    return !!value
  })

export const isLevelField = ({ section, field }: CvSuggestion) =>
  section === 'languages' && field === 'level'

export const missingDateSuggestions = ({ experience, education }: CvContent, label: string) =>
  [
    ...experience.map((item) => ({ item, section: 'experience' })),
    ...education.map((item) => ({ item, section: 'education' })),
  ]
    .filter(({ item }) => !item.startDate)
    .map(({ item, section }): CvSuggestion => ({
      id: `date-${item.id}`,
      section,
      itemId: item.id,
      field: 'startDate',
      before: null,
      after: `<${label}>`,
      reason: null,
      requirementId: null,
      newStatus: null,
    }))
