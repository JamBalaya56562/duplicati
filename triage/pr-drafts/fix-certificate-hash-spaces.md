Title: Allow spaces between the accepted certificate hashes

With `--accept-specified-ssl-hash="AAAA, BBBB"`, the space was read as a part of the second hash, so that certificate was not accepted. The spaces around a hash are now ignored. This is the same for all backends and report modules that accept hashes.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
