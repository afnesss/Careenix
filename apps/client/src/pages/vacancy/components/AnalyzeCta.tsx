import { FileText, WandSparkles } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'

import type { AnalysisCv } from '@/features/analysis/analysis'
import { Button } from '@/shared/ui/button'
import { Select, SelectContent, SelectGroup, SelectItem, SelectLabel, SelectTrigger, SelectValue } from '@/shared/ui/select'

export type CvOption = AnalysisCv & {
  kind: 'base' | 'optimized'
}

type AnalyzeCtaProps = {
  cvs: CvOption[]
  defaultCvId: string | null
  onAnalyze: (cv: AnalysisCv) => void
}

const GROUPS = [
  { kind: 'base', title: 'cv.list.baseTitle' },
  { kind: 'optimized', title: 'cv.list.optimizedTitle' },
] as const

function AnalyzeCta({ cvs, defaultCvId, onAnalyze }: AnalyzeCtaProps) {
  const { t } = useTranslation()
  const [cvId, setCvId] = useState(defaultCvId ?? cvs[0].id)
  const selectedCv = cvs.find((cv) => cv.id === cvId) ?? cvs[0]

  return (
    <section className="border-border-ui bg-surface flex gap-5 rounded-2xl border p-5">
      <span aria-hidden="true" className="bg-soft text-soft-ink flex size-12 shrink-0 items-center justify-center rounded-2xl">
        <WandSparkles className="size-6" />
      </span>
      <div className="flex min-w-0 flex-1 flex-col gap-4">
        <div className="flex flex-col gap-1">
          <h2 className="text-lg font-semibold">{t('vacancyDetail.analyze.title')}</h2>
          <p className="text-text-muted text-sm">{t('vacancyDetail.analyze.description')}</p>
        </div>
        <div className="flex flex-wrap gap-3">
          <Select value={selectedCv.id} onValueChange={setCvId}>
            <SelectTrigger aria-label={t('vacancyDetail.analyze.cvLabel')} className="flex-1 basis-64">
              <span className="flex min-w-0 items-center gap-2">
                <FileText aria-hidden="true" className="text-text-muted" />
                <SelectValue />
              </span>
            </SelectTrigger>
            <SelectContent>
              {GROUPS.map((group) => {
                const items = cvs.filter((cv) => cv.kind === group.kind)
                if (items.length === 0) return null
                return (
                  <SelectGroup key={group.kind}>
                    <SelectLabel>{t(group.title)}</SelectLabel>
                    {items.map((cv) => (
                      <SelectItem key={cv.id} value={cv.id}>
                        {cv.name}
                      </SelectItem>
                    ))}
                  </SelectGroup>
                )
              })}
            </SelectContent>
          </Select>
          <Button type="button" className="max-sm:w-full" onClick={() => onAnalyze({ id: selectedCv.id, name: selectedCv.name })}>
            {t('vacancyDetail.analyze.button')}
            <span className="font-medium opacity-80">· {t('vacancyDetail.credits', { count: 1 })}</span>
          </Button>
        </div>
      </div>
    </section>
  )
}

export { AnalyzeCta }
