import type { AuthUser } from '@/features/auth/types'
import { BASIC_SECTIONS, type Cv } from '../types'
import { DEFAULT_TEMPLATE_ID } from './templates'

function emptyCv(user: AuthUser, language: string): Cv {
  return {
    name: null,
    personal: {
      fullName: user.displayName?.trim() || user.email,
      email: user.email,
      phone: null,
      city: null,
      countryCode: null,
      links: [],
    },
    content: {
      language,
      headline: null,
      summary: null,
      sectionOrder: [...BASIC_SECTIONS],
      sectionTitles: [],
      experience: [],
      volunteer: [],
      education: [],
      skills: [],
      languages: [],
      projects: [],
      certificates: [],
      awards: [],
      publications: [],
      interests: [],
      customSections: [],
    },
    templateId: DEFAULT_TEMPLATE_ID,
  }
}

export { emptyCv }
