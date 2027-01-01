const wordSegmenter = new Intl.Segmenter(undefined, { granularity: 'word' })

export const countWords = (text: string) =>
  [...wordSegmenter.segment(text)].filter((segment) => segment.isWordLike).length

export const firstWord = (text: string) =>
  [...wordSegmenter.segment(text)].find((segment) => segment.isWordLike)?.segment.toLowerCase() ??
  ''

export const splitLines = (text: string) => text.split('\n').filter((line) => line.trim())
