import { FolderGit2, Link2, Plus } from 'lucide-react'
import { useFieldArray, useFormContext } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv, CvProject } from '@/features/cv/types'
import { Button } from '@/shared/ui/button'
import { FormField } from '@/shared/ui/form-field'
import { EditorSection } from '../EditorSection'
import { newId, nullable, TextAreaField, useErrorText } from '../fields'
import { DateRangeFields } from './DateRangeFields'
import { HighlightsField } from './HighlightsField'
import { ItemCard } from './ItemCard'

function emptyProject(): CvProject {
  return {
    id: newId(),
    name: '',
    url: null,
    startDate: null,
    endDate: null,
    isCurrent: false,
    description: null,
    highlights: [],
    technologies: [],
    domains: [],
  }
}

function ProjectsSection() {
  const { t } = useTranslation()
  const errorText = useErrorText()
  const {
    control,
    register,
    formState: { errors },
  } = useFormContext<Cv>()
  const { fields, append, remove } = useFieldArray({
    control,
    name: 'content.projects',
    keyName: 'key',
  })

  return (
    <EditorSection section="projects" icon={FolderGit2} count={fields.length}>
      {fields.map((field, index) => {
        const itemErrors = errors.content?.projects?.[index]

        return (
          <ItemCard
            index={index}
            key={field.key}
            removeLabel={t('cv.editor.removeItem')}
            onRemove={() => remove(index)}
          >
            <div className="grid gap-4 sm:grid-cols-2">
              <FormField
                size="default"
                label={t('cv.editor.fields.projectName')}
                icon={FolderGit2}
                {...register(`content.projects.${index}.name`)}
                error={errorText(itemErrors?.name)}
              />
              <FormField
                size="default"
                type="url"
                label={t('cv.editor.fields.url')}
                icon={Link2}
                placeholder="https://"
                {...register(`content.projects.${index}.url`, nullable)}
                error={errorText(itemErrors?.url)}
              />
            </div>
            <DateRangeFields path={`content.projects.${index}`} />
            <TextAreaField
              label={t('cv.editor.fields.description')}
              {...register(`content.projects.${index}.description`, nullable)}
              error={errorText(itemErrors?.description)}
            />

            <HighlightsField path={`content.projects.${index}`} />
          </ItemCard>
        )
      })}

      <Button
        type="button"
        variant="secondary"
        size="sm"
        icon={Plus}
        className="self-start"
        onClick={() => append(emptyProject())}
      >
        {t('cv.editor.addProject')}
      </Button>
    </EditorSection>
  )
}

export { emptyProject, ProjectsSection }
