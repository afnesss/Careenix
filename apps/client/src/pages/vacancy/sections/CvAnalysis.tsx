import { CircleAlert, Clock, Coins, RefreshCw } from 'lucide-react'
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

const ERROR_VIEWS = {
  failed: { icon: CircleAlert, tone: 'error', message: 'vacancyDetail.errors.failed' },
  'rate-limit': { icon: Clock, tone: 'neutral', message: 'vacancyDetail.errors.rateLimit' },
  'no-credits': { icon: Coins, tone: 'warning', message: 'vacancyDetail.errors.noCredits' },
} as const

type CvAnalysisProps = {
  vacancyId: string
  cvs: CvOption[]
  defaultCvId: string | null
}

function CvAnalysis({ vacancyId, cvs, defaultCvId }: CvAnalysisProps) {
  const { t } = useTranslation()
  const analysis = useVacancyAnalysis(vacancyId, true)
  const analyze = useAnalyzeVacancy(vacancyId)
  const runAnalysis = (cv: AnalysisCv) => analyze.mutate(cv)

  if (analysis.isPending) return <VacancyAnalysisSkeleton />
  if (analyze.isPending) return <AnalysisProgress />

  const errorKind = analyze.error instanceof AnalysisError ? analyze.error.kind : 'failed'
  const errorView = ERROR_VIEWS[errorKind]
  const errorAlert = analyze.isError && (
    <Alert
      icon={errorView.icon}
      tone={errorView.tone}
      action={
        errorKind === 'failed' && (
          <Button type="button" variant="secondary" size="sm" onClick={() => runAnalysis(analyze.variables!)}>
            {t('common.tryAgain')}
          </Button>
        )
      }
    >
      {t(errorView.message)}
    </Alert>
  )

  if (!analysis.data) {
    return (
      <div className="flex flex-col gap-4">
        {errorAlert}
        <AnalyzeCta cvs={cvs} defaultCvId={defaultCvId} onAnalyze={runAnalysis} />
      </div>
    )
  }

  const result = analysis.data
  const reanalyze = () => runAnalysis({ id: result.cvId, name: result.cvName ?? '' })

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
      <AnalysisSummary analysis={result} />
      <AboutRole analysis={result} />
      <Requirements requirements={result.requirements} />
      {result.strengths.length > 0 && <Strengths strengths={result.strengths} />}
      <Improvements improvements={result.improvements} />
    </div>
  )
}

export { CvAnalysis }
