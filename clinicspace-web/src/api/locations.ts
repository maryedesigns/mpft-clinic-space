import type { LocationOption } from '../types/locations'
import { apiFetch } from './client'

export function getRegions(): Promise<LocationOption[]> {
  return apiFetch('/api/locations/regions')
}

export function getSites(regionId: number): Promise<LocationOption[]> {
  return apiFetch(`/api/locations/regions/${regionId}/sites`)
}

export function getBuildings(siteId: number): Promise<LocationOption[]> {
  return apiFetch(`/api/locations/sites/${siteId}/buildings`)
}
