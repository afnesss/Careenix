import { Languages } from 'lucide-react'
import { useState } from 'react'
import { useFormContext } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv, CvLanguage } from '@/features/cv/types'
import { LanguagesField } from '@/features/preferences/components/LanguagesField'
import type { LanguagePreference } from '@/features/preferences/types'
import { LANGUAGE_CODES } from '@/shared/lib/languages'
import { EditorSection } from '../EditorSection'
import { newId } from '../fields'

type Row = LanguagePreference & { id: string }

function toRows(languages: CvLanguage[]): Row[] {
  return languages.map((language) => ({
    id: language.id,
    code: language.code,
    level: language.level ?? '',
  }))
}

function toLanguages(rows: Row[]): CvLanguage[] {
  return rows
    .filter((row) => row.code)
    .map((row) => ({ id: row.id, code: row.code, level: row.level || null }))
}

function LanguagesSection() {
  const { t } = useTranslation()
  const { getValues, setValue } = useFormContext<Cv>()
  const [rows, setRows] = useState<Row[]>(() => toRows(getValues('content.languages')))

  const handleChange = (next: LanguagePreference[]) => {
    const withIds = next.map((row: LanguagePreference & { id?: string }) => ({
      ...row,
      id: row.id ?? newId(),
    }))
    setRows(withIds)
    setValue('content.languages', toLanguages(withIds), { shouldDirty: true })
  }

  return (
    <EditorSection
      section="languages"
      icon={Languages}
      count={rows.filter((row) => row.code).length}
    >
      <LanguagesField
        value={rows}
        onChange={handleChange}
        codes={LANGUAGE_CODES}
        openOnEmpty={false}
      />
    </EditorSection>
  )
}

export { LanguagesSection }
