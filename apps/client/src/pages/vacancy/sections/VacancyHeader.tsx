import { Briefcase, Clock, ExternalLink, MapPin, WandSparkles, Wallet } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Chip, CompanyAvatar, SeniorityProgress, SourceTag } from '@/features/vacancies/components'
import {
  employmentBadges,
  formatLocation,
  formatPostedAt,
  formatSalary,
  remoteBadge,
} from '@/features/vacancies/lib/format'
import { criterionLabel, matchTone } from '@/features/vacancies/lib/match'
import { seniorityMeter } from '@/features/vacancies/lib/seniority'
import type { MatchedVacancy } from '@/features/vacancies/types'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'

type VacancyHeaderProps = {
  vacancy: MatchedVacancy
  onImprove?: () => void
}

function VacancyHeader({ vacancy, onImprove }: VacancyHeaderProps) {
  const { t } = useTranslation()
  const percent = vacancy.match?.percent ?? null
  const matched = (vacancy.match?.criteria ?? []).map((criterion) => criterionLabel(criterion, t))
  const employment = employmentBadges(vacancy, t)
  const location = formatLocation(vacancy)
  const remote = remoteBadge(vacancy, t)
  const salary = formatSalary(vacancy, t)
  const posted = formatPostedAt(vacancy.postedAt, t)
  const meter = seniorityMeter(vacancy, t)

  return (
    <article className="bg-surface overflow-hidden rounded-2xl shadow-md">
      <div className={cn('flex items-center justify-between gap-3 px-5 py-1.5', matchTone(percent))}>
        {matched.length > 0 ? (
          <>
            <Chip className="bg-current/10 font-medium sm:hidden">
              {t('vacancy.card.matches', { count: matched.length })}
            </Chip>
            <ul className="flex flex-wrap gap-1 max-sm:hidden">
              {matched.map((criterion) => (
                <li key={criterion}>
                  <Chip className="bg-current/10 font-medium">{criterion}</Chip>
                </li>
              ))}
            </ul>
          </>
        ) : (
          <p className="font-mono text-[0.7rem] tracking-wide uppercase opacity-80">{t('vacancy.card.freeBrowse')}</p>
        )}

        {percent !== null && (
          <p className="shrink-0 text-sm font-semibold tabular-nums">
            {percent}% <span className="font-medium">{t('vacancyDetail.preferencesFit')}</span>
          </p>
        )}
      </div>

      <div className="grid gap-5 px-5 py-6 sm:grid-cols-[1fr_auto]">
        <div className="flex min-w-0 flex-col gap-3">
          <div className="flex flex-wrap items-start gap-2.5">
            <h1 className="text-xl md:text-3xl leading-tight font-semibold text-balance">{vacancy.title}</h1>
            {employment.length > 0 && (
              <span className="text-accent mt-2 text-[0.7rem] font-medium tracking-wide uppercase">
                {employment.join(' / ')}
              </span>
            )}
          </div>

          <div className="text-text-muted flex flex-wrap items-center gap-x-3 gap-y-1 text-sm">
            <CompanyAvatar
              company={vacancy.company.name}
              logoUrl={vacancy.company.logoUrl}
              className="size-7 rounded-md"
              labelClassName="text-[0.65rem]"
            />
            <span className="text-text-body font-medium">
              {vacancy.company.name ?? t('vacancy.card.companyNotStated')}
            </span>
            {location && (
              <span className="flex items-center gap-1.5">
                <MapPin aria-hidden="true" className="size-4" />
                {location}
              </span>
            )}
            {remote && (
              <span className="flex items-center gap-1.5">
                <Briefcase aria-hidden="true" className="size-4" />
                {remote}
              </span>
            )}
          </div>

          {vacancy.technologies.length > 0 && (
            <ul className="mt-1 flex flex-wrap gap-1.5">
              {vacancy.technologies.map((tech) => (
                <li
                  key={tech}
                  className="bg-surface-tint text-text-muted dark:bg-soft dark:text-soft-ink rounded-md px-2 py-0.5 font-mono text-xs"
                >
                  {tech}
                </li>
              ))}
            </ul>
          )}
        </div>

        <div className="flex flex-col items-start gap-3 sm:items-end">
          <span className="flex items-center gap-1.5 text-sm">
            <Wallet aria-hidden="true" className="text-text-muted size-4" />
            {salary ? (
              <span className="font-medium tabular-nums">{salary}</span>
            ) : (
              <span className="text-text-muted italic">{t('vacancy.salary.notStated')}</span>
            )}
          </span>
          {meter && <SeniorityProgress meter={meter} />}
        </div>
      </div>

      <div className="border-border-ui flex flex-wrap items-center justify-between gap-3 border-t px-5 py-2.5">
        <div className="text-text-muted flex min-w-0 items-center gap-3 text-xs max-sm:flex-col max-sm:items-start max-sm:gap-1">
          <SourceTag name={vacancy.source.name} logoUrl={vacancy.source.logoUrl} />
          {posted && (
            <span className="flex items-center gap-1.5">
              <Clock aria-hidden="true" className="size-3.5" />
              {posted}
            </span>
          )}
        </div>

        <div className="flex flex-wrap gap-2">
          {vacancy.source.url && (
            <Button asChild variant="secondary" className="max-md:w-9 max-md:px-0">
              <a href={vacancy.source.url} target="_blank" rel="noopener noreferrer">
                <span className="max-md:sr-only">{t('vacancyDetail.openOriginal')}</span>
                <ExternalLink aria-hidden="true" />
              </a>
            </Button>
          )}
          {onImprove && (
            <Button type="button" icon={WandSparkles} onClick={onImprove}>
              <span className="sm:hidden">{t('vacancyDetail.improve.buttonShort')}</span>
              <span className="max-sm:hidden">{t('vacancyDetail.improve.button')}</span>
            </Button>
          )}
        </div>
      </div>
    </article>
  )
}

export { VacancyHeader }
