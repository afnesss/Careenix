import { Coins, WandSparkles } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { toast } from 'sonner'

import type { BaseCvSummary } from '@/features/cv/types'
import type { MatchedVacancy } from '@/features/vacancies/types'
import { Button } from '@/shared/ui/button'
import { Dialog, DialogClose, DialogContent, DialogDescription, DialogFooter, DialogTitle } from '@/shared/ui/dialog'
import { Label } from '@/shared/ui/label'
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/shared/ui/select'

const STEPS = ['copy', 'suggest', 'review'] as const

type ImproveCvDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  vacancy: MatchedVacancy
  baseCvs: BaseCvSummary[]
  defaultCvId: string
  credits: number
}

function ImproveCvDialog({ open, onOpenChange, vacancy, baseCvs, defaultCvId, credits }: ImproveCvDialogProps) {
  const { t } = useTranslation()
  const [cvId, setCvId] = useState(defaultCvId)

  function create() {
    onOpenChange(false)
    toast.info(t('vacancyDetail.improve.comingSoon'))
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-lg">
        <DialogTitle>{t('vacancyDetail.improve.title')}</DialogTitle>
        <DialogDescription>
          {[vacancy.title, vacancy.company.name].filter(Boolean).join(' · ')}
        </DialogDescription>

        <div className="mt-6 flex flex-col gap-1.5">
          <Label htmlFor="improve-base-cv">{t('vacancyDetail.improve.startFrom')}</Label>
          <Select value={cvId} onValueChange={setCvId}>
            <SelectTrigger id="improve-base-cv" className="w-full">
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              {baseCvs.map((cv) => (
                <SelectItem key={cv.id} value={cv.id}>
                  {cv.name ?? t('vacancyDetail.improve.untitledCv')}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        <ol className="mt-5 flex flex-col gap-3 text-sm leading-normal">
          {STEPS.map((step, index) => (
            <li key={step} className="flex gap-3">
              <span
                aria-hidden="true"
                className="bg-gold text-on-gold flex size-6 shrink-0 items-center justify-center rounded-full text-xs font-semibold"
              >
                {index + 1}
              </span>
              {t(`vacancyDetail.improve.steps.${step}`)}
            </li>
          ))}
        </ol>

        <p className="bg-surface-tint text-text-muted mt-5 flex items-center gap-2 rounded-xl px-3 py-2.5 text-sm">
          <Coins aria-hidden="true" className="text-accent size-4" />
          {t('vacancyDetail.improve.cost', { count: credits })}
        </p>

        <DialogFooter>
          <DialogClose asChild>
            <Button type="button" variant="secondary">
              {t('common.cancel')}
            </Button>
          </DialogClose>
          <Button type="button" icon={WandSparkles} onClick={create}>
            {t('vacancyDetail.improve.create')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}

export { ImproveCvDialog }
