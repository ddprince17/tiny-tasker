# TinyTasker

Small ASP.NET MVC + Vue task management application built with a clean layered structure and EF Core InMemory persistence.

## Solution structure

- `src/TinyTasker.Contracts`: shared contracts, todo models, internal result models, requests, queries, and configuration options.
- `src/TinyTasker.Core`: application/business logic and service registration.
- `src/TinyTasker.Extrinsic.TodoDb.Contracts`: database-specific contracts for the todo persistence boundary.
- `src/TinyTasker.Extrinsic.TodoDb`: EF Core InMemory persistence, seeding, and repository implementation.
- `src/TinyTasker.Web`: MVC host, API controllers, API view models, exception handling, built-in OpenAPI document generation, Swashbuckle UI, health checks, and the Vue host pages.
- `src/TinyTasker.Web/Frontend`: Vue 3 + Vite + Tailwind source for multiple custom-element web components.
- `tests/TinyTasker.Core.Tests`: core-layer service tests.
- `src/Directory.Build.props`: shared MSBuild properties for application/runtime projects.
- `src/Directory.Packages.props`: central package versions for application/runtime projects.
- `tests/Directory.Build.props`: shared MSBuild properties for test projects.
- `tests/Directory.Packages.props`: central package versions for test projects only.

## Setup

1. Restore backend dependencies:

   ```bash
   dotnet restore TinyTasker.slnx
   ```

2. Install frontend dependencies:

   ```bash
   cd src/TinyTasker.Web/Frontend
   npm install
   ```

3. Build the Vue frontend bundle into `wwwroot/dist`:

   ```bash
   npm run build
   ```

   This emits:
   - `src/TinyTasker.Web/wwwroot/dist/app.js`
   - `src/TinyTasker.Web/wwwroot/dist/main.css`

4. Run the MVC application:

   ```bash
   cd [...]/tiny-tasker
   dotnet run --project src/TinyTasker.Web/TinyTasker.Web.csproj
   ```

5. Open the site and API docs:
   - App: `https://localhost:6913/` or the launch URL emitted by ASP.NET
   - OpenAPI document: `/openapi/v1.json`
   - API UI: `/swagger`
   - Health: `/health`

## API summary

- `GET /api/todo-items`: list tasks with `search`, `status`, `priority`, and `includeArchived` filters.
- `GET /api/todo-items/{id}`: fetch one task.
- `POST /api/todo-items`: create a task.
- `PUT /api/todo-items/{id}`: update title, description, due date, priority, and status.
- `PATCH /api/todo-items/{id}/toggle-complete`: complete or reopen a task.
- `PATCH /api/todo-items/{id}/archive`: archive a task instead of hard deleting it.

## Frontend composition

- `tinytasker-overview`: summary and headline metrics.
- `tinytasker-board`: filtering, task creation modal, and task board interactions.
- The widgets share a small store and API client, but each is mounted through its own custom element so one or many `.cshtml` files can compose them independently.
- This reduces the large-SPA white-page effect because MVC can render the page structure immediately while each widget hydrates on its own.
- The API URL is rendered by MVC into the custom-element properties so backend route changes flow through without hardcoded frontend endpoints.

## Design notes

- The backend follows a light clean architecture to keep business logic out of controllers and EF Core details out of the application layer.
- API-facing shapes are owned by `TinyTasker.Web/ViewModels`, while `TinyTasker.Contracts` keeps internal request/query/result contracts for the core layer.
- Shared MSBuild properties and central package versions are intentionally split between `src` and `tests` so runtime concerns and test concerns remain explicit and easy to inspect independently.
- EF Core InMemory was chosen to satisfy the exercise constraint and keep local setup friction low.
- The Vue app lives inside `TinyTasker.Web/Frontend` as requested, then builds into `wwwroot/dist` so MVC can host it directly without a separate Node runtime in production.
- Tailwind is used for layout and styling so the frontend stays component-focused and easy to extend.
- The frontend is intentionally split into Vue-backed custom elements instead of a single large page app so individual Razor views can opt into only the widgets they need.
- The board uses incremental loading. The overview counters reflect the currently loaded records for the active filters, and a trailing `+` indicates that more matching records exist beyond the loaded set.

## Production-MVP features included

- Built-in ASP.NET OpenAPI document generation with Swashbuckle UI for discoverability.
- Problem Details based exception handling.
- Health check endpoint.
- Seed data for immediate usability.
- Filtering, archiving, completion toggling, and simple workflow transitions.
- Layered abstractions that keep the persistence implementation replaceable.

## Trade-offs and assumptions

- The app uses EF Core InMemory, so persistence is reset on restart and no concurrent multi-instance guarantees exist.
- I kept the architecture intentionally compact instead of adding mediator pipelines, validators, and repository factories that would be heavier than this scope requires.
- The Vue frontend is built into static assets via Vite. That is a pragmatic middle ground between a fully separate SPA deployment and a purely server-rendered MVC UI.
- The current summary counts are derived from the loaded result set rather than the full filtered dataset, which avoids repeated count queries but means the UI intentionally communicates partial totals with a `+` indicator when more records remain.
- Authentication and authorization are not included, but the API surface is structured so policies can be added later.

## Scalability and future work

- Replace InMemory with SQL Server or PostgreSQL and add EF migrations.
- Add optimistic concurrency, audit history, and soft-delete retention policies.
- Add authentication, per-user task ownership, and authorization policies.
- Add request validation pipelines, pagination, and richer filtering/sorting.
- Add a stronger visual treatment for critical-priority items so urgent work stands out immediately.
- Add a quick filter for items due within the next week.
- Add editing support for existing tasks directly from the board UI.
- Add the ability to unarchive archived items.
- Add support for recurring tasks and merge them into the existing task stream when instances are generated.
- Add integration tests for API endpoints and end-to-end frontend tests.
- Add CI automation for `dotnet build`, `dotnet test`, and `npm run build`.
