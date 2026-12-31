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
namespace Duplicati.WebserverCore.Dto;

/// <summary>
/// Whether a login with the password also needs a time-based one-time code
/// </summary>
/// <param name="Enabled">True if a code is needed</param>
public sealed record TotpStatusDto(bool Enabled);

/// <summary>
/// The secret of a setup that has been started, to be entered in an authenticator app
/// </summary>
/// <param name="Secret">The secret, in base32</param>
/// <param name="Uri">The secret as an otpauth URI, which authenticator apps read from a QR code</param>
public sealed record TotpSetupOutputDto(string Secret, string Uri);

/// <summary>
/// A time-based one-time code
/// </summary>
/// <param name="Code">The code the authenticator app shows</param>
public sealed record TotpCodeInputDto(string? Code);
