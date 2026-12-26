import { BriefcaseBusiness, Globe, Mail, MapPin, Phone, Plus, UserRound, X } from 'lucide-react'
import { Controller, useFieldArray, useFormContext, useWatch } from 'react-hook-form'
import { useTranslation } from 'react-i18next'

import type { Cv } from '@/features/cv/types'
import { FormField } from '@/shared/ui/form-field'
import { EditorSection } from '../EditorSection'
import { nullable, useErrorText } from '../fields'
import { useId, useMemo } from 'react'
import { COUNTRY_CODES } from '@/shared/lib/countries'
import { Label } from '@/shared/ui/label'
import { SingleCombobox } from '@/shared/ui/single-combobox'
import { formatPhone, isPhoneTooLong } from '@/shared/lib/phone'
import { Button } from '@/shared/ui/button'
import { Input } from '@/shared/ui/input'
import { Tooltip } from '@/shared/ui/tooltip'

function LinksField() {
  const { t } = useTranslation()
  const errorText = useErrorText()
  const { control, register, formState } = useFormContext<Cv>()
  const { fields, append, remove } = useFieldArray({ control, name: 'personal.links', keyName: 'key' })
  const linkErrors = formState.errors.personal?.links

  return (
    <div className="flex flex-col gap-2">
      <Label>{t('cv.editor.fields.links')}</Label>
      {fields.map((field, index) => {
        const error = linkErrors?.[index]?.type ?? linkErrors?.[index]?.url

        return (
          <div key={field.key} className="flex flex-col gap-1">
            <div className="flex items-center gap-2">
              <Input
                aria-label={t('cv.editor.fields.linkType')}
                placeholder="LinkedIn"
                aria-invalid={linkErrors?.[index]?.type ? true : undefined}
                className="w-1/3"
                {...register(`personal.links.${index}.type`)}
              />
              <Input
                type="url"
                aria-label={t('cv.editor.fields.url')}
                placeholder="https://"
                aria-invalid={linkErrors?.[index]?.url ? true : undefined}
                {...register(`personal.links.${index}.url`)}
              />
              <Tooltip content={t('cv.editor.removeLink')}>
                <Button
                  type="button"
                  variant="ghost"
                  size="icon-sm"
                  icon={X}
                  aria-label={t('cv.editor.removeLink')}
                  onClick={() => remove(index)}
                />
              </Tooltip>
            </div>
            {error && <p className="text-error text-xs">{errorText(error)}</p>}
          </div>
        )
      })}
      <Button
        type="button"
        variant="underlined"
        size="sm"
        icon={Plus}
        className="self-start px-0"
        onClick={() => append({ type: '', url: '' })}
      >
        {t('cv.editor.addLink')}
      </Button>
    </div>
  )
}

function PersonalSection() {
  const { t, i18n } = useTranslation()
  const errorText = useErrorText()
  const {
    register,
    formState: { errors },
    control,
    getValues,
  } = useFormContext<Cv>()
  const regionNames = useMemo(
    () => new Intl.DisplayNames([i18n.resolvedLanguage ?? 'en'], { type: 'region' }),
    [i18n.resolvedLanguage],
  )
  const countryId = useId()
  const countryError = errorText(errors.personal?.countryCode)
  const phoneField = register('personal.phone', nullable)

  const countryCode = useWatch({ control, name: 'personal.countryCode' })

  return (
    <EditorSection section="personal" icon={UserRound} defaultOpen>
      <div className="grid gap-4 sm:grid-cols-2">
        <FormField
          size="default"
          label={t('cv.editor.fields.fullName')}
          icon={UserRound}
          autoComplete="name"
          {...register('personal.fullName')}
          error={errorText(errors.personal?.fullName)}
        />
        <FormField
          size="default"
          label={t('cv.editor.fields.headline')}
          icon={BriefcaseBusiness}
          {...register('content.headline', nullable)}
          error={errorText(errors.content?.headline)}
        />
        <FormField
          size="default"
          type="email"
          label={t('cv.editor.fields.email')}
          icon={Mail}
          autoComplete="email"
          {...register('personal.email', nullable)}
          error={errorText(errors.personal?.email)}
        />
        <FormField
          size="default"
          type="tel"
          label={t('cv.editor.fields.phone')}
          placeholder='+XXX XXX XXX XXX'
          icon={Phone}
          autoComplete="tel"
          {...phoneField}
          // {...register('personal.phone', nullable)}
          onChange={(event) => {
            const previous = getValues('personal.phone') ?? ''
            if (isPhoneTooLong(previous, event.target.value, countryCode)) {
              event.target.value = previous
              return
            }
            event.target.value = formatPhone(event.target.value, countryCode)
            phoneField.onChange(event)
          }}
          error={errorText(errors.personal?.phone)}
        />
        <FormField
          size="default"
          label={t('cv.editor.fields.city')}
          icon={MapPin}
          {...register('personal.city', nullable)}
          error={errorText(errors.personal?.city)}
        />
        <Controller
          control={control}
          name="personal.countryCode"
          render={({ field }) => (
            <div className="flex flex-col gap-2">
              <Label htmlFor={countryId}>{t('cv.editor.fields.countryCode')}</Label>
              <SingleCombobox
                id={countryId}
                items={COUNTRY_CODES}
                value={field.value}
                onChange={field.onChange}
                getLabel={(code) => regionNames.of(code) ?? code}
                placeholder={t('cv.editor.fields.countryPlaceholder')}
                openOnEmpty={false}
                icon={Globe}
                clearable
                aria-invalid={countryError ? true : undefined}
                aria-describedby={countryError ? `${countryId}-error` : undefined}
              />
              {countryError && (
                <p id={`${countryId}-error`} className="text-error text-xs">
                  {countryError}
                </p>
              )}
            </div>
          )}
        />
      </div>
      <LinksField />
    </EditorSection>
  )
}

export { PersonalSection }
