import { fireEvent, render, screen } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import { combine } from '../../utils/dateTimeParts'
import DateTimeInput from './DateTimeInput'

const typeIn = (label: string, value: string) =>
  fireEvent.change(screen.getByLabelText(label), { target: { value } })

describe('DateTimeInput', () => {
  it('asks for day, month and year in that order, the same on every computer', () => {
    render(<DateTimeInput id="start" legend="Start" value={null} onChange={() => {}} />)
    const labels = Array.from(document.querySelectorAll('label')).map((l) => l.textContent)
    expect(labels).toEqual(['Day', 'Month', 'Year', 'Hour (24-hour)', 'Minute'])
    expect(screen.getByLabelText('Day')).toHaveAttribute('id', 'start') // error summary links here
  })

  it('offers hours 00 to 23, with no AM/PM', () => {
    render(<DateTimeInput id="start" legend="Start" value={null} onChange={() => {}} />)
    const hours = Array.from((screen.getByLabelText('Hour (24-hour)') as HTMLSelectElement).options)
      .map((o) => o.value).filter(Boolean)
    expect(hours[0]).toBe('00')
    expect(hours.at(-1)).toBe('23')
    expect(hours).toHaveLength(24)
  })

  it('sends the combined value only once everything is entered', () => {
    const onChange = vi.fn()
    render(<DateTimeInput id="start" legend="Start" value={null} onChange={onChange} />)

    typeIn('Day', '5')
    typeIn('Month', '3')
    typeIn('Year', '2027')
    typeIn('Hour (24-hour)', '14')
    expect(onChange).toHaveBeenLastCalledWith(null)

    typeIn('Minute', '30')
    expect(onChange).toHaveBeenLastCalledWith('2027-03-05T14:30')
  })

  it('shows an existing value', () => {
    render(<DateTimeInput id="start" legend="Start" value="2026-12-05T09:05" onChange={() => {}} />)
    expect(screen.getByLabelText('Day')).toHaveValue('5')
    expect(screen.getByLabelText('Month')).toHaveValue('12')
    expect(screen.getByLabelText('Year')).toHaveValue('2026')
    expect(screen.getByLabelText('Hour (24-hour)')).toHaveValue('09')
    expect(screen.getByLabelText('Minute')).toHaveValue('05')
  })
})

describe('combine', () => {
  const time = { hour: '10', minute: '00' }

  it('accepts a real date, with or without leading zeros', () => {
    expect(combine({ day: '05', month: '03', year: '2027', ...time })).toBe('2027-03-05T10:00')
    expect(combine({ day: '29', month: '2', year: '2028', ...time })).toBe('2028-02-29T10:00')
  })

  it('rejects dates that do not exist or are not numbers', () => {
    expect(combine({ day: '31', month: '2', year: '2027', ...time })).toBeNull()
    expect(combine({ day: '29', month: '2', year: '2027', ...time })).toBeNull() // not a leap year
    expect(combine({ day: '1', month: '13', year: '2027', ...time })).toBeNull()
    expect(combine({ day: 'x', month: '1', year: '2027', ...time })).toBeNull()
    expect(combine({ day: '1', month: '1', year: '27', ...time })).toBeNull()
  })
})
