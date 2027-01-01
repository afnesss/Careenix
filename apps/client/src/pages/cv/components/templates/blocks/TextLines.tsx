import type { ReactNode } from 'react'

import { splitLines } from '@/shared/lib/text'

const BULLET_LIST = 'list-(--cv-bullet) pl-[1.2em] marker:text-(--cv-accent)'

function TextLines({
  text,
  renderLine = (line) => line,
}: {
  text: string
  renderLine?: (line: string) => ReactNode
}) {
  const lines = splitLines(text)
  if (lines.length < 2) return renderLine(text)
  return (
    <ul className={BULLET_LIST}>
      {lines.map((line, index) => (
        <li key={index}>{renderLine(line)}</li>
      ))}
    </ul>
  )
}

export { BULLET_LIST, TextLines }
