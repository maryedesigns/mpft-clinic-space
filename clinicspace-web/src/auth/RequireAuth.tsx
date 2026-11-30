import type { ReactNode } from 'react'
import { Navigate, useLocation } from 'react-router'
import AccessDeniedPage from '../pages/AccessDeniedPage'
import type { Role } from '../types/auth'
import { useAuth } from './useAuth'

interface Props {
  /** If set, only users with this role may see the page. */
  role?: Role
  children: ReactNode
}

/** For usability only: the real protection is the API checking the cookie and role on every call. */
export default function RequireAuth({ role, children }: Props) {
  const { user } = useAuth()
  const location = useLocation()

  if (!user) {
    // Remember where they were going, so the sign-in page can send them back there.
    return <Navigate to="/login" replace state={{ from: location.pathname }} />
  }

  if (role && user.role !== role) return <AccessDeniedPage />

  return children
}
