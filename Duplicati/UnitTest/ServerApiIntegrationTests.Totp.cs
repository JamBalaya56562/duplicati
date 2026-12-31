// Copyright (C) 2026, The Duplicati Team
// https://duplicati.com, hello@duplicati.com
//
// Permission is hereby granted, free of charge, to any person obtaining a
// copy of this software and associated documentation files (the "Software"),
// to deal in the Software without restriction, including without limitation
// the rights to use, copy, modify, merge, publish, distribute, sublicense,
// and/or sell copies of the Software, and to permit persons to whom the
// Software is furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS
// OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING
// FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.
#nullable enable

using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Duplicati.Library.Utility;
using Duplicati.WebserverCore.Dto;
using Duplicati.WebserverCore.Exceptions;
using NUnit.Framework;

namespace Duplicati.UnitTest;

public partial class ServerApiIntegrationTests
{
    /// <summary>
    /// The password of the server that <see cref="WithAuthenticatedServerAsync(Func{HttpClient, Task}, string?, string)"/> starts
    /// </summary>
    private const string TotpTestPassword = "integration-test-password";

    /// <summary>
    /// The code for a time. The code that turned two-factor authentication on is not accepted again,
    /// so the next request uses the code of the step after it, which the server also takes.
    /// </summary>
    private static string TotpCodeAt(string secret, int stepsAhead)
        => Totp.Compute(secret, DateTimeOffset.UtcNow.AddSeconds(stepsAhead * Totp.StepSeconds));

    /// <summary>
    /// Turns two-factor authentication on, and returns the secret
    /// </summary>
    private static async Task<string> EnableTotpAsync(HttpClient httpClient)
    {
        using var setupResponse = await httpClient.PostAsync("/api/v1/auth/totp/setup", null).ConfigureAwait(false);
        Assert.That(setupResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var setup = await setupResponse.Content.ReadFromJsonAsync<TotpSetupOutputDto>(JsonOptions).ConfigureAwait(false);
        Assert.That(setup, Is.Not.Null);
        Assert.That(setup!.Uri, Does.StartWith("otpauth://totp/Duplicati%3A").And.Contain($"secret={setup.Secret}").And.Contain("issuer=Duplicati"));

        using var enableResponse = await httpClient.PostAsJsonAsync("/api/v1/auth/totp/enable", new { code = TotpCodeAt(setup.Secret, 0) }, JsonOptions).ConfigureAwait(false);
        Assert.That(enableResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), await enableResponse.Content.ReadAsStringAsync().ConfigureAwait(false));
        return setup.Secret;
    }

    /// <summary>
    /// Posts to an endpoint without a login, and returns the status and the error of the answer
    /// </summary>
    private static async Task<(HttpStatusCode Status, string? Error)> PostAnonymousAsync(Uri address, string path, object body)
    {
        using var client = new HttpClient { BaseAddress = address };
        using var response = await client.PostAsJsonAsync(path, body, JsonOptions).ConfigureAwait(false);
        var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        return (response.StatusCode, response.IsSuccessStatusCode ? null : (string?)JsonNode.Parse(content)?["Error"]);
    }

    private static async Task<bool> GetTotpStatusAsync(HttpClient httpClient)
        => (await httpClient.GetFromJsonAsync<TotpStatusDto>("/api/v1/auth/totp", JsonOptions).ConfigureAwait(false))!.Enabled;

