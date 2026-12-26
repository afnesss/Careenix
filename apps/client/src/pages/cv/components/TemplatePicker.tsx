import { Check } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { SAMPLE_CV } from '@/features/cv/lib/sampleCv'
import { CV_TEMPLATES } from '@/features/cv/lib/templates'
import { cn } from '@/shared/lib/cn'
import { CvPreview } from './CvPreview'

function TemplatePicker({
  value,
  onChange,
  className,
}: {
  value: string
  onChange: (id: string) => void
  className?: string
}) {
  const { t } = useTranslation()

  return (
    <div
      role="radiogroup"
      aria-label={t('cv.editor.templates')}
      className={cn('flex gap-3 overflow-x-auto pb-1 lg:flex-col lg:overflow-x-visible', className)}
    >
      {CV_TEMPLATES.map((id) => {
        const isActive = id === value

        return (
          <button
            key={id}
            type="button"
            role="radio"
            aria-checked={isActive}
            onClick={() => onChange(id)}
            className={cn(
              'bg-surface flex w-28 shrink-0 cursor-pointer flex-col gap-2 rounded-2xl border-2 p-2 text-left text-sm transition-colors duration-150 lg:w-full',
              'focus-visible:outline-gold-ink outline-none focus-visible:outline-2 focus-visible:outline-offset-2',
              'motion-reduce:transition-none',
              isActive
                ? 'border-gold bg-gold/10 font-semibold'
                : 'border-border-ui hover:border-text-body/25',
            )}
          >
            <span
              aria-hidden="true"
              className={cn(
                'pointer-events-none relative w-full rounded-lg transition-colors duration-150',
                isActive ? 'bg-soft' : 'bg-surface-tint',
              )}
            >
              <CvPreview cv={{ ...SAMPLE_CV, templateId: id }} />
              {isActive && (
                <span className="bg-gold text-chrome absolute top-1.5 right-1.5 flex size-5 items-center justify-center rounded-full shadow-md">
                  <Check className="size-3" />
                </span>
              )}
            </span>
            {t(`cv.templates.${id}`)}
          </button>
        )
      })}
    </div>
  )
}

export { TemplatePicker }
