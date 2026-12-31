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
using Duplicati.Library.Utility;
using Duplicati.WebserverCore.Services;
using NUnit.Framework;

namespace Duplicati.UnitTest;

/// <summary>
/// The codes a login with two-factor authentication accepts
/// </summary>
[TestFixture]
[Category("Server")]
public class TotpServiceTests
{
    /// <summary>
    /// The key of the test vectors in RFC 6238, the ASCII text 12345678901234567890 in base32
    /// </summary>
    private const string RfcKey = "GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ";

    /// <summary>
    /// The last 6 digits of the RFC 6238 test vector for the time 59, which is in step 1
    /// </summary>
    private const string CodeOfStep1 = "287082";

    [Test]
    [TestCase(30L, TestName = "AtTheStartOfItsStep")]
    [TestCase(59L, TestName = "AtTheEndOfItsStep")]
    [TestCase(0L, TestName = "OneStepEarly")]
    [TestCase(89L, TestName = "OneStepLate")]
    public void ACodeIsAcceptedInItsStepAndTheStepsNextToIt(long unixTime)
        => Assert.That(TotpService.FindStep(RfcKey, CodeOfStep1, DateTimeOffset.FromUnixTimeSeconds(unixTime)), Is.EqualTo(1));

    [Test]
    [TestCase(90L, TestName = "TwoStepsLate")]
    [TestCase(1111111109L, TestName = "LongAfter")]
    public void ACodeIsNotAcceptedFurtherAway(long unixTime)
        => Assert.That(TotpService.FindStep(RfcKey, CodeOfStep1, DateTimeOffset.FromUnixTimeSeconds(unixTime)), Is.Null);

    [Test]
    [TestCase(null)]
    [TestCase("")]
    [TestCase("28708")]
    [TestCase("2870820")]
    [TestCase("28708a")]
    [TestCase("２８７０８２", TestName = "FullWidthDigits")]
    public void WhatIsNotSixDigitsIsNotACode(string? code)
        => Assert.That(TotpService.FindStep(RfcKey, code, DateTimeOffset.FromUnixTimeSeconds(59)), Is.Null);

    [Test]
    public void SpacesInACodeAreIgnored()
        => Assert.That(TotpService.FindStep(RfcKey, " 287 082 ", DateTimeOffset.FromUnixTimeSeconds(59)), Is.EqualTo(1));

    [Test]
    public void ANewSecretIsTheBase32OfTwentyRandomBytes()
    {
        var secret = Totp.CreateSecret();
        Assert.That(secret, Has.Length.EqualTo(32).And.Match("^[A-Z2-7]+$"));
        Assert.That(Totp.DecodeSecret(secret), Has.Length.EqualTo(20));
        Assert.That(Totp.CreateSecret(), Is.Not.EqualTo(secret));
    }

    [Test]
    [TestCase(1)]
    [TestCase(5)]
    [TestCase(19)]
    [TestCase(20)]
    public void AnEncodedKeyDecodesToItself(int length)
    {
        var key = new byte[length];
        for (var i = 0; i < length; i++)
            key[i] = (byte)(i * 37 + 11);

        Assert.That(Totp.DecodeSecret(Totp.EncodeSecret(key)), Is.EqualTo(key));
    }

    [Test]
    public void TheRfcKeyEncodesToItsBase32()
        => Assert.That(Totp.EncodeSecret("12345678901234567890"u8), Is.EqualTo(RfcKey));
}
