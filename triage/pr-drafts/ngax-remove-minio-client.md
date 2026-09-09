# Remove the S3 client choice from the old UI

The Minio client was removed from the S3 destination in #8153, so the server always uses the AWS client and only warns when `--s3-client=minio` is set. The old UI still offered "Minio SDK" and wrote `--s3-client` into every S3 destination it saved.

- The "Client library to use" field is gone, and the editor no longer writes `--s3-client`.
- A saved `--s3-client` is still read out of the advanced options and not written back, so saving a destination with `--s3-client=minio` in the old UI also ends its warning.
- The Minio client listed with the v2 API, which the server keeps for `--s3-client=minio`, while the AWS client lists with v1 by default. So for a saved `minio`, the editor adds `--s3-list-api-version=v2` unless a list API version is already set, and the listing does not change.

## Testing

New `ngaxS3Client.spec.ts` (Playwright, against the real server):

- opening a destination saved with `s3-client=minio` and with `s3-client=aws` shows no client field, and saving writes no `s3-client`; `s3-list-api-version=v2` is added for `minio` only;
- a destination saved with `minio` and `s3-list-api-version=v1` keeps `v1`;
- a new S3 destination gets no `s3-client`.

With the old UI of master, all three fail: the client field is there, and `s3-client=minio` is written back. Without the line that adds `v2`, the first fails with `Expected: "v2" Received: null`. With this change, all three pass.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
