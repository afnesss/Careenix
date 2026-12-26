import { LoaderCircle } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Button } from '@/shared/ui/button'
import { VacancyAnalysisSkeleton } from '@/shared/ui/skeletons/VacancyAnalysisSkeleton'

function AnalysisProgress() {
  const { t } = useTranslation()

  return (
    <div role="status" aria-live="polite" className="flex flex-col gap-4">
      <div className="border-border-ui bg-surface flex items-center gap-3 rounded-2xl border px-5 py-3.5">
        <LoaderCircle aria-hidden="true" className="text-accent size-5 animate-spin motion-reduce:animate-none" />
        <p className="flex-1 text-sm font-medium">{t('vacancyDetail.analyze.progress')}</p>
        <Button type="button" size="sm" disabled>
          {t('vacancyDetail.analyze.analyzing')}
        </Button>
      </div>
      <VacancyAnalysisSkeleton />
    </div>
  )
}

export { AnalysisProgress }
