import { Sparkles } from 'lucide-react'
import { Controller, useFormContext, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import { SKILL_CATEGORIES, type Cv, type CvSkill, type SkillCategory } from '@/features/cv/types'
import { TagInput } from '@/shared/ui/tag-input'
import { EditorSection } from '../EditorSection'
import { newId } from '../fields'

function toSkills(names: string[], current: CvSkill[], category: SkillCategory): CvSkill[] {
  return names.map(
    (name) => current.find((skill) => skill.name === name) ?? { id: newId(), name, category },
  )
}

function SkillsSection() {
  const { t } = useTranslation()
  const { control } = useFormContext<Cv>()
  const skills = useWatch({ control, name: 'content.skills' })

  return (
    <EditorSection section="skills" icon={Sparkles} count={skills.length}>
      <Controller
        control={control}
        name="content.skills"
        render={({ field }) => (
          <div className="flex flex-col gap-5">
            {SKILL_CATEGORIES.map((category) => {
              const inCategory = field.value.filter((skill) => skill.category === category)
              const title = t(`cv.skillCategories.${category}`)

              const change = (names: string[]) =>
                field.onChange(
                  SKILL_CATEGORIES.flatMap((item) =>
                    item === category
                      ? toSkills(names, inCategory, category)
                      : field.value.filter((skill) => skill.category === item),
                  ),
                )

              return (
                <div key={category} className="flex flex-col gap-2">
                  <h4 className="text-text-muted text-xs font-semibold tracking-widest uppercase">
                    {title}
                  </h4>
                  <TagInput
                    aria-label={title}
                    placeholder={t('cv.editor.skillPlaceholder')}
                    max={30}
                    addLabel={t('common.add')}
                    getRemoveLabel={(tag) => t('common.removeItem', { item: tag })}
                    value={inCategory.map((skill) => skill.name)}
                    onChange={change}
                  />
                </div>
              )
            })}
          </div>
        )}
      />
    </EditorSection>
  )
}

export { SkillsSection }
