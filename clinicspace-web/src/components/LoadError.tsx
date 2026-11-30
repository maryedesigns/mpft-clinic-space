import { Link } from 'react-router'
import type { ApiError } from '../api/client'

/** 401 never reaches here: the app sends the user to the sign-in page instead. */
export default function LoadError({ error, notFoundTitle }: { error: ApiError; notFoundTitle: string }) {
  if (error.status === 404) {
    return (
      <>
        <h1>{notFoundTitle}</h1>
        <p>It may have been removed, or the link may be wrong.</p>
        <p><Link to="/">Go to your start page</Link></p>
      </>
    )
  }

  return (
    <>
      <h1>Sorry, there is a problem with the service</h1>
      <p>{error.detail ?? 'Try again later.'}</p>
    </>
  )
}
