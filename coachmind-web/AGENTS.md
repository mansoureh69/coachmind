# CoachMind frontend

Read `../AGENTS.md`, `../Business Plan.md`, and the MVP sprint plan before expanding product scope.

## Stack and structure

- Next.js App Router, strict TypeScript, Tailwind CSS v4, shadcn/ui, GSAP, Lenis, and Clerk.
- The scaffold uses the installed Next.js version, not the older version number in the planning document. Consult the installed documentation below.
- `src/app/[locale]`: localized pages and the root HTML layout.
- `src/lib/i18n.ts`: English and Persian copy, supported locales, and locale validation.
- `src/components/ui`: owned shadcn components. Use `components.json` to add components through the official CLI.
- `src/components/cinematic-motion.tsx`: GSAP/Lenis lifecycle. Keep scroll updates outside React state.
- `src/proxy.ts`: locale redirects and Clerk route protection.
- `public/images`: locally stored illustrative photography; attribution in README.

## Design and localization

- Preserve the charcoal `#0d0b0a`, warm ink `#f6efe7`, and ember `#f2773a` brand.
- Use Geist for English and Vazirmatn for Persian through `next/font`.
- Both languages must work on landing, sign-in, sign-up, and error/loading states.
- Set `lang` and `dir` on the server-rendered HTML; use logical spacing properties.
- Use Persian digits in Persian UI and isolate email addresses, times, and hostnames with appropriate direction.
- Keep the current route when switching languages and remember the preference.
- Use GSAP for entrance hierarchy and scroll storytelling, with cleanup and a reduced-motion alternative. Lenis must not intercept form controls or keyboard behavior.
- Illustrative coach names, websites, calendars, and courses must remain identified as examples.

## Auth and integration boundaries

- Clerk development setup has been provisioned through the official CLI. Preserve the local application; do not initialize a replacement or print environment files. Run `clerk doctor` to diagnose configuration.
- Clerk v7's provider belongs inside `<body>`. Use `Show` and `UserButton` for account controls. Keep the official shadcn theme and the English/Persian localizations.
- Protect onboarding both in proxy and in its server component; preserve the locale on sign-in and sign-out redirects.
- Without Clerk keys, show the explicitly labeled frontend preview. Do not send or persist entered credentials.
- With valid Clerk keys, render Clerk's actual localized account components and protect onboarding.
- A successful Clerk session does not create a coach in the .NET API. Provisioning is a separate authenticated integration milestone.
- Do not connect the currently anonymous backend registration endpoint without reviewing identity binding and tenant authorization.
- Do not claim that an onboarding placeholder is the completed Sprint 1 flow.

## Commands and checks

Run from `coachmind-web`:

```sh
npm ci
npm run dev
npm run lint
npm run typecheck
npm run build
```

Before delivery, check English and Persian at desktop and mobile widths, navigation links, locale persistence, form labels and validation, password visibility, FAQs, and reduced motion. Test configured authentication separately with real development credentials; compilation does not prove authentication works.

<!-- BEGIN:nextjs-agent-rules -->

## This is NOT the Next.js you know

This version has breaking changes — APIs, conventions, and file structure may all differ from your training data. Read the relevant guide in `node_modules/next/dist/docs/` (resolved from this file's directory; in monorepos the `next` package may not be visible from the repo root) before writing any code. Heed deprecation notices.

This block is written and re-added by `next dev` — verify at `node_modules/next/dist/server/lib/generate-agent-files.js`. Removing it from a diff only re-creates the uncommitted change; committing it with your work keeps the tree clean.

<!-- END:nextjs-agent-rules -->
