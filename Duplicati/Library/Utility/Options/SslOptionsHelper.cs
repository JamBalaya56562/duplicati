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


using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Duplicati.Library.Interface;

namespace Duplicati.Library.Utility.Options;

/// <summary>
/// Helper class for unified use of SSL certificate options
/// </summary>
public static class SslOptionsHelper
{
    /// <summary>
    /// The name of the ssl option without a prefix
    /// </summary>
    public const string UseSSLOption = "use-ssl";
    /// <summary>
    /// The name of the option that turns TLS off, without a prefix
    /// </summary>
    public const string DisableTlsOption = "disable-tls";
    /// <summary>
    /// The name of the accept any ssl certificate option without a prefix
    /// </summary>
    public const string AcceptAnySslCertificateOption = "accept-any-ssl-certificate";
    /// <summary>
    /// The name of the accept specified ssl hash option without a prefix
    /// </summary>
    public const string AcceptSpecifiedSslHashOption = "accept-specified-ssl-hash";

    /// <summary>
    /// The name of the ignore revocation failure option without a prefix
    /// </summary>
    public const string IgnoreRevocationFailureOption = "ignore-revocation-failure";

    /// <summary>
    /// Gets the SSL certificate options for certificate only
    /// </summary>
    /// <param name="prefix">An optional prefix for the options</param>
    /// <returns>The SSL certificate options</returns>
    public static CommandLineArgument[] GetCertOnlyOptions(string? prefix = null) =>
    [
        new CommandLineArgument($"{prefix}{AcceptAnySslCertificateOption}", CommandLineArgument.ArgumentType.Boolean, Strings.SslOptionsHelper.DescriptionAcceptAnyCertificateShort, Strings.SslOptionsHelper.DescriptionAcceptAnyCertificateLong, "false"),
        new CommandLineArgument($"{prefix}{AcceptSpecifiedSslHashOption}", CommandLineArgument.ArgumentType.String, Strings.SslOptionsHelper.DescriptionAcceptHashShort, Strings.SslOptionsHelper.DescriptionAcceptHashLong),
        new CommandLineArgument($"{prefix}{IgnoreRevocationFailureOption}", CommandLineArgument.ArgumentType.Boolean, Strings.SslOptionsHelper.DescriptionIgnoreRevocationFailureShort, Strings.SslOptionsHelper.DescriptionIgnoreRevocationFailureLong, "false")
    ];

    /// <summary>
    /// Gets the SSL certificate options for SSL only
    /// </summary>
    /// <param name="prefix">An optional prefix for the options</param>
    /// <returns>The SSL certificate options</returns>
    public static CommandLineArgument[] GetSslOnlyOption(string? prefix = null) =>
    [
        new CommandLineArgument($"{prefix}{UseSSLOption}", CommandLineArgument.ArgumentType.Boolean, Strings.SslOptionsHelper.DescriptionUseSSLShort, Strings.SslOptionsHelper.DescriptionUseSSLLong, "true", null, null, UseSslDeprecationMessage(prefix)),
        GetDisableTlsOption(prefix)
    ];

    /// <summary>
    /// Gets the option that turns TLS off, for a destination that declares its own option for turning it on
    /// </summary>
    /// <param name="prefix">An optional prefix for the option</param>
    /// <returns>The option that turns TLS off</returns>
    public static CommandLineArgument GetDisableTlsOption(string? prefix) =>
        new CommandLineArgument($"{prefix}{DisableTlsOption}", CommandLineArgument.ArgumentType.Boolean, Strings.SslOptionsHelper.DescriptionDisableTlsShort, Strings.SslOptionsHelper.DescriptionDisableTlsLong($"{prefix}{UseSSLOption}"), "false");

    /// <summary>
    /// The text that tells what to do instead of using the option that used to turn TLS on,
    /// for a destination that declares that option itself
    /// </summary>
    /// <param name="prefix">An optional prefix for the options</param>
    /// <returns>The deprecation message</returns>
    public static string UseSslDeprecationMessage(string? prefix) =>
        Strings.SslOptionsHelper.UseSslDeprecated($"{prefix}{UseSSLOption}", $"{prefix}{DisableTlsOption}");

    /// <summary>
    /// Tells if TLS was turned off with the option for it, which wins over the option that turns TLS on
    /// </summary>
    /// <param name="options">The options to read</param>
    /// <param name="prefix">An optional prefix for the option</param>
    /// <returns><c>true</c> if the connection must not use TLS</returns>
    public static bool IsTlsDisabled(IReadOnlyDictionary<string, string?> options, string? prefix) =>
        Utility.ParseBoolOption(options, $"{prefix}{DisableTlsOption}");

