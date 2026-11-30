import ErrorMessage from './ErrorMessage'

interface Props {
  /** Field name; the "Yes" radio gets this id so the error summary can link to it. */
  id: string
  legend: string
  /** true = Yes, false = No, null = not answered yet (nothing pre-selected). */
  value: boolean | null
  onChange: (value: boolean) => void
  error?: string
}

/** Nothing is pre-selected, so the user must actively choose (the API requires an answer). */
export default function YesNoRadios({ id, legend, value, onChange, error }: Props) {
  const errorId = `${id}-error`

  return (
    <div className={`nhsuk-form-group${error ? ' nhsuk-form-group--error' : ''}`}>
      <fieldset className="nhsuk-fieldset" aria-describedby={error ? errorId : undefined}>
        <legend className="nhsuk-fieldset__legend nhsuk-fieldset__legend--s">{legend}</legend>
        {error && <ErrorMessage id={errorId} message={error} />}

        <div className="nhsuk-radios nhsuk-radios--inline">
          <div className="nhsuk-radios__item">
            <input className="nhsuk-radios__input" id={id} name={id} type="radio" value="yes"
              checked={value === true} onChange={() => onChange(true)} />
            <label className="nhsuk-label nhsuk-radios__label" htmlFor={id}>Yes</label>
          </div>
          <div className="nhsuk-radios__item">
            <input className="nhsuk-radios__input" id={`${id}-no`} name={id} type="radio" value="no"
              checked={value === false} onChange={() => onChange(false)} />
            <label className="nhsuk-label nhsuk-radios__label" htmlFor={`${id}-no`}>No</label>
          </div>
        </div>
      </fieldset>
    </div>
  )
}
