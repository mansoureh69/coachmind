import Link from "next/link";
import Image from "next/image";
import { ArrowTopRightIcon, ArrowRightIcon, CalendarIcon, VideoIcon, GlobeIcon, PlusIcon } from "@radix-ui/react-icons";
import { notFound } from "next/navigation";
import { Button } from "@/components/ui/button";
import { SiteHeader, Logo } from "@/components/site-header";
import { CinematicMotion } from "@/components/cinematic-motion";
import { dictionaries, isLocale } from "@/lib/i18n";

export default async function Home({ params }: { params: Promise<{ locale: string }> }) {
  const { locale } = await params;
  if (!isLocale(locale)) notFound();
  const t = dictionaries[locale];
  const numbers = new Intl.NumberFormat(locale === "fa" ? "fa-IR" : "en-US");
  return <>
    <SiteHeader locale={locale} />
    <main id="main">
      <section className="hero">
        <div className="hero-horizon" aria-hidden="true"><div className="orbit orbit-one" /><div className="orbit orbit-two" /><div className="planet" /></div>
        <div className="hero-copy container">
          <p className="eyebrow">{t.eyebrow}</p>
          <h1>{t.hero[0]}<br /><span>{t.hero[1]}</span></h1>
          <p className="hero-intro">{t.intro}</p>
          <div className="hero-actions"><Button size="lg" asChild><Link href={`/${locale}/sign-up`}>{t.start}<ArrowTopRightIcon className="direction-icon" /></Link></Button><a className="text-link" href="#platform">{t.explore}<ArrowRightIcon className="direction-icon" /></a></div>
        </div>
        <div className="discipline-strip container">{t.disciplines.map(x => <span key={x}>{x}</span>)}</div>
      </section>
      <section id="platform" className="section container platform-section">
        <div className="section-heading" data-reveal><h2>{t.platformTitle}</h2><p>{t.platformIntro}</p></div>
        <div className="website-feature" data-reveal>
          <div className="feature-copy"><GlobeIcon className="feature-icon" /><h3>{t.features[0].title}</h3><p>{t.features[0].text}</p><Link href={`/${locale}/sign-up`} className="text-link">{t.start}<ArrowTopRightIcon className="direction-icon" /></Link></div>
          <div className="coach-preview">
            <div className="browser-bar"><span className="browser-dots" aria-hidden="true"><i /><i /><i /></span><span dir="ltr">niloufar.coachmind.com</span><GlobeIcon /></div>
            <div className="preview-content"><div><p className="preview-name">{t.coach}</p><p className="preview-specialty">{t.specialty}</p><h4>{t.sampleHeadline}</h4><p>{t.sampleBio}</p><span className="preview-cta">{t.session}<ArrowTopRightIcon /></span></div><div className="portrait"><Image src="/images/coach.jpg" alt={locale === "fa" ? "تصویر نمایشی یک کوچ" : "Illustrative coach portrait"} fill sizes="(max-width: 700px) 40vw, 260px" /></div></div>
            <p className="sample-caption">{t.sample}</p>
          </div>
        </div>
        <div className="feature-pair">
          <article className="booking-feature" data-reveal><CalendarIcon className="feature-icon" /><h3>{t.features[1].title}</h3><p>{t.features[1].text}</p><div className="calendar-preview"><div className="calendar-title"><span>{t.month}</span><span>{t.available}</span></div><div className="calendar-grid">{t.calendarDays.map((day, i) => <span className="weekday" key={`d${i}`}>{day}</span>)}{Array.from({ length: 21 }, (_, i) => <span key={i} className={i === 13 ? "selected-day" : ""}>{numbers.format(i + 5)}</span>)}</div><div className="time-slots">{["10:00", "13:30", "16:00"].map((x, i) => <span className={i === 1 ? "active-slot" : ""} key={x} dir="ltr">{locale === "fa" ? x.replace(/\d/g, d => "۰۱۲۳۴۵۶۷۸۹"[Number(d)]) : x}</span>)}</div></div></article>
          <article className="course-feature" data-reveal><VideoIcon className="feature-icon" /><h3>{t.features[2].title}</h3><p>{t.features[2].text}</p><div className="course-art"><Image src="/images/landscape.jpg" alt={locale === "fa" ? "تپه‌های آرام در نور غروب" : "Quiet hills in the evening light"} fill sizes="(max-width: 700px) 90vw, 550px" /><div className="course-art-copy"><span>{t.courseMeta}</span><h4>{t.course}</h4><p>{t.courseAction}</p></div></div></article>
        </div>
      </section>
      <section id="coaches" className="audience-section section container">
        <div className="section-heading" data-reveal><h2>{t.audienceTitle}</h2><p>{t.audienceIntro}</p></div>
        <div className="audience-list">{t.audiences.map(([title, text], i) => <div className="audience-row" key={title} data-reveal><span className="audience-number">{numbers.format(i + 1).padStart(locale === "fa" ? 1 : 2, "0")}</span><h3>{title}</h3><p>{text}</p><ArrowTopRightIcon aria-hidden="true" className="direction-icon" /></div>)}</div>
      </section>
      <section id="how-it-works" className="process-section section container"><div data-reveal><h2>{t.processTitle}</h2><div className="process-orbit" aria-hidden="true"><span>c.</span></div></div><div className="steps">{t.steps.map(([title, text], i) => <article key={title} data-reveal><span>{numbers.format(i + 1)}</span><div><h3>{title}</h3><p>{text}</p></div></article>)}</div></section>
      <section id="faq" className="faq-section section container"><h2 data-reveal>{t.faqTitle}</h2><div>{t.faqs.map(([q, a]) => <details key={q} data-reveal><summary>{q}<PlusIcon aria-hidden="true" /></summary><p>{a}</p></details>)}</div></section>
      <section className="final-cta section"><div className="container" data-reveal><p>{t.ctaText}</p><h2>{t.cta}</h2><Button size="lg" asChild><Link href={`/${locale}/sign-up`}>{t.start}<ArrowTopRightIcon className="direction-icon" /></Link></Button></div></section>
    </main>
    <footer className="container site-footer"><div><Logo locale={locale} /><p>{t.footer}</p></div><span>© {numbers.format(2026)} CoachMind<br />{t.rights}</span></footer>
    <CinematicMotion />
  </>;
}
