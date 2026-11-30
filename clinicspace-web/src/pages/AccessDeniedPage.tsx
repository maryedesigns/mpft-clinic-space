import { Link } from 'react-router'
import { usePageTitle } from '../hooks/usePageTitle'

export default function AccessDeniedPage() {
  usePageTitle('You do not have access to this page')

  return (
    <>
      <h1>You do not have access to this page</h1>
      <p>This page is not available for your role.</p>
      <p><Link to="/">Go to your start page</Link></p>
    </>
  )
}
