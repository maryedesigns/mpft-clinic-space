import type { AdminSort, RequestDetails, RequestStatus, RequestSummary } from '../types/requests'
import { apiFetch } from './client'

export function getAllRequests(status?: RequestStatus, sort?: AdminSort): Promise<RequestSummary[]> {
  const query = new URLSearchParams()
  if (status) query.set('status', status)
  if (sort) query.set('sort', sort)

  const queryString = query.toString()
  return apiFetch(`/api/admin/requests${queryString ? `?${queryString}` : ''}`)
}

/** Fails with 409 if the request was already decided (e.g. by another admin). */
export function acceptRequest(id: number): Promise<RequestDetails> {
  return apiFetch(`/api/admin/requests/${id}/accept`, { method: 'POST' })
}

export function rejectRequest(id: number): Promise<RequestDetails> {
  return apiFetch(`/api/admin/requests/${id}/reject`, { method: 'POST' })
}
