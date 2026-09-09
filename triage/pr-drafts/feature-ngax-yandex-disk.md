# Add a Yandex Disk destination to the old UI

Part of #1918

The old UI gets a Yandex Disk choice in the destination list, next to Nextcloud / ownCloud. It is the WebDAV backend on `webdav.yandex.ru`, so the form only asks for the username, the app password and the folder, and builds `webdav://webdav.yandex.ru/<folder>?...&use-ssl=true`. SSL is always on, because Yandex Disk only accepts it. A stored WebDAV url on `webdav.yandex.ru` or `webdav.yandex.com` opens in this form.

The new UI gets the same choice in duplicati/ngclient#1016.

## Testing

- `playwright-tests/ngaxYandexDisk.spec.ts`: building the url from the form, opening stored urls (also `webdavs://` on the `.com` host in another case), and keeping a look-alike host in the WebDAV form. With the host check removed, the test that opens stored urls fails.
- `playwright-tests/ngaxNextcloud.spec.ts` still passes.
- Not tested with a real Yandex account. Yandex documents a WebDAV app password and a Yandex 360 plan: https://www.yandex.com/support/yandex-360/customers/disk/web/en/webdav

🤖 Generated with [Claude Code](https://claude.com/claude-code)
