# CoachMind

Poster system for CoachMind (کوچ‌مایند), a platform that gives coaches their own website, online booking, course sales and articles. Its job here: persuade coaches on Instagram and Telegram to join.

## Content fundamentals

- **Language**: Persian, right-to-left, Persian digits (۱۸:۰۰). Latin only for the COACHMIND wordmark.
- **Voice**: a confident peer talking to a professional coach. Second person, short lines, no hype words.
- **Structure of every poster**: pain (hook) → identity promise (headline) → proof the platform works (phone + toasts) → what you get (four pillars) → one action.
- **Headline**: «مهارت شما، شایسته‌ی یک **برند** است.» Exactly one ember word, the one the coach should remember.
- **Draft copy**: all copy in the previews is draft, written from the reference poster. The scarcity line «ظرفیت محدود برای کوچ‌های پیشگام» must be true before publishing; drop it otherwise. The coach «نیلوفر رادمهر» on the phone is fictional sample data.

## Visual foundations

- **Ground** `ground` (#0d0b0a), never pure black. Surfaces step up: `surface`, then `surface-raised`.
- **One accent**: `ember`. Highlights and glow use `ember-bright`; shadow sides `ember-deep`. Text on ember is `on-ember`.
- **The horizon**: every poster sits on an ember sunrise glow rising from the bottom edge (`.cm-horizon`), with a faint dot grain in the top half. It says growth without a stock photo.
- **Depth**: the phone and toasts float on `shadow-float`; only the CTA gets `shadow-ember`.
- **Type**: Vazirmatn (Google Fonts), 900 for display, 500–800 for text. Upright only.
- **Safe margin**: `space-5` (72px) on every side of the feed poster; the story adds 140 / 150px top / bottom for the story UI.
- **Contrast on ground**: ink 17:1, ink-muted 8.4:1, ember text 6.5:1; on-ember on ember 6.2:1.

## Iconography

Line icons on a 24px grid, round caps and joins, stroke 1.8, drawn inline in `ember` (`success` only for the booking check). The logo mark (ember disc, rising arc, dot) is drawn inline until a final logo file exists; there is no uploaded logo yet.

## Formats

| Card | Size | Use |
| --- | --- | --- |
| FeedPoster | 1080 × 1350 | Instagram feed, Telegram channel post |
| StoryPoster | 1080 × 1920 | Instagram and Telegram stories |

## Using these posters

Markup classes live in `components/bundle.css` (all prefixed `cm-`); values come from `tokens.json`. To export, render a poster card at its native width and capture at 1× (2× for a sharper Telegram preview).
