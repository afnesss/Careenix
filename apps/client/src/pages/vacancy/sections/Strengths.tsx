import { ThumbsUp } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { BulletList } from '../components/BulletList'
import { SectionCard } from '../components/SectionCard'

function Strengths({ strengths }: { strengths: string[] }) {
  const { t } = useTranslation()

  return (
    <SectionCard icon={ThumbsUp} iconTone="success" title={t('vacancyDetail.strengths.title')}>
      <BulletList items={strengths} dotClassName="bg-success" />
    </SectionCard>
  )
}

export { Strengths }
