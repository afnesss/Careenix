import { type ReactNode, useContext } from 'react'

import { CvTextContext } from './cvTextContext'
import { TextLines } from './TextLines'

//komponenta kontroluje jestli je predan nejaky context (pro cv suggestions),
//stranka cv improve zna state (diff, approved...), preview co ma rendrovat zna, kontext odstrabuje props drilling
function CvText({
  section,
  itemId = null,
  field,
  text,
  lines = false,
  fallback,
}: {
  section: string
  itemId?: string | null
  field: string
  text: string
  lines?: boolean
  fallback?: ReactNode
}) {
  const renderText = useContext(CvTextContext)
  const custom = renderText?.({ section, itemId, field, text, lines })
  return custom ?? fallback ?? (lines ? <TextLines text={text} /> : text)
}

export { CvText }
