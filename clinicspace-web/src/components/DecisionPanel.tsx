import { useEffect, useRef, useState } from 'react'

export type Decision = 'accept' | 'reject'

interface Props {
  reference: string
  requesterName: string
  /** True while the API call is in progress (buttons are disabled to stop double clicks). */
  deciding: boolean
  onDecide: (decision: Decision) => void
}

/** A decision is final and emails the requester, so it needs a confirm step. */
export default function DecisionPanel({ reference, requesterName, deciding, onDecide }: Props) {
  const [confirming, setConfirming] = useState<Decision | null>(null)
  const headingRef = useRef<HTMLHeadingElement>(null)

  // When the confirm box opens, move focus to it so keyboard and screen reader users land on the question.
  useEffect(() => {
    if (confirming) headingRef.current?.focus()
  }, [confirming])

  if (!confirming) {
    return (
      <div className="nhsuk-button-group">
        <button type="button" className="nhsuk-button" onClick={() => setConfirming('accept')}>
          Accept request
        </button>
        <button type="button" className="nhsuk-button nhsuk-button--warning" onClick={() => setConfirming('reject')}>
          Reject request
        </button>
      </div>
    )
  }

  const verb = confirming === 'accept' ? 'accept' : 'reject'

  return (
    <div className="nhsuk-card nhsuk-card--warning">
      <div className="nhsuk-card__content">
        <h3 className="nhsuk-card__heading" ref={headingRef} tabIndex={-1}>
          Are you sure you want to {verb} <span className="app-nowrap">{reference}</span>?
        </h3>
        <p className="nhsuk-card__description">
          {requesterName} will be sent an email about the decision. A decision cannot be changed afterwards.
        </p>
        <div className="nhsuk-button-group">
          <button type="button" disabled={deciding} onClick={() => onDecide(confirming)}
            className={`nhsuk-button${confirming === 'reject' ? ' nhsuk-button--warning' : ''}`}>
            {deciding ? 'Saving…' : `Yes, ${verb} request`}
          </button>
          <button type="button" className="nhsuk-button nhsuk-button--secondary" disabled={deciding}
            onClick={() => setConfirming(null)}>
            Cancel
          </button>
        </div>
      </div>
    </div>
  )
}
