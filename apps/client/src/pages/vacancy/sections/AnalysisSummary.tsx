import { FileText } from 'lucide-react'
import { useId } from 'react'
import { Trans, useTranslation } from 'react-i18next'

import {
  inStatusGroup,
  STATUS_GROUP_ORDER,
  type StatusGroup,
} from '@/features/analysis/lib/statusGroups'
import type { VacancyAnalysis } from '@/features/analysis/types'
import { formatPostedAt } from '@/features/vacancies/lib/format'
import { cn } from '@/shared/lib/cn'
import { CvFitRing } from '../components/CvFitRing'

const GROUP_TONES: Record<StatusGroup, string> = {
  met: 'bg-success',
  partial: 'bg-gold',
  missing: 'bg-orange',
}

type AnalysisSummaryProps = {
  analysis: VacancyAnalysis
}

function AnalysisSummary({ analysis }: AnalysisSummaryProps) {
  const { t } = useTranslation()
  const titleId = useId()
  const breakdown = STATUS_GROUP_ORDER.map((group) => ({
    group,
    count: analysis.requirements.filter((requirement) => inStatusGroup(requirement, group)).length,
  })).filter((item) => item.count > 0)

  return (
    <section
      aria-labelledby={titleId}
      className="border-border-ui bg-surface grid grid-cols-[auto_1fr] items-center gap-x-5 gap-y-2 rounded-2xl border p-5"
    >
      <div className="flex flex-col items-center gap-1.5 sm:row-span-4">
        <CvFitRing percent={analysis.cvFitPercent} />
        <span className="text-sm font-semibold">{t('vacancyDetail.summary.cvFit')}</span>
      </div>

      <h2 id={titleId} className="text-lg font-semibold">
        {analysis.summaryTitle}
      </h2>
      <p className="col-span-2 text-sm leading-relaxed sm:col-span-1">{analysis.summary}</p>

      <div className="col-span-2 flex flex-col gap-1.5 sm:col-span-1">
        <div aria-hidden="true" className="flex h-2 gap-0.5 overflow-hidden rounded-full">
          {breakdown.map((item) => (
            <span
              key={item.group}
              className={GROUP_TONES[item.group]}
              style={{ flexGrow: item.count }}
            />
          ))}
        </div>
        <ul className="text-text-muted flex flex-wrap gap-x-3.5 gap-y-1 text-xs">
          {breakdown.map((item) => (
            <li key={item.group} className="flex items-center gap-1.5">
              <span
                aria-hidden="true"
                className={cn('size-2 rounded-full', GROUP_TONES[item.group])}
              />
              {t(`vacancyDetail.requirements.filter.${item.group}`)}
              <strong>{item.count}</strong>
            </li>
          ))}
        </ul>
      </div>

      <div className="text-text-muted col-span-2 flex flex-wrap items-center gap-x-4 gap-y-2 text-xs sm:col-span-1">
        <span className="flex items-center gap-1.5">
          <FileText aria-hidden="true" className="size-3.5" />
          <span>
            <Trans
              i18nKey="vacancyDetail.summary.comparedWith"
              values={{ cv: analysis.cvName ?? t('vacancyDetail.improve.untitledCv') }}
              components={{ strong: <strong className="text-text-body font-medium" /> }}
            />
          </span>
        </span>
        <span>
          {t('vacancyDetail.summary.analyzed', { when: formatPostedAt(analysis.analyzedAt, t) })}
        </span>
      </div>
    </section>
  )
}

export { AnalysisSummary }
