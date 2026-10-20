# CoachMind — AGENT.md
# Spec-Driven Development Workflow for AI Agents

> This file governs how any AI agent (Claude Code, MCP agents, sub-agents)
> should reason about and modify this codebase.
> **Read CLAUDE.md first.** This file extends it with agentic workflow rules.

---

## The Golden Rule

**Spec before code.** Before writing a single line of implementation:

1. Identify the aggregate and use-case name
2. Write (or read) the spec block below
3. Only then generate code following the patterns in CLAUDE.md

If you are asked to "add a feature" without a spec, **write the spec first and show it to the user before proceeding.**

---

## Spec Format (Feature Spec Block)

Use this template for every new feature:

```markdown
## SPEC: <Feature Name>

**Aggregate:** <Coach | Client | CoachingSession | Course>
**Use-case type:** Command | Query
**Actor:** Coach | Client | Platform Admin | System

### Intent
One sentence: what does this feature accomplish?

### Business Rules
- Rule 1 (e.g. "A coach can only book a session if their status is Active")
- Rule 2
- ...

### Domain Changes
- [ ] New entity / value object needed? <name>
- [ ] New domain event raised? <EventName>
- [ ] New exception thrown? <ExceptionName>
- [ ] State machine transition? <From> → <To>

### Application Layer
- Command/Query: <Name>Command | <Name>Query
- Response DTO: <Name>Response
- Validation rules: (list)
- Interfaces needed: (IStripeService.MethodX, etc.)

### Infrastructure
- New repository method? (GetByX, etc.)
- External service call? (Stripe, Mux, Calendar, etc.)
- Migration needed? Y/N

### API
- Endpoint: <VERB> /api/<controller>/<action>
- Auth: [AllowAnonymous] | [Authorize]
- Returns: 201 Created | 200 OK

### Acceptance Criteria
- [ ] Given X, when Y, then Z
- [ ] Edge case 1
- [ ] Edge case 2
```

---

## Agent Task Protocol

### Before ANY change

1. **Read CLAUDE.md** — understand dependency rules, conventions, placement
2. **Identify the layer(s)** the change touches
3. **Check existing patterns** — find the most similar feature and mirror its structure exactly
4. **Write the spec** (see above) if not already present
5. **Confirm no Clean Architecture violations** — Domain never references Application or Infrastructure

### Making a change

Follow this order strictly:

```
1. Domain changes first (entities, value objects, events, exceptions)
2. Application changes second (interfaces, commands/queries, handlers, validators)
3. Infrastructure changes third (EF configs, repositories, service impls)
4. API changes last (controllers, middleware, DI registrations)
```

If step N fails, do not proceed to step N+1.

### After a change

- If you added/changed an entity or EF config: remind the user to add a migration
- If you added a domain event: confirm there is a handler or outbox processor for it
- If you added an interface: confirm there is an implementation registered in `Infrastructure/DependencyInjection.cs`
- If you added a new service to DI: verify the lifetime (Scoped vs Singleton) matches its dependencies

---

## Common Vibe-Coding Patterns

### "Add a new feature for coaches to do X"

```
1. Spec block → review with user
2. New command: Application/Features/Coaches/DoX/DoXCommand.cs
3. Handler: DoXCommandHandler.cs (internal sealed, primary constructor)
4. Validator: DoXCommandValidator.cs
5. Controller action in CoachesController.cs
6. Register nothing — MediatR + FluentValidation auto-discover
```

### "Add a new entity Y that belongs to a coach"

```
1. Create Domain/Entities/Y.cs (AggregateRoot, IAuditable, ISoftDeletable if needed)
2. Add TenantId property
3. Add factory method (Y.Create(...))
4. Raise domain event YCreatedEvent
5. Add DbSet<Y> to DbContext
6. Add YConfiguration (IEntityTypeConfiguration<Y>)
7. Add global query filter for soft-delete if ISoftDeletable
8. Add IYRepository to Application/Interfaces
9. Implement YRepository in Infrastructure
10. Register in DI
11. dotnet ef migrations add AddY
```

### "Call an external service (Stripe, Mux, etc.)"

```
1. Define/extend interface in Application/Interfaces/IXxxService.cs
2. Build implementation in Infrastructure/Services/XxxService.cs (internal sealed)
3. Register in Infrastructure/DependencyInjection.cs
4. Inject IXxxService into the handler — never the concrete type
5. Add config section to appsettings.json
```

### "Add a domain event handler"

```
1. Create Application/Features/YYY/Handlers/XxxEventHandler.cs
   → implements INotificationHandler<XxxEvent>
2. Handler is picked up automatically by MediatR
3. If it needs infrastructure (email, calendar): use an interface, not the concrete class
```

---

## What Agents Must NOT Do

| Forbidden | Why |
|-----------|-----|
| Reference `Infrastructure` from `Domain` or `Application` | Breaks Clean Architecture |
| Use `context.Set<T>()` directly in a handler | Breaks repository pattern |
| Throw exceptions for business failures in handlers | Use `Result.Failure()` |
| Add `public` constructors to aggregates | Use factory methods |
| Add `.Where(x => !x.IsDeleted)` manually | EF global filter handles it |
| Inject `CoachingPlatformDbContext` into a handler | Inject a repository |
| Call `SaveChangesAsync()` in a repository | That is UnitOfWork's job |
| Add `using Microsoft.EntityFrameworkCore` to Application layer | Application knows nothing of EF |
| Modify migration files manually | Let EF generate them |
| Put business logic in controllers | Controllers are thin — they send a command, return the result |

---

## Multi-Tenant Awareness

Every agent must check: **does the entity I'm creating/reading belong to a tenant?**

- If yes → it needs `TenantId` property → it needs the EF column mapped as `"TenantId"` (Guid)
- Any query that touches a tenant-scoped entity must scope to `tenantContext.Current`
- Never return data from one tenant to another

---

## Spec Registry

Keep specs here as features are completed:

| Feature | Status | File |
|---------|--------|------|
| RegisterCoach | ✅ Done | `Application/Features/Coaches/RegisterCoach/` |
| RegisterClient | ✅ Done | `Application/Features/Clients/RegisterClient/` |
| BookSession | ✅ Done | `Application/Features/Sessions/BookSession/` |
| CompleteStripeOnboarding | 🔲 Spec needed | — |
| PublishCourse | 🔲 Spec needed | — |
| CancelSession | 🔲 Spec needed | — |
| StripeWebhook | 🔲 Spec needed | — |
| MuxVideoUpload | 🔲 Spec needed | — |
| GoogleCalendarSync | 🔲 Spec needed | — |
| CoachDashboard (query) | 🔲 Spec needed | — |

---

## Useful Commands for Agents

```bash
# Check what's in the solution
dotnet sln CoachingPlatform.sln list

# Verify the build after changes
dotnet build CoachingPlatform.sln --no-restore

# Check EF model (no DB needed)
dotnet ef dbcontext info -p CoachingPlatform.Infrastructure -s CoachingPlatform.Api

# List pending migrations
dotnet ef migrations list -p CoachingPlatform.Infrastructure -s CoachingPlatform.Api

# Format code
dotnet format CoachingPlatform.sln
```

