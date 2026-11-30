// Mirrors the request DTOs in ClinicSpace.Api/Dtos.
// start/end are UK local times with no zone; fields ending in "Utc" are UTC. See utils/dates.ts.

/** Matches Models/RequestStatus.cs */
export type RequestStatus = 'Submitted' | 'Accepted' | 'Rejected'

/** Sort options for the admin list - see RequestService.GetAllAsync. */
export type AdminSort = 'newest' | 'oldest' | 'start'

/** Matches RequestSummaryResponse.cs */
export interface RequestSummary {
  id: number
  reference: string
  requesterName: string
  regionName: string
  siteName: string
  buildingName: string
  startDateTime: string
  endDateTime: string
  status: RequestStatus
  createdAtUtc: string
}

/** Matches RequestDetailsResponse.cs */
export interface RequestDetails {
  id: number
  reference: string
  status: RequestStatus
  requesterName: string
  requesterEmail: string
  costCode: string
  budgetHolderName: string
  budgetHolderEmail: string
  regionId: number
  regionName: string
  siteId: number
  siteName: string
  buildingId: number
  buildingName: string
  startDateTime: string
  endDateTime: string
  sinkRequired: boolean
  clinicalCouchRequired: boolean
  additionalRequirements: string | null
  termsAcceptedAtUtc: string
  reviewedByName: string | null
  reviewedAtUtc: string | null
  createdAtUtc: string
  updatedAtUtc: string
}

/**
 * Matches CreateRequestRequest.cs. Unanswered fields are sent as null (not "") so the API
 * replies with its friendly "Select a region." style message rather than a JSON format error.
 */
export interface CreateRequestInput {
  costCode: string
  budgetHolderName: string
  budgetHolderEmail: string
  regionId: number | null
  siteId: number | null
  buildingId: number | null
  /** UK local time, e.g. "2026-12-15T09:00" */
  startDateTime: string | null
  /** UK local time, e.g. "2026-12-15T12:00" */
  endDateTime: string | null
  sinkRequired: boolean | null
  clinicalCouchRequired: boolean | null
  additionalRequirements: string
  acceptTerms: boolean
}
