Title: Enable nullable in the OAuthHelper and Encryption libraries

Part of #5166

Enables nullable reference types in two more libraries, following the plan in #5166, and removes the per-file `#nullable enable` lines that the project setting now covers:

- `Duplicati.Library.OAuthHelper`: the AuthID given to `OAuthHelperHttpClient` can be null, as it already threw `MissingAuthID` then; the stored AuthID is now set after that check. The optional HTTP client and user agent, the cached access token, the `v2_authid` of an OAuth server response and the `Retry-After` header given to `RetryAfterHelper.SetRetryAfter` can be null. The values of `MultipartItem` that are read from its headers can be null.
- `Duplicati.Library.Encryption`: the GPG program path can be null (no GPG found on Windows), and so can the keys after `Dispose`. The argument strings start empty instead of null, which builds the same arguments. `GPGStreamWrapper.Finish` reads the process, copy and error output into locals, as they are set and cleared together.

Two places that could throw a `NullReferenceException` now throw something clearer: a `Process.Start` that returns no process throws "The GPG process was not started" (wrapped in the same GPG error as before), and the version in the user agent of `OAuthHttpClient` is empty if the assembly has none. Nothing else is meant to change.

Both projects build with no warnings, and the solution builds with no new warnings (Box, Dropbox and OneDrive call the two changed signatures). The tests that reach these classes pass locally (113: `EncryptedFieldHelperTests`, `GPGDecryptionPassphraseTests`, `GPGEncryptionTests`, `GPGPassphraseLineEndingTests`, `MicrosoftGraphListTimeoutTests`, `OAuthAuthIdFormTests`, `OAuthServerAllowListTests`, `RetryAfterHelperTests`, `SharePointV2SiteIdTests`, `FolderDeleteBackendTests`, `StalledUploadTests`).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