    /// <summary>
    /// Tells if the connection uses TLS. It does unless it was turned off, either with the
    /// option for that or with the older option that used to turn TLS on and is now set to false.
    /// </summary>
    /// <param name="options">The options to read</param>
    /// <param name="prefix">An optional prefix for the options</param>
    /// <returns><c>true</c> if the connection uses TLS</returns>
    public static bool IsTlsEnabled(IReadOnlyDictionary<string, string?> options, string? prefix)
    {
        if (IsTlsDisabled(options, prefix))
            return false;

        return !options.ContainsKey($"{prefix}{UseSSLOption}") || Utility.ParseBoolOption(options, $"{prefix}{UseSSLOption}");
    }

    /// <summary>
    /// A warning about how the two TLS options were given
    /// </summary>
    /// <param name="Id">The id of the log message</param>
    /// <param name="Message">The text for the user</param>
    public sealed record TlsOptionWarning(string Id, string Message);

    /// <summary>
    /// Looks at how the option that turns TLS on and the one that turns it off were given,
    /// and returns the warning the user should get, if any. The values are passed as they
    /// were given, so an option that was not given at all can be told from one that is empty.
    /// </summary>
    /// <param name="useSslGiven">Whether the option that turns TLS on was given</param>
    /// <param name="useSslValue">The value of the option that turns TLS on</param>
    /// <param name="disableTlsGiven">Whether the option that turns TLS off was given</param>
    /// <param name="disableTlsValue">The value of the option that turns TLS off</param>
    /// <param name="legacyScheme">The scheme of the url if it asks for TLS with the old suffix, such as <c>webdavs</c>, otherwise <c>null</c></param>
    /// <returns>The warning, or <c>null</c> if there is nothing to tell</returns>
    public static TlsOptionWarning? GetTlsOptionWarning(bool useSslGiven, string? useSslValue, bool disableTlsGiven, string? disableTlsValue, string? legacyScheme)
    {
        var useSsl = useSslGiven && Utility.ParseBool(useSslValue, true);
        var disableTls = disableTlsGiven && Utility.ParseBool(disableTlsValue, true);

        if ((useSsl || legacyScheme != null) && disableTls)
            return new TlsOptionWarning("UseSslAndDisableTls", Strings.SslOptionsHelper.UseSslAndDisableTlsWarning(UseSSLOption, DisableTlsOption));

        if (legacyScheme != null)
            return new TlsOptionWarning("LegacyTlsScheme", Strings.SslOptionsHelper.LegacyTlsSchemeWarning(legacyScheme, legacyScheme.Substring(0, legacyScheme.Length - 1)));

        // The option that used to turn TLS on is reported where all deprecated options are
        return null;
    }

    /// <summary>
    /// The result of bringing a stored destination to the options that are used now
    /// </summary>
    /// <param name="Url">The url to store</param>
    /// <param name="RemoveUseSslOption">Whether the option that used to turn TLS on is to be removed from the options stored next to the url</param>
    public sealed record LegacyTlsRewrite(string Url, bool RemoveUseSslOption);

    /// <summary>
    /// Brings a destination that was stored while a connection was unencrypted unless TLS was
    /// asked for, to the options that are used now, so that it connects the way it did before.
    /// A destination that asked for TLS, with the option or with a scheme such as <c>webdavs</c>,
    /// loses that spelling. One that did not ask for it gets the option that turns TLS off.
    /// The rest of the url is kept as it was written.
    /// </summary>
    /// <param name="url">The stored url</param>
    /// <param name="options">The options stored next to the url, without the leading dashes; the url wins over them</param>
    /// <param name="hasDisableTls">Tells if the destination with the given scheme has the option that turns TLS off</param>
    /// <returns>What to store, or <c>null</c> if nothing changes</returns>
    public static LegacyTlsRewrite? RewriteLegacyTlsUrl(string url, IReadOnlyDictionary<string, string?> options, Func<string, bool> hasDisableTls)
    {
        var baseScheme = GetSchemeWithDisableTls(url, hasDisableTls);
        if (baseScheme == null)
            return null;

        var ix = url.IndexOf("://", StringComparison.Ordinal);
        var legacyScheme = ix != baseScheme.Length;
        var rest = url.Substring(ix + 3);
        var qix = rest.IndexOf('?');
        var head = qix < 0 ? rest : rest.Substring(0, qix);
        var parameters = qix < 0 ? new List<string>() : rest.Substring(qix + 1).Split('&').ToList();

        static string Key(string parameter) => Uri.UnescapeDataString(parameter.Split('=', 2)[0].Replace('+', ' '));
        static string Value(string parameter) => parameter.Contains('=') ? Uri.UnescapeDataString(parameter.Split('=', 2)[1].Replace('+', ' ')) : "";
        string? FromUrl(string name) => parameters.LastOrDefault(x => string.Equals(Key(x), name, StringComparison.OrdinalIgnoreCase)) is string p ? Value(p) : null;
        string? Given(string name) => FromUrl(name) ?? (options.TryGetValue(name, out var v) ? v ?? "" : null);

        var useSslValue = Given(UseSSLOption);
        var useSsl = legacyScheme || (useSslValue != null && Utility.ParseBool(useSslValue, true));
        var disableTlsValue = Given(DisableTlsOption);
        var disableTls = disableTlsValue != null && Utility.ParseBool(disableTlsValue, true);

        // An S3 endpoint that names a scheme decided before, and still does
        var endpointDecides = !legacyScheme && useSslValue == null
            && string.Equals(baseScheme, "s3", StringComparison.OrdinalIgnoreCase)
            && (Given("s3-server-name") ?? "").Contains("://", StringComparison.Ordinal);

        parameters.RemoveAll(x => string.Equals(Key(x), UseSSLOption, StringComparison.OrdinalIgnoreCase));

        if (!useSsl && !disableTls && !endpointDecides)
        {
            parameters.RemoveAll(x => string.Equals(Key(x), DisableTlsOption, StringComparison.OrdinalIgnoreCase));
            parameters.Add($"{DisableTlsOption}=true");
        }

        parameters.RemoveAll(string.IsNullOrEmpty);
        var newUrl = baseScheme + "://" + head + (parameters.Count == 0 ? "" : "?" + string.Join("&", parameters));
        var removeOption = options.ContainsKey(UseSSLOption);

        return newUrl == url && !removeOption ? null : new LegacyTlsRewrite(newUrl, removeOption);
    }

