# Study guide

The catalog feature is complete and is your reference implementation. Each exercise below
adds a real feature to the shop and targets skills that show up in .NET and React job
descriptions and interviews. They get progressively larger.

**How to work through them**

1. Read the reference code the exercise points to before writing anything.
2. Where tests exist, un-skip them first and watch them fail (red), then implement until they pass (green), then tidy up (refactor).
3. Do one exercise per branch and open a pull request against `main`, even working alone. CI runs on every PR, and a history of small, reviewed PRs is good to show an interviewer.
4. Say the "Talk about it" questions out loud. If you can explain the trade-off, you've learned it.

| # | Exercise | Main skills | Size |
| --- | --- | --- | --- |
| 1 | EF Core migrations | EF tooling, schema evolution | S |
| 2 | Update with optimistic concurrency | PUT semantics, rowversion, 409s | M |
| 3 | Soft delete and query filters | Global query filters, DELETE semantics | S |
| 4 | Caching | HybridCache or output caching, invalidation | S |
| 5 | Generated TypeScript types | OpenAPI, contract-first front end | S |
| 6 | Authentication and admin | ASP.NET Core Identity, JWT/bearer, roles, React forms | L |
| 7 | Cart and orders | Aggregates, transactions, stock rules, idempotency | L |
| 8 | Lab batch tracking | State machines, domain modeling, Kanban UI | L |
| 9 | Deploy to Azure | Containers, Azure SQL, GitHub Actions, secrets | M |

---

## Exercise 1: EF Core migrations

**Why:** `EnsureCreated()` builds the schema once and can never change it. Real apps evolve the
schema with migrations that are reviewed, versioned and applied in order.

**Look at:** `CharliesDen.Infrastructure/DependencyInjection.cs` (`InitializeDatabaseAsync`).

**Steps**
1. `cd backend && dotnet tool restore` (installs `dotnet-ef` from `.config/dotnet-tools.json`).
2. Drop the local database so you start clean: `docker compose down -v` then `docker compose up -d sqlserver`.
3. Create the first migration:
   ```bash
   dotnet ef migrations add InitialCreate \
     --project src/CharliesDen.Infrastructure \
     --startup-project src/CharliesDen.Api \
     --output-dir Persistence/Migrations
   ```
4. Read the generated `Up()`/`Down()` methods and the model snapshot. Find the rowversion column and the unique indexes.
5. Replace `EnsureCreatedAsync` with `MigrateAsync`, keeping the execution-strategy wrapper around it. Seeding still runs, because `UseAsyncSeeding` is called after migrations too.
6. Add a column (for example `Plant.GrowthRate`), create a second migration, and see how it changes the snapshot.

**Done when** the API starts against an empty database, creates it through migrations, and the integration tests still pass.

**Stretch:** generate an idempotent SQL script (`dotnet ef migrations script --idempotent`) or a migration bundle, which is how many teams apply migrations in a deployment pipeline instead of at app startup.

**Talk about it**
- Why is applying migrations at startup risky with several app instances?
- What's the difference between `EnsureCreated`, `Migrate`, and a SQL script?
- How would you roll back a bad migration in production?

---

## Exercise 2: Update with optimistic concurrency

**Why:** Two admins edit the same plant; without concurrency control, the last save silently wins.

**Look at:** `Plant.RowVersion`, `PlantConfiguration` (`IsRowVersion()`), `PlantDetailDto.ConcurrencyToken`,
and the skipped tests in `tests/CharliesDen.IntegrationTests/ExerciseTests.cs`.

**Steps**
1. Un-skip the three Exercise 2 tests and run them.
2. Add `UpdatePlantRequest` (common name, description, price, stock quantity, concurrency token) and a validator.
3. Add a domain method such as `Plant.UpdateDetails(...)` that applies the same rules as `Create`.
4. In `CatalogService.UpdatePlantAsync`, load the tracked plant, then tell EF Core which version the client saw:
   ```csharp
   db.Entry(plant).Property(p => p.RowVersion).OriginalValue =
       Convert.FromBase64String(request.ConcurrencyToken);
   ```
   `ICharliesDenDbContext` doesn't expose `Entry` yet, so decide whether to add it to the interface or handle this differently.
5. Catch `DbUpdateConcurrencyException` and throw `ConflictException` (already mapped to 409).
6. Add `[HttpPut("{id:guid}")]` to `PlantsController`: 200 with the updated plant, 404 if missing.

