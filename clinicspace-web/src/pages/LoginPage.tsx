import { useState, type FormEvent } from 'react'
import { Navigate, useLocation, useNavigate } from 'react-router'
import { login } from '../api/auth'
import { ApiError, type FieldErrors } from '../api/client'
import { homePath, useAuth } from '../auth/useAuth'
import ErrorSummary from '../components/ErrorSummary'
import TextInput from '../components/form/TextInput'
import { usePageTitle } from '../hooks/usePageTitle'
import { errorSummaryItems, firstError } from '../utils/formErrors'

// Validation messages come from the API, so the rules live in one place (LoginRequest.cs).
export default function LoginPage() {
  usePageTitle('Sign in')
  const { user, signIn } = useAuth()
  const navigate = useNavigate()
  // The page they tried to open before being sent here (set by RequireAuth).
  const from = (useLocation().state as { from?: string } | null)?.from

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({})
  const [generalError, setGeneralError] = useState<string>()
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setSubmitting(true)
    setFieldErrors({})
    setGeneralError(undefined)

    try {
      const signedIn = await login(email.trim(), password)
      signIn(signedIn)
      navigate(from ?? homePath(signedIn.role), { replace: true })
    } catch (error) {
      if (error instanceof ApiError && error.status === 400) {
        setFieldErrors(error.fieldErrors)
      } else if (error instanceof ApiError) {
        setGeneralError(error.detail ?? error.title)
      } else {
        setGeneralError('Sorry, something went wrong. Try again.')
      }
    } finally {
      setSubmitting(false)
    }
  }

  if (user && !submitting) return <Navigate to={homePath(user.role)} replace />

  const summaryItems = [
    ...(generalError ? [{ fieldId: 'email', message: generalError }] : []),
    ...errorSummaryItems(fieldErrors, ['email', 'password']),
  ]

  return (
    <div className="nhsuk-grid-row">
      <div className="nhsuk-grid-column-two-thirds">
        <ErrorSummary items={summaryItems} />

        <h1>Sign in</h1>
        <p>Sign in to request a clinical space or to review requests.</p>

        <form onSubmit={handleSubmit} noValidate>
          <TextInput id="email" label="Email address" type="email" autoComplete="username"
            value={email} onChange={setEmail} error={firstError(fieldErrors, 'email')} />

          <TextInput id="password" label="Password" type="password" autoComplete="current-password"
            value={password} onChange={setPassword} error={firstError(fieldErrors, 'password')} />

          <button type="submit" className="nhsuk-button" disabled={submitting}>
            {submitting ? 'Signing in…' : 'Sign in'}
          </button>
        </form>
      </div>
    </div>
  )
}
