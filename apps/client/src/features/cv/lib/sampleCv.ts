import type { Cv } from '../types'
import { DEFAULT_TEMPLATE_ID } from './templates'

const SAMPLE_CV: Cv = {
  name: null,
  templateId: DEFAULT_TEMPLATE_ID,
  personal: {
    fullName: 'Jana Nováková',
    email: 'jana@example.com',
    phone: '+420 600 000 000',
    city: 'Praha',
    countryCode: 'CZ',
    links: [],
  },
  content: {
    language: 'en',
    headline: 'Frontend Developer',
    summary:
      'Frontend developer with 5 years of experience building fast, accessible web apps for fintech and e-commerce.',
    sectionOrder: ['summary', 'experience', 'education', 'skills', 'languages'],
    sectionTitles: [],
    experience: [
      {
        id: 'sample-experience-1',
        title: 'Senior Frontend Developer',
        company: 'Fintech Studio',
        city: 'Praha',
        countryCode: 'CZ',
        isRemote: false,
        startDate: '2022-03',
        endDate: null,
        isCurrent: true,
        description: null,
        highlights: [
          { id: 'sample-highlight-1', text: 'Led the redesign of the customer dashboard' },
          { id: 'sample-highlight-2', text: 'Cut page load time by 40 %' },
        ],
        technologies: [],
        domains: [],
      },
      {
        id: 'sample-experience-2',
        title: 'Frontend Developer',
        company: 'Shop Online',
        city: 'Brno',
        countryCode: 'CZ',
        isRemote: false,
        startDate: '2019-06',
        endDate: '2022-02',
        isCurrent: false,
        description: null,
        highlights: [{ id: 'sample-highlight-3', text: 'Built the checkout flow in React' }],
        technologies: [],
        domains: [],
      },
    ],
    volunteer: [],
    education: [
      {
        id: 'sample-education-1',
        institution: 'Czech Technical University',
        city: 'Praha',
        countryCode: 'CZ',
        degree: 'Master',
        field: 'Computer Science',
        level: 'master',
        startDate: '2014',
        endDate: '2019',
        isCurrent: false,
      },
    ],
    skills: [
      { id: 'sample-skills-1', title: 'Technologies', skills: ['React', 'TypeScript', 'CSS'] },
      { id: 'sample-skills-2', title: 'Soft skills', skills: ['Scrum', 'Mentoring'] },
    ],
    languages: [
      { id: 'sample-language-1', code: 'cs', level: 'native' },
      { id: 'sample-language-2', code: 'en', level: 'c1' },
    ],
    projects: [],
    certificates: [],
    awards: [],
    publications: [],
    interests: [],
    customSections: [],
  },
}

export { SAMPLE_CV }
