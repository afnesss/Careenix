import { Coins, FileText, WandSparkles } from 'lucide-react'
import { Trans, useTranslation } from 'react-i18next'
import { toast } from 'sonner'

import type { MatchedVacancy } from '@/features/vacancies/types'
import { Button } from '@/shared/ui/button'
import { Dialog, DialogClose, DialogContent, DialogDescription, DialogFooter, DialogTitle } from '@/shared/ui/dialog'

const STEPS = ['copy', 'suggest', 'review'] as const

type ImproveCvDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  vacancy: MatchedVacancy
  cvName: string
  credits: number
}

function ImproveCvDialog({ open, onOpenChange, vacancy, cvName, credits }: ImproveCvDialogProps) {
  const { t } = useTranslation()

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

        <div className="bg-surface-tint text-text-muted mt-6 flex gap-2.5 rounded-xl px-3.5 py-3 text-sm">
          <FileText aria-hidden="true" className="mt-0.5 size-4 shrink-0" />
          <div className="flex flex-col gap-0.5">
            <span>
              <Trans
                i18nKey="vacancyDetail.improve.basedOn"
                values={{ cv: cvName }}
                components={{ strong: <strong className="text-text-body font-semibold" /> }}
              />
            </span>
            {/* <span className="text-xs">{t('vacancyDetail.improve.basedOnHint')}</span> */}
          </div>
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
