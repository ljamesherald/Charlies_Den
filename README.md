# Charlie's Den

[![CI](https://github.com/ljamesherald/Charlies_Den/actions/workflows/ci.yml/badge.svg)](https://github.com/ljamesherald/Charlies_Den/actions/workflows/ci.yml)

An online shop for lab-grown aquarium, terrarium and orchid plants, built as a full-stack
study project: an **ASP.NET Core 10 Web API** with **EF Core and SQL Server**, and a
**React 19 + TypeScript** front end.

The plant catalog works end to end. The rest of the shop (editing, auth, cart, orders, and a
tissue culture lab tracker) is laid out as guided exercises in
[docs/STUDY_GUIDE.md](docs/STUDY_GUIDE.md), each with failing tests or a clear "done when."

## What's in it

| Area | Tech | What it shows |
| --- | --- | --- |
| API | ASP.NET Core 10, controllers | Thin controllers, DI, problem-details errors, OpenAPI, health checks |
| Data | EF Core 10, SQL Server 2022 | Fluent configuration, rowversion concurrency, `[Flags]` enum filtering, seeding, interceptors |
| Architecture | Clean Architecture (4 projects) | Domain with no dependencies, Application use cases, Infrastructure, API host |
| Validation | FluentValidation | Request and query validation surfaced as field-level 400s |
| Tests | xUnit, WebApplicationFactory, Testcontainers | Unit tests plus integration tests against a real SQL Server in Docker |
| Front end | React 19, TypeScript, Vite | Typed API client, URL-driven filters, accessible components |
| Server state | TanStack Query 5 | Caching, keep-previous-data pagination, retry rules |
| DevOps | Docker Compose, GitHub Actions | One-command local stack, CI on every push |

## Architecture

```mermaid
flowchart LR
    Browser["React app<br/>(Vite dev server or nginx)"] -- "/api/*" --> Api
    subgraph Backend["backend/"]
        Api["CharliesDen.Api<br/>controllers, middleware"] --> App["CharliesDen.Application<br/>services, DTOs, validators"]
        App --> Domain["CharliesDen.Domain<br/>entities, rules"]
        Infra["CharliesDen.Infrastructure<br/>EF Core DbContext"] --> App
        Api --> Infra
    end
    Infra --> Sql[("SQL Server")]
```

Dependencies point inward. `Domain` references nothing; `Application` defines
`ICharliesDenDbContext` and `Infrastructure` implements it; `Api` wires everything together in `Program.cs`.

## Run it

You need **Docker Desktop**. For local development you also need the
**.NET 10 SDK** and **Node.js 22**.

### Option A: everything in Docker

```bash
docker compose up --build
```

Open http://localhost:8080. The API is also exposed at http://localhost:5080.

### Option B: local development (hot reload)

```bash
# 1. Start only SQL Server
docker compose up -d sqlserver

# 2. Run the API (creates and seeds the database on first run)
cd backend
dotnet run --project src/CharliesDen.Api          # http://localhost:5080

# 3. In another terminal, run the React app
cd frontend
npm install
npm run dev                                       # http://localhost:5173
```

The Vite dev server proxies `/api` to the API, so there is no CORS setup.
Try the requests in `backend/src/CharliesDen.Api/CharliesDen.Api.http` from Visual Studio, Rider or VS Code.

> **First-time setup:** after your first `npm install`, commit `frontend/package-lock.json`.
> CI switches to the faster, reproducible `npm ci` once it exists.

### Tests

```bash
cd backend && dotnet test        # unit + integration (Docker must be running)
cd frontend && npm test          # Vitest + Testing Library
```

## API

| Method | Route | Notes |
| --- | --- | --- |
| GET | `/api/categories` | Categories with active plant counts |
| GET | `/api/plants` | Search, filter, sort and page. Query: `search`, `category`, `environment`, `careLevel`, `format`, `light`, `minPrice`, `maxPrice`, `inStockOnly`, `rareOnly`, `sort`, `page`, `pageSize` |
| GET | `/api/plants/{slug}` | Plant detail, 404 if missing |
| POST | `/api/plants` | Create; 201 with `Location`, 400 validation errors, 409 duplicate SKU |
| GET | `/health` | Includes a database check |
| GET | `/openapi/v1.json` | OpenAPI document (Development only) |

Errors use [RFC 9457 problem details](https://www.rfc-editor.org/rfc/rfc9457), for example:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "pageSize": ["'Page Size' must be between 1 and 48. You entered 500."] }
}
```

## Project layout

```
backend/
  src/
    CharliesDen.Domain/          Plant, Category, enums, Slug, DomainException
    CharliesDen.Application/     CatalogService, DTOs, validators, PagedResult
    CharliesDen.Infrastructure/  DbContext, entity configurations, auditing interceptor, seed data
    CharliesDen.Api/             Program.cs, controllers, GlobalExceptionHandler, Dockerfile
  tests/
    CharliesDen.UnitTests/       Domain rules, validators, query logic
    CharliesDen.IntegrationTests/ Real HTTP + real SQL Server; skipped tests for the exercises
  Directory.Packages.props       Central package versions
frontend/
  src/api/                       Typed fetch client, TanStack Query hooks
  src/components/                CultureCup, CategoryShelf, PlantCard, FilterPanel, ...
  src/pages/                     Catalog, plant detail, not found
docs/STUDY_GUIDE.md              Exercises and interview talking points
```

## Next steps

Start with [Exercise 1 in the study guide](docs/STUDY_GUIDE.md#exercise-1-ef-core-migrations).
