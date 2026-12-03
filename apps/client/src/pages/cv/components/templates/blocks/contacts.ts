import { joinParts } from '@/features/cv/lib/preview'
import type { Cv } from '@/features/cv/types'
import { countryName } from '@/shared/lib/countries'

function getContacts({ personal, content }: Cv) {
  return {
    contacts: [personal.email, personal.phone],
    location: joinParts(
      [personal.city, personal.countryCode && countryName(personal.countryCode, content.language)],
      ', ',
    ),
    links: personal.links,
  }
}

export { getContacts }
