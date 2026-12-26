import { Check, Pencil, Plus, Sparkles, X } from 'lucide-react'
import { useState } from 'react'
import { Controller, useFieldArray, useFormContext, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { useFilterOptions } from '@/features/vacancies/filterOptions'
import { Button } from '@/shared/ui/button'
import { Input } from '@/shared/ui/input'
import { MultiSelect, type Option } from '@/shared/ui/multi-select'
import { Tooltip } from '@/shared/ui/tooltip'
import { EditorSection } from '../EditorSection'
import { newId } from '../fields'

function SkillGroup({
  index,
  suggestions,
  onRemove,
}: {
  index: number
  suggestions: Option[]
  onRemove: () => void
}) {
  const { t } = useTranslation()
  const { control, register } = useFormContext<Cv>()
  const group = useWatch({ control, name: `content.skills.${index}` })
  const [editing, setEditing] = useState(!group.title)
  const titleField = register(`content.skills.${index}.title`)
  const displayName = group.title || t('cv.editor.skillGroup')

  function finishEditing(title: string) {
    if (title.trim()) setEditing(false)
  }

  return (
    <div className=" bg-bg flex flex-col gap-3 rounded-xl p-3 md:p-4">
      <div className="flex items-center gap-2">
        {editing ? (
          <>
            <Input
              size="sm"
              autoFocus={!!group.title}
              aria-label={t('cv.editor.skillGroup')}
              placeholder={t('cv.editor.skillGroup')}
              className="font-semibold"
              {...titleField}
              onBlur={(event) => {
                titleField.onBlur(event)
                finishEditing(event.target.value)
              }}
              onKeyDown={(event) => {
                if (event.key !== 'Enter') return
                event.preventDefault()
                finishEditing(event.currentTarget.value)
              }}
            />
            <Tooltip content={t('cv.editor.saveSkillGroup')}>
              <Button
                type="button"
                variant="ghost"
                size="icon-sm"
                icon={Check}
                aria-label={t('cv.editor.saveSkillGroup')}
                className="text-success hover:bg-success/10 hover:text-success shrink-0"
                onClick={() => finishEditing(group.title)}
              />
            </Tooltip>
          </>
        ) : (
          <div className="flex min-w-0 flex-1 items-center gap-1">
            <h3 className="truncate font-semibold">{group.title}</h3>
            <Tooltip content={t('cv.editor.renameSkillGroup')}>
              <Button
                type="button"
                variant="ghost"
                size="icon-sm"
                icon={Pencil}
                aria-label={t('cv.editor.renameSkillGroup')}
                className="text-accent hover:text-accent shrink-0"
                onClick={() => setEditing(true)}
              />
            </Tooltip>
          </div>
        )}
        <Tooltip content={t('cv.editor.removeSkillGroup')}>
          <Button
            type="button"
            variant="ghost"
            size="icon-sm"
            icon={X}
            aria-label={t('cv.editor.removeSkillGroup')}
            className="ml-auto shrink-0"
            onClick={onRemove}
          />
        </Tooltip>
      </div>

      <Controller
        control={control}
        name={`content.skills.${index}.skills`}
        render={({ field: skills }) => (
          <MultiSelect
            aria-label={displayName}
            freeText
            openOnEmpty={false}
            placeholder={t('cv.editor.skillPlaceholder')}
            options={suggestions}
            value={skills.value}
            onChange={skills.onChange}
          />
        )}
      />
      {group.skills.length === 0 && (
        <p className="text-text-muted text-xs">{t('cv.editor.emptySkillGroup')}</p>
      )}
    </div>
  )
}

function SkillsSection() {
  const { t } = useTranslation()
  const { control } = useFormContext<Cv>()
  const { fields, append, remove } = useFieldArray({
    control,
    name: 'content.skills',
    keyName: 'key',
  })
  const groups = useWatch({ control, name: 'content.skills' })
  const count = groups.reduce((sum, group) => sum + group.skills.length, 0)
  const { data: filterOptions } = useFilterOptions()
  const suggestions = filterOptions?.technologies.map((item) => ({ value: item.code, label: item.code })) ?? []

  return (
    <EditorSection section="skills" icon={Sparkles} count={count}>
      {fields.map((field, index) => (
        <SkillGroup
          key={field.key}
          index={index}
          suggestions={suggestions}
          onRemove={() => remove(index)}
        />
      ))}

      <Button
        type="button"
        variant="dashed"
        icon={Plus}
        className="w-full"
        onClick={() => append({ id: newId(), title: '', skills: [] })}
      >
        {t('cv.editor.addSkillGroup')}
      </Button>
    </EditorSection>
  )
}

export { SkillsSection }
