import { useEffect, useRef, type MouseEvent } from 'react'

export interface ErrorSummaryItem {
  /** id of the form field the message is about; omit for a general message */
  fieldId?: string
  message: string
}

/** Receives focus when it appears so screen reader users hear the errors; each message links to its field. */
export default function ErrorSummary({ items }: { items: ErrorSummaryItem[] }) {
  const ref = useRef<HTMLDivElement>(null)

  // Move focus only when the messages themselves change (e.g. after pressing Submit),
  // not on every re-render - otherwise typing in a field would keep pulling focus back here.
  const messages = items.map((item) => item.message).join('\n')
  useEffect(() => {
    if (messages) ref.current?.focus()
  }, [messages])

  if (items.length === 0) return null

  return (
    <div className="nhsuk-error-summary" ref={ref} tabIndex={-1}>
      <div role="alert">
        <h2 className="nhsuk-error-summary__heading">There is a problem</h2>
        <div className="nhsuk-error-summary__body">
          <ul className="nhsuk-list nhsuk-error-summary__list">
            {items.map((item) => (
              <li key={`${item.fieldId ?? ''}-${item.message}`}>
                {item.fieldId
                  ? <a href={`#${item.fieldId}`} onClick={(e) => focusField(e, item.fieldId!)}>{item.message}</a>
                  : item.message}
              </li>
            ))}
          </ul>
        </div>
      </div>
    </div>
  )
}

/** Move focus to the field instead of only scrolling to it. */
function focusField(event: MouseEvent, fieldId: string) {
  const field = document.getElementById(fieldId)
  if (!field) return
  event.preventDefault()
  field.focus()
}
