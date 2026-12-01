import { useState } from 'react'
import ErrorMessage from './ErrorMessage'

interface Props {
  /** Field name; the date box gets this id so the error summary can link to it. */
  id: string
  legend: string
  hint?: string
  /** "YYYY-MM-DDTHH:mm", or null until the date, hour and minute are all chosen. */
  value: string | null
  onChange: (value: string | null) => void
  error?: string
}

const pad = (n: number) => String(n).padStart(2, '0')
const hours = Array.from({ length: 24 }, (_, i) => pad(i))
const minutes = Array.from({ length: 12 }, (_, i) => pad(i * 5))

/**
 * Date plus 24-hour time. A native datetime-local picker shows AM/PM on computers set to a
 * 12-hour locale, so the time is chosen from 00-23 hour and minute lists instead.
 */
export default function DateTimeInput({ id, legend, hint, value, onChange, error }: Props) {
  const [initialDate, initialTime = ''] = (value ?? '').split('T')
  const [date, setDate] = useState(initialDate)
  const [hour, setHour] = useState(initialTime.slice(0, 2))
  const [minute, setMinute] = useState(initialTime.slice(3, 5))

  function change(next: { date?: string; hour?: string; minute?: string }) {
    const d = next.date ?? date
    const h = next.hour ?? hour
    const m = next.minute ?? minute
    setDate(d)
    setHour(h)
    setMinute(m)
    onChange(d && h && m ? `${d}T${h}:${m}` : null)
  }

  const hintId = hint ? `${id}-hint` : undefined
  const errorId = error ? `${id}-error` : undefined
  const describedBy = [hintId, errorId].filter(Boolean).join(' ') || undefined
  const selectClass = `nhsuk-select app-time-select${error ? ' nhsuk-select--error' : ''}`

  return (
    <div className={`nhsuk-form-group${error ? ' nhsuk-form-group--error' : ''}`}>
      <fieldset className="nhsuk-fieldset" aria-describedby={describedBy}>
        <legend className="nhsuk-fieldset__legend nhsuk-fieldset__legend--s">{legend}</legend>
        {hint && <div className="nhsuk-hint" id={hintId}>{hint}</div>}
        {error && <ErrorMessage id={errorId!} message={error} />}

        <div className="nhsuk-date-input">
          <div className="nhsuk-date-input__item">
            <label className="nhsuk-label nhsuk-date-input__label" htmlFor={id}>Date</label>
            <input className={`nhsuk-input${error ? ' nhsuk-input--error' : ''}`} id={id} name={id}
              type="date" value={date} onChange={(e) => change({ date: e.target.value })} />
          </div>
          <div className="nhsuk-date-input__item">
            <label className="nhsuk-label nhsuk-date-input__label" htmlFor={`${id}-hour`}>Hour (24-hour)</label>
            <select className={selectClass} id={`${id}-hour`} name={`${id}-hour`}
              value={hour} onChange={(e) => change({ hour: e.target.value })}>
              <option value="">--</option>
              {hours.map((h) => <option key={h} value={h}>{h}</option>)}
            </select>
          </div>
          <div className="nhsuk-date-input__item">
            <label className="nhsuk-label nhsuk-date-input__label" htmlFor={`${id}-minute`}>Minute</label>
            <select className={selectClass} id={`${id}-minute`} name={`${id}-minute`}
              value={minute} onChange={(e) => change({ minute: e.target.value })}>
              <option value="">--</option>
              {minutes.map((m) => <option key={m} value={m}>{m}</option>)}
            </select>
          </div>
        </div>
      </fieldset>
    </div>
  )
}
