import { fireEvent, render, screen } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import DateTimeInput from './DateTimeInput'

describe('DateTimeInput', () => {
  it('offers hours 00 to 23, with no AM/PM', () => {
    render(<DateTimeInput id="start" legend="Start" value={null} onChange={() => {}} />)
    const hours = Array.from((screen.getByLabelText('Hour (24-hour)') as HTMLSelectElement).options)
      .map((o) => o.value).filter(Boolean)
    expect(hours[0]).toBe('00')
    expect(hours.at(-1)).toBe('23')
    expect(hours).toHaveLength(24)
  })

  it('sends the combined value only once date, hour and minute are all chosen', () => {
    const onChange = vi.fn()
    render(<DateTimeInput id="start" legend="Start" value={null} onChange={onChange} />)

    fireEvent.change(screen.getByLabelText('Date'), { target: { value: '2026-12-15' } })
    fireEvent.change(screen.getByLabelText('Hour (24-hour)'), { target: { value: '14' } })
    expect(onChange).toHaveBeenLastCalledWith(null)

    fireEvent.change(screen.getByLabelText('Minute'), { target: { value: '30' } })
    expect(onChange).toHaveBeenLastCalledWith('2026-12-15T14:30')
  })

  it('shows an existing value', () => {
    render(<DateTimeInput id="start" legend="Start" value="2026-12-15T09:05" onChange={() => {}} />)
    expect(screen.getByLabelText('Hour (24-hour)')).toHaveValue('09')
    expect(screen.getByLabelText('Minute')).toHaveValue('05')
  })
})
