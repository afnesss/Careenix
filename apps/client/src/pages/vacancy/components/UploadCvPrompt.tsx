import { FileUp } from 'lucide-react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router'

import { Button } from '@/shared/ui/button'
import { StateCard } from '@/shared/ui/state-card'

function UploadCvPrompt() {
  const { t } = useTranslation()

  return (
    <StateCard icon={<FileUp />} title={t('vacancyDetail.uploadCv.title')} description={t('vacancyDetail.uploadCv.description')}>
      <Button asChild>
        <Link to="/cv">{t('vacancyDetail.uploadCv.button')}</Link>
      </Button>
    </StateCard>
  )
}

export { UploadCvPrompt }
