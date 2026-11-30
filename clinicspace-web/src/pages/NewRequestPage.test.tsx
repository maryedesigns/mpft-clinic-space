import { screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { Route, Routes } from 'react-router'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '../api/client'
import * as locations from '../api/locations'
import * as requests from '../api/requests'
import { renderWithAuth, testRequester } from '../test/renderWithAuth'
import type { RequestDetails } from '../types/requests'
import NewRequestPage from './NewRequestPage'

beforeEach(() => {
  vi.spyOn(locations, 'getRegions').mockResolvedValue([
    { id: 1, name: 'Derbyshire' },
    { id: 2, name: 'Worcestershire' },
  ])
  vi.spyOn(locations, 'getSites').mockImplementation(async (regionId) =>
    regionId === 1 ? [{ id: 10, name: 'Derby City Health Hub' }] : [{ id: 20, name: 'Worcester Riverside Clinic' }])
  vi.spyOn(locations, 'getBuildings').mockResolvedValue([{ id: 100, name: 'Fern House' }])
})

function renderPage() {
  renderWithAuth(
    <Routes>
      <Route path="/requests/new" element={<NewRequestPage />} />
      <Route path="/requests/:id" element={<p>Details page</p>} />
    </Routes>,
    { user: testRequester, path: '/requests/new' },
  )
}

describe('NewRequestPage', () => {
  it("shows the requester's name and email from their account", async () => {
    renderPage()
    expect(screen.getByText('Riley Green')).toBeInTheDocument()
    expect(screen.getByText('riley.green@example.nhs.uk')).toBeInTheDocument()
  })

  it('loads sites for the chosen region, and clears site and building when the region changes', async () => {
    const user = userEvent.setup()
    const create = vi.spyOn(requests, 'createRequest').mockResolvedValue({ id: 1 } as RequestDetails)
    renderPage()

    const region = screen.getByLabelText('Region')
    const site = screen.getByLabelText('Site')
    const building = screen.getByLabelText('Building')

    await user.selectOptions(region, await screen.findByRole('option', { name: 'Derbyshire' }))
    await user.selectOptions(site, await screen.findByRole('option', { name: 'Derby City Health Hub' }))
    await user.selectOptions(building, await screen.findByRole('option', { name: 'Fern House' }))
    expect(building).toHaveValue('100')

    await user.selectOptions(region, 'Worcestershire')

    expect(site).toHaveValue('')
    expect(building).toHaveValue('')
    expect(await within(site).findByRole('option', { name: 'Worcester Riverside Clinic' })).toBeInTheDocument()
    expect(within(site).queryByRole('option', { name: 'Derby City Health Hub' })).not.toBeInTheDocument()

    // Check what would actually be sent, not just what the screen shows: the old site and
    // building must not be submitted with the new region.
    await user.click(screen.getByRole('button', { name: 'Submit request' }))
    expect(create).toHaveBeenCalledWith(expect.objectContaining({ regionId: 2, siteId: null, buildingId: null }))
  })

  it("shows the API's validation messages in the summary and next to each field", async () => {
    const user = userEvent.setup()
    vi.spyOn(requests, 'createRequest').mockRejectedValue(new ApiError(400, 'Validation failed', undefined, {
      costCode: ['Enter a cost code.'],
      acceptTerms: ['You must accept the terms and conditions.'],
    }))
    renderPage()

    await user.click(screen.getByRole('button', { name: 'Submit request' }))

    const summary = await screen.findByRole('alert')
    expect(within(summary).getByRole('link', { name: 'Enter a cost code.' })).toHaveAttribute('href', '#costCode')
    expect(within(summary).getByRole('link', { name: 'You must accept the terms and conditions.' })).toBeInTheDocument()
    // The message is linked to its field, so screen readers read it with the field.
    expect(screen.getByLabelText('Cost code')).toHaveAccessibleDescription(expect.stringContaining('Enter a cost code.'))
  })

  it('sends unanswered fields as null and goes to the new request after submitting', async () => {
    const user = userEvent.setup()
    const create = vi.spyOn(requests, 'createRequest').mockResolvedValue({ id: 42 } as RequestDetails)
    renderPage()

    await user.type(screen.getByLabelText('Cost code'), 'MH-1234')
    await user.click(screen.getByRole('button', { name: 'Submit request' }))

    expect(create).toHaveBeenCalledWith(expect.objectContaining({ costCode: 'MH-1234', regionId: null, sinkRequired: null }))
    expect(await screen.findByText('Details page')).toBeInTheDocument()
  })
})
