# Charlie's Den

A study project for C#/.NET and React interviews, themed on a lab-grown aquarium,
terrarium and orchid plant shop. See README.md for the overview and
docs/STUDY_GUIDE.md for the exercises.

## How to help in this repo

This is a learning project. The plant catalog is the finished reference implementation;
the exercises in docs/STUDY_GUIDE.md are for Logan to implement himself.

- When Logan is working on an exercise, coach rather than write the solution: point to the
  reference code, explain concepts, give hints, review his code, and help debug errors.
  Write the implementation only if he explicitly asks for it.
- When explaining, connect it to how it would come up in a .NET job interview
  (trade-offs, "why this and not that").
- Infrastructure, tooling and bug fixes outside the exercises are fine to just do.
- Each exercise goes on its own branch with a pull request; CI must pass before merging.

## Stack

- backend/: ASP.NET Core 10 Web API, Clean Architecture
  (Domain -> Application -> Infrastructure -> Api), EF Core 10 + SQL Server 2022,
  FluentValidation, problem-details errors. Central package versions in Directory.Packages.props.
- frontend/: React 19 + TypeScript + Vite, TanStack Query, React Router 7, Vitest.
- Docker Compose runs SQL Server (and optionally the whole stack). GitHub Actions CI in .github/workflows/ci.yml.

## Commands

Logan is on Windows (PowerShell). Docker Desktop must be running for the database and integration tests.

```
docker compose up -d sqlserver                     # database only
cd backend; dotnet test                            # unit + integration tests (Testcontainers)
cd backend; dotnet run --project src/CharliesDen.Api   # API on http://localhost:5080
cd frontend; npm run dev                           # React app on http://localhost:5173 (proxies /api)
cd frontend; npm test; npm run typecheck
```

## Conventions

- Domain entities have private setters; state changes go through methods that enforce rules
  and throw DomainException (mapped to 422).
- Services throw FluentValidation's ValidationException (400) and ConflictException (409);
  GlobalExceptionHandler turns them into problem details. Controllers stay thin.
- Database initialization runs inside db.Database.CreateExecutionStrategy() because
  EnableRetryOnFailure rejects user-initiated transactions.
- Tests in ExerciseTests.cs are skipped until their exercise is implemented.
- frontend/src/api/types.ts mirrors the C# DTOs by hand until Exercise 5 generates them.
