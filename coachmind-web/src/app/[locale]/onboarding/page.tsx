import { notFound, redirect } from "next/navigation";
import Link from "next/link";
import { dictionaries, isLocale } from "@/lib/i18n";
import { Logo } from "@/components/site-header";
import { Button } from "@/components/ui/button";
import { auth } from "@clerk/nextjs/server";
import { AccountControls } from "@/components/account-controls";
export default async function Onboarding({ params }: { params: Promise<{ locale: string }> }) {
  const { locale } = await params;
  if (!isLocale(locale)) notFound();
  if (!process.env.NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY) redirect(`/${locale}/sign-up`);
  const { userId } = await auth();
  if (!userId) redirect(`/${locale}/sign-in`);
  const t = dictionaries[locale];
  return <main id="main" className="container onboarding"><div className="flex items-center justify-between gap-6"><Logo locale={locale} /><AccountControls locale={locale} /></div><h1>{t.onboarding}</h1><p>{t.onboardingText}</p><Button asChild><Link href={`/${locale}`}>{t.back}</Link></Button></main>;
}
