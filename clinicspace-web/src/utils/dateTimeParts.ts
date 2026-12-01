// Splits a booking time into the boxes on the form, and joins the boxes back together.

export interface Parts { day: string; month: string; year: string; hour: string; minute: string }

const pad = (n: number) => String(n).padStart(2, '0')
export const hours = Array.from({ length: 24 }, (_, i) => pad(i))
export const minutes = Array.from({ length: 12 }, (_, i) => pad(i * 5))

/** "2026-12-15T09:05" -> its day, month, year, hour and minute, as shown in the boxes. */
export function split(value: string | null): Parts {
  const match = value?.match(/^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})/)
  if (!match) return { day: '', month: '', year: '', hour: '', minute: '' }
  const [, year, month, day, hour, minute] = match
  return { day: String(Number(day)), month: String(Number(month)), year, hour, minute }
}

/**
 * The boxes as "YYYY-MM-DDTHH:mm", or null if anything is missing or the date doesn't exist
 * (e.g. 31 February). The API then asks the user to enter the date and time.
 */
export function combine({ day, month, year, hour, minute }: Parts): string | null {
  if (!/^\d{1,2}$/.test(day) || !/^\d{1,2}$/.test(month) || !/^\d{4}$/.test(year) || !hour || !minute) {
    return null
  }
  const d = Number(day), m = Number(month), y = Number(year)
  const date = new Date(Date.UTC(y, m - 1, d))
  if (date.getUTCFullYear() !== y || date.getUTCMonth() !== m - 1 || date.getUTCDate() !== d) return null
  return `${year}-${pad(m)}-${pad(d)}T${hour}:${minute}`
}
