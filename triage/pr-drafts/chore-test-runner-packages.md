# Update the test runner packages

Updates the packages that run the unit tests. The tests themselves need no change.

- Microsoft.NET.Test.Sdk 17.14.2 -> 18.13.0. Versions 18.11.1 and later carry the fix for CVE-2026-105544.
- NUnit3TestAdapter 5.2.0 -> 6.4.0. With it, `dotnet test --list-tests` follows `--filter`.
- coverlet.collector 6.0.4 -> 10.1.1. The coverage file is still written.

NUnit 5, Testcontainers 4 and the test packages of `LiveTests` are left for separate PRs, as they need code changes.

Tested on Windows with the filter from `tests.yml`, against the same build with the current packages: the same 40 tests (`FullyQualifiedName~DeleteTests`) passed with both, and the build shows the same warnings.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
