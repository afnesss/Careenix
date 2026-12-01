import { FileX2, Loader2 } from 'lucide-react'
import { useTranslation } from 'react-i18next'
import { Link, useParams } from 'react-router'

import { useSession } from '@/features/auth/session'
import { useCv } from '@/features/cv/cv'
import { emptyCv } from '@/features/cv/lib/emptyCv'
import { Button } from '@/shared/ui/button'
import { Container } from '@/shared/ui/container'
import { StatusCard } from '@/shared/ui/status-card'
import { CvEditor, toFormValues } from './components/CvEditor'

const CvEditorPage = () => {
  const { t, i18n } = useTranslation()
  const { id = '' } = useParams()
  const { data: user } = useSession()
  const isDraft = id === 'draft'
  const { data: cv, isPending, isError } = useCv(id, !isDraft)

  return (
    <div className="bg-bg text-text-body flex min-h-dvh flex-col lg:h-dvh lg:overflow-clip">
      <main id="main" className="flex flex-1 flex-col pt-14 lg:min-h-0">
        <Container className="flex max-w-[1920px] flex-1 flex-col py-4 lg:min-h-0">
          {isDraft ? (
            user && <CvEditor id={null} cv={emptyCv(user, i18n.resolvedLanguage ?? 'en')} />
          ) : isPending ? (
            <div className="text-text-muted flex flex-1 items-center justify-center gap-3">
              <Loader2
                aria-hidden="true"
                className="size-6 animate-spin motion-reduce:animate-none"
              />
              <p>{t('common.loading')}</p>
            </div>
          ) : isError || !cv ? (
            <div className="flex flex-1 items-center justify-center py-16">
              <div className="border-border-ui bg-surface w-full max-w-md rounded-3xl border p-8 shadow-md">
                <StatusCard
                  icon={FileX2}
                  tone={isError ? 'error' : 'neutral'}
                  title={isError ? t('common.somethingWentWrong') : t('cv.editor.notFound.title')}
                  description={t('cv.editor.notFound.description')}
                >
                  <Button size="lg" asChild className="w-full">
                    <Link to="/cv">{t('cv.editor.back')}</Link>
                  </Button>
                </StatusCard>
              </div>
            </div>
          ) : (
            <CvEditor key={cv.id} id={cv.id} cv={toFormValues(cv)} />
          )}
        </Container>
      </main>
    </div>
  )
}

export default CvEditorPage
