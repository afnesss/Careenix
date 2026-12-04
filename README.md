# Careenix

Careenix is a job search assistant for the Czech job market. It gathers vacancies from
several Czech and remote job boards into one place, matches them against a user's
preferences and CV, and helps the user build and improve their CV.

## Why

Job hunting in Czechia means checking many sites. Each one has its own filters, the same
vacancy is often posted on several of them, and descriptions are written in different
languages and formats. Careenix brings this together:

- **One feed.** Vacancies are scraped from many sources on a schedule, cleaned up and
  de-duplicated.
- **Relevant results first.** Vacancies are scored against what the user wants (role,
  seniority, location, salary, technologies and so on) instead of sorted by keyword alone.
- **A CV that fits.** The user imports an existing CV and edits it as structured data,
  then exports it through one of several templates. AI-based matching of a CV against a
  vacancy and suggestions for improving the CV are planned.

## Features

- Sign-up and login with email/password or Google, email confirmation, password reset
- Vacancy scraping from several sources (StartupJobs, Jobspin, MPSV, CoolJobs, Himalayas),
  run on a schedule by background jobs
- AI enrichment of vacancies: missing fields such as seniority and technologies are
  extracted with OpenAI, and embeddings are stored for similarity search
- Search preferences and vacancy matching with a scoring model
- CV module: PDF import parsed by AI into a structured form, section editor with
  drag-and-drop ordering, several visual templates with live preview
- English / Czech interface

## Tech stack

**Backend** (.NET 10)

- ASP.NET Core Web API, ASP.NET Core Identity, JWT with refresh tokens, Google OAuth
- Entity Framework Core with PostgreSQL 18 and pgvector
- Hangfire for scheduled scraping and enrichment jobs
- OpenAI for vacancy enrichment, embeddings and CV parsing
- AngleSharp for HTML parsing, PdfPig for reading PDF CVs
- Brevo for transactional email
- Scalar / OpenAPI for API docs

**Frontend**

- React 19, TypeScript, Vite
- Tailwind CSS 4, shadcn/ui (Radix UI, Base UI)
- TanStack Query, Axios, React Router
- React Hook Form with Zod
- dnd-kit, i18next

**Infrastructure**

- Docker Compose for the database
- GitHub Actions CI (backend build, frontend lint and build)

## Project structure

```
apps/
  backend/
    Careenix.Api          HTTP API: auth, vacancies, preferences, CV
    Careenix.Business     services and matching logic
    Careenix.Data         EF Core DbContext, entities, migrations
    Careenix.Jobs         scrapers for each source and AI enrichment
    Careenix.Jobs.Host    separate process that runs the Hangfire jobs
  client/                 React app
docs/                     design notes and plans
```

## Running locally

Requirements: .NET SDK 10, Node.js, Docker.

1. Fill in `POSTGRES_USER`, `POSTGRES_PASSWORD` and `POSTGRES_DB` in `.env`, then start
   the database:
   ```
   docker compose up -d
   ```
   Postgres listens on port `5434`.
2. Set the connection string and keys (OpenAI, Brevo, Google, JWT) in
   `appsettings.Development.json` or user secrets for `Careenix.Api` and
   `Careenix.Jobs.Host`.
3. Apply migrations:
   ```
   dotnet ef database update --project apps/backend/Careenix.Data --startup-project apps/backend/Careenix.Api
   ```
4. Start the API (`http://localhost:5103`) and, if you need scraping, the jobs host
   (`http://localhost:5265`):
   ```
   dotnet run --project apps/backend/Careenix.Api
   dotnet run --project apps/backend/Careenix.Jobs.Host
   ```
5. Start the client:
   ```
   cd apps/client
   npm install
   npm run dev
   ```
