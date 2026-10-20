"use client";
import Link from "next/link";
import { Show, UserButton } from "@clerk/nextjs";
import { Button } from "@/components/ui/button";
import { dictionaries, type Locale } from "@/lib/i18n";

export function AccountControls({ locale, mobile = false }: { locale: Locale; mobile?: boolean }) {
  const t = dictionaries[locale];
  const signedOut = <>
    <Link className={mobile ? undefined : "header-signin"} href={`/${locale}/sign-in`}>{t.signIn}</Link>
    <Button variant="outline" className={mobile ? undefined : "header-cta"} asChild><Link href={`/${locale}/sign-up`}>{t.signup}</Link></Button>
  </>;
  if (!process.env.NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY) return signedOut;
  return <>
    <Show when="signed-out">{signedOut}</Show>
    <Show when="signed-in">
      <Link href={`/${locale}/onboarding`} className="text-link" prefetch={false}>{locale === "fa" ? "فضای من" : "My space"}</Link>
      <UserButton />
    </Show>
  </>;
}
