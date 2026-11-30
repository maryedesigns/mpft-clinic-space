import type { RequestStatus } from '../types/requests'

const colours: Record<RequestStatus, string> = {
  Submitted: 'nhsuk-tag--blue',
  Accepted: 'nhsuk-tag--green',
  Rejected: 'nhsuk-tag--red',
}

/** The word is always shown, so colour is never the only clue. */
export default function StatusTag({ status }: { status: RequestStatus }) {
  return <strong className={`nhsuk-tag ${colours[status]}`}>{status}</strong>
}
