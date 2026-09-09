# ngclient への依頼: ユーザーのホームを、選んだソースの一覧で名前で見せる（duplicati#8385 の続き）

> 12-19: [duplicati/ngclient#1015](https://github.com/duplicati/ngclient/pull/1015) として出た。マージされたらこのファイルを消す。

## 背景

duplicati#8385（canary 2.4.2.101、12-18 に入った、Fixes duplicati#1739）で、サーバーが LocalSystem（Windows）や root（Linux・macOS）で動くとき、フォルダーツリーの特別なフォルダーに各ユーザーのホームを足した。

- ツリーの項目: 表示名 `Home (alice)`、ID（バックアップに保存される値）`%USER_HOME_alice%`、kind `special:user_home`（`Duplicati/Library/RestAPI/UserHomeFolders.cs`・`SpecialFolders.cs`）。
- systeminfo の `SpecialFolders` にも同じ `{ ID: '%USER_HOME_alice%', Path: 'C:\Users\alice' }` が入る（`SystemInfoProvider.cs` は `SpecialFolders.Nodes` を返す）。だから `resolvedShortcutPath` はもう動くはず（確かめること）。
- 名前に `%` は入らない（サーバーが除く）。名前は Windows ではプロファイルのフォルダー名、Linux は `/etc/passwd` の名前、macOS は `/Users` の下のフォルダー名。

## 今の ngclient で起きること

`projects/ngclient/src/app/backup/source-data/source-data.component.ts`:

- `displayPathParts` は `SHORTCUT_NAMES` と QNAP の `%QNAP_SHARE_…%` しか知らないので、`%USER_HOME_alice%/Documents/` は記号のまま一覧に出る。
- `sourcePathKind` は `special:user_home_alice` を返し、`treeNodeBadgeForKind` で `special`（星）に落ちる。ツリーの方も `special:user_home` は `tree-node-badges.ts` に無いので星になる。

## 作ってほしいもの

1. `displayPathParts`: `%USER_HOME_名前%` を `Home (名前)` と見せる（サーバーのツリーと同じ表示名）。例: `%USER_HOME_alice%/Documents/` → `Home (alice)/Documents`。QNAP と同じ置き方（`USER_HOME_PREFIX`）。
2. `sourcePathKind`: `%USER_HOME_…%` そのものは `special:user_home` を返す（サブフォルダーは今と同じく null）。
3. `tree-node-badges.ts`: `special:user_home` を足す。アイコンは `special:home` と同じ `shicon:user`、ラベルは例えば `` $localize`Home folder of a user` ``（新しい文言は i18n の抽出に入る）。

## 確かめ方

- spec: `source-data.component.spec.ts` の `displayPath` の例（`%QNAP_SHARE_Multimedia%/Photos/` の隣）に `%USER_HOME_alice%/Documents/` → `Home (alice)/Documents` を足す。kind と印、`resolvedShortcutPath`（systeminfo に `%USER_HOME_alice%` がある場合）も。変更を戻すと落ちることを確かめる。
- `file-tree.listing.spec.ts` の `badge('qnap:share')` の隣に `special:user_home`。
- 実機で見るなら: サーバーを LocalSystem か root で動かす必要がある。手元で無理なら spec だけでよい（PR に書く）。

## PR

- 本文に `Part of duplicati/duplicati#1739`（#1739 は #8385 で閉じているので Fixes ではない）と、サーバー側の duplicati/duplicati#8385。
- 古いサーバーではトークンが来ないだけなので、互換の扱いは要らない。
