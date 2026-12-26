export function formatMonthYear(value: string, locale: string) {
  const [year, month] = value.split('-').map(Number)
  if (!month) return String(year)

  return new Intl.DateTimeFormat(locale, { month: 'short', year: 'numeric' }).format(
    new Date(year, month - 1, 1),
  )
}
