import { ArrowRight, FileText } from 'lucide-react'
import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router'

import { Button } from '@/shared/ui/button'

function SectionEmpty({ children }: { children: ReactNode }) {
  return (
    <div className="border-border-ui text-text-muted flex flex-col gap-3 rounded-2xl border border-dashed p-5 text-sm sm:flex-row sm:items-center sm:justify-between">
      {children}
    </div>
  )
}

function CvListEmpty({ actions }: { actions: ReactNode }) {
  const { t } = useTranslation()

  return (
    <div className="mx-auto flex max-w-md flex-col items-center py-16 text-center">
      <span
        aria-hidden="true"
        className="bg-gold-ink/20 text-gold-ink flex size-14 items-center justify-center rounded-2xl"
      >
        <FileText className="size-7" />
      </span>
      <h2 className="mt-6 text-2xl font-semibold tracking-tight">{t('cv.list.emptyTitle')}</h2>
      <p className="text-text-muted mt-3 text-sm">{t('cv.list.emptyDescription')}</p>
      <div className="mt-8">{actions}</div>
    </div>
  )
}

function NoMatchesEmpty({ query }: { query: string }) {
  const { t } = useTranslation()

  return (
    <SectionEmpty>
      <span>{t('cv.list.noMatches', { query })}</span>
    </SectionEmpty>
  )
}

function BaseCvsEmpty() {
  const { t } = useTranslation()

  return (
    <SectionEmpty>
      <span>{t('cv.list.baseEmpty')}</span>
    </SectionEmpty>
  )
}

function TailoredCvsEmpty() {
  const { t } = useTranslation()

  return (
    <SectionEmpty>
      <div aria-hidden="true" className="hidden shrink-0 items-center sm:flex">
        <span className="h-14 w-10 rounded-sm bg-white border border-border-ui" />
        <span className="bg-gold h-px w-8" />
        <span className="bg-gold size-3 rounded-full" />
        <span className="border-border-ui w-8 border-t border-dashed" />
        <span className="border-border-ui h-14 w-10 rounded-sm border border-dashed" />
      </div>
      <div className="flex min-w-0 flex-1 flex-col gap-1 sm:px-4">
        <p className="text-text-body text-base font-semibold">{t('cv.list.optimizedEmptyTitle')}</p>
        <p>{t('cv.list.optimizedEmpty')}</p>
      </div>
      <Button variant="primary" asChild className="self-start sm:self-auto">
        <Link to="/search">
          {t('cv.list.goToSearch')}
          <ArrowRight aria-hidden="true" />
        </Link>
      </Button>
    </SectionEmpty>
  )
}

export { BaseCvsEmpty, CvListEmpty, NoMatchesEmpty, TailoredCvsEmpty }
