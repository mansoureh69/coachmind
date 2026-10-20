import { NextRequest, NextResponse } from "next/server";
import { clerkMiddleware } from "@clerk/nextjs/server";

function route(request: NextRequest) {
  const path = request.nextUrl.pathname;
  if (path === "/") {
    const language = request.cookies.get("coachmind-locale")?.value;
    const locale = language === "fa" || (!language && request.headers.get("accept-language")?.startsWith("fa")) ? "fa" : "en";
    return NextResponse.redirect(new URL(`/${locale}`, request.url));
  }
  if (["/login", "/register", "/sign-in", "/sign-up"].includes(path)) {
    return NextResponse.redirect(new URL(`/en/${path === "/register" || path === "/sign-up" ? "sign-up" : "sign-in"}`, request.url));
  }
  return NextResponse.next();
}
const withClerk = clerkMiddleware(async (auth, request) => {
  const protectedRoute = request.nextUrl.pathname.match(/^\/(en|fa)\/onboarding(?:\/|$)/);
  if (protectedRoute) {
    await auth.protect({ unauthenticatedUrl: new URL(`/${protectedRoute[1]}/sign-in`, request.url).toString() });
  }
  return route(request);
});
export default function proxy(...args: Parameters<typeof withClerk>) {
  if (process.env.NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY) return withClerk(...args);
  return route(args[0]);
}
export const config = { matcher: ["/((?!_next|.*\\..*).*)"] };
