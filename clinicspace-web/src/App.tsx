import { Navigate, Route, Routes } from 'react-router'
import RequireAuth from './auth/RequireAuth'
import { homePath, useAuth } from './auth/useAuth'
import Layout from './components/Layout'
import AdminRequestsPage from './pages/AdminRequestsPage'
import LoginPage from './pages/LoginPage'
import MyRequestsPage from './pages/MyRequestsPage'
import NewRequestPage from './pages/NewRequestPage'
import NotFoundPage from './pages/NotFoundPage'
import RequestDetailsPage from './pages/RequestDetailsPage'

// Hiding a page here is for usability only; the API enforces the same role rules.
export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/" element={<RequireAuth><HomeRedirect /></RequireAuth>} />

        <Route path="/my-requests" element={<RequireAuth role="Requester"><MyRequestsPage /></RequireAuth>} />
        <Route path="/requests/new" element={<RequireAuth role="Requester"><NewRequestPage /></RequireAuth>} />
        <Route path="/requests/:id" element={<RequireAuth><RequestDetailsPage /></RequireAuth>} />

        <Route path="/admin/requests" element={<RequireAuth role="Admin"><AdminRequestsPage /></RequireAuth>} />

        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}

function HomeRedirect() {
  const { user } = useAuth()
  return <Navigate to={homePath(user!.role)} replace />
}