    /// <summary>
    /// With two-factor authentication on, the password alone does not log in, and a code logs in once
    /// </summary>
    [Test]
    [Category("Integration")]
    public async Task ALoginNeedsTheCodeWhenTwoFactorIsOn_Async()
    {
        await WithAuthenticatedServerAsync(async httpClient =>
        {
            var address = httpClient.BaseAddress!;
            Assert.That(await GetTotpStatusAsync(httpClient).ConfigureAwait(false), Is.False);

            // A setup that is started changes nothing, and a wrong code does not complete it
            using (var setupOnly = await httpClient.PostAsync("/api/v1/auth/totp/setup", null).ConfigureAwait(false))
                Assert.That(setupOnly.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            using (var wrongEnable = await httpClient.PostAsJsonAsync("/api/v1/auth/totp/enable", new { code = "000000x" }, JsonOptions).ConfigureAwait(false))
                Assert.That(wrongEnable.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(await GetTotpStatusAsync(httpClient).ConfigureAwait(false), Is.False);
            Assert.That((await PostAnonymousAsync(address, "/api/v1/auth/login", new { password = TotpTestPassword }).ConfigureAwait(false)).Status, Is.EqualTo(HttpStatusCode.OK));

            var secret = await EnableTotpAsync(httpClient).ConfigureAwait(false);
            Assert.That(await GetTotpStatusAsync(httpClient).ConfigureAwait(false), Is.True);

            // The login that turned it on stays logged in, and the secret is not handed out or taken as a setting
            var settings = await httpClient.GetStringAsync("/api/v1/serversettings").ConfigureAwait(false);
            Assert.That(settings, Does.Not.Contain(secret).And.Not.Contain("totp-secret"));
            using (var patch = await httpClient.PatchAsJsonAsync("/api/v1/serversettings", new System.Collections.Generic.Dictionary<string, string> { ["totp-secret"] = "" }).ConfigureAwait(false))
                Assert.That(patch.IsSuccessStatusCode, Is.True);
            using (var put = await httpClient.PutAsJsonAsync("/api/v1/serversetting/totp-secret", "").ConfigureAwait(false))
                Assert.That(put.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(await GetTotpStatusAsync(httpClient).ConfigureAwait(false), Is.True);
            using (var again = await httpClient.PostAsync("/api/v1/auth/totp/setup", null).ConfigureAwait(false))
                Assert.That(again.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));

            // The page that asks for the login can tell that it has to ask for the code
            using (var anonymous = new HttpClient { BaseAddress = address })
            using (var status = await anonymous.PostAsync("/api/v1/auth/status", null).ConfigureAwait(false))
                Assert.That((bool?)JsonNode.Parse(await status.Content.ReadAsStringAsync().ConfigureAwait(false))?["totpRequired"], Is.True);

            // Without a code the answer is the same for a right and a wrong password
            Assert.That(await PostAnonymousAsync(address, "/api/v1/auth/login", new { password = TotpTestPassword }).ConfigureAwait(false),
                Is.EqualTo((HttpStatusCode.Unauthorized, (string?)TotpRequiredException.MESSAGE)));
            Assert.That(await PostAnonymousAsync(address, "/api/v1/auth/login", new { password = "not-the-password" }).ConfigureAwait(false),
                Is.EqualTo((HttpStatusCode.Unauthorized, (string?)TotpRequiredException.MESSAGE)));
            Assert.That(await PostAnonymousAsync(address, "/api/v1/auth/issuesignintoken", new { password = TotpTestPassword }).ConfigureAwait(false),
                Is.EqualTo((HttpStatusCode.Unauthorized, (string?)TotpRequiredException.MESSAGE)));

            // A wrong code, and the code that turned it on, do not log in
            Assert.That(await PostAnonymousAsync(address, "/api/v1/auth/login", new { password = TotpTestPassword, totpCode = "12345" }).ConfigureAwait(false),
                Is.EqualTo((HttpStatusCode.Unauthorized, (string?)"Failed to log in")));
            Assert.That((await PostAnonymousAsync(address, "/api/v1/auth/login", new { password = TotpTestPassword, totpCode = TotpCodeAt(secret, 0) }).ConfigureAwait(false)).Status,
                Is.EqualTo(HttpStatusCode.Unauthorized));

            // The right code with a wrong password does not log in, and is not used up by it
            var code = TotpCodeAt(secret, 1);
            Assert.That((await PostAnonymousAsync(address, "/api/v1/auth/login", new { password = "not-the-password", totpCode = code }).ConfigureAwait(false)).Status,
                Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That((await PostAnonymousAsync(address, "/api/v1/auth/login", new { password = TotpTestPassword, totpCode = code }).ConfigureAwait(false)).Status,
                Is.EqualTo(HttpStatusCode.OK));
            Assert.That((await PostAnonymousAsync(address, "/api/v1/auth/login", new { password = TotpTestPassword, totpCode = code }).ConfigureAwait(false)).Status,
                Is.EqualTo(HttpStatusCode.Unauthorized), "A code logs in once");
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Two-factor authentication is turned off with a code, not with the login alone, and the password logs in again afterwards
    /// </summary>
    [Test]
    [Category("Integration")]
    public async Task TwoFactorIsTurnedOffWithACode_Async()
    {
        await WithAuthenticatedServerAsync(async httpClient =>
        {
            var address = httpClient.BaseAddress!;
            var secret = await EnableTotpAsync(httpClient).ConfigureAwait(false);

            using (var noCode = await httpClient.PostAsJsonAsync("/api/v1/auth/totp/disable", new { }, JsonOptions).ConfigureAwait(false))
                Assert.That(noCode.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            using (var wrongCode = await httpClient.PostAsJsonAsync("/api/v1/auth/totp/disable", new { code = "12345" }, JsonOptions).ConfigureAwait(false))
                Assert.That(wrongCode.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(await GetTotpStatusAsync(httpClient).ConfigureAwait(false), Is.True);

            using (var disable = await httpClient.PostAsJsonAsync("/api/v1/auth/totp/disable", new { code = TotpCodeAt(secret, 1) }, JsonOptions).ConfigureAwait(false))
                Assert.That(disable.StatusCode, Is.EqualTo(HttpStatusCode.OK), await disable.Content.ReadAsStringAsync().ConfigureAwait(false));
            Assert.That(await GetTotpStatusAsync(httpClient).ConfigureAwait(false), Is.False);

            Assert.That((await PostAnonymousAsync(address, "/api/v1/auth/login", new { password = TotpTestPassword }).ConfigureAwait(false)).Status, Is.EqualTo(HttpStatusCode.OK));
            using var anonymous = new HttpClient { BaseAddress = address };
            using var status = await anonymous.PostAsync("/api/v1/auth/status", null).ConfigureAwait(false);
            Assert.That((bool?)JsonNode.Parse(await status.Content.ReadAsStringAsync().ConfigureAwait(false))?["totpRequired"], Is.False);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// A signin token is given out for the password and a code, and then logs in by itself.
    /// The tray icon and the ServerUtil on the same machine log in with such tokens.
    /// </summary>
    [Test]
    [Category("Integration")]
    public async Task ASigninTokenNeedsTheCodeAndThenLogsIn_Async()
    {
        await WithAuthenticatedServerAsync(async httpClient =>
        {
            var secret = await EnableTotpAsync(httpClient).ConfigureAwait(false);

            using var anonymous = new HttpClient { BaseAddress = httpClient.BaseAddress! };
            using (var wrongCode = await anonymous.PostAsJsonAsync("/api/v1/auth/issuesignintoken", new { password = TotpTestPassword, totpCode = "12345" }, JsonOptions).ConfigureAwait(false))
                Assert.That(wrongCode.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));

            using var issued = await anonymous.PostAsJsonAsync("/api/v1/auth/issuesignintoken", new { password = TotpTestPassword, totpCode = TotpCodeAt(secret, 1) }, JsonOptions).ConfigureAwait(false);
            Assert.That(issued.StatusCode, Is.EqualTo(HttpStatusCode.OK), await issued.Content.ReadAsStringAsync().ConfigureAwait(false));
            var token = (await issued.Content.ReadFromJsonAsync<SigninTokenOutputDto>(JsonOptions).ConfigureAwait(false))!.Token;

            using var signin = await anonymous.PostAsJsonAsync("/api/v1/auth/signin", new { signinToken = token }, JsonOptions).ConfigureAwait(false);
            Assert.That(signin.StatusCode, Is.EqualTo(HttpStatusCode.OK), await signin.Content.ReadAsStringAsync().ConfigureAwait(false));
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// The endpoints that set two-factor authentication up need a login
    /// </summary>
    [Test]
    [Category("Integration")]
    public async Task TheTwoFactorSetupNeedsALogin_Async()
    {
        await WithAuthenticatedServerAsync(async httpClient =>
        {
            using var anonymous = new HttpClient { BaseAddress = httpClient.BaseAddress! };
            using (var status = await anonymous.GetAsync("/api/v1/auth/totp").ConfigureAwait(false))
                Assert.That(status.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            foreach (var path in new[] { "setup", "enable", "disable" })
                using (var response = await anonymous.PostAsJsonAsync($"/api/v1/auth/totp/{path}", new { code = "123456" }, JsonOptions).ConfigureAwait(false))
                    Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), path);
        }).ConfigureAwait(false);
    }
}
