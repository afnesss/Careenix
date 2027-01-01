import { isAxiosError } from 'axios'
import { ArrowLeft, CircleAlert, SearchX } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Link, useParams } from 'react-router'

import { useVacancyAnalysis } from '@/features/analysis/analysis'
import { useSession } from '@/features/auth/session'
import { useBaseCvs, useOptimizedCvs } from '@/features/cv/cv'
import { usePreferences } from '@/features/preferences/preferences'
import { useVacancy } from '@/features/vacancies/vacancy'
import { Button } from '@/shared/ui/button'
import { Container } from '@/shared/ui/container'
import { VacancyAnalysisSkeleton } from '@/shared/ui/skeletons/VacancyAnalysisSkeleton'
import { VacancyDetailSkeleton } from '@/shared/ui/skeletons/VacancyDetailSkeleton'
import { StateCard } from '@/shared/ui/state-card'
import type { CvOption } from './components/AnalyzeCta'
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
  const optimizedCvs = useOptimizedCvs(!!user)
  const [isImproveOpen, setIsImproveOpen] = useState(false)

  const untitled = t('vacancyDetail.improve.untitledCv')
  const byLastModified = (a: { lastModifiedAt: string }, b: { lastModifiedAt: string }) =>
    b.lastModifiedAt.localeCompare(a.lastModifiedAt)
  const cvs: CvOption[] = [
    ...(baseCvs.data ?? []).toSorted(byLastModified).map((cv) => ({
      id: cv.id,
      name: cv.name ?? untitled,
      kind: 'base' as const,
    })),
    ...(optimizedCvs.data ?? []).toSorted(byLastModified).map((cv) => ({
      id: cv.id,
      name: cv.name ?? cv.vacancyTitle ?? untitled,
      kind: 'optimized' as const,
    })),
  ]
  const analysis = useVacancyAnalysis(id, !!user && cvs.length > 0)
  const openImprove = user && analysis.data ? () => setIsImproveOpen(true) : undefined

  function renderAnalysis(originalUrl: string | null) {
    if (isSessionPending) return <VacancyAnalysisSkeleton />
    if (!user) return <LoginPrompt originalUrl={originalUrl} />
    if (baseCvs.isPending || optimizedCvs.isPending || preferences.isPending) return <VacancyAnalysisSkeleton />
    if (cvs.length === 0) return <UploadCvPrompt />
    return <CvAnalysis vacancyId={id} cvs={cvs} defaultCvId={preferences.data?.sourceCvId ?? null} />
  }

  function renderContent() {
    if (vacancy.isPending) return <VacancyDetailSkeleton />

    if (vacancy.isError && !(isAxiosError(vacancy.error) && vacancy.error.response?.status === 404)) {
      return (
        <StateCard
          icon={<CircleAlert />}
          title={t('vacancyDetail.loadError.title')}
          description={t('vacancyDetail.loadError.description')}
        >
          <Button variant="secondary" loading={vacancy.isRefetching} onClick={() => vacancy.refetch()}>
            {t('common.tryAgain')}
          </Button>
        </StateCard>
      )
    }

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

        {user && analysis.data && (
          <ImproveCvDialog
            open={isImproveOpen}
            onOpenChange={setIsImproveOpen}
            vacancy={data}
            cvName={analysis.data.cvName ?? untitled}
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
