import { Award, BookOpen, GraduationCap, Plus } from 'lucide-react'
import { useFieldArray, useFormContext } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv, CvEducation } from '@/features/cv/types'
import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { EditorSection } from '../EditorSection'
import { newId, nullable, useErrorText } from '../fields'
import { DateRangeFields } from './DateRangeFields'
import { ItemCard } from './ItemCard'

function emptyEducation(): CvEducation {
  return {
    id: newId(),
    institution: '',
    city: null,
    countryCode: null,
    degree: null,
    field: null,
    level: null,
    startDate: null,
    endDate: null,
    isCurrent: false,
  }
}

function EducationSection() {
  const { t } = useTranslation()
  const errorText = useErrorText()
  const {
    control,
    register,
    formState: { errors },
  } = useFormContext<Cv>()
  const { fields, append, remove } = useFieldArray({
    control,
    name: 'content.education',
    keyName: 'key',
  })

  return (
    <EditorSection
      title={t('cv.editor.sections.education')}
      icon={GraduationCap}
      count={fields.length}
    >
      {fields.map((field, index) => {
        const itemErrors = errors.content?.education?.[index]

        return (
          <ItemCard
            index={index}
            key={field.key}
            removeLabel={t('cv.editor.removeItem')}
            onRemove={() => remove(index)}
          >
            <FormField
              size="default"
              label={t('cv.editor.fields.institution')}
              icon={GraduationCap}
              {...register(`content.education.${index}.institution`)}
              error={errorText(itemErrors?.institution)}
            />
            <div className="grid gap-4 sm:grid-cols-2">
              <FormField
                size="default"
                label={t('cv.editor.fields.degree')}
                icon={Award}
                {...register(`content.education.${index}.degree`, nullable)}
                error={errorText(itemErrors?.degree)}
              />
              <FormField
                size="default"
                label={t('cv.editor.fields.field')}
                icon={BookOpen}
                {...register(`content.education.${index}.field`, nullable)}
                error={errorText(itemErrors?.field)}
              />
            </div>
            <DateRangeFields path={`content.education.${index}`} />
          </ItemCard>
        )
      })}

      <Button
        type="button"
        variant="secondary"
        size="sm"
        icon={Plus}
        className="self-start"
        onClick={() => append(emptyEducation())}
      >
        {t('cv.editor.addEducation')}
      </Button>
    </EditorSection>
  )
}

export { EducationSection }
