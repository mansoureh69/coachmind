import test from "node:test";
import assert from "node:assert/strict";

const base = process.env.SMOKE_BASE_URL || "http://localhost:3000";
const clerkEnabled = process.env.SMOKE_AUTH === "clerk";
for (const locale of ["en", "fa"]) {
  test(`${locale}: landing language, direction, sections and calls to action`, async () => {
    const response = await fetch(`${base}/${locale}`);
    assert.equal(response.status, 200);
    const html = await response.text();
    assert.match(html, new RegExp(`lang="${locale}"`));
    assert.match(html, new RegExp(`dir="${locale === "fa" ? "rtl" : "ltr"}"`));
    for (const id of ["platform", "coaches", "how-it-works", "faq"]) assert.ok(html.includes(`id="${id}"`));
    assert.ok(html.includes(`href="/${locale}/sign-up"`));
    assert.ok(html.includes(locale === "fa" ? "شما زندگی‌ها را تغییر می‌دهید." : "You change lives."));
    assert.ok(!html.includes("Ú©"), "No mojibake in metadata or content");
  });
  for (const route of ["sign-in", "sign-up"]) {
    test(`${locale}: ${route} renders ${clerkEnabled ? "Clerk authentication" : "accessible preview controls"}`, async () => {
      const response = await fetch(`${base}/${locale}/${route}`);
      assert.equal(response.status, 200);
      const html = await response.text();
      if (clerkEnabled) {
        assert.ok(!html.includes('id="password"'), "Custom preview form must be absent");
        assert.ok(html.includes("clerk"), "Clerk bootstrap must be present");
        return;
      }
      for (const id of ["email", "password", ...(route === "sign-up" ? ["name"] : [])]) {
        assert.ok(html.includes(`id="${id}"`));
        assert.ok(html.includes(`for="${id}"`));
      }
      assert.ok(html.includes('type="password"'));
      assert.ok(html.includes('role="status"'));
    });
  }
}
test("root honors Persian language and saved preference", async () => {
  let response = await fetch(base, { redirect: "manual", headers: { "Accept-Language": "fa-IR,fa;q=0.9" } });
  assert.equal(response.status, 307);
  assert.ok(response.headers.get("location").endsWith("/fa"));
  response = await fetch(base, { redirect: "manual", headers: { Cookie: "coachmind-locale=en", "Accept-Language": "fa" } });
  assert.ok(response.headers.get("location").endsWith("/en"));
});
test("onboarding protects both locales; unknown locales return 404", async () => {
  for (const locale of ["en", "fa"]) {
    const response = await fetch(`${base}/${locale}/onboarding`, { redirect: "manual" });
    const html = await response.text();
    const destination = `/${locale}/${clerkEnabled ? "sign-in" : "sign-up"}`;
    assert.ok(response.headers.get("location")?.includes(destination) || html.includes(destination));
    if (clerkEnabled) assert.ok(!html.includes('class="container onboarding"'), "Protected content must not render");
  }
  assert.equal((await fetch(`${base}/de`)).status, 404);
});
test("local illustration images load", async () => {
  for (const image of ["coach", "landscape"]) {
    const response = await fetch(`${base}/images/${image}.jpg`);
    assert.equal(response.status, 200);
    assert.match(response.headers.get("content-type"), /image\/jpeg/);
    assert.ok((await response.arrayBuffer()).byteLength > 1000);
  }
});
