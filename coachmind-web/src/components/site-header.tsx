"use client";
import Link from "next/link";
import { usePathname } from "next/navigation";
import { useState } from "react";
import { GlobeIcon, HamburgerMenuIcon, Cross1Icon } from "@radix-ui/react-icons";
import { AccountControls } from "@/components/account-controls";
import { Button } from "@/components/ui/button";
import { dictionaries, type Locale } from "@/lib/i18n";

export function Logo({ locale }: { locale: Locale }) {
  return <Link href={`/${locale}`} className="logo" aria-label="CoachMind"><span className="logo-mark" aria-hidden="true">c<span /></span><span dir="ltr">coachmind<span className="logo-period">.</span></span></Link>;
}
export function LanguageSwitch({ locale }: { locale: Locale }) {
  const pathname = usePathname();
  const other = locale === "en" ? "fa" : "en";
  const destination = pathname.replace(/^\/(en|fa)(?=\/|$)/, `/${other}`);
  return <Link className="language-switch" href={destination} hrefLang={other} lang={other} onClick={() => { document.cookie = `coachmind-locale=${other};path=/;max-age=31536000;SameSite=Lax`; }}><GlobeIcon aria-hidden="true" />{other === "fa" ? "فارسی" : "English"}</Link>;
}
export function SiteHeader({ locale }: { locale: Locale }) {
  const [open, setOpen] = useState(false);
  const t = dictionaries[locale];
  const anchors = ["platform", "coaches", "how-it-works", "faq"];
  return <header className="site-header"><div className="header-inner"><Logo locale={locale} /><nav className="desktop-nav" aria-label={locale === "fa" ? "منوی اصلی" : "Main navigation"}>{t.nav.map((label, i) => <a key={label} href={`#${anchors[i]}`}>{label}</a>)}</nav><div className="header-actions"><LanguageSwitch locale={locale} /><AccountControls locale={locale} /><Button variant="ghost" size="icon" className="mobile-toggle" aria-label={open ? t.close : t.menu} aria-expanded={open} aria-controls="mobile-menu" onClick={() => setOpen(!open)}>{open ? <Cross1Icon /> : <HamburgerMenuIcon />}</Button></div></div>{open && <nav id="mobile-menu" className="mobile-menu">{t.nav.map((label, i) => <a key={label} href={`#${anchors[i]}`} onClick={() => setOpen(false)}>{label}</a>)}<AccountControls locale={locale} mobile /></nav>}</header>;
}
