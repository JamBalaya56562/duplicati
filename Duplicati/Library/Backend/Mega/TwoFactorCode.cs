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

using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;

namespace Duplicati.Library.Backend.Mega;

/// <summary>
/// Computes the time-based one-time passwords (RFC 6238) that MEGA uses for two-factor
/// authentication: 6 digits that change every 30 seconds, computed with HMAC-SHA1
/// </summary>
internal static class TwoFactorCode
{
    /// <summary>
    /// The characters of the base32 encoding (RFC 4648)
    /// </summary>
    private const string Base32Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

    /// <summary>
    /// The number of seconds a code is valid
    /// </summary>
    private const int PeriodSeconds = 30;

    /// <summary>
    /// Computes the code for a point in time
    /// </summary>
    /// <param name="base32Key">The shared key, as shown by MEGA when two-factor authentication is set up</param>
    /// <param name="time">The time to get the code for</param>
    /// <returns>The 6 digit code</returns>
    public static string Compute(string base32Key, DateTimeOffset time)
    {
        Span<byte> counter = stackalloc byte[sizeof(long)];
        BinaryPrimitives.WriteInt64BigEndian(counter, time.ToUnixTimeSeconds() / PeriodSeconds);

        // The last 4 bits of the hash select the 31 bits that make up the code (RFC 4226, section 5.3)
        var hash = HMACSHA1.HashData(DecodeBase32(base32Key), counter);
        var number = BinaryPrimitives.ReadInt32BigEndian(hash.AsSpan(hash[^1] & 0xf)) & int.MaxValue;
        return (number % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Decodes a base32 value, in upper or lower case and with or without padding
    /// </summary>
    /// <param name="value">The value to decode</param>
    /// <returns>The decoded bytes</returns>
    private static byte[] DecodeBase32(string value)
    {
        var result = new List<byte>();
        var buffer = 0;
        var bits = 0;
        foreach (var c in value.TrimEnd('='))
        {
            var index = Base32Alphabet.IndexOf(char.ToUpperInvariant(c));
            if (index < 0)
                throw new ArgumentException("The value is not a valid base32 string", nameof(value));

            buffer = (buffer << 5) | index;
            bits += 5;
            if (bits >= 8)
            {
                bits -= 8;
                result.Add((byte)(buffer >> bits));
                buffer &= (1 << bits) - 1;
            }
        }

        return result.Count > 0
            ? result.ToArray()
            : throw new ArgumentException("The value is empty", nameof(value));
    }
}
