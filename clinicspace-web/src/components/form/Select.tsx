import type { LocationOption } from '../../types/locations'
import FormGroup from './FormGroup'

interface Props {
  id: string
  label: string
  value: number | null
  onChange: (value: number | null) => void
  options: LocationOption[]
  placeholder: string
  error?: string
}

/**
 * Never disabled: a disabled field can't receive focus, so the error summary link would not work.
 * The placeholder says what to choose first instead.
 */
export default function Select({ id, label, value, onChange, options, placeholder, error }: Props) {
  return (
    <FormGroup id={id} label={label} error={error}>
      {(describedBy) => (
        <select
          className={`nhsuk-select${error ? ' nhsuk-select--error' : ''}`}
          id={id}
          name={id}
          value={value ?? ''}
          onChange={(e) => onChange(e.target.value ? Number(e.target.value) : null)}
          aria-describedby={describedBy}
        >
          <option value="">{placeholder}</option>
          {options.map((option) => (
            <option key={option.id} value={option.id}>{option.name}</option>
          ))}
        </select>
      )}
    </FormGroup>
  )
}
