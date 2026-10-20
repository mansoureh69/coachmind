# CoachMind — CLAUDE.md

> **Vibe:** This is a white-label coaching SaaS ("Shopify for coaches").
> Every coach gets their own subdomain, their own clients, their own courses.
> The codebase is boring on purpose — Clean Architecture, CQRS, DDD, no magic.
> Before you touch anything, understand the layer it lives in and its dependencies.

---

## Quick Start

```bash
# Restore & build
dotnet restore CoachingPlatform.sln
dotnet build  CoachingPlatform.sln

# Run API (auto-migrates in Development)
dotnet run --project CoachingPlatform.Api

# Add EF migration after changing domain/entities
dotnet ef migrations add <Name> \
  -p CoachingPlatform.Infrastructure \
  -s CoachingPlatform.Api

# Apply migrations manually
dotnet ef database update \
  -p CoachingPlatform.Infrastructure \
  -s CoachingPlatform.Api
```

---

## Architecture at a Glance

```
CoachingPlatform.Domain          ← No dependencies. Pure C#.
CoachingPlatform.Application     ← Depends on Domain only.
CoachingPlatform.Infrastructure  ← Implements Application interfaces.
CoachingPlatform.Api             ← Depends on Application + Infrastructure.
```

**Dependency rule (absolute):**  
`Domain` ← `Application` ← `Infrastructure` + `Api`  
Nothing in `Domain` or `Application` may reference `Infrastructure` or `Api`.

---

## Domain Model

| Aggregate      | Key Concepts                                                |
|----------------|-------------------------------------------------------------|
| `Coach`        | IS the tenant (`TenantId = new TenantId(coach.Id)`). Has `Subdomain` (Slug), `Email`, `Status`, `SubscriptionPlan`, Stripe onboarding. |
| `Client`       | Scoped to a TenantId. Has `ClerkUserId` for auth linkage.   |
| `CoachingSession` | State machine: Scheduled → InProgress → Completed/Cancelled/NoShow. Linked to Google Calendar. |
| `Course`       | Publishable/unpublishable. Has `Price` (Money). Soft-deletable. |

### Value Objects
- `Email` — normalised lowercase, regex-validated
- `Slug` — subdomain-safe (`^[a-z0-9][a-z0-9-]{1,61}[a-z0-9]$`)
- `TenantId` — wraps `Guid`, rejects `Guid.Empty`
- `Money` — `Amount` (decimal) + `Currency` (ISO 3-char)

### Domain Events (→ Outbox → handlers)
- `CoachRegisteredEvent` — triggers welcome email, Clerk user creation
- `CoachStripeOnboardedEvent` — unlocks payment features
- `SessionBookedEvent` — triggers Google Calendar event + confirmation email
- `SessionCancelledEvent` — triggers cancellation email + calendar update

---

## CQRS Pattern

Every feature lives in `Application/Features/<Aggregate>/<UseCase>/`:

```
Features/
  Coaches/
    RegisterCoach/
      RegisterCoachCommand.cs        ← IRequest<Result<T>>
      RegisterCoachCommandHandler.cs ← IRequestHandler<,> (internal sealed)
      RegisterCoachCommandValidator.cs ← AbstractValidator<>
```

- **Commands** mutate state → return `Result<T>`
- **Queries** read state → return `Result<T>` or the DTO directly
- **Result<T>** — never throw for business failures; always return `Result.Failure("message")`
- Handlers are `internal sealed` — only MediatR calls them
- Validators are picked up automatically via `AddValidatorsFromAssembly`

---

## Multi-Tenancy

The `SubdomainTenantMiddleware` runs **before** auth:

1. Extracts subdomain from `{subdomain}.platform.com`
2. Looks up `Coach` by `Subdomain.Value`
3. Writes `coach.Id` (Guid) into `HttpContext.Items["TenantId"]`
4. `HttpContextTenantContext` reads it → `ITenantContext.Current`

**Local dev override:** Add header `X-Tenant-Subdomain: acme` to any request.

