import { Search, X } from 'lucide-react'
import type { ComponentProps } from 'react'
import { useTranslation } from 'react-i18next'

import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from '@/shared/ui/input-group'

type SearchInputProps = Omit<ComponentProps<typeof InputGroupInput>, 'type' | 'size'> & {
  size?: ComponentProps<typeof InputGroup>['size']
  onClear?: () => void
}

function SearchInput({ size, className, onClear, ...props }: SearchInputProps) {
  const { t } = useTranslation()

  return (
    <InputGroup size={size} className={className}>
      <InputGroupAddon>
        <Search aria-hidden="true" />
      </InputGroupAddon>
      <InputGroupInput
        type="search"
        className="[&::-webkit-search-cancel-button]:appearance-none"
        {...props}
      />
      {onClear && props.value && (
        <InputGroupAddon align="inline-end">
          <InputGroupButton
            size="icon-xs"
            icon={X}
            aria-label={t('common.clear')}
            title={t('common.clear')}
            onClick={onClear}
          />
        </InputGroupAddon>
      )}
    </InputGroup>
  )
}

export { SearchInput }
