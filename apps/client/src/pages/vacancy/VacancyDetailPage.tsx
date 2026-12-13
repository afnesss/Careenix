import { ArrowLeft, SearchX } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Link, useParams } from 'react-router'

import { useSession } from '@/features/auth/session'
import { useBaseCvs } from '@/features/cv/cv'
import { usePreferences } from '@/features/preferences/preferences'
import { useVacancy } from '@/features/vacancies/vacancy'
import { Button } from '@/shared/ui/button'
import { Container } from '@/shared/ui/container'
import { VacancyAnalysisSkeleton } from '@/shared/ui/skeletons/VacancyAnalysisSkeleton'
import { VacancyDetailSkeleton } from '@/shared/ui/skeletons/VacancyDetailSkeleton'
import { StateCard } from '@/shared/ui/state-card'
import { ImproveCvDialog } from './components/ImproveCvDialog'
import { LoginPrompt } from './components/LoginPrompt'
import { UploadCvPrompt } from './components/UploadCvPrompt'
import { CriteriaPanel } from './sections/CriteriaPanel'
import { CvAnalysis } from './sections/CvAnalysis'
import { TailorCta } from './sections/TailorCta'
import { VacancyHeader } from './sections/VacancyHeader'

function VacancyDetailPage() {
  const { t } = useTranslation()
  const { id = '' } = useParams()
  const vacancy = useVacancy(id)
  const { data: user, isPending: isSessionPending } = useSession()
  const preferences = usePreferences()
  const baseCvs = useBaseCvs(!!user)
  const [isImproveOpen, setIsImproveOpen] = useState(false)

  const cvs = baseCvs.data ?? []
  const baseCv = cvs.toSorted((a, b) => b.lastModifiedAt.localeCompare(a.lastModifiedAt))[0]
  const openImprove = user && baseCv ? () => setIsImproveOpen(true) : undefined

  function renderAnalysis(originalUrl: string | null) {
    if (isSessionPending) return <VacancyAnalysisSkeleton />
    if (!user) return <LoginPrompt originalUrl={originalUrl} />
    if (baseCvs.isPending) return <VacancyAnalysisSkeleton />
    if (!baseCv) return <UploadCvPrompt />
    return <CvAnalysis vacancyId={id} cvName={baseCv.name ?? t('vacancyDetail.improve.untitledCv')} />
  }

  function renderContent() {
    if (vacancy.isPending) return <VacancyDetailSkeleton />

    if (!vacancy.data) {
      return (
        <StateCard icon={<SearchX />} title={t('vacancyDetail.notFound.title')} description={t('vacancyDetail.notFound.description')}>
          <Button asChild variant="secondary">
            <Link to="/jobs">{t('vacancyDetail.back')}</Link>
          </Button>
        </StateCard>
      )
    }

    const data = vacancy.data

    return (
      <>
        <Link
          to="/jobs"
          className="text-accent hover:text-soft-ink inline-flex items-center gap-1.5 self-start text-sm font-medium"
        >
          <ArrowLeft aria-hidden="true" className="size-4" />
          {t('vacancyDetail.back')}
        </Link>

        <VacancyHeader vacancy={data} onImprove={openImprove} />

        <div className="grid items-start gap-5 lg:grid-cols-[1fr_20rem]">
          <div className="flex min-w-0 flex-col gap-5">{renderAnalysis(data.source.url)}</div>

          {user && (preferences.data || openImprove) && (
            <aside className="flex flex-col gap-5">
              {preferences.data && <CriteriaPanel vacancy={data} preferences={preferences.data} />}
              {openImprove && <TailorCta onImprove={openImprove} />}
            </aside>
          )}
        </div>

        {user && baseCv && (
          <ImproveCvDialog
            open={isImproveOpen}
            onOpenChange={setIsImproveOpen}
            vacancy={data}
            baseCvs={cvs}
            defaultCvId={baseCv.id}
            credits={user.creditBalance}
          />
        )}
      </>
    )
  }

  return (
    <div className="bg-bg text-text-body min-h-dvh">
      <main id="main" className="pt-14">
        <Container className="flex flex-col gap-5 py-6 pb-16">{renderContent()}</Container>
      </main>
    </div>
  )
}

export default VacancyDetailPage
