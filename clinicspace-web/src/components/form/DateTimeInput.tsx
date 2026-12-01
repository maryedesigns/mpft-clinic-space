import { useState } from 'react'
import { combine, hours, minutes, split, type Parts } from '../../utils/dateTimeParts'
import ErrorMessage from './ErrorMessage'

interface Props {
  /** Field name; the Day box gets this id so the error summary can link to it. */
  id: string
  legend: string
  hint?: string
  /** "YYYY-MM-DDTHH:mm", or null until a real date, hour and minute are all entered. */
  value: string | null
  onChange: (value: string | null) => void
  error?: string
}

/**
 * NHS-style Day / Month / Year boxes plus 24-hour hour and minute lists. The browser's own
 * date and time pickers follow the computer's region (mm/dd/yyyy, AM/PM on a US-set machine),
 * so this shows the same UK format to everyone.
 */
export default function DateTimeInput({ id, legend, hint, value, onChange, error }: Props) {
  const [parts, setParts] = useState<Parts>(() => split(value))

  function change(next: Partial<Parts>) {
    const updated = { ...parts, ...next }
    setParts(updated)
    onChange(combine(updated))
  }

  const hintId = hint ? `${id}-hint` : undefined
  const errorId = error ? `${id}-error` : undefined
  const describedBy = [hintId, errorId].filter(Boolean).join(' ') || undefined
  const inputClass = (width: number) =>
    `nhsuk-input nhsuk-date-input__input nhsuk-input--width-${width}${error ? ' nhsuk-input--error' : ''}`
  const selectClass = `nhsuk-select app-time-select${error ? ' nhsuk-select--error' : ''}`

  const textBox = (part: 'day' | 'month' | 'year', label: string, width: number, boxId: string) => (
    <div className="nhsuk-date-input__item">
      <label className="nhsuk-label nhsuk-date-input__label" htmlFor={boxId}>{label}</label>
      <input className={inputClass(width)} id={boxId} name={boxId} type="text" inputMode="numeric"
        value={parts[part]} onChange={(e) => change({ [part]: e.target.value.trim() })} />
    </div>
  )

  return (
    <div className={`nhsuk-form-group${error ? ' nhsuk-form-group--error' : ''}`}>
      <fieldset className="nhsuk-fieldset" aria-describedby={describedBy}>
        <legend className="nhsuk-fieldset__legend nhsuk-fieldset__legend--s">{legend}</legend>
        {hint && <div className="nhsuk-hint" id={hintId}>{hint}</div>}
        {error && <ErrorMessage id={errorId!} message={error} />}

        <div className="nhsuk-date-input">
          {textBox('day', 'Day', 2, id)}
          {textBox('month', 'Month', 2, `${id}-month`)}
          {textBox('year', 'Year', 4, `${id}-year`)}
          <div className="nhsuk-date-input__item">
            <label className="nhsuk-label nhsuk-date-input__label" htmlFor={`${id}-hour`}>Hour (24-hour)</label>
            <select className={selectClass} id={`${id}-hour`} name={`${id}-hour`}
              value={parts.hour} onChange={(e) => change({ hour: e.target.value })}>
              <option value="">--</option>
              {hours.map((h) => <option key={h} value={h}>{h}</option>)}
            </select>
          </div>
          <div className="nhsuk-date-input__item">
            <label className="nhsuk-label nhsuk-date-input__label" htmlFor={`${id}-minute`}>Minute</label>
            <select className={selectClass} id={`${id}-minute`} name={`${id}-minute`}
              value={parts.minute} onChange={(e) => change({ minute: e.target.value })}>
              <option value="">--</option>
              {minutes.map((m) => <option key={m} value={m}>{m}</option>)}
            </select>
          </div>
        </div>
      </fieldset>
    </div>
  )
}
