// Booking times (start/end) are UK wall-clock times with no zone: show them exactly as written,
// never shifted by the viewer's time zone. Fields ending in "Utc" are UTC and converted to UK time.

const ukFormat = (timeZone: string) =>
  new Intl.DateTimeFormat('en-GB', { dateStyle: 'long', timeStyle: 'short', timeZone })

const asWrittenFormat = ukFormat('UTC')            // used to show a time exactly as written
const ukTimeFormat = ukFormat('Europe/London')     // converts a UTC moment to UK time

/** Booking time, shown exactly as stored: "2026-12-15T09:00:00" -> "15 December 2026 at 09:00". */
export function formatBookingTime(value: string): string {
  const [date, time = '00:00'] = value.split('T')
  const [year, month, day] = date.split('-').map(Number)
  const [hour, minute] = time.split(':').map(Number)
  // Treat the wall-clock time as UTC and format it as UTC, so no time-zone shift can happen.
  return asWrittenFormat.format(new Date(Date.UTC(year, month - 1, day, hour, minute)))
}

/**
 * A booking's start and end together, for lists:
 *   same day:      "20 December 2026, 12:00 to 15:00"
 *   different day: "20 December 2026 at 12:00 to 21 December 2026 at 09:00"
 */
export function formatBookingRange(start: string, end: string): string {
  if (start.slice(0, 10) === end.slice(0, 10)) {
    const [startDate, startTime] = formatBookingTime(start).split(' at ')
    const [, endTime] = formatBookingTime(end).split(' at ')
    return `${startDate}, ${startTime} to ${endTime}`
  }
  return `${formatBookingTime(start)} to ${formatBookingTime(end)}`
}

/** UTC timestamp, converted to UK time: "2026-11-25T16:47:12Z" -> "25 November 2026 at 16:47". */
export function formatTimestamp(utcValue: string): string {
  return ukTimeFormat.format(new Date(utcValue))
}
