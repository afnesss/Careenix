import { Award, BadgeCheck, BookOpen, Building2, CalendarDays, Link2, Plus } from 'lucide-react'
import { useFieldArray, useFormContext } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv, CvTitledItem } from '@/features/cv/types'
import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { EditorSection } from '../EditorSection'
import { newId, nullable, TextAreaField, useErrorText } from '../fields'
import { ItemCard } from './ItemCard'

type TitledItemsSectionKey = 'certificates' | 'awards' | 'publications'

const config = {
  certificates: { icon: BadgeCheck, addLabel: 'cv.editor.addCertificate' },
  awards: { icon: Award, addLabel: 'cv.editor.addAward' },
  publications: { icon: BookOpen, addLabel: 'cv.editor.addPublication' },
}

function emptyTitledItem(): CvTitledItem {
  return {
    id: newId(),
    name: '',
    issuer: null,
    date: null,
    url: null,
    description: null,
  }
}

function TitledItemsSection({ section }: { section: TitledItemsSectionKey }) {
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
  const { icon, addLabel } = config[section]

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
              label={t('cv.editor.fields.name')}
              icon={icon}
              {...register(`content.${section}.${index}.name`)}
              error={errorText(itemErrors?.name)}
            />
            <div className="grid gap-4 sm:grid-cols-2">
              <FormField
                size="default"
                label={t('cv.editor.fields.issuer')}
                icon={Building2}
                {...register(`content.${section}.${index}.issuer`, nullable)}
                error={errorText(itemErrors?.issuer)}
              />
              <FormField
                size="default"
                label={t('cv.editor.fields.date')}
                icon={CalendarDays}
                placeholder={t('cv.editor.datePlaceholder')}
                {...register(`content.${section}.${index}.date`, nullable)}
                error={errorText(itemErrors?.date)}
              />
            </div>
            <FormField
              size="default"
              type="url"
              label={t('cv.editor.fields.url')}
              icon={Link2}
              placeholder="https://"
              {...register(`content.${section}.${index}.url`, nullable)}
              error={errorText(itemErrors?.url)}
            />
            <TextAreaField
              label={t('cv.editor.fields.description')}
              {...register(`content.${section}.${index}.description`, nullable)}
              error={errorText(itemErrors?.description)}
            />
          </ItemCard>
        )
      })}

      <Button
        type="button"
        variant="secondary"
        size="sm"
        icon={Plus}
        className="self-start"
        onClick={() => append(emptyTitledItem())}
      >
        {t(addLabel)}
      </Button>
    </EditorSection>
  )
}

export { emptyTitledItem, TitledItemsSection }
