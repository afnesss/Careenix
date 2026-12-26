import * as React from 'react'
import { PlusIcon, XIcon } from 'lucide-react'

import { cn } from '@/shared/lib/cn'
import { InputGroup, InputGroupAddon, InputGroupButton, InputGroupInput } from '@/shared/ui/input-group'

type TagInputProps = Omit<React.ComponentProps<typeof InputGroupInput>, 'value' | 'onChange' | 'size'> & {
  value: string[]
  onChange: (value: string[]) => void
  max?: number
  size?: React.ComponentProps<typeof InputGroup>['size']
  addLabel?: string
  getRemoveLabel?: (tag: string) => string
}

function TagInput({
  value,
  onChange,
  max = 5,
  size,
  addLabel = 'Add',
  getRemoveLabel = (tag) => `Remove ${tag}`,
  className,
  disabled,
  ...props
}: TagInputProps) {
  const [draft, setDraft] = React.useState('')
  const isFull = value.length >= max

  function addTag() {
    const tag = draft.trim()
    if (!tag || isFull) return

    const exists = value.some((item) => item.toLowerCase() === tag.toLowerCase())
    if (!exists) onChange([...value, tag])
    setDraft('')
  }

  function removeTag(tag: string) {
    onChange(value.filter((item) => item !== tag))
  }

  function handleKeyDown(event: React.KeyboardEvent<HTMLInputElement>) {
    if (event.key !== 'Enter' || event.nativeEvent.isComposing) return
    event.preventDefault()
    addTag()
  }

  return (
    <div data-slot="tag-input" className={cn('space-y-2', className)}>
      <InputGroup size={size}>
        <InputGroupInput
          value={draft}
          onChange={(event) => setDraft(event.target.value)}
          onKeyDown={handleKeyDown}
          disabled={disabled || isFull}
          {...props}
        />
        <InputGroupAddon align="inline-end" className="self-stretch py-1">
          <InputGroupButton
            variant="secondary"
            size="xs"
            className="h-full px-2 rounded-lg"
            aria-label={addLabel}
            disabled={disabled || isFull}
            onClick={addTag}
          >
            Add<PlusIcon />
          </InputGroupButton>
        </InputGroupAddon>
      </InputGroup>

      {value.length > 0 && (
        <ul className="flex flex-wrap gap-1.5">
          {value.map((tag) => (
            <li key={tag}>
              <button
                type="button"
                aria-label={getRemoveLabel(tag)}
                disabled={disabled}
                onClick={() => removeTag(tag)}
                className="group flex h-6 w-fit cursor-pointer items-center gap-1 rounded-lg bg-soft pr-1.5 pl-2 text-xs font-medium whitespace-nowrap text-soft-ink transition-colors duration-150 ease-out outline-none hover:bg-soft-ink/15 focus-visible:outline-2 focus-visible:outline-gold-ink disabled:pointer-events-none motion-reduce:transition-none"
              >
                {tag}
                <XIcon
                  aria-hidden="true"
                  className="size-3 opacity-50 transition-opacity duration-150 ease-out group-hover:opacity-100 group-focus-visible:opacity-100 motion-reduce:transition-none"
                />
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}

export { TagInput }
