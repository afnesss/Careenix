import { Trash2 } from 'lucide-react'
import type { ReactNode } from 'react'

import { Button } from '@/shared/ui/button'
import { Tooltip } from '@/shared/ui/tooltip'

function ItemCard({
  index,
  removeLabel,
  onRemove,
  children,
}: {
  index: number
  removeLabel: string
  onRemove: () => void
  children: ReactNode
}) {
  return (
    <div className="border-border-ui bg-bg flex flex-col gap-4 rounded-xl border p-4">
      <div className="flex items-center justify-between gap-3">
        <span
          aria-hidden="true"
          className="bg-gold text-chrome flex size-7 items-center justify-center rounded-full text-sm font-semibold shadow-md"
        >
          {index + 1}
        </span>
        <Tooltip content={removeLabel}>
          <Button
            type="button"
            variant="ghost"
            size="icon-sm"
            icon={Trash2}
            aria-label={removeLabel}
            className="text-error hover:text-error -mr-2"
            onClick={onRemove}
          />
        </Tooltip>
      </div>
      {children}
    </div>
  )
}

export { ItemCard }
