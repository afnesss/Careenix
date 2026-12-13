import { Briefcase } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import type { VacancyAnalysis } from '@/features/analysis/types'
import { Chip } from '@/features/vacancies/components'
import { BulletList } from '../components/BulletList'
import { SectionCard } from '../components/SectionCard'

function AboutRole({ analysis }: { analysis: VacancyAnalysis }) {
  const { t } = useTranslation()

  return (
    <SectionCard
      icon={Briefcase}
      title={t('vacancyDetail.about.title')}
      aside={<Chip className="bg-soft text-soft-ink font-medium">{t('vacancyDetail.about.personalized')}</Chip>}
    >
      <p className="text-sm leading-relaxed">{analysis.roleSummary}</p>
      <h3 className="text-text-muted font-sans text-xs font-semibold tracking-wide uppercase">
        {t('vacancyDetail.about.responsibilities')}
      </h3>
      <BulletList items={analysis.responsibilities} dotClassName="bg-gold" />
    </SectionCard>
  )
}

export { AboutRole }
