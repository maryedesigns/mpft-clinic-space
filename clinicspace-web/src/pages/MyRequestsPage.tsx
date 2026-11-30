import { Link } from 'react-router'
import { getMyRequests } from '../api/requests'
import LoadError from '../components/LoadError'
import RequestsTable from '../components/RequestsTable'
import { useApiData } from '../hooks/useApiData'
import { usePageTitle } from '../hooks/usePageTitle'

export default function MyRequestsPage() {
  usePageTitle('My requests')
  const { data: requests, error, loading } = useApiData(getMyRequests, undefined)

  if (error) return <LoadError error={error} notFoundTitle="Requests not found" />

  return (
    <>
      <h1>My requests</h1>
      <Link to="/requests/new" className="nhsuk-button">Request a clinical space</Link>

      {loading && <p>Loading your requests…</p>}

      {requests && requests.length === 0 && (
        <p>You have not made any requests yet.</p>
      )}

      {requests && requests.length > 0 && (
        <RequestsTable caption="My requests, newest first" requests={requests} />
      )}
    </>
  )
}
