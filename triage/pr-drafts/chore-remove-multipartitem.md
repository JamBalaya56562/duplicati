Title: Remove the unused MultipartItem class

Related to #5166

`MultipartItem` in the OAuthHelper library has had no users since the Box backend moved to `HttpClient` in [3fd663e9](https://github.com/duplicati/duplicati/commit/3fd663e923153bee42bde45053cc6a4ccdfe7437) (2025-03). A search of the repository finds no other reference, and the solution builds with no new warnings without it.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
