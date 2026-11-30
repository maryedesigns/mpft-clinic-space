import { describe, expect, it } from 'vitest'
import { errorSummaryItems, firstError } from './formErrors'

describe('firstError', () => {
  it('returns only the first message for a field (one message per field)', () => {
    const errors = { email: ['Enter your email address.', 'Enter an email address in the correct format.'] }
    expect(firstError(errors, 'email')).toBe('Enter your email address.')
  })

  it('returns undefined for a field with no error', () => {
    expect(firstError({}, 'email')).toBeUndefined()
  })
})

describe('errorSummaryItems', () => {
  it('lists errors in the order the fields appear on the form, not the order the API sent them', () => {
    const errors = { siteId: ['Select a site.'], costCode: ['Enter a cost code.'] }

    expect(errorSummaryItems(errors, ['costCode', 'regionId', 'siteId'])).toEqual([
      { fieldId: 'costCode', message: 'Enter a cost code.' },
      { fieldId: 'siteId', message: 'Select a site.' },
    ])
  })

  it('still shows an error for a field that is not on the form, without a link', () => {
    const errors = { somethingElse: ['Unexpected problem.'] }
    expect(errorSummaryItems(errors, ['costCode'])).toEqual([{ message: 'Unexpected problem.' }])
  })
})
