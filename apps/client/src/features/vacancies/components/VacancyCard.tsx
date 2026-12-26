import { Clock, Briefcase, ExternalLink, MapPin, Wallet } from 'lucide-react'
import { useTranslation } from 'react-i18next'
import { Link, useNavigate } from 'react-router'

import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'
import { MATCH_LIMIT, TECH_LIMIT } from '../constants'
import type { VacancyCardProps } from '../types'
import {
  employmentBadges,
  formatLocation,
  formatPostedAt,
  formatSalary,
  remoteBadge,
  splitTechnologies,
} from '../lib/format'
import { criterionLabel, matchTone } from '../lib/match'
import { seniorityMeter } from '../lib/seniority'
import { Chip } from './Chip'
import { CompanyAvatar } from './CompanyAvatar'
import { SeniorityProgress } from './SeniorityProgress'
import { SourceTag } from './SourceTag'

function VacancyCard({ vacancy, salaryLabel, seniorityLabel, onOpen }: VacancyCardProps) {
  const { t } = useTranslation()
  const navigate = useNavigate()
  const detailPath = `/jobs/${vacancy.id}`
  const salary = salaryLabel ?? formatSalary(vacancy, t)
  const location = formatLocation(vacancy)
  const posted = formatPostedAt(vacancy.postedAt, t)
  const { visible, overflow } = splitTechnologies(vacancy, TECH_LIMIT)
  const remote = remoteBadge(vacancy, t)
  const matchPercent = vacancy.match?.percent ?? null
  const matched = (vacancy.match?.criteria ?? []).map((criterion) => criterionLabel(criterion, t))
  const hasMatch = matched.length > 0
  const visibleMatches = matched.slice(0, MATCH_LIMIT)
  const matchOverflow = matched.length - visibleMatches.length

  const employment = employmentBadges(vacancy, t)
  const seniority = seniorityMeter(vacancy, t)
  const meter = seniority && seniorityLabel ? { ...seniority, label: seniorityLabel.toUpperCase() } : seniority

  return (
    <article
      onClick={onOpen ?? (() => navigate(detailPath))}
      className="bg-surface flex h-full flex-col overflow-hidden rounded-2xl 
      shadow-md cursor-pointer hover:scale-101 transition-transform duration-200"
    >
      <div
        className={cn(
          'flex items-center justify-between gap-3 px-4 py-1.5',
          matchTone(matchPercent),
        )}
      >
        <div className="flex min-w-0 items-center gap-2">

          {!hasMatch &&
            <p className="mt-0.5 font-mono text-[0.7rem] tracking-wide uppercase opacity-80 [text-box-trim:trim-both]">
              {t('vacancy.card.freeBrowse')}
            </p>}

          {hasMatch && (
            <>
              <Chip className="bg-current/10 font-medium sm:hidden">
                {t('vacancy.card.matches', { count: matched.length })}
              </Chip>

              <ul className="flex flex-wrap gap-1 max-sm:hidden">
                {visibleMatches.map((criterion) => (
                  <li key={criterion}>
                    <Chip className="bg-current/10 font-medium">{criterion}</Chip>
                  </li>
                ))}
                {matchOverflow > 0 ? (
                  <li>
                    <Chip className="font-medium opacity-80">{t('vacancy.card.more', { count: matchOverflow })}</Chip>
                  </li>
                ) : null}
              </ul>
            </>
          )}
        </div>

        {matchPercent !== null ? (
          <p className="shrink-0 text-sm font-semibold tabular-nums">{matchPercent}%</p>
        ) : null}
      </div>

      <div className="grid flex-1 content-start gap-4 p-4 sm:grid-cols-[1fr_auto]">
        <div className="flex min-w-0 flex-col">
          <div className="flex min-w-0 items-start gap-2">
            <h3 className="font-display text-lg leading-tight font-semibold text-balance">
              {vacancy.title}
            </h3>

            {employment.length > 0 ? (
              <span className="text-accent mt-0.5 flex shrink-0 items-center gap-1.5 text-[0.7rem] font-medium tracking-wide uppercase">
                {employment.join(' / ')}
              </span>
            ) : null}

            {salaryLabel ? (
              <span className="ml-auto flex shrink-0 items-center gap-1.5 text-sm font-medium sm:hidden">
                <Wallet aria-hidden="true" className="text-text-muted size-4 shrink-0" />
                {salaryLabel}
              </span>
            ) : null}
          </div>

          <div className="mt-2 flex min-w-0 items-center gap-2">
            <CompanyAvatar
              company={vacancy.company.name}
              logoUrl={vacancy.company.logoUrl}
              className="size-6 rounded-md"
              labelClassName="text-[0.6rem]"
            />

            <div className="text-text-muted flex min-w-0 flex-wrap items-center gap-x-3 gap-y-0.5 text-sm">
              <p className="truncate">{vacancy.company.name ?? t('vacancy.card.companyNotStated')}</p>

              {location ? (
                <p className="flex min-w-0 items-center gap-1.5">
                  <MapPin aria-hidden="true" className="size-4 shrink-0" />
                  <span className="truncate">{location}</span>
                </p>
              ) : null}

              {remote ? (
                <p className="flex min-w-0 items-center gap-1.5">
                  <Briefcase aria-hidden="true" className="size-4 shrink-0" />
                  <span className="truncate">{remote}</span>
                </p>
              ) : null}
            </div>
          </div>

        </div>

        <div className="flex flex-col items-start gap-3 sm:col-start-2 sm:row-start-1 sm:items-end">
          <span className={cn('flex items-center gap-1.5 text-sm', salaryLabel && 'max-sm:hidden')}>
            <Wallet aria-hidden="true" className="text-text-muted size-4 shrink-0" />
            {salary ? (
              <span className="font-medium tabular-nums">{salary}</span>
            ) : (
              <span className="text-text-muted italic">{t('vacancy.salary.notStated')}</span>
            )}
          </span>

          {meter ? <SeniorityProgress meter={meter} /> : null}
        </div>

        {visible.length > 0 ? (
          <ul className="flex flex-wrap gap-1.5 sm:col-start-1 sm:row-start-2">
            {visible.map((tech) => (
              <li
                key={tech}
                className="bg-surface-tint text-text-muted dark:bg-soft dark:text-soft-ink rounded-md px-2 py-0.5 font-mono text-xs break-words"
              >
                {tech}
              </li>
            ))}
            {overflow > 0 ? (
              <li className="text-text-muted px-1.5 py-0.5 font-mono text-xs font-medium">
                +{overflow}
              </li>
            ) : null}
          </ul>
        ) : null}
      </div>

      <div className="border-border-ui mt-auto flex items-center justify-between gap-3 border-t px-4 py-2">
        <div className="text-text-muted flex min-w-0 items-center gap-3 text-xs max-sm:flex-col max-sm:items-start max-sm:gap-1">
          <SourceTag name={vacancy.source.name} logoUrl={vacancy.source.logoUrl} />

          {posted ? (
            <span className="flex items-center gap-1.5">
              <Clock aria-hidden="true" className="size-3.5 shrink-0" />
              {posted}
            </span>
          ) : null}
        </div>

        <div className="flex shrink-0 items-center gap-3">
          {vacancy.source.url ? (
            <a
              href={vacancy.source.url}
              target="_blank"
              rel="noopener noreferrer"
              title={t('vacancy.card.openOriginal', { source: vacancy.source.name })}
              aria-label={t('vacancy.card.openOriginal', { source: vacancy.source.name })}
              onClick={(event) => event.stopPropagation()}
              className="text-text-muted hover:text-text-body flex items-center gap-1 text-xs underline-offset-2 hover:underline"
            >
              <span className="max-sm:hidden">{t('vacancy.card.original')}</span>
              <ExternalLink aria-hidden="true" className="size-3.5 shrink-0" />
            </a>
          ) : null}

          {onOpen ? (
            <Button
              type="button"
              variant="secondary"
              size="sm"
              onClick={(event) => {
                event.stopPropagation()
                onOpen()
              }}
            >
              {t('vacancy.card.viewDetails')}
            </Button>
          ) : (
            <Button asChild variant="secondary" size="sm">
              <Link to={detailPath} onClick={(event) => event.stopPropagation()}>
                {t('vacancy.card.viewDetails')}
              </Link>
            </Button>
          )}
        </div>
      </div>
    </article>
  )
}

export { VacancyCard }
