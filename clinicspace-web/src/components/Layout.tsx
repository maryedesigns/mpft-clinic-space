import { Outlet } from 'react-router'
import { useAuth } from '../auth/useAuth'
import Header from './Header'

export default function Layout() {
  const { loading } = useAuth()

  return (
    <>
      {/* Lets keyboard users jump past the header straight to the page content. */}
      <a className="nhsuk-skip-link" href="#maincontent">Skip to main content</a>
      <Header />
      <div className="nhsuk-width-container">
        <main className="nhsuk-main-wrapper" id="maincontent" role="main">
          {/* Wait until we know who is signed in, so pages don't flash the sign-in screen. */}
          {loading ? <p>Loading…</p> : <Outlet />}
        </main>
      </div>
    </>
  )
}
