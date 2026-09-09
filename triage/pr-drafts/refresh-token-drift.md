## Summary
For #5508, which is closed.

A browser can send a refresh, miss the answer (for example when the computer goes to sleep) and send the same refresh token again. The server accepts a token one step behind for a short while instead of logging the user out, and still treats a token two steps behind as re-used. No test covered this. This PR only adds a test.

## Testing
- New test `ServerApiIntegrationTests.ARefreshTokenOneStepBehindIsAccepted_Async`. It logs in with a real server and refreshes three times with the same cookie: the first and second refresh are accepted, the third gets 401. With the allowance for a token one step behind set to zero, the second refresh is rejected and the test fails. On master it passes.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
