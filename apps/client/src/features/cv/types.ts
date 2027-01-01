import { z } from 'zod'

import { educationSchema, languageLevelSchema } from '@/features/preferences/types'
import { isPhoneValid } from '@/shared/lib/phone'

export const DATE_PATTERN = /^\d{4}(-(0[1-9]|1[0-2]))?$/

const requiredText = z.string().trim().min(1, 'cv.validation.required')
const optionalText = z.string().nullable()
const dateSchema = z.string().regex(DATE_PATTERN, 'cv.validation.dateFormat').nullable()
const countryCodeSchema = z.string().max(2, 'cv.validation.countryCode').nullable()

export const cvLinkSchema = z.object({
  type: requiredText,
  url: requiredText,
})

export const cvPersonalSchema = z
  .object({
    fullName: requiredText,
    email: z.email('cv.validation.email').nullable(),
    phone: optionalText,
    city: optionalText,
    countryCode: countryCodeSchema,
    links: z.array(cvLinkSchema),
  })
  .refine((personal) => !personal.phone || isPhoneValid(personal.phone, personal.countryCode), {
    path: ['phone'],
    message: 'cv.validation.phone',
  })

export const cvTextItemSchema = z.object({
  id: requiredText,
  text: requiredText,
})

export const cvSectionTitleSchema = z.object({
  section: requiredText,
  title: requiredText,
})

export const cvExperienceSchema = z.object({
  id: requiredText,
  title: requiredText,
  company: requiredText,
  city: optionalText,
  countryCode: countryCodeSchema,
  isRemote: z.boolean(),
  startDate: dateSchema,
  endDate: dateSchema,
  isCurrent: z.boolean(),
  description: optionalText,
  highlights: z.array(cvTextItemSchema),
  technologies: z.array(z.string()),
  domains: z.array(z.string()),
})

export const cvEducationSchema = z.object({
  id: requiredText,
  institution: requiredText,
  city: optionalText,
  countryCode: countryCodeSchema,
  degree: optionalText,
  field: optionalText,
  level: educationSchema.nullable(),
  startDate: dateSchema,
  endDate: dateSchema,
  isCurrent: z.boolean(),
})

export const SKILL_CATEGORIES = ['technology', 'methodology', 'competency'] as const

export const cvSkillGroupSchema = z.object({
  id: requiredText,
  title: z.string(),
  skills: z.array(z.string()),
})

export const cvLanguageSchema = z.object({
  id: requiredText,
  code: requiredText,
  level: languageLevelSchema.nullable(),
})

export const cvProjectSchema = z.object({
  id: requiredText,
  name: requiredText,
  url: optionalText,
  startDate: dateSchema,
  endDate: dateSchema,
  isCurrent: z.boolean(),
  description: optionalText,
  highlights: z.array(cvTextItemSchema),
  technologies: z.array(z.string()),
  domains: z.array(z.string()),
})

export const cvTitledItemSchema = z.object({
  id: requiredText,
  name: requiredText,
  issuer: optionalText,
  date: dateSchema,
  url: optionalText,
  description: optionalText,
})

export const cvCustomSectionSchema = z.object({
  id: requiredText,
  title: requiredText,
  items: z.array(cvTextItemSchema),
})

export const cvContentSchema = z
  .object({
    language: requiredText,
    headline: optionalText,
    summary: optionalText,
    sectionOrder: z.array(z.string()),
    sectionTitles: z.array(cvSectionTitleSchema),
    experience: z.array(cvExperienceSchema),
    volunteer: z.array(cvExperienceSchema),
    education: z.array(cvEducationSchema),
    skills: z.array(cvSkillGroupSchema),
    languages: z.array(cvLanguageSchema),
    projects: z.array(cvProjectSchema),
    certificates: z.array(cvTitledItemSchema),
    awards: z.array(cvTitledItemSchema),
    publications: z.array(cvTitledItemSchema),
    interests: z.array(cvTextItemSchema),
    customSections: z.array(cvCustomSectionSchema),
  })
  .superRefine((content, ctx) => {
    content.sectionOrder.forEach((key, index) => {
      if (!isSectionFilled(content, key)) {
        ctx.addIssue({
          code: 'custom',
          path: ['sectionOrder', index],
          message: 'cv.validation.emptySection',
        })
      }
    })
  }) //jde i pres refine ale refine potrebuje type of isSectionFilled a super refine ne

export const cvSchema = z.object({
  name: z.string().trim().nullable(),
  personal: cvPersonalSchema,
  content: cvContentSchema,
  templateId: z.string().min(1).max(50),
})

export type CvLink = z.infer<typeof cvLinkSchema>
export type CvPersonal = z.infer<typeof cvPersonalSchema>
export type CvTextItem = z.infer<typeof cvTextItemSchema>
export type CvSectionTitle = z.infer<typeof cvSectionTitleSchema>
export type CvExperience = z.infer<typeof cvExperienceSchema>
export type CvEducation = z.infer<typeof cvEducationSchema>
export type CvSkillGroup = z.infer<typeof cvSkillGroupSchema>
export type CvLanguage = z.infer<typeof cvLanguageSchema>
export type CvProject = z.infer<typeof cvProjectSchema>
export type CvTitledItem = z.infer<typeof cvTitledItemSchema>
export type CvCustomSection = z.infer<typeof cvCustomSectionSchema>
export type CvContent = z.infer<typeof cvContentSchema>
export type Cv = z.infer<typeof cvSchema>
export type SavedCv = Cv & { id: string }

export const CUSTOM_SECTION_PREFIX = 'custom:'

export function isSectionFilled(content: CvContent, key: string) {
  if (key.startsWith(CUSTOM_SECTION_PREFIX)) {
    return content.customSections.some(
      (section) => CUSTOM_SECTION_PREFIX + section.id === key && section.items.length > 0,
    )
  }
  if (key === 'skills') return content.skills.some((group) => group.skills.length > 0)
  const value = content[key as CvSectionKey]
  return Array.isArray(value) ? value.length > 0 : Boolean(value)
}

export type CvSectionKey =
  | 'summary'
  | 'experience'
  | 'education'
  | 'skills'
  | 'languages'
  | 'projects'
  | 'volunteer'
  | 'certificates'
  | 'awards'
  | 'publications'
  | 'interests'

export const BASIC_SECTIONS = ['summary', 'experience'] as const satisfies readonly CvSectionKey[]

export type CvPreviewData = Pick<Cv, 'personal' | 'content' | 'templateId'>// vybira z cv sekce personal content.. ostatni vynecha

export type BaseCvSummary = {
  id: string
  name: string | null
  createdAt: string
  lastModifiedAt: string
  optimizedCount: number
} & CvPreviewData

export type CvReference = {
  id: string
  name: string | null
  createdAt: string
}

export type OptimizedCvSummary = {
  id: string
  name: string | null
  vacancyId: string | null
  vacancyTitle: string | null
  vacancyUrl: string | null
  company: string | null
  companyLogoUrl: string | null
  matchPercent: number | null
  baseCv: CvReference | null
  lastModifiedAt: string
} & CvPreviewData
