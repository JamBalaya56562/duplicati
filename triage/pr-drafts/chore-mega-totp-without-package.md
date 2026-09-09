Title: Compute the MEGA two-factor code without Otp.NET

`Otp.NET` was only used to compute the 6 digit code from the two-factor key of a MEGA account. The code is an HMAC-SHA1 of the time, so .NET has all that is needed.

The new tests use the vectors of RFC 6238 and a code computed with Otp.NET. Not tested against a real MEGA account.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
