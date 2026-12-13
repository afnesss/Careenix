import { WandSparkles } from 'lucide-react'
import { useId } from 'react'
import { useTranslation } from 'react-i18next'

import { Button } from '@/shared/ui/button'

function TailorCta({ onImprove }: { onImprove: () => void }) {
  const { t } = useTranslation()
  const titleId = useId()

  return (
    <section aria-labelledby={titleId} className="bg-text-body text-bg flex flex-col gap-3 rounded-2xl p-5">
      <span aria-hidden="true" className="bg-gold text-on-gold flex size-9 items-center justify-center rounded-xl">
        <WandSparkles className="size-4.5" />
      </span>
      <h2 id={titleId} className="text-lg font-semibold">
        {t('vacancyDetail.tailor.title')}
      </h2>
      <p className="text-sm leading-normal opacity-80">{t('vacancyDetail.tailor.description')}</p>
      <Button type="button" size="lg" onClick={onImprove}>
        {t('vacancyDetail.improve.button')}
      </Button>
    </section>
  )
}

export { TailorCta }
