import { SOURCE_OPTIONS } from '@/features/preferences/mockOptions'
import { Switch } from '@/shared/ui/switch'

type SourcesListProps = {
  excludedSources: string[]
  onChange: (excludedSources: string[]) => void
}

function SourcesList({ excludedSources, onChange }: SourcesListProps) {
  function toggleSource(key: string, checked: boolean) {
    onChange(checked ? excludedSources.filter((item) => item !== key) : [...excludedSources, key])
  }

  return (
    <ul className="divide-y divide-border-ui rounded-xl border border-border-ui">
      {SOURCE_OPTIONS.map((source) => {
        const switchId = `source-${source.key}`

        return (
          <li key={source.key} className="flex items-center gap-3 px-3 py-2.5">
            <img src={source.logoUrl} alt="" className="size-6 shrink-0 rounded object-contain" />
            <div className="flex min-w-0 flex-1 flex-col">
              <label htmlFor={switchId} className="min-w-0 flex-1 cursor-pointer truncate text-sm font-medium">
                {source.name}
              </label>
              <a
                href={source.url}
                target="_blank"
                rel="noopener"
                className="truncate text-xs text-text-muted hover:underline"
              >
                {source.url}
              </a>
            </div>
            <Switch
              id={switchId}
              checked={!excludedSources.includes(source.key)}
              onCheckedChange={(checked) => toggleSource(source.key, checked)}
            />
          </li>
        )
      })}
    </ul>
  )
}

export { SourcesList }
