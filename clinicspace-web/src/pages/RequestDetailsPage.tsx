import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router'
import { acceptRequest, rejectRequest } from '../api/admin'
import { ApiError } from '../api/client'
import { getRequest } from '../api/requests'
import { homePath, useAuth } from '../auth/useAuth'
import DecisionPanel, { type Decision } from '../components/DecisionPanel'
import ErrorSummary from '../components/ErrorSummary'
import LoadError from '../components/LoadError'
import StatusTag from '../components/StatusTag'
import SuccessBanner from '../components/SuccessBanner'
import SummaryList from '../components/SummaryList'
import { useApiData } from '../hooks/useApiData'
import { usePageTitle } from '../hooks/usePageTitle'
import type { RequestDetails } from '../types/requests'
import { formatBookingTime, formatTimestamp } from '../utils/dates'

/** An id that isn't a positive whole number can't exist, so it is "not found" without asking the API. */
function loadRequest(idFromAddress: string) {
  return /^[1-9]\d*$/.test(idFromAddress)
    ? getRequest(Number(idFromAddress))
    : Promise.reject(new ApiError(404, 'Request not found'))
}

/**
 * key={id}: moving from one request to another starts the page afresh, so nothing
 * (a decision message, an open confirm box) carries over to the wrong request.
 */
export default function RequestDetailsPage() {
  const id = useParams().id ?? ''
  return <RequestDetailsView key={id} id={id} />
}

function RequestDetailsView({ id }: { id: string }) {
  const { user } = useAuth()
  const location = useLocation()
  const navigate = useNavigate()
  const isAdmin = user!.role === 'Admin'

  // The "Request submitted" banner is shown once, then removed from history so a refresh doesn't repeat it.
  const [justSubmitted] = useState(() => (location.state as { justSubmitted?: boolean } | null)?.justSubmitted === true)
  useEffect(() => {
    if (justSubmitted) navigate(location.pathname, { replace: true, state: null })
  }, [justSubmitted, navigate, location.pathname])

  const { data: loaded, error, loading } = useApiData(loadRequest, id)

  const [updated, setUpdated] = useState<RequestDetails>()
  const [deciding, setDeciding] = useState(false)
  const [decisionMade, setDecisionMade] = useState(false)
  const [decisionError, setDecisionError] = useState<string>()
  const request = updated ?? loaded

  usePageTitle(request ? `Request ${request.reference}`
    : error?.status === 404 ? 'Request not found'
    : 'Request details')

  async function handleDecide(decision: Decision) {
    if (!request) return
    setDeciding(true)
    setDecisionError(undefined)

    try {
      setUpdated(await (decision === 'accept' ? acceptRequest(request.id) : rejectRequest(request.id)))
      setDecisionMade(true)
    } catch (err) {
      if (err instanceof ApiError && err.status === 409) {
        // Someone else decided it first (409). Explain, and load its current status, so the
        // admin sees what was decided instead of being told to refresh.
        setDecisionError('Another administrator made a decision on this request before yours was saved. Its current status is shown below.')
        getRequest(request.id).then(setUpdated).catch(() => { /* keep showing what we have */ })
      } else {
        setDecisionError(err instanceof ApiError ? (err.detail ?? err.title) : 'Sorry, something went wrong. Try again.')
      }
    } finally {
      setDeciding(false)
    }
  }

  const backLink = (
    <Link className="nhsuk-back-link" to={homePath(user!.role)}>
      {isAdmin ? 'Back to all requests' : 'Back to my requests'}
    </Link>
  )

  if (error) return <>{backLink}<LoadError error={error} notFoundTitle="Request not found" /></>
  if (loading || !request) return <>{backLink}<p>Loading request…</p></>

  return (
    <div className="nhsuk-grid-row">
      <div className="nhsuk-grid-column-two-thirds">
        {backLink}

        <ErrorSummary items={decisionError ? [{ message: decisionError }] : []} />

        {justSubmitted && (
          <SuccessBanner heading={`Request ${request.reference} submitted`}>
            <p>An administrator will review it. You will get an email when it is accepted or rejected.</p>
          </SuccessBanner>
        )}

        {decisionMade && (
          <SuccessBanner heading={`Request ${request.reference} ${request.status.toLowerCase()}`}>
            <p>{request.requesterName} will be sent an email about the decision.</p>
          </SuccessBanner>
        )}

        <span className="nhsuk-caption-l">Clinical space request</span>
        <h1>{request.reference}</h1>
        <p>Status: <StatusTag status={request.status} /></p>

        <h2 className="nhsuk-heading-m">Requester</h2>
        <SummaryList rows={[
          { key: 'Name', value: request.requesterName },
          { key: 'Email address', value: request.requesterEmail },
        ]} />

        <h2 className="nhsuk-heading-m">Budget</h2>
        <SummaryList rows={[
          { key: 'Cost code', value: request.costCode },
          { key: 'Budget holder name', value: request.budgetHolderName },
          { key: 'Budget holder email address', value: request.budgetHolderEmail },
        ]} />

        <h2 className="nhsuk-heading-m">Location and time</h2>
        <SummaryList rows={[
          { key: 'Region', value: request.regionName },
          { key: 'Site', value: request.siteName },
          { key: 'Building', value: request.buildingName },
          { key: 'Start', value: formatBookingTime(request.startDateTime) },
          { key: 'End', value: formatBookingTime(request.endDateTime) },
        ]} />

        <h2 className="nhsuk-heading-m">Requirements</h2>
        <SummaryList rows={[
          { key: 'Sink required', value: request.sinkRequired ? 'Yes' : 'No' },
          { key: 'Clinical couch required', value: request.clinicalCouchRequired ? 'Yes' : 'No' },
          {
            key: 'Other requirements',
            // React escapes this text, so anything typed in the form is shown, never run as HTML.
            // pre-wrap keeps the line breaks the requester typed.
            value: request.additionalRequirements
              ? <span style={{ whiteSpace: 'pre-wrap' }}>{request.additionalRequirements}</span>
              : 'None',
          },
        ]} />

        <h2 className="nhsuk-heading-m">History</h2>
        <SummaryList rows={[
          { key: 'Submitted', value: formatTimestamp(request.createdAtUtc) },
          { key: 'Terms and conditions accepted', value: formatTimestamp(request.termsAcceptedAtUtc) },
          {
            key: 'Decision',
            value: request.reviewedAtUtc
              ? `${request.status} by ${request.reviewedByName} on ${formatTimestamp(request.reviewedAtUtc)}`
              : 'Waiting for an administrator to review',
          },
          { key: 'Last updated', value: formatTimestamp(request.updatedAtUtc) },
        ]} />

        {/* Only administrators, and only while the request is still waiting for a decision.
            The API enforces both rules too (403 for requesters, 409 once decided). */}
        {isAdmin && request.status === 'Submitted' && (
          <>
            <h2 className="nhsuk-heading-m">Make a decision</h2>
            <DecisionPanel reference={request.reference} requesterName={request.requesterName}
              deciding={deciding} onDecide={handleDecide} />
          </>
        )}
      </div>
    </div>
  )
}
