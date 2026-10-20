# CoachMind web

Next.js App Router + TypeScript frontend based on the business plan, MVP sprint plan, and existing brand tokens.

## Run

Requires Node.js 20.9+.

```sh
npm ci
npm run dev
```

Open http://localhost:3000/en or http://localhost:3000/fa. The root selects the saved language preference, then the browser language.

## Included

- Responsive cinematic landing page with ember horizon, illustrative coach website, booking/course previews, coaching disciplines, onboarding overview, and FAQs.
- GSAP reveal/parallax motion and Lenis scrolling with cleanup and reduced-motion support.
- English/Persian dictionaries, server-rendered lang/dir, RTL spacing, Vazirmatn, Persian numerals, and language switching.
- Official shadcn Button/Input components customized with CoachMind tokens.
- Localized sign-in/sign-up, field validation, password visibility, and loading/error states.
- Optional Clerk integration and protected onboarding handoff.
- Signed-in profile menu, account management, sign-out, and locale-aware protected-route redirects.
- Clerk's official shadcn theme with CoachMind colors.

## Authentication

Copy `.env.example` to `.env.local`, supply matching Clerk development publishable and secret keys, and restart. Configure allowed origins and sign-in methods in Clerk. Real Clerk account/verification components replace the preview forms automatically. Successful authentication falls back to `/{locale}/onboarding`.

Without keys, the forms are explicitly labeled previews. They validate locally but never transmit, log, or persist credentials, create accounts, or claim login success.

Onboarding is a handoff, not coach provisioning. A Clerk account does not create a tenant. The existing anonymous .NET registration endpoint requires identity-binding review before integration.

## Routes

- `/en`, `/fa`: platform marketing.
- `/{locale}/sign-in`, `/{locale}/sign-up`: account entry and Clerk verification subroutes.
- `/{locale}/onboarding`: protected next-sprint handoff.
- `/login`, `/register`: English entry aliases.

## Checks

```sh
npm run lint
npm run typecheck
npm run build
npm run start
# In another terminal while the production server is running:
npm run test:smoke
```

Smoke checks assume preview mode without Clerk keys. They check HTTP rendering, RTL, localized form labels, redirects, unsupported locales, and images. They do not replace interactive browser testing or a real Clerk account flow.

For a configured Clerk instance, run smoke checks with `SMOKE_AUTH=clerk` (PowerShell: `$env:SMOKE_AUTH='clerk'; npm run test:smoke`). This checks that the preview form is replaced and unauthenticated onboarding requests go to sign-in. Complete sign-in and sign-out in a browser to verify the full session lifecycle.

The provider lives inside `<body>` as required by Clerk v7. Both proxy and the onboarding server component verify authentication. `UserButton` exposes account management and sign-out; sign-out returns to the current language's landing page.

If initialized with accountless development credentials, claim the application from your own terminal with `npx -y clerk@latest auth login`. Temporary development credentials are not production credentials. Do not commit `.env.local`.

## Next sprint boundaries

Tenant websites, coach provisioning, profile editing, availability, Stripe payments, Mux delivery, and dashboards are not connected. Subscriptions and custom domains are later milestones. Product illustrations are sample data, not live functionality.

## Source map

- `src/lib/i18n.ts`: marketing and preview form translations.
- `src/app/[locale]/layout.tsx`: language, fonts, metadata, optional Clerk provider.
- `src/components/cinematic-motion.tsx`: animation lifecycle.
- `src/components/auth-screen.tsx`: real Clerk UI and fallback preview.
- `src/components/ui`: shadcn source; `components.json` configures its CLI.
- `src/proxy.ts`: redirects and route protection.
- `src/app/globals.css`: responsive brand styling.

## Illustrative assets

Niloufar Radmehr is fictional sample data from the brand brief. Photography is illustrative, not an endorsement:

- Portrait source: https://images.unsplash.com/photo-1580489944761-15a19d654956
- Landscape source: https://images.unsplash.com/photo-1472396961693-142e6e269027

Images are stored locally. Replace them with approved coach/course assets before launch.
