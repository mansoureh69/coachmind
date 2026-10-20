import type { Metadata } from "next";
import { notFound } from "next/navigation";
import { Geist, Vazirmatn } from "next/font/google";
import { ClerkProvider } from "@clerk/nextjs";
import { shadcn } from "@clerk/ui/themes";
import { enUS, faIR } from "@clerk/localizations";
import { dictionaries, isLocale } from "@/lib/i18n";
import "../globals.css";

const geist = Geist({ subsets: ["latin"], variable: "--font-geist" });
const vazirmatn = Vazirmatn({ subsets: ["arabic"], variable: "--font-vazirmatn" });

export async function generateMetadata({ params }: { params: Promise<{ locale: string }> }): Promise<Metadata> {
  const { locale } = await params;
  const fa = locale === "fa";
  return {
    title: { default: fa ? "کوچ‌مایند | خانه‌ای برای کوچینگ شما" : "CoachMind | A home for your coaching practice", template: "%s | CoachMind" },
    description: fa ? dictionaries.fa.intro : dictionaries.en.intro,
    alternates: { languages: { en: "/en", fa: "/fa" } },
    robots: { index: true, follow: true },
  };
}

export default async function LocaleLayout({ children, params }: { children: React.ReactNode; params: Promise<{ locale: string }> }) {
  const { locale } = await params;
  if (!isLocale(locale)) notFound();
  const content = <><a className="skip-link" href="#main">{dictionaries[locale].skip}</a>{children}</>;
  return <html lang={locale} dir={locale === "fa" ? "rtl" : "ltr"} className={`${geist.variable} ${vazirmatn.variable}`}><body>
    {process.env.NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY ? (
      <ClerkProvider localization={locale === "fa" ? faIR : enUS} signInUrl={`/${locale}/sign-in`} signUpUrl={`/${locale}/sign-up`} signInFallbackRedirectUrl={`/${locale}/onboarding`} signUpFallbackRedirectUrl={`/${locale}/onboarding`} afterSignOutUrl={`/${locale}`} appearance={{ theme: shadcn, variables: { colorPrimary: "#f2773a", colorBackground: "#181412", colorForeground: "#f6efe7", colorMutedForeground: "#b4a89c", colorInput: "#221c19", colorInputForeground: "#f6efe7", borderRadius: "14px" } }}>{content}</ClerkProvider>
    ) : content}
  </body></html>;
}

