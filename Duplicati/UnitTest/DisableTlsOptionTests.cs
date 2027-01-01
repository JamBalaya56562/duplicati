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
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Duplicati.Library.Backend;
using Duplicati.Library.Interface;
using Duplicati.Library.Logging;
using Duplicati.Library.Main;
using Duplicati.Library.Utility.Options;
using NUnit.Framework;

namespace Duplicati.UnitTest;

/// <summary>
/// Tests for <c>--disable-tls</c>, the option that replaces <c>--use-ssl=false</c> as the way
/// to ask for a connection without encryption, and for TLS being what a connection uses
/// when nothing is said (issue #5205). The destinations are checked on
/// the connection they open, as that is where the option has to arrive.
/// </summary>
[TestFixture]
[Category("Backend")]
public class DisableTlsOptionTests : BasicSetupHelper
{
    /// <summary>
    /// The first byte of a TLS connection, the record type of the handshake
    /// </summary>
    private const byte TlsHandshake = 0x16;

    private sealed class LogSink : ILogDestination
    {
        public List<LogEntry> Entries { get; } = [];

        public void WriteMessage(LogEntry entry)
            => Entries.Add(entry);
    }

    private static Dictionary<string, string?> Options(string? useSsl, string? disableTls)
    {
        var options = new Dictionary<string, string?>();
        if (useSsl != null)
            options["use-ssl"] = useSsl;
        if (disableTls != null)
            options["disable-tls"] = disableTls;
        return options;
    }

    private static IBackend CreateBackend(string kind, int port, Dictionary<string, string?> options)
    {
        switch (kind)
        {
            case "webdav":
                return new WEBDAV($"webdav://127.0.0.1:{port}/folder", options);
            case "tahoe":
                return new TahoeBackend($"tahoe://127.0.0.1:{port}/uri/URI:DIR2:abc", options);
            case "s3":
                options["aws-access-key-id"] = "test-access-key";
                options["aws-secret-access-key"] = "test-secret-key";
                options["s3-server-name"] = $"localhost:{port}";
                return new S3("s3://test-bucket/pfx", options);
            case "s3-https-endpoint":
                options["aws-access-key-id"] = "test-access-key";
                options["aws-secret-access-key"] = "test-secret-key";
                options["s3-server-name"] = $"https://localhost:{port}";
                return new S3("s3://test-bucket/pfx", options);
            case "s3-http-endpoint":
                options["aws-access-key-id"] = "test-access-key";
                options["aws-secret-access-key"] = "test-secret-key";
                options["s3-server-name"] = $"http://localhost:{port}";
                return new S3("s3://test-bucket/pfx", options);
            default:
                throw new ArgumentException(kind);
        }
    }

    /// <summary>
    /// Lets the destination list its files against a listener, and returns the first byte
    /// that arrives, which tells a TLS handshake from a plain request
    /// </summary>
    private static async Task<byte> FirstByteSentAsync(string kind, Dictionary<string, string?> options)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        using var backend = CreateBackend(kind, port, options);
        var call = Task.Run(async () =>
        {
            try
            {
                await foreach (var _ in backend.ListAsync(cts.Token))
                {
                }
            }
            catch
            {
                // The listener never answers, so the call always fails
            }
        });

        var buffer = new byte[1];
        using (var client = await listener.AcceptTcpClientAsync(cts.Token))
            Assert.That(await client.GetStream().ReadAsync(buffer, cts.Token), Is.EqualTo(1), "Nothing was sent");

