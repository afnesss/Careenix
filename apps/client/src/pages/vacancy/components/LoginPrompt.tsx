import { Lock } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { useAuthDialog } from '@/features/auth/hooks/useAuthDialog'
import { Button } from '@/shared/ui/button'
import { StateCard } from '@/shared/ui/state-card'

function LoginPrompt({ originalUrl }: { originalUrl: string | null }) {
  const { t } = useTranslation()
  const { openAuth } = useAuthDialog()

  return (
    <StateCard icon={<Lock />} title={t('vacancyDetail.login.title')} description={t('vacancyDetail.login.description')}>
      <Button type="button" onClick={() => openAuth('login')}>
        {t('vacancyDetail.login.button')}
      </Button>
      {originalUrl && (
        <Button asChild variant="secondary">
          <a href={originalUrl} target="_blank" rel="noopener noreferrer">
            {t('vacancyDetail.openOriginal')}
          </a>
        </Button>
      )}
    </StateCard>
  )
}

export { LoginPrompt }
