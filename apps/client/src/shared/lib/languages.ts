export const LANGUAGE_CODES = [
  'en', 'cs', 'sk', 'uk', 'pl', 'de', 'ru', 'fr', 'es', 'it', 'pt', 'nl',
  'sv', 'da', 'no', 'fi', 'is', 'et', 'lv', 'lt', 'hu', 'ro', 'bg', 'el',
  'hr', 'sr', 'sl', 'bs', 'mk', 'sq', 'mt', 'ga', 'ca', 'eu', 'gl', 'lb',
  'be', 'ka', 'hy', 'az', 'kk', 'uz', 'tr', 'he', 'ar', 'fa', 'hi', 'ur',
  'bn', 'ta', 'vi', 'th', 'id', 'ms', 'tl', 'zh', 'ja', 'ko', 'mn', 'sw',
]

export function languageName(code: string, locale: string) {
  const name = new Intl.DisplayNames([locale], { type: 'language' }).of(code) ?? code
  return name.charAt(0).toLocaleUpperCase(locale) + name.slice(1)
}
