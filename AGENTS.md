# CoachMind agent guide

## Read first

- `Business Plan.md`: business positioning, proposed tiers, commercial assumptions, and risks.
- `CoachMind MVP Sprint Plan.html`: delivery order and demo acceptance criteria.
- `tokens.json` and `README.md`: existing CoachMind brand and copy guidance.
- `coachmind-web/AGENTS.md`: frontend-specific implementation rules.
- Before changing backend code, read `backend/CLAUDE.md` and `backend/AGENT.md`. Their Clean Architecture and spec-driven workflow apply within the backend.

## Product identity

CoachMind is a white-label coaching operating system for independent coaches and consultants worldwide. Executive, business, health, and life coaches are primary audiences. The coach is the brand; CoachMind provides the infrastructure.

The long-term product combines a branded public website, booking, course delivery, and a client portal. Avoid positioning it as an AI coach, a generic appointment tool, or an already-operational coach marketplace.

Localized, culturally natural experiences are a core differentiator. The current frontend supports English and Persian. Arabic and Turkish are potential expansion markets, not implemented locales.

## Scope and delivery precedence

Use the business plan for product intent and the sprint plan for implementation scope. Document conflicts rather than silently treating future capabilities as shipped.

| Sprint | Priority |
| --- | --- |
| 0 | Next.js scaffold, Clerk configuration, infrastructure, tenant-routing foundation |
| 1 | Coach registration, subdomain, profile, Stripe Connect onboarding, session types |
| 2 | Tenant public page, client registration, availability and booking |
| 3 | Session checkout, verified payment confirmation, confirmation emails |
| 4 | Course authoring, Mux video delivery, publication and purchase |
| 5 | Dashboard totals, cancellation/refund flow, responsive polish and complete demo |

Demo narrative: coach signs up, receives a subdomain, configures their profile and sessions, publishes a course; a client visits the coach site, books and pays, buys a course; the coach sees the result in their dashboard.

Custom domains must not block MVP launch: start with subdomains; custom domains are a later milestone (Month 4+ in the business plan). Subscription billing, group sessions, advanced analytics, and the client enrolled-course portal are post-MVP in the sprint plan. Team seats and agency management are commercial roadmap items.

## Commercial context, not current functionality

The business model is B2B SaaS, paid by coaches monthly, with no per-client fee. Proposed tiers:

| Tier | Proposed price | Planned limits |
| --- | --- | --- |
| Starter | €29/month, no setup fee | Subdomain, one course, five active clients |
| Pro | €79/month, no setup fee | Custom domain, unlimited use, all themes |
| Studio | €149/month + €299 setup | Removal of platform branding, team seats, priority support |
| Agency | Custom | Multiple coaches and client organizations |

Year 2+ proposals include a 5% Starter transaction fee, paid setup, marketplace listing, and email marketing. Do not implement these fees or publish purchasable plans merely because they appear here. Pricing, entitlements, tax handling, payment eligibility, and launch availability require a real implementation and confirmed product copy.

Forecasts are internal assumptions, not marketing proof. The plan contains a Year 1 SOM estimate of 500 coaches while the financial projection uses 100 paying coaches; retain that distinction. Competitor claims, market figures, and the localization timing thesis are unverified planning assumptions. Never invent testimonials, coach counts, scarcity, or customer revenue.

## Repository boundaries

- `backend/`: existing .NET API, Domain, Application, and Infrastructure layers.
- `coachmind-web/`: Next.js frontend; keep its dependencies and commands inside that directory.
- Root `components/`: existing poster components, not the React component library.
- Business documents and existing poster assets are source materials. Do not overwrite them as part of frontend work.

## Engineering rules

- State feature scope and acceptance criteria before implementing substantive workflows.
- Keep authentication, coach profile provisioning, and payments separate. A Clerk account alone is not a provisioned coach.
- Enforce authentication and authorization on the server. Derive identity from a verified session, never a submitted email or client-provided user ID.
- Treat host/subdomain headers as untrusted. Validate against an approved base domain and resolve tenant authorization on the backend. A tenant header alone is not access control.
- Never expose one coach's clients, sessions, payments, or courses to another tenant.
- Keep secrets server-side. Only public publishable keys may use `NEXT_PUBLIC_`.
- Clearly label fixtures and preview states. Never simulate successful authentication, checkout, booking, or account creation as real.
- Preserve native keyboard navigation, semantic labels, responsive layout, reduced-motion support, and Persian RTL behavior.
- Report checks actually run and distinguish scaffolded UI from connected backend functionality.

## Current frontend scope

The initial frontend delivers a platform marketing page, English/Persian navigation and content, sign-in/sign-up entry pages, optional Clerk integration, and a protected onboarding handoff. Product illustrations are fixtures. Booking, payments, course delivery, tenant websites, coach provisioning, and full dashboards remain separate sprint work.
