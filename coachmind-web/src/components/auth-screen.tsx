"use client";
import Link from "next/link";
import { SignIn, SignUp } from "@clerk/nextjs";
import { useState } from "react";
import { EyeOpenIcon, EyeClosedIcon, ArrowLeftIcon, ArrowTopRightIcon } from "@radix-ui/react-icons";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Logo, LanguageSwitch } from "@/components/site-header";
import { dictionaries, type Locale } from "@/lib/i18n";

export function AuthScreen({ locale, mode, configured }: { locale: Locale; mode: "sign-in" | "sign-up"; configured: boolean }) {
  const t = dictionaries[locale];
  const signup = mode === "sign-up";
  const [show, setShow] = useState(false);
  const [message, setMessage] = useState("");
  return <div className="auth-page"><header className="auth-header"><Logo locale={locale} /><LanguageSwitch locale={locale} /></header><main id="main" className="auth-main"><aside className="auth-story"><div className="auth-orbit" aria-hidden="true" /><p className="eyebrow">{t.eyebrow}</p><h2>{t.authQuote}</h2><p>{t.footer}</p></aside><section className="auth-panel"><Link className="text-link back-link" href={`/${locale}`}><ArrowLeftIcon className="direction-icon" />{t.back}</Link><h1>{signup ? t.registerTitle : t.authTitle}</h1><p className="auth-subtitle">{signup ? t.registerText : t.authText}</p>
    {configured ? (signup ? <SignUp routing="path" path={`/${locale}/sign-up`} signInUrl={`/${locale}/sign-in`} /> : <SignIn routing="path" path={`/${locale}/sign-in`} signUpUrl={`/${locale}/sign-up`} />) : <>
      <div className="preview-notice"><strong>{t.preview}</strong><p>{t.previewText}</p></div>
      <form onSubmit={event => { event.preventDefault(); setMessage(t.unavailable); }} className="auth-form">
        {signup && <div className="field"><label htmlFor="name">{t.name}</label><Input id="name" name="name" autoComplete="name" required minLength={2} maxLength={100} /></div>}
        <div className="field"><label htmlFor="email">{t.email}</label><Input id="email" name="email" type="email" autoComplete="email" dir="ltr" placeholder="you@example.com" required /></div>
        <div className="field"><label htmlFor="password">{t.password}</label><div className="password-field"><Input id="password" name="password" type={show ? "text" : "password"} autoComplete={signup ? "new-password" : "current-password"} minLength={8} maxLength={128} dir="ltr" required /><button type="button" aria-label={show ? t.hide : t.show} aria-pressed={show} onClick={() => setShow(!show)}>{show ? <EyeClosedIcon /> : <EyeOpenIcon />}</button></div></div>
        <Button size="lg" type="submit" className="w-full">{signup ? t.create : t.signIn}<ArrowTopRightIcon className="direction-icon" /></Button>
        <p role="status" className="form-status">{message}</p>
      </form>
      <p className="auth-switch">{signup ? t.hasAccount : t.noAccount} <Link href={`/${locale}/${signup ? "sign-in" : "sign-up"}`}>{signup ? t.signIn : t.signup}</Link></p>
    </>}
  </section></main></div>;
}
