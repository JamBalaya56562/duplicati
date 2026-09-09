Page the root list of a backup when the client asks for it

The restore and delete screens of the new UI first ask `POST /api/v2/backup/list-folder` for the roots of a version, with `Paths: null`. The server returned every root at once, whatever `PageSize` and `Page` said, so a backup with 2,000 separate source folders sent about 566 kB before the first row could be shown.

With `PageRoots: true` and a `PageSize` above zero, the roots now come in pages like the contents of a folder:

- in the order of their full paths, so the pages of one version join up without gaps or repeats
- `PageInfo` gives the requested page, the page size, the number of roots and the number of pages
- a page past the end is empty, with the right totals

Clients that do not ask get what they got before: without `PageRoots`, or with a `PageSize` of 0, all the roots come on one page. Paging by default would cut short clients that leave `PageSize` out, which the server reads as 1000. A server that supports this reports the API extension `v2:backup:list-folder-root-paging`, so the UI can tell it apart from an older one. How the roots are grouped is unchanged.

The server still reads every entry of the version to find the roots, as a root is only known once the entries below it are passed; what gets smaller is the response.

Tested:

- `TheRootsComeInPagesWhenTheClientAsksForIt_Async` backs up 23 roots through a real server and checks the full list without `PageRoots`, `PageSize: 0`, the first, next, last and out-of-range pages, and that the pages together are the full list. It and `SystemInfoReportsTheRootPagingExtension_Async` fail without the change.
- `ListFolderRootPageTests` covers an empty result, the pages in order and a page past the end.
- On an isolated server with 2,000 separate source folders: the first page of 10 is 2,947 bytes instead of 565,907, the 200 pages together equal the full list, and requests without `PageRoots` return the same 565,907 bytes as before the change.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
