import { useMemo } from 'react'
import { useSearchParams } from 'react-router'
import { getAllRequests } from '../api/admin'
import FormGroup from '../components/form/FormGroup'
import LoadError from '../components/LoadError'
import RequestsTable from '../components/RequestsTable'
import { useApiData } from '../hooks/useApiData'
import { usePageTitle } from '../hooks/usePageTitle'
import type { AdminSort, RequestStatus } from '../types/requests'

const statusOptions: { value: RequestStatus | ''; label: string }[] = [
  { value: '', label: 'All statuses' },
  { value: 'Submitted', label: 'Submitted' },
  { value: 'Accepted', label: 'Accepted' },
  { value: 'Rejected', label: 'Rejected' },
]

const sortOptions: { value: AdminSort; label: string }[] = [
  { value: 'newest', label: 'Newest first' },
  { value: 'oldest', label: 'Oldest first' },
  { value: 'start', label: 'Soonest booking first' },
]

interface Filter {
  status?: RequestStatus
  sort: AdminSort
}

// Outside the component so useApiData gets the same function each time.
function loadRequests(filter: Filter) {
  return getAllRequests(filter.status, filter.sort)
}

// Filter and sort live in the address, so they survive a refresh, work with Back and can be bookmarked.
export default function AdminRequestsPage() {
  usePageTitle('All requests')
  const [searchParams, setSearchParams] = useSearchParams()

  // Only accept values we know; anything else in the address falls back to the default.
  const statusParam = searchParams.get('status')
  const status = statusOptions.some((o) => o.value && o.value === statusParam) ? statusParam as RequestStatus : undefined
  const sortParam = searchParams.get('sort')
  const sort = sortOptions.some((o) => o.value === sortParam) ? sortParam as AdminSort : 'newest'

  // Same object while status and sort are unchanged, so useApiData only reloads when they change.
  const filter = useMemo<Filter>(() => ({ status, sort }), [status, sort])
  const { data: requests, error, loading } = useApiData(loadRequests, filter)

  function updateFilter(name: 'status' | 'sort', value: string) {
    setSearchParams((current) => {
      const next = new URLSearchParams(current)
      if (value && !(name === 'sort' && value === 'newest')) next.set(name, value)
      else next.delete(name)   // keep the address short: defaults are left out
      return next
    })
  }

  if (error) return <LoadError error={error} notFoundTitle="Requests not found" />

  return (
    <>
      <h1>All requests</h1>

      <div className="nhsuk-grid-row">
        <div className="nhsuk-grid-column-one-third">
          <FormGroup id="status" label="Status">
            {() => (
              <select className="nhsuk-select" id="status" value={status ?? ''}
                onChange={(e) => updateFilter('status', e.target.value)}>
                {statusOptions.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
              </select>
            )}
          </FormGroup>
        </div>
        <div className="nhsuk-grid-column-one-third">
          <FormGroup id="sort" label="Sort by">
            {() => (
              <select className="nhsuk-select" id="sort" value={sort}
                onChange={(e) => updateFilter('sort', e.target.value)}>
                {sortOptions.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
              </select>
            )}
          </FormGroup>
        </div>
      </div>

      {/* Announced by screen readers when the filter changes, so they know the list has updated. */}
      <p aria-live="polite">
        {loading ? 'Loading requests…' : `Showing ${requests!.length} ${requests!.length === 1 ? 'request' : 'requests'}`}
      </p>

      {requests && requests.length > 0 && (
        <RequestsTable caption="All requests" requests={requests} showRequester />
      )}
    </>
  )
}
