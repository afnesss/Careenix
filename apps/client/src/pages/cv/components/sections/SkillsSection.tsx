import { Sparkles } from 'lucide-react'
import { Controller, useFormContext, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv, CvSkill } from '@/features/cv/types'
import { TagInput } from '@/shared/ui/tag-input'
import { EditorSection } from '../EditorSection'
import { newId } from '../fields'

function toSkills(names: string[], current: CvSkill[]): CvSkill[] {
  return names.map(
    (name) => current.find((skill) => skill.name === name) ?? { id: newId(), name, category: null },
  )
}

function SkillsSection() {
  const { t } = useTranslation()
  const { control } = useFormContext<Cv>()
  const skills = useWatch({ control, name: 'content.skills' })

  return (
    <EditorSection title={t('cv.editor.sections.skills')} icon={Sparkles} count={skills.length}>
      <Controller
        control={control}
        name="content.skills"
        render={({ field }) => (
          <TagInput
            aria-label={t('cv.editor.fields.skill')}
            placeholder={t('cv.editor.skillPlaceholder')}
            max={60}
            addLabel={t('common.add')}
            getRemoveLabel={(tag) => t('common.removeItem', { item: tag })}
            value={field.value.map((skill) => skill.name)}
            onChange={(names) => field.onChange(toSkills(names, field.value))}
          />
        )}
      />
    </EditorSection>
  )
}

export { SkillsSection }
