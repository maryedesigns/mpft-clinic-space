import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { ApiError, type FieldErrors } from '../api/client'
import { getBuildings, getRegions, getSites } from '../api/locations'
import { createRequest } from '../api/requests'
import { useAuth } from '../auth/useAuth'
import ErrorSummary from '../components/ErrorSummary'
import Checkbox from '../components/form/Checkbox'
import Select from '../components/form/Select'
import Textarea from '../components/form/Textarea'
import TextInput from '../components/form/TextInput'
import YesNoRadios from '../components/form/YesNoRadios'
import { usePageTitle } from '../hooks/usePageTitle'
import type { LocationOption } from '../types/locations'
import type { CreateRequestInput } from '../types/requests'
import { errorSummaryItems, firstError } from '../utils/formErrors'

const emptyForm: CreateRequestInput = {
  costCode: '',
  budgetHolderName: '',
  budgetHolderEmail: '',
  regionId: null,
  siteId: null,
  buildingId: null,
  startDateTime: null,
  endDateTime: null,
  sinkRequired: null,
  clinicalCouchRequired: null,
  additionalRequirements: '',
  acceptTerms: false,
}

/** The form's fields from top to bottom - the error summary lists problems in this order. */
const fieldOrder: (keyof CreateRequestInput)[] = [
  'costCode', 'budgetHolderName', 'budgetHolderEmail',
  'regionId', 'siteId', 'buildingId',
  'startDateTime', 'endDateTime',
  'sinkRequired', 'clinicalCouchRequired', 'additionalRequirements',
  'acceptTerms',
]

const locationsLoadError = 'Sorry, the list of locations could not be loaded. Refresh the page to try again.'

