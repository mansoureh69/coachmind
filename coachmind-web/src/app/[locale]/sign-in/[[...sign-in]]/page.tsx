import { notFound } from "next/navigation";
import { AuthScreen } from "@/components/auth-screen";
import { isLocale } from "@/lib/i18n";
export default async function SignInPage({ params }: { params: Promise<{ locale: string }> }) {
  const { locale } = await params;
  if (!isLocale(locale)) notFound();
  return <AuthScreen locale={locale} mode="sign-in" configured={Boolean(process.env.NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY)} />;
}
