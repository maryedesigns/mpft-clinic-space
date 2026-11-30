import FormGroup from './FormGroup'

interface Props {
  id: string
  label: string
  value: string
  onChange: (value: string) => void
  maxLength: number
  hint?: string
  error?: string
}

/** The "characters remaining" count is announced politely by screen readers as the user types. */
export default function Textarea({ id, label, value, onChange, maxLength, hint, error }: Props) {
  const remaining = maxLength - value.length
  const countId = `${id}-count`

  return (
    <FormGroup id={id} label={label} hint={hint} error={error}>
      {(describedBy) => (
        <>
          <textarea
            className={`nhsuk-textarea${error ? ' nhsuk-textarea--error' : ''}`}
            id={id}
            name={id}
            rows={5}
            maxLength={maxLength}
            value={value}
            onChange={(e) => onChange(e.target.value)}
            aria-describedby={[describedBy, countId].filter(Boolean).join(' ')}
          />
          <div className="nhsuk-hint nhsuk-character-count__message" id={countId} aria-live="polite">
            You have {remaining} {remaining === 1 ? 'character' : 'characters'} remaining
          </div>
        </>
      )}
    </FormGroup>
  )
}
