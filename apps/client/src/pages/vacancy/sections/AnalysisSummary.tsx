import { FileText, RefreshCw } from 'lucide-react'
import { useId } from 'react'
import { Trans, useTranslation } from 'react-i18next'

import { cvFitPercent } from '@/features/analysis/lib/fit'
import type { VacancyAnalysis } from '@/features/analysis/types'
import { formatPostedAt } from '@/features/vacancies/lib/format'
import { Button } from '@/shared/ui/button'
import { CvFitRing } from '../components/CvFitRing'

type AnalysisSummaryProps = {
  analysis: VacancyAnalysis
  onReanalyze: () => void
}

function AnalysisSummary({ analysis, onReanalyze }: AnalysisSummaryProps) {
  const { t } = useTranslation()
  const titleId = useId()

  return (
    <section
      aria-labelledby={titleId}
      className="border-border-ui bg-surface flex flex-wrap items-center gap-5 rounded-2xl border p-5"
    >
      <div className="flex shrink-0 flex-col items-center gap-1.5">
        <CvFitRing percent={cvFitPercent(analysis.requirements)} />
        <span className="text-sm font-semibold">{t('vacancyDetail.summary.cvFit')}</span>
      </div>

      <div className="flex min-w-0 flex-1 basis-80 flex-col gap-2">
        <h2 id={titleId} className="text-lg font-semibold">
          {analysis.summaryTitle}
        </h2>
        <p className="text-sm leading-relaxed">{analysis.summary}</p>

        <div className="text-text-muted flex flex-wrap items-center gap-x-4 gap-y-2 text-xs">
          <span className="flex items-center gap-1.5">
            <FileText aria-hidden="true" className="size-3.5" />
            <span>
              <Trans
                i18nKey="vacancyDetail.summary.comparedWith"
                values={{ cv: analysis.cvName }}
                components={{ strong: <strong className="text-text-body font-medium" /> }}
              />
            </span>
          </span>
          <span>{t('vacancyDetail.summary.analyzed', { when: formatPostedAt(analysis.analyzedAt, t) })}</span>
          {/* <Button type="button" variant="ghost" size="sm" icon={RefreshCw} onClick={onReanalyze}>
            {t('vacancyDetail.summary.reanalyze')}
          </Button> */}
        </div>
      </div>
    </section>
  )
}

export { AnalysisSummary }
