function formatCvDate(iso: string, language: string | undefined) {
  const date = new Date(iso)
  if (Number.isNaN(date.getTime())) return iso

  return date.toLocaleDateString(language, { day: '2-digit', month: '2-digit', year: 'numeric' })
}

export { formatCvDate }
