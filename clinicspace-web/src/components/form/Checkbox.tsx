import ErrorMessage from './ErrorMessage'

interface Props {
  id: string
  label: string
  checked: boolean
  onChange: (checked: boolean) => void
  error?: string
}

export default function Checkbox({ id, label, checked, onChange, error }: Props) {
  const errorId = `${id}-error`

  return (
    <div className={`nhsuk-form-group${error ? ' nhsuk-form-group--error' : ''}`}>
      {error && <ErrorMessage id={errorId} message={error} />}
      <div className="nhsuk-checkboxes">
        <div className="nhsuk-checkboxes__item">
          <input className="nhsuk-checkboxes__input" id={id} name={id} type="checkbox"
            checked={checked} onChange={(e) => onChange(e.target.checked)}
            aria-describedby={error ? errorId : undefined} />
          <label className="nhsuk-label nhsuk-checkboxes__label" htmlFor={id}>{label}</label>
        </div>
      </div>
    </div>
  )
}
