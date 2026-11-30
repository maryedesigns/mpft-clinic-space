import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { getCurrentUser, logout } from '../api/auth'
import { setUnauthorizedHandler } from '../api/client'
import type { CurrentUser } from '../types/auth'
import { AuthContext, type AuthState } from './useAuth'

/**
 * The sign-in cookie is HttpOnly, so JavaScript can't read it: on load, ask the API
 * (GET /api/auth/me) whether it is still valid.
 */
export default function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<CurrentUser | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    getCurrentUser()
      .then(setUser)
      .catch(() => setUser(null))   // 401 = not signed in, which is fine
      .finally(() => setLoading(false))
  }, [])

  // If any API call later says "not signed in" (cookie expired), forget the user.
  // The route guards then send them to the sign-in page.
  useEffect(() => {
    setUnauthorizedHandler(() => setUser(null))
    return () => setUnauthorizedHandler(undefined)
  }, [])

  const signOut = useCallback(async () => {
    try {
      await logout()
    } finally {
      setUser(null)   // clear the user even if the API call failed
    }
  }, [])

  const value = useMemo<AuthState>(
    () => ({ user, loading, signIn: setUser, signOut }),
    [user, loading, signOut],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
