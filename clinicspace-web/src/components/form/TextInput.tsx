import FormGroup from './FormGroup'

interface Props {
  id: string
  label: string
  value: string
  onChange: (value: string) => void
  hint?: string
  error?: string
  type?: 'text' | 'email' | 'password' | 'datetime-local'
  autoComplete?: string
  /** NHS.UK width class, e.g. "nhsuk-input--width-10" for short answers like a cost code. */
  widthClass?: string
}

export default function TextInput({
  id, label, value, onChange, hint, error, type = 'text', autoComplete, widthClass,
}: Props) {
  return (
    <FormGroup id={id} label={label} hint={hint} error={error}>
      {(describedBy) => (
        <input
          className={['nhsuk-input', widthClass, error && 'nhsuk-input--error'].filter(Boolean).join(' ')}
          id={id}
          name={id}
          type={type}
          autoComplete={autoComplete}
          spellCheck={false}
          value={value}
          onChange={(e) => onChange(e.target.value)}
          aria-describedby={describedBy}
        />
      )}
    </FormGroup>
  )
}
