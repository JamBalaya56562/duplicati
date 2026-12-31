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
using System.Security.Cryptography;
using System.Text;
using Duplicati.Library.Utility;
using Duplicati.Server.Database;
using Duplicati.WebserverCore.Abstractions;

namespace Duplicati.WebserverCore.Services;

/// <summary>
/// Checks time-based one-time codes against the secret in the server settings.
/// The started setup and the last used code are kept in memory, so they are lost when the server restarts.
/// </summary>
/// <param name="connection">The server database</param>
public class TotpService(Connection connection) : ITotpService
{
    /// <summary>
    /// The number of steps before and after the current one whose code is accepted, for a clock that is off
    /// </summary>
    internal const int AcceptedDrift = 1;

    /// <summary>
    /// The time a started setup can be completed
    /// </summary>
    private static readonly TimeSpan SetupLifetime = TimeSpan.FromMinutes(10);

    /// <summary>
    /// The lock guarding the started setup and the last used step
    /// </summary>
    private readonly object _lock = new();

    /// <summary>
    /// The secret of the started setup
    /// </summary>
    private string? _pendingSecret;

    /// <summary>
    /// The time the started setup can no longer be completed
    /// </summary>
    private DateTimeOffset _pendingExpires;

    /// <summary>
    /// The step of the last accepted code. That code and older ones are not accepted again,
    /// so a code that was seen on its way cannot be used once more.
    /// </summary>
    private long _lastUsedStep = long.MinValue;

    /// <inheritdoc/>
    public bool IsEnabled => !string.IsNullOrWhiteSpace(connection.ApplicationSettings.TotpSecret);

    /// <inheritdoc/>
    public bool VerifyCode(string? code)
    {
        var secret = connection.ApplicationSettings.TotpSecret;
        if (string.IsNullOrWhiteSpace(secret))
            return false;

        lock (_lock)
        {
            var step = FindStep(secret, code, DateTimeOffset.UtcNow);
            if (step == null || step.Value <= _lastUsedStep)
                return false;

            _lastUsedStep = step.Value;
            return true;
        }
    }

    /// <inheritdoc/>
    public TotpSetup BeginSetup()
    {
        var secret = Totp.CreateSecret();
        lock (_lock)
        {
            _pendingSecret = secret;
            _pendingExpires = DateTimeOffset.UtcNow + SetupLifetime;
        }

        // The label is what the authenticator app shows for the entry
        var label = Uri.EscapeDataString($"Duplicati:{Environment.MachineName}");
        return new TotpSetup(secret, $"otpauth://totp/{label}?secret={secret}&issuer=Duplicati");
    }

    /// <inheritdoc/>
    public bool CompleteSetup(string? code)
    {
        lock (_lock)
        {
            var now = DateTimeOffset.UtcNow;
            if (_pendingSecret == null || now > _pendingExpires)
                return false;

            var step = FindStep(_pendingSecret, code, now);
            if (step == null)
                return false;

            connection.ApplicationSettings.TotpSecret = _pendingSecret;
            _pendingSecret = null;
            // The code that completed the setup does not also log in
            _lastUsedStep = step.Value;
            return true;
        }
    }

    /// <inheritdoc/>
    public void Disable()
    {
        lock (_lock)
        {
            connection.ApplicationSettings.TotpSecret = null;
            _pendingSecret = null;
            _lastUsedStep = long.MinValue;
        }
    }

    /// <summary>
    /// Finds the time step a code belongs to
    /// </summary>
    /// <param name="secret">The base32 secret</param>
    /// <param name="code">The code to look for; spaces in it are ignored</param>
    /// <param name="now">The current time</param>
    /// <returns>The step, or <c>null</c> if the code is not the one of the current step or of an accepted step around it</returns>
    internal static long? FindStep(string secret, string? code, DateTimeOffset now)
    {
        var digits = (code ?? "").Replace(" ", "");
        if (digits.Length != Totp.Digits || !digits.All(char.IsAsciiDigit))
            return null;

        var given = Encoding.ASCII.GetBytes(digits);
        var current = now.ToUnixTimeSeconds() / Totp.StepSeconds;
        long? found = null;
        // Every step is compared, so the time taken does not tell which one matched
        for (var step = current - AcceptedDrift; step <= current + AcceptedDrift; step++)
        {
            var expected = Encoding.ASCII.GetBytes(Totp.Compute(secret, DateTimeOffset.FromUnixTimeSeconds(step * Totp.StepSeconds)));
            if (CryptographicOperations.FixedTimeEquals(expected, given))
                found ??= step;
        }

        return found;
    }
}
