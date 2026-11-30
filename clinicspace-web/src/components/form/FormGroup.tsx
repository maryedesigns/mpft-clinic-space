import type { ReactNode } from 'react'
import ErrorMessage from './ErrorMessage'

interface Props {
  /** id of the input; the error message gets id "<id>-error" */
  id: string
  label: string
  hint?: string
  error?: string
  /** Receives the aria-describedby value to put on the input (hint and error ids). */
  children: (describedBy: string | undefined) => ReactNode
}

/** The hint and error are linked to the input (aria-describedby) so screen readers read them with it. */
export default function FormGroup({ id, label, hint, error, children }: Props) {
  const hintId = hint ? `${id}-hint` : undefined
  const errorId = error ? `${id}-error` : undefined
  const describedBy = [hintId, errorId].filter(Boolean).join(' ') || undefined

  return (
    <div className={`nhsuk-form-group${error ? ' nhsuk-form-group--error' : ''}`}>
      <label className="nhsuk-label" htmlFor={id}>{label}</label>
      {hint && <div className="nhsuk-hint" id={hintId}>{hint}</div>}
      {error && <ErrorMessage id={errorId!} message={error} />}
      {children(describedBy)}
    </div>
  )
}