Every entity that belongs to a coach has a `TenantId`. EF Global Query Filters
enforce soft-delete automatically; **do not add `.Where(x => !x.IsDeleted)`** manually.

---

## Persistence Rules

| Rule | Detail |
|------|--------|
| Only `AggregateRoot` DbSets in DbContext | `Coaches`, `Clients`, `Sessions`, `Courses`, `OutboxMessages` |
| Value objects via `OwnsOne` | Use `ConfigureMoney` / `ConfigureEmail` extensions |
| Shadow audit props | `CreatedAtUtc`, `CreatedBy`, `ModifiedAtUtc`, `ModifiedBy` — never map them on the entity |
| Soft deletes | Implement `ISoftDeletable`, never `.Remove()` unless you mean it |
| Never query without going through a repository | No `context.Set<T>()` in handlers |
| Interceptor order | `SoftDeleteInterceptor` → `AuditableEntityInterceptor` → `SlowQueryInterceptor` |

---

## Outbox Pattern

Domain events are **never dispatched directly**. Flow:

1. Aggregate raises event via `RaiseDomainEvent()`
2. `UnitOfWork.SaveChangesAsync()` harvests events → serialises to `OutboxMessage`
3. `OutboxProcessor` (BackgroundService, 5-second tick) calls `OutboxBatchProcessor`
4. Processor dispatches via MediatR `IPublisher` → notification handlers react

**To handle a domain event:** implement `INotificationHandler<TEvent>` in `Application` or `Infrastructure`.

---

## Auth (Clerk JWT)

- All JWTs are issued by Clerk (external)
- Infrastructure registers `JwtBearer` pointing at `Clerk:Authority`
- `CurrentUserService` reads `sub` claim as UserId, `email` claim as Email
- No ASP.NET Core Identity — Clerk owns the user store

---

## Error Handling

- Business failures → `Result.Failure("message")` — never throw
- Domain rule violations → throw `DomainException` subclass
- `GlobalExceptionHandler` maps exceptions to `ProblemDetails`:
  - `ValidationException` → 400
  - `DomainException` → 422
  - `InvalidSessionStateException` / `InvalidCoachStateException` → 409
  - `KeyNotFoundException` → 404
  - Unhandled → 500

---

## External Services (interfaces in Application, implementations in Infrastructure)

| Interface | Implementation | Notes |
|-----------|---------------|-------|
| `IStripeService` | — to be built | Stripe Connect marketplace |
| `IStorageService` | — to be built | Cloudflare R2 via AWS S3 SDK |
| `IMuxService` | — to be built | Mux video |
| `IEmailSender` | — to be built | Resend |
| `ICalendarService` | — to be built | Google Calendar v3 |

---

## Coding Conventions

- **Nullability:** `#nullable enable` everywhere — no `!` suppressions without comment
- **Primary constructors** on handlers and services (C# 12)
- **`internal sealed`** on all handlers, validators, repository impls, service impls
- **No static helpers in Domain** — behaviour lives on aggregates
- **No `public` constructors on aggregates** — always use factory methods (`Register`, `Book`, `Create`)
- **No anemic models** — put behaviour where the data lives
- **Async all the way** — `ConfigureAwait(false)` not required (ASP.NET Core, not library code)
- **One class per file**, filename = class name

---

## File Placement Cheat Sheet

| What | Where |
|------|-------|
| New entity | `Domain/Entities/` |
| New value object | `Domain/ValueObjects/` |
| New domain event | `Domain/Events/` |
| New domain exception | `Domain/Exceptions/` |
| New CQRS feature | `Application/Features/<Aggregate>/<UseCase>/` |
| New application interface | `Application/Interfaces/` |
| New EF configuration | `Infrastructure/Persistence/Configurations/` |
| New repository | `Infrastructure/Persistence/Repositories/` |
| New external service impl | `Infrastructure/Services/` |
| New controller | `Api/Controllers/` |
| New middleware | `Api/Middleware/` |

