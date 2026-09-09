Title: Use the .NET websocket for the remote control connection

`Websocket.Client` was only used for the connection to the remote server, and brings `System.Reactive` and `Microsoft.IO.RecyclableMemoryStream` (1.4 MB together). Its own reconnect logic has no setting for a delay, so the code had to turn it off and on around it.

A small wrapper around `ClientWebSocket` now runs a single connection, and one loop connects, runs the connection and waits before it connects again. The random delays are the same as before.

Two things are different:

- When the server asks the client to stay disconnected, the client no longer reconnects if it is the server that closes the connection.
- An error from a message of an ended connection does not affect the next connection.

The existing reconnect tests pass unchanged. New tests cover the handshake, a control request, large and split messages, closing, a lost connection and a connect timeout. Not tested against the real console.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
