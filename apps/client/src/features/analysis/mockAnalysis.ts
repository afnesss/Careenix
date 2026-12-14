import type { AnalysisErrorKind, VacancyAnalysis } from './types'

type MockState = 'ready' | 'none' | 'stale' | AnalysisErrorKind

export const MOCK_STATE: MockState = 'none'

export const mockAnalysis: VacancyAnalysis = {
  summaryTitle: 'Good fit, with two gaps to close',
  summary:
    'Your React and TypeScript experience covers the core of this role. The biggest gaps are automated testing and Next.js; both are learnable, and testing is a must-have here.',
  roleSummary:
    'You would join a 6-person product team building a B2B logistics dashboard. Day to day it is close to what you did at Skylane: React + TypeScript screens on top of a REST API, with more ownership of testing and release quality than you have had so far.',
  responsibilities: [
    'Build and maintain dashboard features in React and TypeScript',
    'Write unit and integration tests for new and existing code',
    'Contribute components to the shared design system in Storybook',
    'Review pull requests and pair with backend developers on API design',
  ],
  requirements: [
    {
      id: 'r1',
      importance: 'must',
      status: 'met',
      text: '3+ years of commercial experience with React',
      evidence: 'Frontend Developer, Skylane (2021 – present): built and maintained React dashboards for fleet managers.',
    },
    {
      id: 'r2',
      importance: 'must',
      status: 'met',
      text: 'Strong TypeScript',
      evidence: 'Migrated a 40k-line codebase from JavaScript to TypeScript.',
    },
    {
      id: 'r3',
      importance: 'must',
      status: 'partial',
      text: 'State management with Redux or TanStack Query',
      evidence: 'Used React Query for server state. Redux is not mentioned in your CV.',
    },
    {
      id: 'r4',
      importance: 'must',
      status: 'missing',
      text: 'Unit and integration testing (Jest, Testing Library)',
      evidence: null,
    },
    {
      id: 'r5',
      importance: 'nice',
      status: 'partial',
      text: 'Design systems, Storybook',
      evidence: 'Maintained a shared UI components library used by 3 teams. Storybook is not mentioned.',
    },
    {
      id: 'r6',
      importance: 'nice',
      status: 'missing',
      text: 'Next.js or other SSR framework',
      evidence: null,
    },
    {
      id: 'r7',
      importance: 'nice',
      status: 'met',
      text: 'English B2 or higher',
      evidence: 'Languages: English — C1.',
    },
  ],
  strengths: [
    '3+ years shipping React dashboards, the same product type as this team builds',
    'Led a JavaScript to TypeScript migration, which matches their strict typing culture',
    'Already maintained a shared component library',
  ],
  improvements: [
    {
      kind: 'add-to-cv',
      impact: 'high',
      text: 'Mention the Storybook setup from your Skylane component library: your CV describes the library but not the tool.',
    },
    {
      kind: 'add-to-cv',
      impact: 'medium',
      text: 'Describe the React Query work as “server state management”: it partly covers their state-management requirement.',
    },
    {
      kind: 'learn',
      impact: 'high',
      text: 'Jest and React Testing Library: a must-have here. A small tested side project would close this gap.',
    },
    { kind: 'learn', impact: 'low', text: 'Next.js basics: nice to have, not required.' },
  ],
  cvId: 'mock-cv',
  cvName: 'Frontend CV',
  analyzedAt: new Date(Date.now() - 2 * 86_400_000).toISOString(),
  isStale: false,
}
