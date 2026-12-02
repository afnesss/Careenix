import { Briefcase, Building2, HandHeart, MapPin, Plus } from 'lucide-react'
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

type ExperienceSectionKey = 'experience' | 'volunteer'

const config = {
  experience: {
    icon: Briefcase,
    titleLabel: 'cv.editor.fields.jobTitle',
    companyLabel: 'cv.editor.fields.company',
    addLabel: 'cv.editor.addExperience',
  },
  volunteer: {
    icon: HandHeart,
    titleLabel: 'cv.editor.fields.role',
    companyLabel: 'cv.editor.fields.organization',
    addLabel: 'cv.editor.addVolunteer',
  },
}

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

function ExperienceSection({ section }: { section: ExperienceSectionKey }) {
  const { t } = useTranslation()
  const errorText = useErrorText()
  const {
    control,
    register,
    formState: { errors },
  } = useFormContext<Cv>()
  const { fields, append, remove } = useFieldArray({
    control,
    name: `content.${section}`,
    keyName: 'key',
  })
  const { icon, titleLabel, companyLabel, addLabel } = config[section]

  return (
    <EditorSection section={section} icon={icon} count={fields.length}>
      {fields.map((field, index) => {
        const itemErrors = errors.content?.[section]?.[index]

        return (
          <ItemCard
            index={index}
            key={field.key}
            removeLabel={t('cv.editor.removeItem')}
            onRemove={() => remove(index)}
          >
            <FormField
              size="default"
              label={t(titleLabel)}
              icon={icon}
              {...register(`content.${section}.${index}.title`)}
              error={errorText(itemErrors?.title)}
            />
            <div className="grid gap-4 sm:grid-cols-2">

              <FormField
                size="default"
                label={t(companyLabel)}
                icon={Building2}
                {...register(`content.${section}.${index}.company`)}
                error={errorText(itemErrors?.company)}
              />
              <FormField
                size="default"
                label={t('cv.editor.fields.city')}
                icon={MapPin}
                {...register(`content.${section}.${index}.city`, nullable)}
                error={errorText(itemErrors?.city)}
              />
            </div>

            <DateRangeFields path={`content.${section}.${index}`} />

            <TextAreaField
              label={t('cv.editor.fields.description')}
              {...register(`content.${section}.${index}.description`, nullable)}
              error={errorText(itemErrors?.description)}
            />

            <HighlightsField path={`content.${section}.${index}`} />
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
        {t(addLabel)}
      </Button>
    </EditorSection>
  )
}

export { emptyExperience, ExperienceSection }
