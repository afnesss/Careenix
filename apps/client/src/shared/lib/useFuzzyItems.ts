import Fuse from 'fuse.js'
import { useMemo } from 'react'

type SearchEntry = {
  value: string
  searchTexts: string[]
}

function useFuzzyItems(entries: SearchEntry[], query: string) {
  return useMemo(() => {
    const trimmed = query.trim()

    if (!trimmed) return entries.map((entry) => entry.value)

    const fuse = new Fuse(entries, {
      keys: ['searchTexts'],
      threshold: 0.3,
      ignoreLocation: true,
      ignoreDiacritics: true,
    })

    return fuse.search(trimmed).map((result) => result.item.value)
  }, [entries, query])
}

export type { SearchEntry }
export { useFuzzyItems }
