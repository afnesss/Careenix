import {
  AsYouType,
  isValidPhoneNumber,
  validatePhoneNumberLength,
  type CountryCode,
} from 'libphonenumber-js/max'

const DEFAULT_COUNTRY: CountryCode = 'CZ'
const MAX_DIGITS = 13

const digitCount = (value: string) => value.replace(/\D/g, '').length

function formatPhone(value: string, country: string | null | undefined) {
  return new AsYouType((country ?? DEFAULT_COUNTRY) as CountryCode).input(value)
}

function isPhoneTooLong(previous: string, next: string, country: string | null | undefined) {
  const code = (country ?? DEFAULT_COUNTRY) as CountryCode
  if (digitCount(next) <= digitCount(previous)) return false

  return (
    digitCount(next) > MAX_DIGITS ||
    validatePhoneNumberLength(next, code) === 'TOO_LONG' ||
    (isValidPhoneNumber(previous, code) && !isValidPhoneNumber(next, code))
  )
}

function isPhoneValid(value: string, country: string | null | undefined) {
  return isValidPhoneNumber(value, (country ?? DEFAULT_COUNTRY) as CountryCode)
}

export { formatPhone, isPhoneTooLong, isPhoneValid }
