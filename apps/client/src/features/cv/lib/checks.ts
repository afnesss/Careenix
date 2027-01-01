import { countWords, firstWord } from '@/shared/lib/text'
import type { Cv } from '../types'

export type CheckStatus = 'ok' | 'warn' | 'fail'

export type CvCheck = {
  id: string
  status: CheckStatus
  targets: string[]
}

type CvTextRef = {
  target: string
  text: string
  kind: 'headline' | 'summary' | 'description' | 'bullet'
}
//ats procents are calculated in fe
const DECORATIVE = /[\p{Extended_Pictographic}★☆✓✔✗✘●○■□◆◇►▶➤⇒]/u //unicode emoji
const STATUS_POINTS: Record<CheckStatus, number> = { ok: 1, warn: 0.5, fail: 0 }

export const targetKey = (itemId: string | null, section: string, field: string) =>
  `${itemId ?? section}|${field}`

const collectTexts = ({ content }: Cv): CvTextRef[] => {
  const refs: CvTextRef[] = []
  const add = (target: string, text: string | null, kind: CvTextRef['kind']) => {
    if (text?.trim()) refs.push({ target, text, kind })
  }

  add(targetKey(null, 'headline', 'headline'), content.headline, 'headline')
  add(targetKey(null, 'summary', 'summary'), content.summary, 'summary')
  for (const section of ['experience', 'volunteer', 'projects'] as const) {
    for (const item of content[section]) {
      add(targetKey(item.id, section, 'description'), item.description, 'description')
      for (const highlight of item.highlights) {
        add(targetKey(highlight.id, section, 'text'), highlight.text, 'bullet')
      }
    }
  }
  for (const section of content.customSections) {
    for (const item of section.items)
      add(targetKey(item.id, 'customSections', 'text'), item.text, 'bullet')
  }
  return refs
}

const check = (id: string, status: CheckStatus, targets: string[] = []): CvCheck => ({
  id,
  status,
  targets: status === 'ok' ? [] : targets,
})

export const runChecks = (cv: Cv): CvCheck[] => {
  const { personal, content } = cv
  const texts = collectTexts(cv)
  const statements = texts.filter((ref) => ref.kind === 'description' || ref.kind === 'bullet')
  const bullets = texts.filter((ref) => ref.kind === 'bullet')
  const targetsOf = (refs: CvTextRef[]) => refs.map((ref) => ref.target)

  const decorated = texts.filter((ref) => DECORATIVE.test(ref.text))
  const undatedItems = [
    ...content.experience.map((item) => ({ item, section: 'experience' })),
    ...content.education.map((item) => ({ item, section: 'education' })),
  ].filter(({ item }) => !item.startDate)
  const hasExperience = content.experience.length > 0 || content.projects.length > 0
  const hasSkills = content.skills.some((group) => group.skills.length > 0)

  const summaryWords = countWords(content.summary ?? '')
  const longBullets = bullets.filter((ref) => countWords(ref.text) > 35)
  const starts = statements.map((ref) => ({ ref, word: firstWord(ref.text) }))
  const repeatedStarts = starts.filter(
    ({ word }) => word && starts.filter((start) => start.word === word).length >= 3,
  )
  const totalWords = texts.reduce((sum, ref) => sum + countWords(ref.text), 0)

  return [
    check('noDecorative', decorated.length ? 'warn' : 'ok', targetsOf(decorated)),
    check('email', personal.email ? 'ok' : 'fail'),
    check('phone', personal.phone ? 'ok' : 'warn'),
    check(
      'fullLinks',
      personal.links.every((link) => /^https?:\/\//i.test(link.url)) ? 'ok' : 'warn',
    ),
    check(
      'dates',
      undatedItems.length ? 'warn' : 'ok',
      undatedItems.map(({ item, section }) => targetKey(item.id, section, 'startDate')),
    ),
    check('coreSections', !hasExperience ? 'fail' : hasSkills ? 'ok' : 'warn'),

    check('headline', content.headline?.trim() ? 'ok' : 'warn', [
      targetKey(null, 'headline', 'headline'),
    ]),
    check('summaryLength', summaryWords >= 20 && summaryWords <= 120 ? 'ok' : 'warn', [
      targetKey(null, 'summary', 'summary'),
    ]),
    check('conciseBullets', longBullets.length ? 'warn' : 'ok', targetsOf(longBullets)),
    check(
      'variedStarts',
      repeatedStarts.length ? 'warn' : 'ok',
      repeatedStarts.map(({ ref }) => ref.target),
    ),
    check('wordCount', totalWords >= 150 && totalWords <= 900 ? 'ok' : 'warn'),
  ]
}

export const checkScore = (checks: CvCheck[]) =>
  checks.length === 0
    ? 100
    : Math.round(
        (100 * checks.reduce((sum, item) => sum + STATUS_POINTS[item.status], 0)) / checks.length,
      )
