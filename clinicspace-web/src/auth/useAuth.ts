import { createContext, useContext } from 'react'
import type { CurrentUser, Role } from '../types/auth'

export interface AuthState {
  user: CurrentUser | null
  /** True while the app is asking the API who is signed in (on first load). */
  loading: boolean
  signIn: (user: CurrentUser) => void
  signOut: () => Promise<void>
}

export const AuthContext = createContext<AuthState | null>(null)

/** Must be used inside <AuthProvider>. */
export function useAuth(): AuthState {
  const auth = useContext(AuthContext)
  if (!auth) throw new Error('useAuth must be used inside <AuthProvider>')
  return auth
}

export function homePath(role: Role): string {
  return role === 'Admin' ? '/admin/requests' : '/my-requests'
}
