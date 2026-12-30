import { FileText } from 'lucide-react'
import { useId } from 'react'
import { Trans, useTranslation } from 'react-i18next'

import { CvFitRing } from '@/features/analysis/components/CvFitRing'
import { StatusBreakdown } from '@/features/analysis/components/StatusBreakdown'
import type { VacancyAnalysis } from '@/features/analysis/types'
import { formatPostedAt } from '@/features/vacancies/lib/format'

type AnalysisSummaryProps = {
  analysis: VacancyAnalysis
}

function AnalysisSummary({ analysis }: AnalysisSummaryProps) {
  const { t } = useTranslation()
  const titleId = useId()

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

      <StatusBreakdown requirements={analysis.requirements} className="col-span-2 sm:col-span-1" />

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
