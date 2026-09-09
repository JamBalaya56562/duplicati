# ngclient への依頼: 保存先の一覧に Yandex Disk（WebDAV のプリセット）を足す（duplicati#1918）

## 背景

duplicati#1918（2016 年から開いている要望）は、Yandex Disk を保存先の一覧に足してほしいというもの。Yandex Disk は WebDAV で使え、Duplicati の WebDAV のバックエンドで動いた報告がある（2017 年のコメント、`Duplicati/UnitTest/WebDavListNameTests.cs` に `webdav.yandex.ru` の応答のテストもある）。サーバー側の変更は要らない。

Yandex の公式のヘルプ（https://yandex.com/support/disk/webdav 、https://www.yandex.com/support/id/en/authorization/app-passwords ）による接続のしかた:

- サーバー `https://webdav.yandex.ru`、ポート 443、SSL/TLS が必須。
- ユーザー名は Yandex のユーザー名。パスワードは Yandex ID で種類「WebDAV」として作る「アプリのパスワード」。アカウントのパスワードやメール用のアプリのパスワードでは入れない。
- ロシア語の開発者向けページ（https://yandex.ru/dev/disk/doc/ru/concepts/quickstart ）には「WebDAV は Yandex 360 の契約者だけ」とある（英語のヘルプには無い。確かめていない）。
- 2022 年のコメントによると、2019-10 から Yandex は WebDAV の速度を絞っている。

公式の REST API（OAuth だけ）は、Duplicati のチームが OAuth のアプリを登録する必要があるので、この依頼には入れない。

## 作ってほしいもの

`projects/ngclient/src/app/backup/destination/destination.config.ts` の Nextcloud / ownCloud（`key: 'webdav'`、`customKey: NEXTCLOUD_KEY`）と同じ形で、WebDAV のプリセットを 1 つ足す。

1. 一覧の項目: 表示名 `Yandex Disk`、説明は例えば「Store backups in Yandex Disk using WebDAV.」、`searchTerms` に `yandex`。アイコンは WebDAV のもの（Yandex のロゴは使わない）。`backupDestinationOnly` は Nextcloud に合わせる。
2. 入力欄: フォルダー、ユーザー名（必須）、パスワード（必須。説明に「Yandex ID で種類 WebDAV のアプリのパスワードを作って使う」）。サーバーとポートと SSL は見せずに固定する。
3. 作る URL: `webdav://webdav.yandex.ru/<フォルダー>?use-ssl=true&auth-username=…&auth-password=…`（フォルダーのエンコードは Nextcloud の `encodePathPreservingSlashes` と同じ）。
4. 読み戻し（`mapper.from`）: ホストが `webdav.yandex.ru`（大文字小文字は無視、`webdav.yandex.com` も）の `webdav://` の URL は、このプリセットとして開く。それ以外の WebDAV の URL は今までどおり WebDAV として開く（既存の保存先の見え方を変えない）。入力途中の下書き（Nextcloud の `nextcloud-…` の扱い）が要るかは、Nextcloud を見て決める。
5. 新しい文言は i18n の抽出に入る。

## 確かめ方

- `destination.nextcloud-mapper.spec.ts` を手本に、Yandex の mapper の spec を作る: フォルダーあり・なし・空白や日本語の名前で `to` と `from` が往復すること、`use-ssl=true` が付くこと、Yandex 以外の WebDAV の URL は WebDAV のまま開くこと。変更を戻すと落ちることを確かめる。
- `destination.config-lookup.spec.ts` の検索（`yandex`）も。
- 実際の Yandex アカウントは無いので、接続は確かめられない。PR に「Yandex での接続は試していない」と書く。

## PR

- 本文に `Fixes duplicati/duplicati#1918`。
- 確かめたことと、確かめていないこと（実アカウント、Yandex 360 の契約の要否）を分けて書く。

## 結果

ngclient#1016（`codex/yandex-disk-destination`）になった（12-19）。unit-tests が赤で、原因は `core/states/destinationconfig.state.spec.ts` の 2 件（WebDAV 系の選択肢の一覧を完全一致で見ている）。期待値に yandex を足す修正が amend された（613f7a85）。unit-tests は緑（12-19）。
