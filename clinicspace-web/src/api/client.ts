/** Field name -> messages, e.g. { email: ["Enter your email address."] } */
export type FieldErrors = Record<string, string[]>

/** The API's ProblemDetails error: a title, an optional detail and, for 400s, messages per field. */
export class ApiError extends Error {
  readonly status: number
  readonly title: string
  readonly detail?: string
  readonly fieldErrors: FieldErrors

  constructor(status: number, title: string, detail?: string, fieldErrors: FieldErrors = {}) {
    super(detail ?? title)
    this.status = status
    this.title = title
    this.detail = detail
    this.fieldErrors = fieldErrors
  }
}

/** Set by the AuthProvider: called on a 401 (e.g. the cookie expired) so the app returns to sign-in. */
let onUnauthorized: (() => void) | undefined

export function setUnauthorizedHandler(handler: (() => void) | undefined) {
  onUnauthorized = handler
}

export async function apiFetch<T>(url: string, options: RequestInit = {}): Promise<T> {
  let response: Response
  try {
    response = await fetch(url, {
      ...options,
      headers: {
        Accept: 'application/json',
        ...(options.body ? { 'Content-Type': 'application/json' } : {}),
        ...options.headers,
      },
    })
  } catch {
    // The request never reached the API (it is not running, or the network is down).
    throw new ApiError(0, 'The service is not available', 'Check your connection and try again.')
  }

  // A 401 from the sign-in endpoints is expected (wrong password, not signed in yet),
  // so only treat it as "session ended" for the other endpoints.
  if (response.status === 401 && !url.startsWith('/api/auth/')) onUnauthorized?.()

  if (!response.ok) throw await toApiError(response)

  if (response.status === 204) return undefined as T
  const text = await response.text()
  return (text ? JSON.parse(text) : undefined) as T
}

async function toApiError(response: Response): Promise<ApiError> {
  const problem = await response.json().catch(() => null)

  return new ApiError(
    response.status,
    problem?.title ?? defaultTitle(response.status),
    problem?.detail,
    normaliseFieldErrors(problem?.errors),
  )
}

/**
 * The API names fields after its C# properties ("Email", "BudgetHolderEmail").
 * The form uses camelCase ("email", "budgetHolderEmail"), so convert the keys.
 */
function normaliseFieldErrors(errors: unknown): FieldErrors {
  if (!errors || typeof errors !== 'object') return {}

  const result: FieldErrors = {}
  for (const [key, messages] of Object.entries(errors as Record<string, string[]>)) {
    const field = key.replace(/^\$\./, '')
    const camel = field.charAt(0).toLowerCase() + field.slice(1)
    result[camel] = messages
  }
  return result
}

function defaultTitle(status: number): string {
  switch (status) {
    case 401: return 'You are not signed in'
    case 403: return 'You do not have access to this page'
    case 404: return 'Not found'
    default: return 'Sorry, there is a problem with the service'
  }
}