// All validation rules are checked by the API; this page shows its message next to each field.
export default function NewRequestPage() {
  usePageTitle('Request a clinical space')
  const { user } = useAuth()
  const navigate = useNavigate()

  const [form, setForm] = useState<CreateRequestInput>(emptyForm)
  const [regions, setRegions] = useState<LocationOption[]>([])
  const [sites, setSites] = useState<LocationOption[]>([])
  const [buildings, setBuildings] = useState<LocationOption[]>([])
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({})
  const [generalError, setGeneralError] = useState<string>()
  const [submitting, setSubmitting] = useState(false)

  // The latest region/site chosen. If the user changes their choice before a list has loaded,
  // the older reply is ignored, so the dropdowns can never show the wrong sites or buildings.
  const latestRegion = useRef<number | null>(null)
  const latestSite = useRef<number | null>(null)

  function update<K extends keyof CreateRequestInput>(field: K, value: CreateRequestInput[K]) {
    setForm((current) => ({ ...current, [field]: value }))
  }

  useEffect(() => {
    getRegions().then(setRegions).catch(() => setGeneralError(locationsLoadError))
  }, [])

  function handleRegionChange(regionId: number | null) {
    setForm((current) => ({ ...current, regionId, siteId: null, buildingId: null }))
    setSites([])
    setBuildings([])
    latestRegion.current = regionId
    latestSite.current = null
    if (regionId === null) return

    getSites(regionId)
      .then((list) => { if (latestRegion.current === regionId) setSites(list) })
      .catch(() => setGeneralError(locationsLoadError))
  }

  function handleSiteChange(siteId: number | null) {
    setForm((current) => ({ ...current, siteId, buildingId: null }))
    setBuildings([])
    latestSite.current = siteId
    if (siteId === null) return

    getBuildings(siteId)
      .then((list) => { if (latestSite.current === siteId) setBuildings(list) })
      .catch(() => setGeneralError(locationsLoadError))
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setSubmitting(true)
    setFieldErrors({})
    setGeneralError(undefined)

    try {
      const created = await createRequest(form)
      navigate(`/requests/${created.id}`, { state: { justSubmitted: true } })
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

  const error = (field: keyof CreateRequestInput) => firstError(fieldErrors, field)
  const summaryItems = [
    ...(generalError ? [{ message: generalError }] : []),
    ...errorSummaryItems(fieldErrors, fieldOrder),
  ]

  return (
    <div className="nhsuk-grid-row">
      <div className="nhsuk-grid-column-two-thirds">
        <ErrorSummary items={summaryItems} />

        <h1>Request a clinical space</h1>

        <form onSubmit={handleSubmit} noValidate>
          <h2 className="nhsuk-heading-m">Your details</h2>
          <p className="nhsuk-hint">These come from your account.</p>
          <dl className="nhsuk-summary-list">
            <div className="nhsuk-summary-list__row">
              <dt className="nhsuk-summary-list__key">Name</dt>
              <dd className="nhsuk-summary-list__value">{user?.fullName}</dd>
            </div>
            <div className="nhsuk-summary-list__row">
              <dt className="nhsuk-summary-list__key">Email address</dt>
              <dd className="nhsuk-summary-list__value">{user?.email}</dd>
            </div>
          </dl>

          <h2 className="nhsuk-heading-m">Budget</h2>
          <TextInput id="costCode" label="Cost code" hint="2 to 20 letters, numbers or hyphens, for example MH-1234"
            widthClass="nhsuk-input--width-10" value={form.costCode}
            onChange={(v) => update('costCode', v)} error={error('costCode')} />
          <TextInput id="budgetHolderName" label="Budget holder name" autoComplete="off"
            value={form.budgetHolderName} onChange={(v) => update('budgetHolderName', v)}
            error={error('budgetHolderName')} />
          <TextInput id="budgetHolderEmail" label="Budget holder email address" type="email" autoComplete="off"
            value={form.budgetHolderEmail} onChange={(v) => update('budgetHolderEmail', v)}
            error={error('budgetHolderEmail')} />

          <h2 className="nhsuk-heading-m">Location</h2>
          <Select id="regionId" label="Region" placeholder="Select a region"
            options={regions} value={form.regionId} onChange={handleRegionChange} error={error('regionId')} />
          <Select id="siteId" label="Site"
            placeholder={form.regionId === null ? 'Select a region first' : 'Select a site'}
            options={sites} value={form.siteId} onChange={handleSiteChange} error={error('siteId')} />
          <Select id="buildingId" label="Building"
            placeholder={form.siteId === null ? 'Select a site first' : 'Select a building'}
            options={buildings} value={form.buildingId} onChange={(v) => update('buildingId', v)}
            error={error('buildingId')} />

          {/* The date picker shows dates in the format of the user's own computer, so the hints
              describe what to enter rather than showing one fixed format. */}
          <h2 className="nhsuk-heading-m">When do you need the space?</h2>
          <TextInput id="startDateTime" label="Start date and time" type="datetime-local"
            hint="Use the time at the clinic (UK time)" value={form.startDateTime ?? ''}
            onChange={(v) => update('startDateTime', v || null)} error={error('startDateTime')} />
          <TextInput id="endDateTime" label="End date and time" type="datetime-local"
            hint="Must be after the start" value={form.endDateTime ?? ''}
            onChange={(v) => update('endDateTime', v || null)} error={error('endDateTime')} />

          <h2 className="nhsuk-heading-m">Requirements</h2>
          <YesNoRadios id="sinkRequired" legend="Is a sink required?"
            value={form.sinkRequired} onChange={(v) => update('sinkRequired', v)} error={error('sinkRequired')} />
          <YesNoRadios id="clinicalCouchRequired" legend="Is a clinical couch required?"
            value={form.clinicalCouchRequired} onChange={(v) => update('clinicalCouchRequired', v)}
            error={error('clinicalCouchRequired')} />
          <Textarea id="additionalRequirements" label="Any other requirements (optional)"
            hint="For example, wheelchair access or a room for a carer" maxLength={1000}
            value={form.additionalRequirements} onChange={(v) => update('additionalRequirements', v)}
            error={error('additionalRequirements')} />

          <h2 className="nhsuk-heading-m">Terms and conditions</h2>
          <details className="nhsuk-details">
            <summary className="nhsuk-details__summary">
              <span className="nhsuk-details__summary-text">Read the terms and conditions</span>
            </summary>
            <div className="nhsuk-details__text">
              <p>Placeholder terms and conditions for this exercise.</p>
              <p>By submitting this request you confirm the details are correct, that the cost code may be
                charged for the space, and that you will leave the room clean and ready for the next user.</p>
            </div>
          </details>
          <Checkbox id="acceptTerms" label="I accept the terms and conditions"
            checked={form.acceptTerms} onChange={(v) => update('acceptTerms', v)} error={error('acceptTerms')} />

          <button type="submit" className="nhsuk-button" disabled={submitting}>
            {submitting ? 'Submitting…' : 'Submit request'}
          </button>
          <p><Link to="/my-requests">Cancel and go back to my requests</Link></p>
        </form>
      </div>
    </div>
  )
}