        cts.Cancel();
        await call;
        return buffer[0];
    }

    [Test]
    [TestCase(null, null, true)]
    [TestCase("true", null, true)]
    [TestCase("false", null, false)]
    [TestCase("true", "true", false)]
    [TestCase("true", "false", true)]
    [TestCase("true", "", false)]
    [TestCase(null, "true", false)]
    public void TurningTlsOffWinsOverTurningItOn(string? useSsl, string? disableTls, bool expected)
    {
        Assert.That(SslOptionsHelper.Parse(Options(useSsl, disableTls)).UseSSL, Is.EqualTo(expected));
    }

    [Test]
    [TestCase("webdav")]
    [TestCase("tahoe")]
    [TestCase("s3")]
    [TestCase("s3-https-endpoint")]
    public void TheDestinationDeclaresTheOption(string kind)
    {
        using var backend = CreateBackend(kind, 1, Options(null, null));
        Assert.That(backend.SupportedCommands.Select(x => x.Name), Does.Contain("disable-tls"));
    }

    [Test]
    [TestCase("webdav", null, null, true)]
    [TestCase("webdav", "true", null, true)]
    [TestCase("webdav", "false", null, false)]
    [TestCase("webdav", "true", "true", false)]
    [TestCase("webdav", null, "true", false)]
    [TestCase("tahoe", null, null, true)]
    [TestCase("tahoe", "false", null, false)]
    [TestCase("tahoe", "true", "true", false)]
    [TestCase("tahoe", null, "true", false)]
    [TestCase("s3", null, null, true)]
    [TestCase("s3", "true", null, true)]
    [TestCase("s3", "false", null, false)]
    [TestCase("s3", "true", "true", false)]
    [TestCase("s3", null, "true", false)]
    [TestCase("s3-https-endpoint", null, null, true)]
    [TestCase("s3-https-endpoint", null, "true", false)]
    [TestCase("s3-http-endpoint", null, null, false)]
    [TestCase("s3-http-endpoint", "true", null, true)]
    public async Task TheConnectionIsOpenedWithOrWithoutTls(string kind, string? useSsl, string? disableTls, bool expectTls)
    {
        var first = await FirstByteSentAsync(kind, Options(useSsl, disableTls));

        Assert.That(first == TlsHandshake, Is.EqualTo(expectTls), $"The first byte sent was 0x{first:x2}");
    }

    [Test]
    [TestCase(false, null, false, null, null, null)]
    [TestCase(true, "true", false, null, null, null)]
    [TestCase(true, "false", false, null, null, null)]
    [TestCase(true, "true", true, "true", null, "UseSslAndDisableTls")]
    [TestCase(true, "true", true, "", null, "UseSslAndDisableTls")]
    [TestCase(true, "true", true, "false", null, null)]
    [TestCase(true, "false", true, "true", null, null)]
    [TestCase(false, null, true, "true", null, null)]
    [TestCase(false, null, false, null, "webdavs", "LegacyTlsScheme")]
    [TestCase(false, null, true, "true", "webdavs", "UseSslAndDisableTls")]
    [TestCase(false, null, true, "false", "webdavs", "LegacyTlsScheme")]
    public void TheWarningFollowsHowTheOptionsWereGiven(bool useSslGiven, string? useSsl, bool disableTlsGiven, string? disableTls, string? legacyScheme, string? expectedId)
    {
        var warning = SslOptionsHelper.GetTlsOptionWarning(useSslGiven, useSsl, disableTlsGiven, disableTls, legacyScheme);

        Assert.That(warning?.Id, Is.EqualTo(expectedId));
    }

    [Test]
    public void TheWarningForTheOldSchemeNamesTheNewOne()
    {
        var warning = SslOptionsHelper.GetTlsOptionWarning(false, null, false, null, "webdavs");

        Assert.That(warning!.Message, Does.Contain("webdavs://").And.Contain("webdav://"));
    }

    private async Task<List<string>> WarningsFromAnOperationAsync(string url, string? useSsl, string? disableTls)
    {
        var options = new Dictionary<string, string>(this.TestOptions)
        {
            ["number-of-retries"] = "0"
        };
        if (useSsl != null)
            options["use-ssl"] = useSsl;
        if (disableTls != null)
            options["disable-tls"] = disableTls;

        var logSink = new LogSink();
        using var isolatingScope = Log.StartIsolatingScope(true);
        using var log = Log.StartScope(logSink, LogMessageType.Warning);

        using (var c = new Controller(url, options, null))
        {
            try
            {
                await c.ListRemoteAsync();
            }
            catch
            {
                // Nothing listens on the port; the options are checked before the connection is made
            }
        }

        // The deprecation warning has one id for all options, so the option is kept with it
        return logSink.Entries.Select(x => x.Id == "DeprecatedOption" && (x.Message?.Contains("--use-ssl") ?? false) ? "DeprecatedOption:use-ssl" : x.Id ?? "").ToList();
    }

    private const string S3Url = "s3://test-bucket/pfx?aws-access-key-id=a&aws-secret-access-key=b&s3-server-name=localhost:1";

    [Test]
    [TestCase("webdav://127.0.0.1:1/folder", "true", null, "DeprecatedOption:use-ssl")]
    [TestCase("webdav://127.0.0.1:1/folder", "false", null, "DeprecatedOption:use-ssl")]
    [TestCase("webdav://127.0.0.1:1/folder", "true", "true", "UseSslAndDisableTls")]
    [TestCase("webdavs://127.0.0.1:1/folder", null, null, "LegacyTlsScheme")]
    [TestCase("webdavs://127.0.0.1:1/folder", null, "true", "UseSslAndDisableTls")]
    [TestCase("tahoe://127.0.0.1:1/uri/URI:DIR2:abc", "true", null, "DeprecatedOption:use-ssl")]
    [TestCase(S3Url, "true", null, "DeprecatedOption:use-ssl")]
    [TestCase(S3Url, "false", null, "DeprecatedOption:use-ssl")]
    public async Task AnOperationWarnsAboutTheOldWaysToAskForTls(string url, string? useSsl, string? disableTls, string expectedId)
    {
        var ids = await WarningsFromAnOperationAsync(url, useSsl, disableTls);

        Assert.That(ids.Count(x => x == expectedId), Is.EqualTo(1), string.Join(", ", ids));
    }

    [Test]
    [TestCase("webdav://127.0.0.1:1/folder", null)]
    [TestCase("webdav://127.0.0.1:1/folder", "true")]
    [TestCase("tahoe://127.0.0.1:1/uri/URI:DIR2:abc", null)]
    [TestCase(S3Url, null)]
    [TestCase(S3Url, "true")]
    [TestCase("ftps://127.0.0.1:1/folder", null)]
    public async Task AnOperationSaysNothingWithoutTheOldOptions(string url, string? disableTls)
    {
        var ids = await WarningsFromAnOperationAsync(url, null, disableTls);

        Assert.That(ids, Has.None.EqualTo("DeprecatedOption:use-ssl").And.None.EqualTo("UseSslAndDisableTls").And.None.EqualTo("LegacyTlsScheme")
            .And.None.EqualTo("UnsupportedOption").And.None.EqualTo("DefaultBooleanOption"), string.Join(", ", ids));
    }

    [Test]
    public async Task ADestinationWithoutTheOptionIsNotToldAboutIt()
    {
        // The file destination has neither option, so it only reports them as unsupported
        var ids = await WarningsFromAnOperationAsync("file://" + this.TARGETFOLDER, "false", null);

        Assert.That(ids, Has.None.EqualTo("DeprecatedOption:use-ssl").And.None.EqualTo("LegacyTlsScheme"));
    }
}
