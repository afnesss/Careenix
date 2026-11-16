import { Search } from 'lucide-react'
import type { ComponentProps } from 'react'

import { InputGroup, InputGroupAddon, InputGroupInput } from '@/shared/ui/input-group'

type SearchInputProps = Omit<ComponentProps<typeof InputGroupInput>, 'type' | 'size'> & {
  size?: ComponentProps<typeof InputGroup>['size']
}

function SearchInput({ size, className, ...props }: SearchInputProps) {
  return (
    <InputGroup size={size} className={className}>
      <InputGroupAddon>
        <Search aria-hidden="true" />
      </InputGroupAddon>
      <InputGroupInput type="search" {...props} />
    </InputGroup>
  )
}

export { SearchInput }
