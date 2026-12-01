# MPFT Clinic Space

A small internal web application for **Midlands Partnership University NHS Foundation Trust** staff to request clinical spaces, and for administrators to accept or reject those requests.

## Contents

1. [Overview](#1-overview)
2. [Running the application locally](#2-running-the-application-locally)
3. [Database setup, migrations and seed data](#3-database-setup-migrations-and-seed-data)
4. [Running the automated tests](#4-running-the-automated-tests)
5. [Email notifications](#5-email-notifications)
6. [Assumptions, design decisions and trade-offs](#6-assumptions-design-decisions-and-trade-offs)
7. [Use of AI-assisted development](#7-use-of-ai-assisted-development)
8. [Screenshots](#8-screenshots)

---

## 1. Overview

| Role | Can |
|---|---|
| **Requester** | Sign in · create a clinical space request · see their own requests and each one's status (*My Requests*) · view a request's details |
| **Administrator** | Sign in · see requests from all users (filter by status, sort) · view a request's details · accept or reject a request |

A request captures: the requester's name and email (taken from their account), cost code, budget holder name and email, a location chosen as **Region → Site → Building**, start and end date/time, whether a sink and/or clinical couch are needed, optional free-text requirements, and acceptance of the terms and conditions.

New requests are stored as **Submitted**. When an administrator accepts or rejects one, its status changes to **Accepted** or **Rejected**, the requester is **emailed**, and the new status appears in their *My Requests*.

**Technology** (chosen to match the Trust's core stack):

| Area | Technology |
|---|---|
| API | ASP.NET Core Web API, **.NET 10 (LTS)**, C# |
| Database | **SQL Server** (LocalDB by default) via **Entity Framework Core 10** with migrations |
| Authentication | Cookie authentication, passwords hashed with ASP.NET Core `PasswordHasher` (PBKDF2) |
| API documentation | OpenAPI + **Swagger UI** |
| Front end | **React 19 + TypeScript**, built with **Vite**, **React Router**, styled with the **[NHS.UK design system](https://service-manual.nhs.uk/design-system)** (`nhsuk-frontend`) |
| Tests | Back end: **xUnit** integration tests using `WebApplicationFactory` against a real SQL Server test database. Front end: **Vitest** + **React Testing Library** |

---

## 2. Running the application locally

### Prerequisites

- **.NET 10 SDK** — `dotnet --version` should show `10.0.x` ([download](https://dotnet.microsoft.com/download/dotnet/10.0))
- **SQL Server LocalDB** — installed with Visual Studio's *ASP.NET and web development* workload.
  Any other SQL Server also works — see [Using a different SQL Server](#using-a-different-sql-server).
- **Node.js 22 LTS** (includes npm) — `node --version` should show `v22.x` ([download](https://nodejs.org/)). Only needed to build the front end.
- Any editor. To open the solution in Visual Studio you need **Visual Studio 2026** (2022 cannot open .NET 10 projects).

### Run the whole application (one server)

From the repository folder:

1. **Build the front end once** (and again after changing it). This puts the finished React app in `ClinicSpace.Api/wwwroot`:
   ```powershell
   npm --prefix clinicspace-web install
   ```
   ```powershell
   npm --prefix clinicspace-web run build
   ```
2. **Start the API**, which also serves the front end:
   ```powershell
   dotnet run --project ClinicSpace.Api --launch-profile https
   ```
   (In Visual Studio: open `MPFT Clinic Space.sln`, select the **https** profile of **ClinicSpace.Api** and press **F5**.)
3. Open **https://localhost:7238** and sign in with a [test account](#test-accounts).
   API documentation is at **https://localhost:7238/swagger**, and **/health** reports API and database status.

On first run the app automatically **creates the database, applies migrations and loads the seed data** — no other setup is needed.

If your browser warns about the certificate, trust the .NET development certificate once:

```powershell
dotnet dev-certs https --trust
```

### Working on the front end (live reload)

Run the API and the Vite dev server side by side, in two terminals:

```powershell
dotnet run --project ClinicSpace.Api --launch-profile https
```
```powershell
npm --prefix clinicspace-web run dev
```

Then open **http://localhost:5173**. The Vite server forwards `/api` and `/health` to the API, so the browser still talks to one address and the sign-in cookie works without CORS.

| Command (in `clinicspace-web`) | What it does |
|---|---|
| `npm run dev` | Development server at **http://localhost:5173** with live reload (start the API first). |
| `npm run build` | Type-checks, then builds the finished app into **`ClinicSpace.Api/wwwroot`**. |
| `npm test` | Runs the 30 front-end tests once. |
| `npm run lint` | Checks the code for common mistakes (oxlint). |

### Test accounts

These come from the exercise spreadsheet (`ClinicSpace.Api/csv-seed-data/users.csv`).

| Role | Email | Password |
|---|---|---|
| Administrator | `pat.jones@example.nhs.uk` (also `aman.singh`, `sam.taylor`, `jordan.brown` @example.nhs.uk) | `AdminPass!23` |
| Requester | `riley.green@example.nhs.uk` (and 9 others in `users.csv`) | `Password123!` |

### Trying the workflow

1. Sign in as **`riley.green@example.nhs.uk`** / `Password123!` → you land on **My requests**.
2. Choose **Request a clinical space**, fill in the form (Region → Site → Building narrow down as you choose) and press **Submit request**. Try submitting it empty first to see the validation messages.
3. The request opens with status **Submitted**; it also appears in **My requests**.
4. **Sign out**, then sign in as **`pat.jones@example.nhs.uk`** / `AdminPass!23` → you land on **All requests**. Filter by status or change the sort if you like.
5. Open the request, press **Accept request** (or **Reject request**) and confirm.
6. Open the newest email in `ClinicSpace.Api/sent-emails/` (see [Email notifications](#5-email-notifications)).
7. Sign in as Riley again: **My requests** shows the new status.

---

## 3. Database setup, migrations and seed data

### Automatic (default)

When the app starts in the **Development** environment it:

1. **Creates the database** `MpftClinicSpace` if it doesn't exist and **applies any pending EF Core migrations**.
2. **Seeds** reference data from `ClinicSpace.Api/csv-seed-data/` (exported from the exercise spreadsheet):
   - `buildings.csv` → **11 regions, 22 sites, 44 buildings**
   - `users.csv` → **14 users** (4 administrators, 10 requesters). Passwords are **hashed** before saving; plain-text passwords are never stored.

Seeding is **idempotent**: it only adds rows that are missing, so restarting the app never creates duplicates.

> In production, migrations would be applied as a controlled release step rather than at start-up, and users would come from Microsoft Entra rather than a CSV.

### Tables

| Table | Holds |
|---|---|
| `Users` | Name, email (the sign-in name), password **hash** and role (`Requester` / `Admin`). |
| `Regions`, `Sites`, `Buildings` | The location hierarchy from the spreadsheet: a region has many sites, a site has many buildings. |
| `ClinicalSpaceRequests` | One row per request: who asked (`RequesterId`), who pays (cost code, budget holder), where (`BuildingId`), when (start/end in UK local time), sink/couch, optional requirements, when the terms were accepted, `Status` (`Submitted` / `Accepted` / `Rejected`), who decided it and when, audit timestamps, and `RowVersion`. |

**Rules enforced by the database itself** (as well as by the API):

- `EndDateTime` must be after `StartDateTime` (a `CHECK` constraint).
- Emails are unique; region names are unique, site names are unique within a region, and building names within a site.
- All relationships use **restricted deletes**: deleting a user or building can never silently delete requests.
- `Status` and `Role` are stored as words, so the data is readable in SQL.
- `RowVersion` changes on every update, so a save based on an out-of-date copy is refused (two admins can't overwrite each other's decision).
- Indexes support the two main lists: *My Requests* (`RequesterId`, `CreatedAtUtc`) and the admin list (`Status`, `CreatedAtUtc`).

### Manual migration commands

The EF Core tool is pinned in `dotnet-tools.json`; restore it once:

```powershell
dotnet tool restore
```

| Task | Command |
|---|---|
| Apply migrations | `dotnet ef database update --project ClinicSpace.Api` |
| Create a migration after changing a model | `dotnet ef migrations add <Name> --project ClinicSpace.Api --output-dir Data/Migrations` |
| Delete the database (it's recreated on next run) | `dotnet ef database drop --project ClinicSpace.Api` |

### Using a different SQL Server

The default connection string (in `ClinicSpace.Api/appsettings.Development.json`) uses LocalDB:

```
Server=(localdb)\mssqllocaldb;Database=MpftClinicSpace;Trusted_Connection=True;...
```

To use another SQL Server **without changing any project files**, store your own connection string in .NET **user-secrets** (kept in your Windows profile, never committed):

```powershell
dotnet user-secrets set "ConnectionStrings:ClinicSpace" "Server=localhost;Database=MpftClinicSpace;Trusted_Connection=True;TrustServerCertificate=True" --project ClinicSpace.Api
```

The tests automatically use the same server.

---

## 4. Running the automated tests

### Back end (57 tests)

```powershell
dotnet test
```

*(Stop the app first if it is running — a running API locks its build files.)*

**57 tests**, all run against the **real API** (in memory) and a **real SQL Server database**.

- Tests use a separate database, **`MpftClinicSpace_Tests`**, on the same server as the app. It is deleted and rebuilt (migrations + seed data) at the start of every test run, so tests are repeatable and never touch development data.
- Emails are captured by a fake sender so tests can check recipient, subject and content.

| Area | What is tested |
|---|---|
| Sign-in | valid login and secure cookie (HttpOnly, Secure, SameSite=Strict) · wrong password and unknown email give the same 401 · validation errors · `/me` · logout · password hash never returned |
| Access control | every endpoint requires sign-in · requesters get 403 on admin endpoints · admins get 403 on requester-only endpoints · a requester can't open another user's request (404) |
| Locations | regions sorted · Region → Site → Building lookups · unknown ids 404 · server rejects a building that isn't in the chosen site/region |
| Creating requests | stored as Submitted · requester name/email always from the account · every required field · terms must be accepted · end after start · start not in the past · email and cost-code formats |
| My Requests / details | only own requests, newest first · admins can open any request |
| Admin | sees all users' requests · status filter · accept and reject update status and reviewer · new status shows in My Requests · a decided request can't be decided again (409) · unknown request 404 |
| Email | requester is emailed on accept and on reject with the right content · a failed email doesn't undo the decision |
| Concurrency | `RowVersion` refuses a stale update from a second admin |
| Seed data | correct counts · hashed passwords · re-running seeding adds nothing · CSV parsing |
| Serving the front end | a mistyped API address (e.g. `/api/requestz`) returns a "not found" error, not the React page · page addresses such as `/my-requests` open even when signed out, so the app can show the sign-in page; the data on them still needs sign-in |

### Front end (30 tests)

```powershell
npm --prefix clinicspace-web test
```

Runs in seconds in a simulated browser (jsdom) with the API faked, so no server or database is needed. Tests find elements the way a user or screen reader does (by label, role and text), so they also check that labels and roles are correct.

| Area | What is tested |
|---|---|
| Dates | booking times are shown exactly as stored (never shifted by time zone) · UTC timestamps are shown in UK time, including British Summer Time · same-day and overnight ranges |
| Form errors | one message per field · errors listed in the order of the form · an unexpected error is never hidden |
| API client | 400 field names converted for the form · 409 messages kept · "service not available" when the API can't be reached · a 401 on a data call ends the session, but a wrong password does not |
| Access control | signed out → sign-in page · wrong role → "no access" · right role → the page |
| Date and time input | Day / Month / Year order on every computer · hours offered as 00–23 (no AM/PM) · the value is sent only once everything is entered · an existing value is shown · dates that don't exist (31 February, 29 February in a non-leap year, month 13) are rejected |
| Request form | name and email from the account · Region → Site → Building, with site and building cleared when the region changes (checked in what is *submitted*, not just on screen) · API validation messages in the summary and next to each field · unanswered fields sent as `null` |

---

## 5. Email notifications

When a request is **accepted or rejected**, the requester receives an email with the decision, location, dates, requirements and who decided it.

How emails are delivered is set in **`ClinicSpace.Api/appsettings.json`**:

```json
"Email": {
  "Mode": "File",
  "FromAddress": "no-reply@clinicspace.mpft.local",
  "FromName": "MPFT Clinic Space",
  "FileFolder": "sent-emails",
  "SmtpHost": "localhost",
  "SmtpPort": 25,
  "SmtpEnableSsl": false,
  "SmtpUserName": "",
  "SmtpPassword": ""
}
```

### Option A — File mode (default, nothing to set up)

Each email is saved as a standard **`.eml`** file in **`ClinicSpace.Api/sent-emails/`**, and the console log prints the file path:

```
Email "CSR-000001 accepted" saved to ...\ClinicSpace.Api\sent-emails\20261125-174953_CSR-000001-accepted.eml
```

**To verify:** sign in as an administrator, accept or reject a request (see [Trying the workflow](#trying-the-workflow)), then double-click the newest `.eml` file — it opens in Outlook / Windows Mail like a real email (or open it in Notepad). The [screenshots](screenshots/12-email-notification.jpg) show an example.

### Option B — SMTP mode (real mail server or a local test inbox)

For a local test inbox, [smtp4dev](https://github.com/rnwood/smtp4dev) works well:

```powershell
dotnet tool install -g Rnwood.Smtp4dev
```

```powershell
smtp4dev
```

Then set `"Mode": "Smtp"` (smtp4dev listens on `localhost:25` by default), run the app, accept or reject a request, and view the email in smtp4dev's web inbox (the address is shown when smtp4dev starts).

The mode can also be switched without editing the file, e.g. for one run:

```powershell
$env:Email__Mode = "Smtp"; dotnet run --project ClinicSpace.Api --launch-profile https
```

### How it works

The app only depends on an `IEmailSender` interface; `Program.cs` plugs in `FileEmailSender` or `SmtpEmailSender` based on `Email:Mode`, so switching is a configuration change, not a code change. Emails are sent **after** the decision is saved — if sending fails, the error is logged and the decision is kept.

---

## 6. Assumptions, design decisions and trade-offs

### Assumptions

- **Sign-in name:** the users spreadsheet has no username column, so the **email address is the username** (case-insensitive).
- **Roles:** only *Requesters* create requests; *Administrators* review them (an admin trying to create a request gets 403).
- **Decisions are final:** only a *Submitted* request can be accepted or rejected. No reason is captured for a rejection (not in the brief).
- **Times:** start/end are **UK local time** (09:00 means 9am at the clinic, including British Summer Time), entered and shown in 24-hour format. The start must be in the future and the end after the start. System timestamps (`...Utc`) are stored in UTC.
- **Cost code:** format not specified — accepted as 2–20 letters, numbers or hyphens.
- **Sink / couch:** the requester must actively choose Yes or No (no hidden default).
- **Terms and conditions:** placeholder; the time they were accepted is recorded as evidence.
- **Email recipients:** the decision email goes to the requester (the budget holder is not copied).
- **Clashes:** the brief doesn't ask the system to detect double-bookings, so overlapping requests are allowed and left to the administrator's judgement.

### Design decisions

**Back end**

| Decision | Reason |
|---|---|
| **Layered structure** — Controllers → Services → Data, with Models and Dtos | Clear separation of concerns; a familiar, maintainable .NET layout, proportionate to the size of the app. |
| **Dtos separate from Models** | Controls exactly what leaves the API (e.g. the password hash never can). |
| **Validation in three places** | Attributes on Dtos (field rules), the service (rules needing the clock or database, e.g. building belongs to site), and database constraints as a safety net. The server never trusts the browser. |
| **Secure cookie authentication** | HttpOnly, Secure, SameSite=Strict; a fallback policy means every endpoint needs sign-in unless explicitly `[AllowAnonymous]`. Another user's request returns 404, not 403, so its existence isn't revealed. |
| **Optimistic concurrency (`RowVersion`)** | If two admins decide the same request at once, the second gets 409 instead of silently overwriting. |
| **Email via an interface (file or SMTP)** | Demonstrable with zero setup, switchable by configuration, and easily faked in tests. |
| **Integration tests on a separate real SQL Server database** | `MpftClinicSpace_Tests` is rebuilt each run, so tests start from a known state and never touch development data. A real database (not EF Core's in-memory provider or SQLite) is needed to prove the rules SQL Server enforces: the `CHECK` constraint, unique indexes, restricted deletes and `RowVersion`. |

**Front end**

| Decision | Reason |
|---|---|
| **NHS.UK design system** | The standard look for NHS services, with accessible, tested patterns (error summary, radios, summary lists, tags). A small `app.css` adds two classes, prefixed `app-`. |
| **Same address for app and API** | The browser only ever talks to one address: the API serves the built app, and in development Vite passes `/api` calls on to the API. So the sign-in cookie works with its strictest security settings, with no extra cross-site (CORS) setup. |
| **Validation rules live on the server** | The form shows the API's message for each field instead of repeating the rules in JavaScript, so the rules can't drift apart. |
| **Two kinds of date** | Booking times are UK clinic wall-clock times shown exactly as stored; system timestamps are UTC and shown in UK time (GMT/BST). |
| **Accessibility** | Labels on every field, error messages linked to their fields, focus moved to the error summary and confirm box, status shown as words not just colour, a page title per page, skip link. |

### Trade-offs and what I would add for production

- **Authentication:** username/password is a stand-in, as the brief says. In production this would be **Microsoft Entra ID** (OpenID Connect); the rest of the app only relies on the user id, name, email and role claims, so only the sign-in part would change.
- **Brute-force protection:** no login rate limiting or account lockout — Entra would provide this; otherwise ASP.NET Core's rate limiter could be added.
- **Database changes:** migrations run automatically at start-up in Development only; production would apply them in a controlled release (e.g. a CI/CD step or SQL script reviewed via change control).
- **Lists:** no paging on *My Requests* or the admin list — fine at this scale, would be added as volumes grow.
- **Filtering on *My Requests*:** the admin list has a status filter and sort; *My Requests* does not, because a requester usually has only a few requests, shown newest first with a status tag on each.
- **Email:** sent in the same request as the decision; at scale it would go through a background queue with retries.
- **Monitoring:** structured logging and `/health` are in place; production would add centralised logging/alerting (e.g. Azure Application Insights).
- **Front-end types written by hand:** the TypeScript types in `clinicspace-web/src/types` mirror the C# Dtos by hand. Fine for six small types; for a larger API I would generate them from the OpenAPI document (e.g. with `openapi-typescript`).
- **Front-end build not committed:** `ClinicSpace.Api/wwwroot` is generated by `npm run build`, so it is git-ignored like `bin/`. The cost is one extra command after cloning; a CI/CD pipeline would build it as part of a release.
- **End-to-end tests:** the workflow was checked by hand in the browser and is covered by unit/component and API tests; browser-driven end-to-end tests (e.g. Playwright) would be added for a production service.
- **Date and time entry:** uses the NHS-style **Day / Month / Year** boxes and **24-hour** hour (00–23) and minute (5-minute steps) lists instead of the browser's own picker. The browser picker follows the user's computer (mm/dd/yyyy and AM/PM on a US-set machine), so the same date could be read differently by different people; this way everyone sees the UK format, matching how dates and times are shown elsewhere. The cost is losing the pop-up calendar. A date that doesn't exist (e.g. 31 February) is treated as not entered, so the user is asked to enter the date and time again.

---

## 7. Use of AI-assisted development

I used **Claude (Anthropic) via Claude Code** as a pair-programming assistant throughout this exercise.

**Where AI helped**
- **Planning:** interpreting the brief and spreadsheet, and planning the stages and architecture.
- **Backend:** database design, migrations, CSV seeding, authentication, the API and email notifications.
- **Frontend:** building the React app in stages, from authentication and routing to the request and admin screens.
- **Testing & debugging:** writing integration tests and working through errors.
- **Documentation:** structuring and drafting this README.

**How I reviewed, validated and adapted it**
- **Step-by-step review:** I worked through the project one stage at a time, reviewing changes before proceeding and asking Claude to explain anything I did not fully understand.
- **Understanding and simplifying code:** Where implementations were more complex than I felt necessary or comfortable maintaining, I simplified them. For example, I removed login rate limiting and some advanced query logic. I also restructured the project into a layered Controllers / Services / Models / DTOs architecture that I could comfortably understand and maintain.
- **Questioning technical recommendations:** I did not automatically accept every suggestion. For example, I questioned whether sharing DTO types between the backend and frontend was necessary. After considering the trade-offs, I decided to retain separately maintained, hand-written types and documented that decision.
- **Testing and validation:** I validated the implementation at each stage using automated tests (57 backend and 30 frontend tests), manually testing the application in a browser against the real API, and checking the underlying data in SQL Server and generated email files.
- **Identifying and fixing issues:** Testing and manual checks helped identify several genuine issues, which were investigated and corrected. These included an incorrect expected region count, UTC timestamps missing a timezone marker, incorrect navigation following sign-out, an error summary unexpectedly taking keyboard focus while typing, an unknown /api route returning the React application, and a test that was passing despite the underlying bug still being present.

**My understanding of the final implementation**

I understand the codebase, its architecture and the key technical decisions made throughout the exercise. I can explain how the different components work together and why particular approaches were chosen.

---

## 8. Screenshots

Taken from the running application. All 13 images are in the [`screenshots/`](screenshots/) folder, grouped below by the evidence the brief asks for.

| Evidence | Screenshots |
|---|---|
| The login experience | [01 Sign in](screenshots/01-sign-in.jpg) |
| Creation of a clinical space request | [02 Validation messages](screenshots/02-request-validation.jpg) · [03](screenshots/03-request-form-1.jpg), [04](screenshots/04-request-form-2.jpg), [05](screenshots/05-request-form-3.jpg) Request form · [06 Request submitted](screenshots/06-request-submitted.jpg) |
| The My Requests view and request statuses | [07 My requests (Submitted, Accepted and Rejected)](screenshots/07-my-requests.jpg) · [13 Requester sees the decision](screenshots/13-requester-sees-decision.jpg) |
| The administrator request view and accept/reject process | [08 All requests](screenshots/08-admin-all-requests.jpg) · [09 Review a request](screenshots/09-admin-review-request.jpg) · [10 Confirm accept](screenshots/10-admin-confirm-accept.jpg) · [11 Request accepted](screenshots/11-admin-request-accepted.jpg) |
| An email notification (development equivalent) | [12 Email saved as an `.eml` file](screenshots/12-email-notification.jpg) |
