import { Briefcase, Building2, MapPin, Plus } from 'lucide-react'
import { useFieldArray, useFormContext } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv, CvExperience } from '@/features/cv/types'
import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { EditorSection } from '../EditorSection'
import { newId, nullable, TextAreaField, useErrorText } from '../fields'
import { DateRangeFields } from './DateRangeFields'
import { HighlightsField } from './HighlightsField'
import { ItemCard } from './ItemCard'

function emptyExperience(): CvExperience {
  return {
    id: newId(),
    title: '',
    company: '',
    city: null,
    countryCode: null,
    isRemote: false,
    startDate: null,
    endDate: null,
    isCurrent: false,
    description: null,
    highlights: [],
    technologies: [],
    domains: [],
  }
}

function ExperienceSection() {
  const { t } = useTranslation()
  const errorText = useErrorText()
  const {
    control,
    register,
    formState: { errors },
  } = useFormContext<Cv>()
  const { fields, append, remove } = useFieldArray({
    control,
    name: 'content.experience',
    keyName: 'key',
  })

  return (
    <EditorSection
      title={t('cv.editor.sections.experience')}
      icon={Briefcase}
      count={fields.length}
    >
      {fields.map((field, index) => {
        const itemErrors = errors.content?.experience?.[index]

        return (
          <ItemCard
            index={index}
            key={field.key}
            removeLabel={t('cv.editor.removeItem')}
            onRemove={() => remove(index)}
          >
            <FormField
              size="default"
              label={t('cv.editor.fields.jobTitle')}
              icon={Briefcase}
              {...register(`content.experience.${index}.title`)}
              error={errorText(itemErrors?.title)}
            />
            <div className="grid gap-4 sm:grid-cols-2">

              <FormField
                size="default"
                label={t('cv.editor.fields.company')}
                icon={Building2}
                {...register(`content.experience.${index}.company`)}
                error={errorText(itemErrors?.company)}
              />
              <FormField
                size="default"
                label={t('cv.editor.fields.city')}
                icon={MapPin}
                {...register(`content.experience.${index}.city`, nullable)}
                error={errorText(itemErrors?.city)}
              />
            </div>

            <DateRangeFields path={`content.experience.${index}`} />

            <TextAreaField
              label={t('cv.editor.fields.description')}
              {...register(`content.experience.${index}.description`, nullable)}
              error={errorText(itemErrors?.description)}
            />

            <HighlightsField path={`content.experience.${index}`} />
          </ItemCard>
        )
      })}

      <Button
        type="button"
        variant="secondary"
        size="sm"
        icon={Plus}
        className="self-start"
        onClick={() => append(emptyExperience())}
      >
        {t('cv.editor.addExperience')}
      </Button>
    </EditorSection>
  )
}

export { ExperienceSection }
