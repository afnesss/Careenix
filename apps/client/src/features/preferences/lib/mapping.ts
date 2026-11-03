import { EMPTY_PREFERENCES, type LanguageLevel, type PreferencesDto, type PreferencesForm } from '../types'

function toDto(form: PreferencesForm): PreferencesDto {
  return {
    ...form,
    language: form.language
      .filter((row) => row.code)
      .map((row) => (row.level ? `${row.code}-${row.level}` : row.code)),
  }
}

function fromDto(dto: PreferencesDto): PreferencesForm {
  return {
    ...dto,
    language: dto.language.map((value) => {
      const [code, level = ''] = value.split('-', 2)
      return { code, level: level as LanguageLevel | '' }
    }),
    currency: dto.currency ?? EMPTY_PREFERENCES.currency,
  }
}

export { fromDto, toDto }
