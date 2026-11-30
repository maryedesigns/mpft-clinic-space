import { render } from '@testing-library/react'
import type { ReactNode } from 'react'
import { MemoryRouter } from 'react-router'
import { vi } from 'vitest'
import { AuthContext, type AuthState } from '../auth/useAuth'
import type { CurrentUser } from '../types/auth'

export const testRequester: CurrentUser = { id: 1, fullName: 'Riley Green', email: 'riley.green@example.nhs.uk', role: 'Requester' }
export const testAdmin: CurrentUser = { id: 2, fullName: 'Pat Jones', email: 'pat.jones@example.nhs.uk', role: 'Admin' }

/**
 * Renders a component as if the app were running: inside a router (starting at `path`)
 * and with a chosen signed-in user (or nobody), without calling the real API.
 */
export function renderWithAuth(ui: ReactNode, { user = null, path = '/' }: { user?: CurrentUser | null; path?: string } = {}) {
  const auth: AuthState = { user, loading: false, signIn: vi.fn(), signOut: vi.fn() }

  return render(
    <AuthContext.Provider value={auth}>
      <MemoryRouter initialEntries={[path]}>{ui}</MemoryRouter>
    </AuthContext.Provider>,
  )
}
