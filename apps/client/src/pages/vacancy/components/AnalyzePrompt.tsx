import { WandSparkles } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Button } from '@/shared/ui/button'

type AnalyzePromptProps = {
  cvName: string
  onAnalyze: () => void
}

function AnalyzePrompt({ cvName, onAnalyze }: AnalyzePromptProps) {
  const { t } = useTranslation()

  return (
    <section className="border-border-ui bg-surface flex flex-wrap items-center gap-x-5 gap-y-4 rounded-2xl border p-5">
      <span aria-hidden="true" className="bg-soft text-soft-ink flex size-12 shrink-0 items-center justify-center rounded-2xl">
        <WandSparkles className="size-6" />
      </span>
      <div className="flex min-w-0 flex-1 basis-72 flex-col gap-1">
        <h2 className="text-lg font-semibold">{t('vacancyDetail.analyze.title')}</h2>
        <p className="text-text-muted text-sm">{t('vacancyDetail.analyze.description', { cv: cvName })}</p>
      </div>
      <Button type="button" onClick={onAnalyze}>
        {t('vacancyDetail.analyze.button')}
        <span className="font-medium opacity-80">· {t('vacancyDetail.credits', { count: 1 })}</span>
      </Button>
    </section>
  )
}

export { AnalyzePrompt }
