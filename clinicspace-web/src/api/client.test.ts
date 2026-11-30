import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError, apiFetch, setUnauthorizedHandler } from './client'

/** Makes the next fetch() return this status and JSON body, as the API would. */
function fakeResponse(status: number, body?: unknown) {
  vi.spyOn(globalThis, 'fetch').mockResolvedValue(
    new Response(body === undefined ? null : JSON.stringify(body), { status }),
  )
}

/** Runs the call and returns the ApiError it throws. */
async function errorFrom(call: Promise<unknown>): Promise<ApiError> {
  try {
    await call
  } catch (error) {
    if (error instanceof ApiError) return error
  }
  throw new Error('Expected an ApiError')
}

afterEach(() => setUnauthorizedHandler(undefined))

describe('apiFetch', () => {
  it('returns the JSON body when the call succeeds', async () => {
    fakeResponse(200, [{ id: 1, name: 'Derbyshire' }])
    await expect(apiFetch('/api/locations/regions')).resolves.toEqual([{ id: 1, name: 'Derbyshire' }])
  })

  it('turns a 400 validation reply into field errors with camelCase names', async () => {
    fakeResponse(400, {
      title: 'One or more validation errors occurred.',
      errors: { CostCode: ['Enter a cost code.'], BuildingId: ['Select a building.'] },
    })

    const error = await errorFrom(apiFetch('/api/requests', { method: 'POST', body: '{}' }))

    expect(error.status).toBe(400)
    expect(error.fieldErrors).toEqual({ costCode: ['Enter a cost code.'], buildingId: ['Select a building.'] })
  })

  it("keeps the API's title and detail, e.g. for 409 already decided", async () => {
    fakeResponse(409, { title: 'Request already decided', detail: 'This request has already been accepted or rejected.' })

    const error = await errorFrom(apiFetch('/api/admin/requests/1/accept', { method: 'POST' }))

    expect(error.status).toBe(409)
    expect(error.title).toBe('Request already decided')
    expect(error.detail).toBe('This request has already been accepted or rejected.')
  })

  it('reports "service not available" when the API cannot be reached', async () => {
    vi.spyOn(globalThis, 'fetch').mockRejectedValue(new TypeError('Failed to fetch'))

    const error = await errorFrom(apiFetch('/api/requests/mine'))

    expect(error.status).toBe(0)
    expect(error.title).toBe('The service is not available')
  })

  it('tells the app the session has ended when a data call returns 401', async () => {
    const onUnauthorized = vi.fn()
    setUnauthorizedHandler(onUnauthorized)
    fakeResponse(401)

    await errorFrom(apiFetch('/api/requests/mine'))

    expect(onUnauthorized).toHaveBeenCalledOnce()
  })

  it('does not treat a wrong password (401 from sign-in) as an ended session', async () => {
    const onUnauthorized = vi.fn()
    setUnauthorizedHandler(onUnauthorized)
    fakeResponse(401, { title: 'Sign-in failed' })

    await errorFrom(apiFetch('/api/auth/login', { method: 'POST', body: '{}' }))

    expect(onUnauthorized).not.toHaveBeenCalled()
  })
})