    /// <summary>
    /// Gets the scheme of the destination that a url is for, if that destination has the option
    /// that turns TLS off. A scheme such as <c>webdavs</c> gives <c>webdav</c>: the suffix was the
    /// short way to ask for TLS, and the loader still reads it that way.
    /// </summary>
    /// <param name="url">The url</param>
    /// <param name="hasDisableTls">Tells if the destination with the given scheme has the option that turns TLS off</param>
    /// <returns>The scheme, or <c>null</c> if the url is for a destination without the option</returns>
    public static string? GetSchemeWithDisableTls(string url, Func<string, bool> hasDisableTls)
    {
        var ix = url.IndexOf("://", StringComparison.Ordinal);
        if (ix <= 0)
            return null;

        var scheme = url.Substring(0, ix);
        if (hasDisableTls(scheme))
            return scheme;

        if (scheme.Length < 2 || !scheme.EndsWith("s", StringComparison.OrdinalIgnoreCase))
            return null;

        var shorter = scheme.Substring(0, scheme.Length - 1);
        return hasDisableTls(shorter) ? shorter : null;
    }

    /// <summary>
    /// Gets the SSL certificate options
    /// </summary>
    /// <param name="prefix">An optional prefix for the options</param>
    /// <returns>The SSL certificate options</returns>
    public static CommandLineArgument[] GetOptions(string? prefix = null) =>
    [
        .. GetSslOnlyOption(prefix),
        .. GetCertOnlyOptions(prefix)
    ];

    /// <summary>
    /// Parses the SSL certificate options from a dictionary
    /// </summary>
    /// <param name="options">The dictionary to parse</param>
    /// <param name="prefix">An optional prefix for the options</param>
    /// <returns>The parsed SSL certificate options</returns>
    public static SslCertificateOptions Parse(IReadOnlyDictionary<string, string?> options, string? prefix = null)
    {
        var acceptSpecificCertificatesString = options.TryGetValue($"{prefix}{AcceptSpecifiedSslHashOption}", out var value) ? value : null;
        return new SslCertificateOptions(
            IsTlsEnabled(options, prefix),
            Utility.ParseBoolOption(options, $"{prefix}{AcceptAnySslCertificateOption}"),
            string.IsNullOrWhiteSpace(acceptSpecificCertificatesString) ? Array.Empty<string>() : acceptSpecificCertificatesString.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries),
            Utility.ParseBoolOption(options, $"{prefix}{IgnoreRevocationFailureOption}")
        );
    }

    /// <summary>
    /// Structure to hold the SSL certificate options
    /// </summary>
    /// <param name="UseSSL">Flag to indicate if SSL is used</param>
    /// <param name="AcceptAllCertificates">Flag to accept all certificates</param>
    /// <param name="AcceptSpecificCertificateHashes">Array of specific certificate hashes to accept</param>
    /// <param name="IgnoreRevocationFailure">Flag to ignore certificate revocation check failures</param>
    public sealed record SslCertificateOptions(bool UseSSL, bool AcceptAllCertificates, string[] AcceptSpecificCertificateHashes, bool IgnoreRevocationFailure)
    {
        /// <summary>
        /// Creates a handler with the SSL certificate options
        /// </summary>
        /// <returns>The created handler</returns>
        public HttpClientHandler CreateHandler()
        {
            var handler = new HttpClientHandler();
            return ConfigureHandler(handler);
        }

        /// <summary>
        /// Configures an existing handler with the SSL certificate options
        /// </summary>
        /// <param name="handler">The handler to configure</param>
        /// <returns>The configured handler</returns>
        public HttpClientHandler ConfigureHandler(HttpClientHandler handler)
        {
            HttpClientHelper.ConfigureHandlerCertificateValidator(handler, AcceptAllCertificates, AcceptSpecificCertificateHashes, IgnoreRevocationFailure);
            return handler;
        }
    }
}
