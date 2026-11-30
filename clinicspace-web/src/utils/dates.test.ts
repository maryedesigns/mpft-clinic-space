import { describe, expect, it } from 'vitest'
import { formatBookingRange, formatBookingTime, formatTimestamp } from './dates'

describe('formatBookingTime (UK clinic wall-clock time)', () => {
  it('shows the time exactly as stored', () => {
    expect(formatBookingTime('2026-12-15T09:00:00')).toBe('15 December 2026 at 09:00')
  })

  it('never shifts a summer booking by an hour', () => {
    // 09:00 at the clinic in July is still 09:00, whatever the viewer's time zone.
    expect(formatBookingTime('2026-07-01T09:00:00')).toBe('1 July 2026 at 09:00')
  })

  it('accepts times without seconds, as the form sends them', () => {
    expect(formatBookingTime('2026-12-15T09:00')).toBe('15 December 2026 at 09:00')
  })
})

describe('formatTimestamp (UTC system time shown in UK time)', () => {
  it('shows winter (GMT) times unchanged', () => {
    expect(formatTimestamp('2026-11-25T16:47:12Z')).toBe('25 November 2026 at 16:47')
  })

  it('adds an hour in summer (BST)', () => {
    expect(formatTimestamp('2026-07-01T08:00:00Z')).toBe('1 July 2026 at 09:00')
  })
})

describe('formatBookingRange', () => {
  it('shows the date once for a same-day booking', () => {
    expect(formatBookingRange('2026-12-20T12:00:00', '2026-12-20T15:00:00')).toBe('20 December 2026, 12:00 to 15:00')
  })

  it('shows both dates when the booking crosses midnight', () => {
    expect(formatBookingRange('2026-12-20T22:00:00', '2026-12-21T02:00:00'))
      .toBe('20 December 2026 at 22:00 to 21 December 2026 at 02:00')
  })
})
