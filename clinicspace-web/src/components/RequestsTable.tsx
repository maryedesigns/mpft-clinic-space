import { Link } from 'react-router'
import type { RequestSummary } from '../types/requests'
import { formatBookingRange } from '../utils/dates'
import StatusTag from './StatusTag'

interface Props {
  caption: string
  requests: RequestSummary[]
  showRequester?: boolean
}

export default function RequestsTable({ caption, requests, showRequester = false }: Props) {
  return (
    // role + label: screen readers announce the scrollable box by the table's caption.
    // tabIndex: keyboard users can focus the box and scroll it with the arrow keys.
    <div className="app-table-scroll" role="region" aria-labelledby="requests-caption" tabIndex={0}>
      <table className="nhsuk-table">
        <caption className="nhsuk-table__caption nhsuk-u-visually-hidden" id="requests-caption">{caption}</caption>
        <thead className="nhsuk-table__head">
          <tr className="nhsuk-table__row">
            <th className="nhsuk-table__header" scope="col">Reference</th>
            {showRequester && <th className="nhsuk-table__header" scope="col">Requester</th>}
            <th className="nhsuk-table__header" scope="col">Location</th>
            <th className="nhsuk-table__header" scope="col">Date and time</th>
            <th className="nhsuk-table__header" scope="col">Status</th>
          </tr>
        </thead>
        <tbody className="nhsuk-table__body">
          {requests.map((request) => (
            <tr className="nhsuk-table__row" key={request.id}>
              <td className="nhsuk-table__cell app-nowrap">
                <Link to={`/requests/${request.id}`}>{request.reference}</Link>
              </td>
              {showRequester && <td className="nhsuk-table__cell">{request.requesterName}</td>}
              <td className="nhsuk-table__cell">
                {request.buildingName}, {request.siteName}, {request.regionName}
              </td>
              <td className="nhsuk-table__cell">
                {formatBookingRange(request.startDateTime, request.endDateTime)}
              </td>
              <td className="nhsuk-table__cell app-nowrap"><StatusTag status={request.status} /></td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
