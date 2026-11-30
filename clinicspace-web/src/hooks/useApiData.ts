import { useEffect, useState } from 'react'
import { ApiError } from '../api/client'

interface ApiData<T> {
  data?: T
  error?: ApiError
  loading: boolean
}

interface Result<T, A> {
  arg: A
  data?: T
  error?: ApiError
}

/**
 * Loads data when a page opens and whenever `arg` changes. `load` must be defined outside the
 * component so it is the same function on every render. A reply that arrives after `arg` changes
 * or the page closes is ignored.
 */
export function useApiData<T, A>(load: (arg: A) => Promise<T>, arg: A): ApiData<T> {
  const [result, setResult] = useState<Result<T, A>>()

  useEffect(() => {
    let current = true

    load(arg)
      .then((data) => { if (current) setResult({ arg, data }) })
      .catch((error) => { if (current) setResult({ arg, error: toApiError(error) }) })

    return () => { current = false }
  }, [load, arg])

  // Still loading until we have a result for the *current* argument
  // (e.g. after moving from request 3 to request 4, request 3's data is not shown).
  if (!result || result.arg !== arg) return { loading: true }
  return { data: result.data, error: result.error, loading: false }
}

function toApiError(error: unknown): ApiError {
  return error instanceof ApiError
    ? error
    : new ApiError(0, 'Sorry, there is a problem with the service', 'Try again later.')
}
