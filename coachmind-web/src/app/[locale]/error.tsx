"use client";
import { useParams } from "next/navigation";
import { dictionaries } from "@/lib/i18n";
import { Button } from "@/components/ui/button";
export default function ErrorPage({ reset }: { error: Error & { digest?: string }; reset: () => void }) {
  const { locale } = useParams();
  const t = dictionaries[locale === "fa" ? "fa" : "en"];
  return <main id="main" className="container onboarding"><h1>{t.error}</h1><Button onClick={reset}>{t.retry}</Button></main>;
}
