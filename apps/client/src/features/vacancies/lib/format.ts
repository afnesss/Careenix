import type { TFunction } from 'i18next'

import { DAY_MS, HOUR_MS, MINUTE_MS, NBSP } from '../constants'
import type { MatchedVacancy, RemoteType } from '../types'

function formatAmount(value: number) {
  return new Intl.NumberFormat('en')
    .formatToParts(value)
    .map((part) => (part.type === 'group' ? NBSP : part.value))
    .join('')
}

type SalaryParts = { amount: string; suffix: string }

function salaryParts(vacancy: MatchedVacancy, t: TFunction): SalaryParts | null {
  if (!vacancy.salary) return null

  const { min, max, currency, unit } = vacancy.salary
  if (min === null && max === null) return null

  const suffix = `${currency ?? ''}${unit ? t(`vacancy.salary.unit.${unit}`) : ''}`

  if (min !== null && max !== null) {
    return {
      amount: `${formatAmount(min)}${NBSP}–${NBSP}${formatAmount(max)}`,
      suffix,
    }
  }

  if (min !== null) {
    return { amount: t('vacancy.salary.from', { amount: formatAmount(min) }), suffix }
  }

  return { amount: t('vacancy.salary.upTo', { amount: formatAmount(max ?? 0) }), suffix }
}

function formatSalary(vacancy: MatchedVacancy, t: TFunction): string | null {
  const parts = salaryParts(vacancy, t)
  if (!parts) return null

  return parts.suffix ? `${parts.amount} ${parts.suffix}` : parts.amount
}

function formatRemote(remoteType: RemoteType[], t: TFunction): string | null {
  const labels = remoteType.map((value) => t(`vacancy.remote.${value}`))

  return labels.length > 0 ? labels.join(' · ') : null
}

function formatLocation(vacancy: MatchedVacancy): string | null {
  const cities = vacancy.location.city.map((value) => value.trim()).filter(Boolean)
  const country = vacancy.location.countryCode.map((value) => value.trim()).filter(Boolean)[0] ?? null

  if (cities.length > 0) {
    const head = cities.slice(0, 2).join(' · ')
    const overflow = cities.length > 2 ? ` +${cities.length - 2}` : ''

    return country ? `${head}${overflow}, ${country}` : `${head}${overflow}`
  }

  return country
}

function remoteBadge(vacancy: MatchedVacancy, t: TFunction): string | null {
  return formatRemote(vacancy.location.remoteType, t)
}

function employmentBadges(vacancy: MatchedVacancy, t: TFunction): string[] {
  return vacancy.employmentType
    .filter((value) => value !== 'full-time')
    .map((value) => t(`vacancy.employment.${value}`))
}

function splitTechnologies(vacancy: MatchedVacancy, limit: number) {
  const list = vacancy.technologies.map((value) => value.trim()).filter(Boolean)

  return { visible: list.slice(0, limit), overflow: Math.max(list.length - limit, 0) }
}

function formatPostedAt(postedAt: string | null, t: TFunction): string | null {
  if (!postedAt) return null

  const posted = new Date(postedAt)
  if (Number.isNaN(posted.getTime())) return null

  const elapsed = Date.now() - posted.getTime()
  const minutes = Math.floor(elapsed / MINUTE_MS)
  const hours = Math.floor(elapsed / HOUR_MS)
  const days = Math.floor(elapsed / DAY_MS)
  if (minutes <= 0) return t('vacancy.posted.justNow')
  if (hours <= 0) return t('vacancy.posted.minutes', { count: minutes })
  if (days <= 0) return t('vacancy.posted.hours', { count: hours })
  if (days === 1) return t('vacancy.posted.yesterday')
  if (days < 7) return t('vacancy.posted.days', { count: days })
  if (days < 30) return t('vacancy.posted.weeks', { count: Math.floor(days / 7) })

  return t('vacancy.posted.months', { count: Math.floor(days / 30) })
}

function companyInitials(company: string | null): string | null {
  if (!company) return null

  const words = company.split(/[\s.·-]+/).filter(Boolean)
  if (words.length === 0) return null

  return words
    .slice(0, 2)
    .map((word) => word.charAt(0).toUpperCase())
    .join('')
}

export {
  companyInitials,
  employmentBadges,
  formatLocation,
  formatPostedAt,
  formatRemote,
  formatSalary,
  remoteBadge,
  salaryParts,
  splitTechnologies,
}
