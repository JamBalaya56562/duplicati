import { expect, Page, test } from "@playwright/test";

const SERVER_URL = process.env.SERVER_URL || "http://localhost:8200";
const LOGIN_URL = `${SERVER_URL}/login.html`;
const NGAX_URL = `${SERVER_URL}/ngax/index.html`;
const WEBSERVICE_PASSWORD = process.env.WEBSERVICE_PASSWORD || "easy1234";

test.use({ locale: "en-US" });

async function login(page: Page) {
  // After a successful login the page continues to the new UI, which refreshes the
  // login token while it loads. Leaving it halfway can leave ngax with a token the
  // server already replaced, so stop at an empty page instead.
  const rootUrl = `${SERVER_URL}/`;
  await page.route(rootUrl, (route) =>
    route.fulfill({ contentType: "text/html", body: "<html></html>" }),
  );
  await page.goto(LOGIN_URL);
  await page.fill("#login-password", WEBSERVICE_PASSWORD);
  await page.click("#login-button");
  await page.waitForURL(rootUrl);
  await page.unroute(rootUrl);
}

// The server only knows the real code, so a server with two-factor authentication is played here.
// It takes the code 123456, and records what it is sent.
async function fakeTotpServer(page: Page, enabled: boolean) {
  const state = { enabled, requests: [] as string[] };
  const json = (body: unknown, status = 200) => ({ status, contentType: "application/json", body: JSON.stringify(body) });
  // A notification of the server would lie over the buttons of a short page
  await page.route(/\/api\/v1\/notifications$/, (route) => route.fulfill(json([])));
  await page.route(/\/api\/v1\/auth\/totp(\/\w+)?$/, (route) => {
    const request = route.request();
    const action = request.url().split("/api/v1/auth/")[1];
    if (request.method() === "GET") return route.fulfill(json({ Enabled: state.enabled }));

    state.requests.push(`${action} ${request.postData() ?? ""}`);
    if (action === "totp/setup") return route.fulfill(json({ Secret: "GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ", Uri: "otpauth://totp/x" }));
    if (request.postDataJSON()?.Code !== "123456") return route.fulfill(json({ Error: "The code is not correct", Code: 400 }, 400));

    state.enabled = action === "totp/enable";
    return route.fulfill(json({ Enabled: state.enabled }));
  });
  return state;
}

test("ngax settings turn two-factor authentication on with a code from the app", async ({ page }) => {
  await login(page);
  const server = await fakeTotpServer(page, false);
  await page.goto(`${NGAX_URL}#/settings`);

  await expect(page.locator("#totpStatus")).toHaveText("Two-factor authentication is off");
  await expect(page.locator("#totpCode")).toBeHidden();
  await page.click("#beginTotpSetup");
  await expect(page.locator("#totpSecret")).toHaveText("GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ");

  // A wrong code shows the error of the server and keeps the setup open
  await page.fill("#totpCode", "000000");
  await page.click("#enableTotp");
  await expect(page.locator(".modal-dialog, .dialog").filter({ hasText: "The code is not correct" }).first()).toBeVisible();
  await page.locator(".modal-dialog, .dialog").locator("text=OK").first().click();
  await expect(page.locator("#totpSecret")).toBeVisible();

  await page.fill("#totpCode", "123456");
  await page.click("#enableTotp");
  await expect(page.locator("#totpStatus")).toHaveText("Two-factor authentication is on");
  await expect(page.locator("#totpSecret")).toBeHidden();
  await expect(page.locator("#totpCode")).toHaveValue("");
  expect(server.requests).toEqual(["totp/setup ", 'totp/enable {"Code":"000000"}', 'totp/enable {"Code":"123456"}']);
});

test("ngax settings turn two-factor authentication off with a code", async ({ page }) => {
  await login(page);
  const server = await fakeTotpServer(page, true);
  await page.goto(`${NGAX_URL}#/settings`);

  await expect(page.locator("#totpStatus")).toHaveText("Two-factor authentication is on");
  await expect(page.locator("#beginTotpSetup")).toBeHidden();
  await page.fill("#totpCode", "123456");
  await page.click("#disableTotp");

  await expect(page.locator("#totpStatus")).toHaveText("Two-factor authentication is off");
  await expect(page.locator("#beginTotpSetup")).toBeVisible();
  expect(server.requests).toEqual(['totp/disable {"Code":"123456"}']);
});

test("ngax settings forget a setup that is cancelled", async ({ page }) => {
  await login(page);
  const server = await fakeTotpServer(page, false);
  await page.goto(`${NGAX_URL}#/settings`);

  await page.click("#beginTotpSetup");
  await expect(page.locator("#totpSecret")).toBeVisible();
  await page.click("#cancelTotpSetup");

  await expect(page.locator("#totpStatus")).toHaveText("Two-factor authentication is off");
  await expect(page.locator("#totpSecret")).toBeHidden();
  expect(server.requests).toEqual(["totp/setup "]);
});
