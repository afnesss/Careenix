import { useContext } from 'react'

import { CvTextContext } from './cvTextContext'

//komponenta kontroluje jestli je predan nejaky context (pro cv suggestions), 
//stranka cv improve zna state (diff, approved...), preview co ma rendrovat zna, kontext odstrabuje props drilling
function CvText({
  section,
  itemId = null,
  field,
  text,
}: {
  section: string
  itemId?: string | null
  field: string
  text: string
}) {
  const renderText = useContext(CvTextContext)
  return renderText ? renderText({ section, itemId, field, text }) : text
}

export { CvText }
