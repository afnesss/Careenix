import { z } from 'zod'

import {
  employmentTypeSchema,
  remoteTypeSchema,
  senioritySchema,
  type EmploymentType,
  type RemoteType,
  type Seniority,
} from '@/features/vacancies/types'

const currencySchema = z.enum(['CZK', 'EUR', 'USD'])

const educationSchema = z.enum([
  'none',
  'basic',
  'secondary',
  'secondary-with-exam',
  'higher-vocational',
  'bachelor',
  'master',
  'doctorate',
])

const languageLevelSchema = z.enum(['a1', 'a2', 'b1', 'b2', 'c1', 'c2', 'native'])

const languagePreferenceSchema = z.object({
  code: z.string(),
  level: z.union([languageLevelSchema, z.literal('')]),
})

const preferencesFormSchema = z.object({
  desiredRoles: z.array(z.string()),
  countryCode: z.array(z.string()),
  city: z.array(z.string()),
  remoteType: z.array(remoteTypeSchema),
  seniority: z.array(senioritySchema),
  employmentType: z.array(employmentTypeSchema),
  technologies: z.array(z.string()),
  industryGroup: z.array(z.string()),
  language: z.array(languagePreferenceSchema),
  education: educationSchema.nullable(),
  salaryMin: z.number().positive().nullable(),
  currency: currencySchema,
  excludedSources: z.array(z.string()),
  sourceCvId: z.string().nullable(),
})

type Currency = z.infer<typeof currencySchema>
type Education = z.infer<typeof educationSchema>
type LanguageLevel = z.infer<typeof languageLevelSchema>
type LanguagePreference = z.infer<typeof languagePreferenceSchema>
type PreferencesForm = z.infer<typeof preferencesFormSchema>

type PreferencesDto = {
  desiredRoles: string[]
  countryCode: string[]
  city: string[]
  remoteType: RemoteType[]
  seniority: Seniority[]
  employmentType: EmploymentType[]
  technologies: string[]
  industryGroup: string[]
  language: string[]
  education: Education | null
  salaryMin: number | null
  currency: Currency | null
  excludedSources: string[]
  sourceCvId: string | null
}

type PreferencesFromCvDto = Pick<
  PreferencesDto,
  'desiredRoles' | 'countryCode' | 'city' | 'seniority' | 'technologies' | 'language' | 'education'
>

const EMPTY_PREFERENCES: PreferencesForm = {
  desiredRoles: [],
  countryCode: [],
  city: [],
  remoteType: [],
  seniority: [],
  employmentType: [],
  technologies: [],
  industryGroup: [],
  language: [],
  education: null,
  salaryMin: null,
  currency: 'CZK',
  excludedSources: [],
  sourceCvId: null,
}

export type {
  Currency,
  Education,
  LanguageLevel,
  LanguagePreference,
  PreferencesDto,
  PreferencesForm,
  PreferencesFromCvDto,
}
export {
  currencySchema,
  educationSchema,
  EMPTY_PREFERENCES,
  languageLevelSchema,
  languagePreferenceSchema,
  preferencesFormSchema,
}
