import type { FieldErrors } from '../api/client'
import type { ErrorSummaryItem } from '../components/ErrorSummary'

/** The NHS.UK pattern is one message per field, so show the first. */
export function firstError(errors: FieldErrors, field: string): string | undefined {
  return errors[field]?.[0]
}

/**
 * @param fieldOrder the form's field names, top to bottom; each input needs id={fieldName} for its link.
 * An error for a field not on the form is still shown, just without a link.
 */
export function errorSummaryItems(errors: FieldErrors, fieldOrder: string[]): ErrorSummaryItem[] {
  const known = fieldOrder
    .filter((field) => firstError(errors, field))
    .map((field) => ({ fieldId: field, message: firstError(errors, field)! }))

  const unknown = Object.keys(errors)
    .filter((field) => !fieldOrder.includes(field))
    .map((field) => ({ message: firstError(errors, field)! }))

  return [...known, ...unknown]
}
