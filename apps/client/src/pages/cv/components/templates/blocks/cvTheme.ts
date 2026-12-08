import type { CSSProperties } from 'react'

type CvFonts = { body: string; heading: string }

function cvTheme(accent: string, muted: string, fonts?: CvFonts) {
  return {
    '--cv-accent': accent,
    '--cv-muted': muted,
    ...(fonts && { fontFamily: fonts.body, '--cv-heading': fonts.heading }),
  } as CSSProperties
}

export { cvTheme }
