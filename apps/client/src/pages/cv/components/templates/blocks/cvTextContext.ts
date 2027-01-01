import { createContext, type ReactNode } from 'react'

type CvTextField = {
  section: string
  itemId: string | null
  field: string
  text: string
  lines?: boolean
}

const CvTextContext = createContext<((field: CvTextField) => ReactNode) | null>(null)

export type { CvTextField }

export { CvTextContext }
