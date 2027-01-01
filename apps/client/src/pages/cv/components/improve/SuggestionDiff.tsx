import { diffWords } from 'diff'
import { CircleAlert } from 'lucide-react'
import { Popover } from 'radix-ui'
import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'

import type { CvSuggestion } from '@/features/analysis/types'
import {
  isFilled,
  isLevelField,
  PLACEHOLDER_SOURCE,
  placeholderLabels,
} from '@/features/cv/lib/suggestions'
import { cn } from '@/shared/lib/cn'
import { countWords } from '@/shared/lib/text'
import { Button } from '@/shared/ui/button'
import { PlaceholderFields } from './PlaceholderFields'

const FEW_CHANGED_WORDS = 5
const SHORT_TEXT_WORDS = 12

const REMOVED = 'bg-error/20 rounded-sm'
const ADDED = 'bg-success/25 rounded-sm'

const PLACEHOLDER = new RegExp(`(${PLACEHOLDER_SOURCE})`)

function Placeholders({ text }: { text: string }) {
  const { t } = useTranslation()
  return text.split(PLACEHOLDER).map((part, index) =>
    index % 2 === 1 ? (
      <mark
        key={index}
        title={t('cvImprove.placeholderHint')}
        className="bg-gold/30 border-gold/70 rounded-sm border border-dashed px-1 text-inherit"
      >
        {part.slice(1, -1)}
      </mark>
    ) : (
      part
    ),
  )
}

type Decision = 'accepted' | 'rejected'

const REASON_KINDS = [
  { prefix: 'Please check:', key: 'check' },
  { prefix: 'Fill in:', key: 'fill' },
] as const

function SuggestionReason({ reason }: { reason: string }) {
  const { t } = useTranslation()
  const kind = REASON_KINDS.find((item) => reason.startsWith(item.prefix))
  if (!kind) return <p className="text-xs leading-normal">{reason}</p>
  return (
    <div className="bg-gold/15 flex gap-2 rounded-lg p-2.5 text-xs leading-normal">
      <CircleAlert aria-hidden="true" className="text-gold-hover mt-px size-3.5 shrink-0" />
      <p>
        <strong className="font-semibold">{t(`cvImprove.reason.${kind.key}`)}</strong>{' '}
        {reason.slice(kind.prefix.length).trim()}
      </p>
    </div>
  )
}

const inlineDiff = (before: string, after: string) => {
  const parts = diffWords(before, after)
  return parts.map((part, index) =>
    part.removed ? (
      <span key={index} className={REMOVED}>
        {part.value}
      </span>
    ) : part.added ? (
      <span key={index}>
        {parts[index - 1]?.removed && ' '}
        <span className={ADDED}>
          <Placeholders text={part.value} />
        </span>
      </span>
    ) : (
      <span key={index}>{part.value}</span>
    ),
  )
}

type SuggestionDiffProps = {
  suggestion: CvSuggestion
  nav?: ReactNode
  selected: boolean
  isTouch: boolean
  onSelect: () => void
  fills: string[]
  onFillChange: (index: number, value: string) => void
  onDecide: (decision: Decision) => void
}

function SuggestionDiff({
  suggestion,
  nav,
  selected,
  isTouch,
  onSelect,
  fills,
  onFillChange,
  onDecide,
}: SuggestionDiffProps) {
  const { t } = useTranslation()
  const before = suggestion.before ?? ''
  const after = suggestion.after ?? ''
  const labels = placeholderLabels(after)
  const parts = diffWords(before, after)
  const changedWords = parts
    .filter((part) => part.added || part.removed)
    .reduce((sum, part) => sum + countWords(part.value), 0)
  const isInline = changedWords <= FEW_CHANGED_WORDS || countWords(after) <= SHORT_TEXT_WORDS

  return (
    <Popover.Root open={selected && !isTouch}>
      <Popover.Anchor asChild>
        <span
          id={`suggestion-${suggestion.id}`}
          onClick={onSelect}
          className={cn(
            'hover:ring-gold/40 block cursor-pointer rounded-sm hover:ring-2',
            selected && 'ring-gold/70 hover:ring-gold/70 ring-2',
          )}
        >
          {isInline ? (
            inlineDiff(before, after)
          ) : (
            <span className="flex flex-col gap-0.5">
              {before && (
                <span className="bg-error/5 block rounded-sm px-1.5 py-0.5">
                  {parts.map((part, index) =>
                    part.added ? null : part.removed ? (
                      <span key={index} className={cn(REMOVED, 'line-through')}>
                        {part.value}
                      </span>
                    ) : (
                      <span key={index}>{part.value}</span>
                    ),
                  )}
                </span>
              )}
              {after && (
                <span className="bg-success/5 block rounded-sm px-1.5 py-0.5">
                  {parts.map((part, index) =>
                    part.removed ? null : part.added ? (
                      <span key={index} className={ADDED}>
                        <Placeholders text={part.value} />
                      </span>
                    ) : (
                      <span key={index}>{part.value}</span>
                    ),
                  )}
                </span>
              )}
            </span>
          )}
        </span>
      </Popover.Anchor>

      <Popover.Portal>
        <Popover.Content
          data-keep-selection
          align="start"
          sideOffset={6}
          hideWhenDetached
          onOpenAutoFocus={(event) => event.preventDefault()}
          className="border-border-ui bg-surface text-text-body z-50 flex w-75 flex-col gap-3 rounded-xl border p-3.5 shadow-md"
        >
          {nav}
          {suggestion.reason && <SuggestionReason reason={suggestion.reason} />}
          {labels.length > 0 && (
            <PlaceholderFields
              labels={labels}
              values={fills}
              levels={isLevelField(suggestion)}
              onChange={onFillChange}
            />
          )}
          <div className="flex gap-2">
            <Button
              variant="secondary"
              size="sm"
              className="flex-1"
              onClick={() => onDecide('rejected')}
            >
              {t('cvImprove.panel.reject')}
            </Button>
            <Button
              size="sm"
              className="flex-1"
              disabled={!isFilled(suggestion, fills)}
              onClick={() => onDecide('accepted')}
            >
              {t('cvImprove.panel.accept')}
            </Button>
          </div>
        </Popover.Content>
      </Popover.Portal>
    </Popover.Root>
  )
}

export type { Decision }

export { Placeholders, SuggestionDiff, SuggestionReason }
