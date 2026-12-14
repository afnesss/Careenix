import { CircleAlert, Clock, RefreshCw } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { type AnalysisCv, AnalysisError, useAnalyzeVacancy, useVacancyAnalysis } from '@/features/analysis/analysis'
import { Alert } from '@/shared/ui/alert'
import { Button } from '@/shared/ui/button'
import { VacancyAnalysisSkeleton } from '@/shared/ui/skeletons/VacancyAnalysisSkeleton'
import { AnalysisProgress } from '../components/AnalysisProgress'
import { AnalyzeCta, type CvOption } from '../components/AnalyzeCta'
import { AboutRole } from './AboutRole'
import { AnalysisSummary } from './AnalysisSummary'
import { Improvements } from './Improvements'
import { Requirements } from './Requirements'
import { Strengths } from './Strengths'

type CvAnalysisProps = {
  vacancyId: string
  cvs: CvOption[]
}

function CvAnalysis({ vacancyId, cvs }: CvAnalysisProps) {
  const { t } = useTranslation()
  const analysis = useVacancyAnalysis(vacancyId, true)
  const analyze = useAnalyzeVacancy(vacancyId)
  const runAnalysis = (cv: AnalysisCv) => analyze.mutate(cv)

  if (analysis.isPending) return <VacancyAnalysisSkeleton />
  if (analyze.isPending) return <AnalysisProgress />

  const isRateLimited = analyze.error instanceof AnalysisError && analyze.error.kind === 'rate-limit'
  const errorAlert = analyze.isError && (
    <Alert
      icon={isRateLimited ? Clock : CircleAlert}
      tone={isRateLimited ? 'neutral' : 'error'}
      action={
        !isRateLimited && (
          <Button type="button" variant="secondary" size="sm" onClick={() => runAnalysis(analyze.variables!)}>
            {t('common.tryAgain')}
          </Button>
        )
      }
    >
      {t(isRateLimited ? 'vacancyDetail.errors.rateLimit' : 'vacancyDetail.errors.failed')}
    </Alert>
  )

  if (!analysis.data) {
    return (
      <div className="flex flex-col gap-4">
        {errorAlert}
        <AnalyzeCta cvs={cvs} onAnalyze={runAnalysis} />
      </div>
    )
  }

  const result = analysis.data
  const reanalyze = () => runAnalysis({ id: result.cvId, name: result.cvName })

  return (
    <div className="flex flex-col gap-5">
      {errorAlert}
      {result.isStale && (
        <Alert
          icon={RefreshCw}
          tone="warning"
          action={
            <Button type="button" variant="secondary" size="sm" onClick={reanalyze}>
              {t('vacancyDetail.summary.reanalyze')} · {t('vacancyDetail.credits', { count: 1 })}
            </Button>
          }
        >
          <strong className="font-semibold">{t('vacancyDetail.stale.title')}</strong> {t('vacancyDetail.stale.description')}
        </Alert>
      )}
      <AnalysisSummary analysis={result} onReanalyze={reanalyze} />
      <AboutRole analysis={result} />
      <Requirements requirements={result.requirements} />
      <Strengths strengths={result.strengths} />
      <Improvements improvements={result.improvements} />
    </div>
  )
}

export { CvAnalysis }
