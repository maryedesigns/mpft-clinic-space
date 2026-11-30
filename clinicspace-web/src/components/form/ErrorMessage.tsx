/** NHS.UK error message shown above a field. "Error:" is read out by screen readers only. */
export default function ErrorMessage({ id, message }: { id: string; message: string }) {
  return (
    <span className="nhsuk-error-message" id={id}>
      <span className="nhsuk-u-visually-hidden">Error:</span> {message}
    </span>
  )
}
