
import { Container } from '@/shared/ui/container'
import { ThemeToggle } from '@/widgets/ThemeToggle'
import { MOCK_VACANCIES } from '../../features/vacancies/mockVacancies'
import { VacancyCard } from '../../features/vacancies/components/VacancyCard'
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/shared/ui/select'
import { Input } from '@/shared/ui/input'
import { Switch } from '@/shared/ui/switch'
import { useState } from 'react'
import { Combobox, ComboboxChip, ComboboxChips, ComboboxChipsInput, ComboboxContent, ComboboxEmpty, ComboboxInput, ComboboxItem, ComboboxList, ComboboxTrigger, ComboboxValue, useComboboxAnchor } from '@/shared/ui/combobox'
import { Button } from '@/shared/ui/button'
import { ToggleGroup, ToggleGroupItem } from '@/shared/ui/toggle-group'
import { TagInput } from '@/shared/ui/tag-input'

const frameworks = ["Next.js", "SvelteKit", "Nuxt.js", "Remix", "Astro", "Nuxt.js", "Remix", "Astro"]
const UiPreviewPage = () => {
  const [boolA, setBoolA] = useState(true);
  const [value, setValue] = useState<string[]>([])
  const [roles, setRoles] = useState<string[]>(['Frontend developer'])
  const anchor = useComboboxAnchor()


  return (
    <div className="bg-bg text-text-body flex min-h-dvh flex-col">
      <header className="border-border-ui bg-chrome/95 sticky top-0 z-10 border-b backdrop-blur">
        <Container className="flex h-14 items-center justify-between gap-4">
          <div className="flex min-w-0 items-center gap-3">
            <span className="bg-soft text-soft-ink shrink-0 rounded-full px-2.5 py-0.5 font-mono text-xs">
              dev
            </span>
            <span className="truncate text-sm font-medium">Vacancy card — design proposals</span>
          </div>

          <div className="flex shrink-0 items-center gap-2">
            <ThemeToggle />
          </div>
        </Container>
      </header>

      <main id="main" className="flex-1 pb-10">

        <Container>
          <div className='flex flex-col gap-5'>
            <div className='flex items-center gap-5 mt-4'>
              <Select >
                <SelectTrigger className="w-60">
                  <SelectValue placeholder="Currency" />
                </SelectTrigger>
                <SelectContent sideOffset={1} className='p-1'>
                  <SelectItem value="czk">CZK</SelectItem>
                  <SelectItem value="eur">EUR</SelectItem>
                  <SelectItem value="usd">USD</SelectItem>
                </SelectContent>
              </Select>
              <Input
                id={'3'}
                placeholder="Expected salary"
              />
              <Switch checked={boolA} onClick={() => setBoolA(prev => !prev)}></Switch>
            </div>
            <div className='flex flex-wrap items-center gap-5 mt-4'>
              <Combobox items={frameworks}>
                <ComboboxInput placeholder="Select a framework" className="max-w-sm" />
                <ComboboxContent>
                  <ComboboxEmpty>No items found.</ComboboxEmpty>
                  <ComboboxList>
                    {(item) => (
                      <ComboboxItem key={item} value={item}>
                        {item}
                      </ComboboxItem>
                    )}
                  </ComboboxList>
                </ComboboxContent>
              </Combobox>
              <Combobox
                items={frameworks}
                multiple
                value={value}
                onValueChange={setValue}
              >
                <ComboboxChips ref={anchor} className="w-70">
                  <ComboboxValue>
                    {value.map((item) => (
                      <ComboboxChip key={item}>{item}</ComboboxChip>
                    ))}
                  </ComboboxValue>
                  <ComboboxChipsInput placeholder="Add framework" />
                  <ComboboxTrigger className="ml-auto" />
                </ComboboxChips>
                <ComboboxContent anchor={anchor}>
                  <ComboboxEmpty>No items found.</ComboboxEmpty>
                  <ComboboxList>
                    {(item) => (
                      <ComboboxItem key={item} value={item}>
                        {item}
                      </ComboboxItem>
                    )}
                  </ComboboxList>
                </ComboboxContent>
              </Combobox>
              <Button variant={"primary"}>Primary</Button>
              <Button variant={"secondary"}>Secondary</Button>
              <Button variant={"social"}>Social</Button>
              <Button variant={"ghost"}>Ghost</Button>
            </div>
            <ToggleGroup variant="outline" type="multiple">
              <ToggleGroupItem value="bold" aria-label="Toggle bold">
                Junior
              </ToggleGroupItem>
              <ToggleGroupItem value="italic" aria-label="Toggle italic">
                Middle
              </ToggleGroupItem>
              <ToggleGroupItem value="strikethrough" aria-label="Toggle strikethrough">
                Senior
              </ToggleGroupItem>
            </ToggleGroup>
            <TagInput
              value={roles}
              onChange={setRoles}
              placeholder="e.g. Frontend developer"
              className="max-w-md"
            />
          </div>
          <div className="mt-8 flex flex-col gap-4">
            {MOCK_VACANCIES.map((vacancy) => (
              <VacancyCard key={vacancy.id} vacancy={vacancy} />
            ))}
          </div>
        </Container>
      </main>
    </div>
  )
}

export default UiPreviewPage
