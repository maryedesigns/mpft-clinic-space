import type { CreateRequestInput, RequestDetails, RequestSummary } from '../types/requests'
import { apiFetch } from './client'

export function createRequest(input: CreateRequestInput): Promise<RequestDetails> {
  return apiFetch('/api/requests', { method: 'POST', body: JSON.stringify(input) })
}

export function getMyRequests(): Promise<RequestSummary[]> {
  return apiFetch('/api/requests/mine')
}

export function getRequest(id: number): Promise<RequestDetails> {
  return apiFetch(`/api/requests/${id}`)
}