**Done when** the three Exercise 2 tests pass.

**Talk about it**
- Optimistic vs. pessimistic concurrency: when would you lock rows instead?
- PUT vs. PATCH. Which is this, really?
- Why send the token in the body rather than an `If-Match` ETag header? (Try the header version as a stretch.)

---

## Exercise 3: Soft delete and query filters

**Why:** Deleting a plant that appears in past orders breaks history. Hide it instead.

**Steps**
1. Un-skip `DeletePlant_HidesItFromTheCatalog`.
2. Add `Plant.Deactivate()` and a `DELETE /api/plants/{id}` endpoint that returns 204.
3. Today, every query remembers to filter `IsActive`. Replace that with a global query filter in
   `PlantConfiguration`: `builder.HasQueryFilter(p => p.IsActive)`, then remove the manual `IsActive` checks.
4. Notice the category counts in `GetCategoriesAsync` still work. Why?

**Done when** the test passes and no service code mentions `IsActive` except `Deactivate`.

**Stretch:** EF Core 10 adds *named* query filters, so you can disable just one filter (say, soft delete)
while keeping others (say, a multi-tenant filter). Read up on it and use a named filter.

**Talk about it**
- What are the pitfalls of global query filters (unique indexes, `Include`, admin screens)?
- Soft delete vs. an archive table vs. temporal tables.

---

## Exercise 4: Caching

**Why:** Categories change rarely but load on every visit.

**Steps**
1. Add `HybridCache` (`builder.Services.AddHybridCache()`, package `Microsoft.Extensions.Caching.Hybrid`) and cache `GetCategoriesAsync` for five minutes.
2. Creating a plant changes a category's count. Invalidate the cache entry in `CreatePlantAsync` (use a tag or a known key).
3. Alternative to compare: ASP.NET Core output caching on the controller action (`[OutputCache]`). Which layer should own caching?

**Done when** the second request for categories doesn't hit SQL (watch the EF Core command log in the console) and creating a plant updates the counts.

**Talk about it**
- In-memory vs. distributed cache (Redis). What breaks with three API instances and in-memory caching?
- Cache stampede, and how HybridCache prevents it.

---

## Exercise 5: Generated TypeScript types

**Why:** `frontend/src/api/types.ts` is hand-copied from the C# DTOs. Rename a property in C# and the React app breaks at runtime, not compile time.

**Steps**
1. Run the API and fetch `http://localhost:5080/openapi/v1.json`. Read how your DTOs and enums appear.
2. Add `openapi-typescript` as a dev dependency and a script: `"gen:api": "openapi-typescript http://localhost:5080/openapi/v1.json -o src/api/schema.ts"`.
3. Rewrite `types.ts` to re-export from the generated `components["schemas"]`.
4. Rename a DTO property in C#, regenerate, and watch `npm run typecheck` catch every usage.

**Stretch:** add an interactive API reference page with `Scalar.AspNetCore` (`app.MapScalarApiReference()`).

**Talk about it:** contract-first vs. code-first APIs; how you'd version an API (`/v2`, headers, or never breaking changes).

---

## Exercise 6: Authentication and admin

**Why:** Right now anyone can `POST /api/plants`.

**Steps**
1. Add ASP.NET Core Identity with EF Core stores (`IdentityDbContext`, or a separate context). Expose `MapIdentityApi<TUser>()` for register/login with bearer tokens, or issue JWTs yourself; try to explain why you chose one.
2. Add an `Admin` role, seed one admin user from configuration (never hard-code the password), and add `[Authorize(Roles = "Admin")]` to the write endpoints.
3. Add integration tests: anonymous POST gets 401, a customer gets 403, an admin gets 201.
4. React: a login page, an auth context that stores the token, and an `apiFetch` that attaches `Authorization: Bearer ...`.
5. React: an **Add plant** admin form. Show `ApiError.fieldErrors` next to each field so server validation messages appear in the UI.
6. Move secrets out of `appsettings.Development.json` with `dotnet user-secrets`.

**Done when** only admins can create plants, and validation errors show beside the right fields.

**Talk about it**
- Cookies vs. bearer tokens for a browser SPA. Where should a token live (memory, `localStorage`, an HttpOnly cookie) and what attacks does each invite (XSS, CSRF)?
- Authentication vs. authorization; roles vs. policies vs. claims.

