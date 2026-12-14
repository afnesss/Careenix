import {
  EMPTY_PREFERENCES,
  type LanguageLevel,
  type PreferencesDto,
  type PreferencesForm,
  type PreferencesFromCvDto,
} from '../types'

function toDto(form: PreferencesForm): PreferencesDto {
  return {
    ...form,
    language: form.language
      .filter((row) => row.code)
      .map((row) => (row.level ? `${row.code}-${row.level}` : row.code)),
  }
}

function toLanguageRows(values: string[]) {
  return values.map((value) => {
    const [code, level = ''] = value.split('-', 2)
    return { code, level: level as LanguageLevel | '' }
  })
}

function fromDto(dto: PreferencesDto): PreferencesForm {
  return {
    ...dto,
    language: toLanguageRows(dto.language),
    currency: dto.currency ?? EMPTY_PREFERENCES.currency,
  }
}

function replaceIfPresent<T>(current: T[], fromCv: T[]) {
  return fromCv.length > 0 ? fromCv : current
}

function mergeFromCv(form: PreferencesForm, fromCv: PreferencesFromCvDto, cvId: string): PreferencesForm {
  return {
    ...form,
    sourceCvId: cvId,
    desiredRoles: replaceIfPresent(form.desiredRoles, fromCv.desiredRoles),
    countryCode: replaceIfPresent(form.countryCode, fromCv.countryCode),
    city: replaceIfPresent(form.city, fromCv.city),
    seniority: replaceIfPresent(form.seniority, fromCv.seniority),
    technologies: replaceIfPresent(form.technologies, fromCv.technologies),
    language: replaceIfPresent(form.language, toLanguageRows(fromCv.language)),
    education: fromCv.education ?? form.education,
  }
}

export { fromDto, mergeFromCv, toDto }
