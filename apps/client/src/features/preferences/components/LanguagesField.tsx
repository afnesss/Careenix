import { XIcon } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { languageName } from '@/shared/lib/languages'
import { Button } from '@/shared/ui/button'
import { LANGUAGE_CODES, LANGUAGE_LEVELS } from '../mockOptions'
import type { LanguageLevel, LanguagePreference } from '../types'
import { SingleCombobox } from '@/shared/ui/single-combobox'

type LanguagesFieldProps = {
  value: LanguagePreference[]
  onChange: (value: LanguagePreference[]) => void
  codes?: string[]
  openOnEmpty?: boolean
}

function LanguagesField({
  value,
  onChange,
  codes = LANGUAGE_CODES,
  openOnEmpty = true,
}: LanguagesFieldProps) {
  const { t, i18n } = useTranslation()
  const isFull = value.length >= codes.length

  function updateRow(index: number, patch: Partial<LanguagePreference>) {
    onChange(rows.map((row, i) => (i === index ? { ...row, ...patch } : row)))
  }

  function removeRow(index: number) {
    onChange(rows.filter((_, i) => i !== index))
  }

  function addRow() {
    onChange([...value, { code: '', level: '' }])
  }
  const rows: LanguagePreference[] = value.length === 0 ? [{ code: '', level: '' }] : value

  return (
    <div className="flex flex-col items-start gap-2">
      {rows.map((row, index) => {
        const usedElsewhere = value.filter((_, i) => i !== index).map((other) => other.code)
        const available = codes.filter((code) => !usedElsewhere.includes(code))


        return (
          <div key={index} className="grid w-full grid-cols-[1fr_1fr_auto] gap-2 items-center">
            <SingleCombobox
              aria-label={t('search.panel.language')}
              items={available}
              value={row.code || null}
              onChange={(code) => updateRow(index, { code: code ?? '' })}
              getLabel={(code) => languageName(code, i18n.resolvedLanguage ?? 'en')}
              placeholder={t('search.panel.language')}
              openOnEmpty={openOnEmpty}
            />
            <SingleCombobox
              aria-label={t('search.panel.level')}
              items={LANGUAGE_LEVELS}
              value={row.level || null}
              onChange={(level) => updateRow(index, { level: (level as LanguageLevel | null) ?? '' })}
              getLabel={(level) => t(`languageLevel.${level.toLowerCase()}`)}
              placeholder={t('search.panel.level')}
            />
            <Button
              type="button"
              variant="ghost"
              disabled={value.length === 0}
              size="icon-sm"
              icon={XIcon}
              aria-label={t('search.panel.removeLanguage')}
              onClick={() => removeRow(index)}
            />
          </div>
        )
      })}
      <Button type="button" variant="underlined" size="sm" disabled={isFull} onClick={addRow} className='px-0'>
        {t('search.panel.addLanguage')}
      </Button>
    </div>
  )
}

export { LanguagesField }
