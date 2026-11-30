import { screen } from '@testing-library/react'
import { Route, Routes } from 'react-router'
import { describe, expect, it } from 'vitest'
import { renderWithAuth, testAdmin, testRequester } from '../test/renderWithAuth'
import RequireAuth from './RequireAuth'

/** A tiny app with a sign-in page and one admin-only page. */
const routes = (
  <Routes>
    <Route path="/login" element={<p>Sign-in page</p>} />
    <Route path="/admin/requests" element={<RequireAuth role="Admin"><p>Admin page</p></RequireAuth>} />
  </Routes>
)

describe('RequireAuth', () => {
  it('sends someone who is not signed in to the sign-in page', () => {
    renderWithAuth(routes, { user: null, path: '/admin/requests' })
    expect(screen.getByText('Sign-in page')).toBeInTheDocument()
    expect(screen.queryByText('Admin page')).not.toBeInTheDocument()
  })

  it('shows "no access" to a signed-in user with the wrong role', () => {
    renderWithAuth(routes, { user: testRequester, path: '/admin/requests' })
    expect(screen.getByRole('heading', { name: 'You do not have access to this page' })).toBeInTheDocument()
    expect(screen.queryByText('Admin page')).not.toBeInTheDocument()
  })

  it('shows the page to a user with the right role', () => {
    renderWithAuth(routes, { user: testAdmin, path: '/admin/requests' })
    expect(screen.getByText('Admin page')).toBeInTheDocument()
  })
})
