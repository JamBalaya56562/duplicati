Title: Call the HashiCorp Vault API directly instead of through VaultSharp

The secret provider makes four kinds of requests: the AppRole login, and reading, checking and writing a secret. A small client on `HttpClient` now makes them, so the `VaultSharp` package (0.7 MB) is gone.

The requests were compared before and after with a local server. They are the same, except that the body is sent as `application/json` instead of `text/plain`. An error now has the status code in its message.

`namespace`, `vaultservicetimeout` and `usevaulttokenheaderinsteadofauthorizationheader` could already be set in the url, but were missing in the list of options. They still work, and are now listed.

Tested with Vault 1.17, with a token and with AppRole. Namespaces need Vault Enterprise, so only the header was checked.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
