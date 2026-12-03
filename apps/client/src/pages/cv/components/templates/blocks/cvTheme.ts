import type { CSSProperties } from 'react'

function cvTheme(accent: string, muted: string) {
  return { '--cv-accent': accent, '--cv-muted': muted } as CSSProperties
}

export { cvTheme }
