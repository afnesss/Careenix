import type { CSSProperties } from 'react'

type CvFonts = { body: string; heading: string }

function cvTheme(accent: string, muted: string, fonts?: CvFonts, bullet = '"• "') {
  return {
    '--cv-accent': accent,
    '--cv-muted': muted,
    '--cv-bullet': bullet,
    ...(fonts && { fontFamily: fonts.body, '--cv-heading': fonts.heading }),
  } as CSSProperties
}

export { cvTheme }
