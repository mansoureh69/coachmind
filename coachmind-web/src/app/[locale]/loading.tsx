"use client";
import { useParams } from "next/navigation";
import { dictionaries } from "@/lib/i18n";
export default function Loading() {
  const { locale } = useParams();
  return <main id="main" className="container onboarding" role="status" aria-live="polite"><p>{dictionaries[locale === "fa" ? "fa" : "en"].loading}</p></main>;
}