---

## Exercise 7: Cart and orders

**Why:** This is the core of the business and has the most interesting rules.

**Steps**
1. Front end: a cart stored in React context and `localStorage` (cart, quantity changes, subtotal). Enable the **Add to cart** button.
2. Domain: an `Order` aggregate with `OrderLine`s. Lines copy the price at purchase time. Why?
3. `POST /api/orders`: in one transaction, check stock, call `Plant.AdjustStock(-quantity)` for each line, and save the order. Two buyers racing for the last Bucephalandra: one must get a 409.
4. Accept an `Idempotency-Key` header so a double-clicked "Place order" doesn't create two orders.
5. `GET /api/orders/mine` for the signed-in customer (builds on Exercise 6).

**Done when** an integration test proves that overselling is impossible under concurrent requests.

**Talk about it:** aggregates and consistency boundaries; why `EnableRetryOnFailure` conflicts with manual transactions (look up `CreateExecutionStrategy`); idempotency.

---

## Exercise 8: Lab batch tracking

**Why:** This models the actual tissue culture business, and it's a showcase of domain modeling.

**Model**
- `CultureBatch`: plant, batch code, vessel count, start date, current stage.
- Stages: `Initiation -> Multiplication -> Rooting -> Acclimation -> Ready`, plus `Contaminated` (terminal) from any stage.
- `ContaminationLog` entries (date, vessels lost, notes, bacterial or fungal).
- Subculturing (Multiplication) can multiply the vessel count.

**Rules to enforce in the domain, with unit tests**
- Stages only move forward one step at a time, or to `Contaminated`.
- Losing every vessel marks the batch contaminated automatically.
- Moving a batch to `Ready` adds its plantlets to the plant's stock (`Plant.AdjustStock`).

**API and UI:** CRUD endpoints for admins, plus a Kanban board in React with one column per stage.
Show contamination rate per plant: a real metric for deciding what to grow.

**Talk about it:** state machines in code; domain events (`BatchReadyEvent` updates stock) vs. direct calls.

---

## Exercise 9: Deploy to Azure

**Why:** "Cloud experience" is on most listings. This gives you a concrete story.

**Steps**
1. Create Azure SQL Database (serverless tier keeps it cheap) and an Azure Container Registry.
2. Push the API and web images from GitHub Actions. Authenticate with OpenID Connect (federated credentials), not stored secrets.
3. Run both on **Azure Container Apps**, or the API on App Service and the front end on Static Web Apps.
4. Use Key Vault or Container Apps secrets for the connection string, and a managed identity for SQL if you're feeling ambitious.
5. Apply migrations from the pipeline (the migration bundle from Exercise 1), not at app startup.
6. Add OpenTelemetry and Application Insights; find a slow query in the traces.

**Done when** a push to `main` builds, tests and deploys, and the live site loads the catalog.

**Talk about it:** containers vs. App Service vs. Functions; blue-green or slot deployments; how you'd keep costs down.

---

## Interview talking points from the finished catalog

You can speak to each of these from code you've read and run:

- **Clean Architecture.** Why `Domain` has no references, and what `ICharliesDenDbContext` buys (and costs) compared to a repository per entity.
- **Rich vs. anemic domain models.** `Plant` has private setters and enforces rules in `Create` and `AdjustStock`.
- **EF Core.** `AsNoTracking` for reads, projection to DTOs in SQL, why paging needs a stable `ThenBy(p => p.Id)`, the `[Flags]` enum translating to a bitwise `&` in SQL, and how `IQueryable` composition differs from `IEnumerable`.
- **Errors.** `IExceptionHandler` plus problem details gives one consistent error shape; why 400 vs. 409 vs. 422.
- **Testing.** Unit tests for rules; integration tests with `WebApplicationFactory` and a real SQL Server through Testcontainers instead of the EF in-memory provider (which doesn't behave like SQL).
- **Dependency injection lifetimes.** Why the DbContext is scoped, why `AuditingInterceptor` can be a singleton, and what a captive dependency is.
- **GUID v7 keys.** Time-ordered GUIDs avoid index fragmentation.
- **React.** Server state (TanStack Query) vs. UI state, filters in the URL, `keepPreviousData` for smooth paging, and how the typed `ApiError` drives error and not-found screens.
