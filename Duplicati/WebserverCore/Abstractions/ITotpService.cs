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
namespace Duplicati.WebserverCore.Abstractions;

/// <summary>
/// The secret of a setup that has been started
/// </summary>
/// <param name="Secret">The secret, in base32</param>
/// <param name="Uri">The secret as an otpauth URI</param>
public sealed record TotpSetup(string Secret, string Uri);

/// <summary>
/// The time-based one-time codes (RFC 6238) that a login with the password can be made to need
/// </summary>
public interface ITotpService
{
    /// <summary>
    /// Gets a value indicating whether a login with the password needs a code
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// Checks a code against the stored secret. A code is accepted once.
    /// </summary>
    /// <param name="code">The code to check</param>
    /// <returns><c>true</c> if the code is the one for the current time, or for the step before or after it</returns>
    bool VerifyCode(string? code);

    /// <summary>
    /// Makes a new secret and keeps it until the setup is completed. Nothing is stored yet.
    /// </summary>
    /// <returns>The secret to enter in the authenticator app</returns>
    TotpSetup BeginSetup();

    /// <summary>
    /// Stores the secret of the started setup, if the code shows that the authenticator app has it
    /// </summary>
    /// <param name="code">A code from the authenticator app</param>
    /// <returns><c>true</c> if the secret was stored</returns>
    bool CompleteSetup(string? code);

    /// <summary>
    /// Removes the stored secret, so a login needs the password only
    /// </summary>
    void Disable();
}
