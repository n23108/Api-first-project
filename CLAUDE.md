# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A course homework project: an ASP.NET Core Web API (.NET 9) for a small jewelry shop (users, products, categories, orders, order items), backed by SQL Server via EF Core, with a static HTML/JS front end. Work is reviewed via pull requests; reviewers leave English `//` comments in the code with questions about assignment requirements. Read those comments before changing the code they sit on.

## Rules, skills and MCP servers (under `.claude/`)

- `.claude/rules/clean-code.md` and `.claude/rules/rest-api.md` are always-on rules. Follow them for all code and endpoints you write or change.
- `.claude/skills/new-endpoint/` is the skill for adding endpoints.
- `.claude/mcps/dab-config.json` is the Data API builder config. `.mcp.json` must stay in the repo root, because Claude Code only looks for it there.

## Commands

```
dotnet build WEB-API.slnx                 # build everything
dotnet run --project WEB-API              # run the API (http://localhost:5141, https://localhost:7246)
```

- Swagger UI is at `/swagger` in Development. The front end is `/home.html` (in `WEB-API/wwwroot`).
- `WEB-API/WEB-API.http` holds sample requests.
- Tests: `dotnet test WEB-API.slnx` runs everything. To run a single test class, add `--filter CategoriesControllerTests`. There's no lint setup.
  - `Tests/WEB-API.Tests` holds unit tests (xUnit + Moq), with no database. Each layer replaces the layer below it with a mock. Repository unit tests use EF's in-memory provider plus the real AutoMapper profile, not a mocked `DbContext`.
  - `Tests/WEB-API.IntegrationTests` holds repository tests against real SQL Server: LocalDB, database `management_tests`. `TestDatabaseFixture` creates that database from the EF model, empties the tables before each test and deletes it at the end. These tests never touch the real `management` DB. New integration test classes inherit `DatabaseTestBase`. It puts them in the shared `Database` collection so they run one at a time, and it provides `Insert`/`ReadFromDatabase` helpers that use a separate DbContext.
  - Known bugs get a test of the *correct* behaviour marked `[Fact(Skip = "Known bug: ...")]`. When the bug is fixed, remove the `Skip`.
- The DB connection string named `"home"` in `WEB-API/appsettings.json` points at a local SQL Server machine; the app needs a reachable `management` database. Entities and `ManagementDbContext` were scaffolded from that existing DB (database-first): column names are snake_case and mapped in `OnModelCreating`. There are no migrations.

## Layout: the real app vs. leftovers

The solution `WEB-API.slnx` contains five projects. Only these are live:

- `WEB-API/` – the ASP.NET host: controllers, `Program.cs` (all DI registrations), `Mapper.cs` (the AutoMapper profile), `nlog.config`, `wwwroot/`.
- `Services/` (its csproj is `services.csproj`; the solution and references spell the folder `services/`, which works only because Windows paths are case-insensitive).
- `Repositories/` – `ManagementDbContext` and data access.
- `Entities/` – EF entity classes.
- `DTOs/` – request/response types, mostly C# `record`s with positional constructors.

There are also two test projects under `Tests/` (see Commands).

The repo root may still hold an older single-project copy (`WEB-API.csproj`, `Program.cs`, `Controllers/`, `wwwroot/`, `Users.cs`, `User.txt`) from before the layered split, and `Repositories/User.txt` from when users were stored in a JSON-lines file. These are not part of the solution and are due to be deleted. Edit the files under `WEB-API/` instead. Build output (`bin/`, `obj/`, `.vs/`) is git-ignored.

## Architecture

Request flow: **Controller → `I*Service` → `I*Repository` → `ManagementDbContext`**, each layer registered in `WEB-API/Program.cs`. Existing registrations are scoped. New ones use `AddTransient`. To add an endpoint, use the `new-endpoint` skill (`.claude/skills/new-endpoint/SKILL.md`). It requires agreeing on the DTO with the user before any code is written.

Things that are not obvious from any single file:

- **Mapping happens in the repositories**, not in services or controllers. Repositories take `IMapper`, accept and return DTOs, and convert to and from entities. All maps are in the single `WEB_API.Mapper` profile; a new DTO needs a `CreateMap` there.
  - Map each direction explicitly. `.ReverseMap()` doesn't reverse `ForCtorParam`/`ForMember`, and that once made categories save with a `null` name.
  - `category_name` is `nchar(30)`, so SQL Server pads it with spaces. The mapper trims it, and only the integration tests can catch padding problems.
- **Not-found and failure handling:**
  - Repository `Get*` methods return `null` when nothing is found. `Update*` and `Delete*` return `false`. They never throw for a missing row.
  - Services return `ServiceResult` or `ServiceResult<T>` with a `ServiceStatus` (`Success`, `NotFound`, `Invalid`, `Conflict`). Users have their own `UserOperationResult`.
  - Controllers turn a status into an HTTP code with `ServiceResultExtensions` (`ToNoContentResult` / `ToErrorResult`): 204, 404, 400 or 409 as ProblemDetails.
- **Routes** are explicit and plural: `api/users`, `api/categories`, `api/products`, `api/orders`, `api/passwords`.
  - Order items are a sub-resource at `api/orders/{orderId}/items`. Every item query is scoped to its order.
- **Products:** `GET api/products` binds a `ProductSearchQuery` from the query string (`page`, `pageSize`, `description`, `categoryIds`, `minPrice`, `maxPrice`). It returns `PagedResult<ProductsDto>(Items, TotalCount)`, sorted by price.
- **Orders:**
  - The client never sends the total or the date. `OrderTotalCalculator` calculates `TotalSum` from the product prices × quantities, and `OrdersService` sets `Date` from the injected `TimeProvider`.
  - Every change to an order's items recalculates that order's total.
  - Order DTOs are split into `OrderRequestDto` / `OrderResponseDto`, and item DTOs into `OrderItemRequestDto` / `OrderItemResponseDto`.
- **Deleting** a category that still has products, or a product that is in an order, returns 409.
- `ManagementDbContext` is registered as **Scoped** (the `AddDbContext` default), so all repositories in one request share one context. Don't make it Transient. Repositories must change only entities they loaded themselves (no `Update(newEntity)`), or two tracked copies of the same row will conflict.
- `products.price` is `decimal(18, 0)`, so prices are whole numbers in the database.
- Password strength uses `zxcvbn-core` in `PasswordsService` (a score below 3 is weak). `UsersService` enforces it, and `PasswordsController` exposes the check to the front end (`api/passwords`). `UsersService` returns a `UserOperationResult` status, and `UsersController` maps it to an HTTP code.
- Logging is NLog (`builder.Host.UseNLog()`), configured in `WEB-API/nlog.config`: JSON files under `c:\temp\` and an email target for errors. The SMTP password comes from the `NLOG_SMTP_PASSWORD` environment variable. Never put it back in the file.
- `.claude/mcps/dab-config.json` + `.mcp.json` configure the Data API builder MCP server (`dab`, DAB 2.1.7, which needs the .NET 10 SDK).
  - It's read-only: the anonymous role can only read, `Users.password` is hidden, and only the `describe_entities`, `read_records` and `aggregate_records` tools are enabled.
  - Keep it that way. The real `management` DB must never be written to by Claude. Use GET-only smoke tests; anything that writes goes to the LocalDB test database.
  - DAB 2.x installs as `dab.cmd`, so `.mcp.json` starts it with `cmd /c dab ...`.
- Users' passwords are stored and compared in plain text (`UserRepository.GetUserByCredentials`). The password column is nvarchar(50), so hashing requires widening it first.
- Messages shown to end users (for example in `PasswordsService`) are in Hebrew.
