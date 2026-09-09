# 待っているもの（ブランチ以外）

ほかの人の返事・マージ・リリースを待っているものと、リリースされて手を付けられるものだけを書く。片付いたら行を消す。
PR・Issue・フォーラムの最後の投稿の状態は 12-27 に確かめた。ブランチと自分の PR は `BRANCHES.md`。close を提案して返事を待つ古い要望は `ISSUES.md` の表。

## 出ている版（12-27）

| 版 | タグ | 中身 |
|---|---|---|
| canary 2.4.2.102（12-26） | `v2.4.2.102_canary_2026-12-26` | 今の master（590079a1）と同じ。同梱の ngclient は 0.0.260（ngclient#1027 まで。#1028〜#1030 は入っていない） |
| beta 2.4.2.1（12-16） | `v2.4.2.1_beta_2026-12-16` | canary 2.4.2.100（12-12）の中身（master 0507ae11）に、#8127・#8243・#8244・#8303・#8307・#8341・#8342 を足したもの。TarGzip・TarZstd は無効 |
| stable 2.4.1.2（11-30） | `v2.4.1.2_stable_2026-11-30` | 2.4.1.1 に #7969・#8094・#8011 を足したもの |

- canary 2.4.1.104 は 11-28 と 12-05 の 2 つがある。書くときは日付を添える。
- 「直った」の知らせは、canary か stable のタグにその修正が入ってから出す（中身で確かめる）。beta だけでは知らせない（利用者の判断 12-06）。documentation には beta も書く（同日）。

## ほかの人の PR（レビュー済み）

| PR | 待っているもの |
|---|---|
| [#8559](https://github.com/duplicati/duplicati/pull/8559#pullrequestreview-6506155895) ユーザー名なしのパスワードの URL | 作者の修正 → 再レビュー。`QuerystringMasking` の `Mask` と `Remove` が `ssh://:pw@host` のパスワードを隠さない（**検証済み**） |
| [#8614](https://github.com/duplicati/duplicati/pull/8614#pullrequestreview-6514871733) `--dbpath` を付けた削除 | 作者の修正 → 再レビュー。保存済みのパスと同じ `--dbpath` だと、まだデータベースが動く |
| [#8618](https://github.com/duplicati/duplicati/pull/8618#pullrequestreview-6514872900) FTP のパスの記号 | 作者の修正 → 再レビュー。`FtpConfig` に `SanitizeUrlEncoding = false` も要る |
| [#8492](https://github.com/duplicati/duplicati/pull/8492#issuecomment-8084105148) 区画の表が無いディスク | 作者の修正 → 再レビュー（メンテナーからの依頼）。12-26 に作者へ呼びかけた |
| [#8563](https://github.com/duplicati/duplicati/pull/8563)・[#8581](https://github.com/duplicati/duplicati/pull/8581)・[#8583](https://github.com/duplicati/duplicati/pull/8583)・[#8589](https://github.com/duplicati/duplicati/pull/8589)・[#8608](https://github.com/duplicati/duplicati/pull/8608) | マージ。承認済み |
| [#8584](https://github.com/duplicati/duplicati/pull/8584)・[#8585](https://github.com/duplicati/duplicati/pull/8585)・[#8587](https://github.com/duplicati/duplicati/pull/8587)・[#8588](https://github.com/duplicati/duplicati/pull/8588)、#8595〜#8625 の残り 28 本 | マージ。「問題なし」とコメント済み。#8606 と #8609 は互いに衝突する（両方に書いた） |

マージされたら手を付けるもの（理由は `BRANCHES.md`）: #8563 と #8583 → `chore/nunit-5`、#8587 → `fix/restore-all-files-unique-legacy`、#8617 → `fix/local-secret-providers`。

## 返事を待っている Issue・スレッド

| 相手 | 何を待っているか |
|---|---|
| [#8518](https://github.com/duplicati/duplicati/issues/8518#issuecomment-8097138082) WebDAV の URL の余分な `/` | 報告者が canary 2.4.2.102 を HiDrive で試した結果（理由: HiDrive ではこちらで試せない） |
| [#8395](https://github.com/duplicati/duplicati/issues/8395#issuecomment-8097144513) 1&1 の WebDAV で 2 回目の同期が 405 | 報告者が canary 2.4.2.102 で試した結果（理由: 1&1 のサーバーではこちらで試せない） |
| [#8514](https://github.com/duplicati/duplicati/issues/8514#issuecomment-8094919320) Hyper-V の変更ブロックの追跡（RCT） | 試すブランチができた知らせ。実装は提案者に任せ、テストを手伝うと書いた。ファイル全体のハッシュの扱いはメンテナーの返事待ちなので、こちらからは決めない。この PC で変更範囲が返るかは**未検証**（理由: 仮想マシンを作る前に利用者に確かめる） |
| [#8542](https://github.com/duplicati/duplicati/issues/8542#issuecomment-8058000051) 2.4 に上げたら PST を取れない（閉じた） | 報告者の返事。データベースのパス・保存先・バックアップ元の直し方を案内した。スタートメニューの項目に `--no-hosted-server` が付いていなかった理由は不明 |
| [#8436](https://github.com/duplicati/duplicati/issues/8436#issuecomment-7877175322) バックアップ後のテストが、変わっていないファイルを `Modified` と報告 | 報告者のメモリテストの結果（本人が RAM の故障を疑っている）。こちらから返事は要らない |
| [#8247](https://github.com/duplicati/duplicati/issues/8247#issuecomment-7623908025) Drime の重複ファイル | 再実行の結果。Duplicati は同じ名前を 2 回送っていない（**検証済み**、一時テスト）ので、Drime 側で 2 つになったと見ている（**推測**）。また起きて、ログで送信が 1 回だけなら、Drime に報告するか、アップロード後に複製を消す処理を検討する |
| [#6209](https://github.com/duplicati/duplicati/issues/6209#issuecomment-7861095273) WebDAV で 504 | 報告者の返事。手前のプロキシのタイムアウトと説明し、WebDAV のソフトを尋ねた |
| [#8261](https://github.com/duplicati/duplicati/issues/8261#issuecomment-7728263443) Apprise の通知 | 要望者の返事。ntfy へは今の機能で送れると答えた（`ISSUES.md`） |
| [#2049](https://github.com/duplicati/duplicati/issues/2049#issuecomment-7861455067)・[#2149](https://github.com/duplicati/duplicati/issues/2149#issuecomment-7868888892)・[#2229](https://github.com/duplicati/duplicati/issues/2229#issuecomment-7869462195) | close。根拠を付けて提案した（12-19〜20）。#2149 の注意: 新しい OAuth サーバーの AuthID は、`--oauth-url` を付けないと「No such key」になる |
| [#8420](https://github.com/duplicati/duplicati/issues/8420) ディスクイメージの復元テスト | close。提案者が「閉じてよい」と書いた |
| フォーラム [23119](https://forum.duplicati.com/t/23119/3) 英語とドイツ語が混ざる | 報告者の返事。毎回起きるのは、Firefox が終了時にサイトのデータを消す設定のため（**推測**）。違えば調べ直す |
| フォーラム [23094](https://forum.duplicati.com/t/23094/2) `ADDLOCAL=ALL` の MSI が巻き戻る | 報告者の `installer.log`。来たら読み、MSI の不具合なら直す |
| フォーラム [22649](https://forum.duplicati.com/t/22649/42) Jottacloud の 429 | 報告者の比較の結果 |
| フォーラム [22797](https://forum.duplicati.com/t/22797/4) 2.4.0.1 に上げた感想 | 報告者の返事。提案 #1（クラッシュのダイアログの文字のコピー）は手を付けていない |

まだ返信していないもの: フォーラム [22646](https://forum.duplicati.com/t/22646/15)（12-26、stable 2.4.1.2 の Linux でメモリとスワップが増えたまま）。終わった操作のメモリを放す #8035 は beta 2.4.2.1 から入っていて、同じ症状の #8372 はそれで直った。返信は利用者の承認を取る。

## `Fixes` を付け忘れない（利用者の指示 12-26）

**左の Issue の最後の PR には、必ず `Fixes` を書く**（ほかのリポジトリでは `Fixes duplicati/duplicati#N`）。画面の PR を ngclient と ngax の組で出すときは、**いつも ngclient の方に `Fixes`** を書く（理由: 「後の方に書く」と決めると忘れる）。canary が出たら、まずこの表を見る。

| Issue | `Fixes` を書く PR | 状態 |
|---|---|---|
| #8308 IMAP・CalDAV・CardDAV | [documentation#80](https://github.com/duplicati/documentation/pull/80) | マージ待ち（`Fixes` 付き） |
| #5482 従量制の回線 | [documentation#81](https://github.com/duplicati/documentation/pull/81) | マージ待ち（`Fixes` 付き） |
| #2346 失敗したファイルの記録 | [documentation#82](https://github.com/duplicati/documentation/pull/82) | マージ待ち（`Fixes` 付き） |
| #2991 パスワードの変更 | [documentation#79](https://github.com/duplicati/documentation/pull/79) | マージ待ち（`Fixes` 付き） |
| #5166 nullable | `chore/nullable-unittest`（下書きに記入済み） | `chore/nullable-main` のマージのあと |
| #2885 設定の取り込み | ngclient の `feature/import-keep-database`（下書きに記入済み） | 本体の同じ名前の枝のマージのあと |
| #2901 権限を絞ったログイン | ngclient の `feature/restricted-login`（下書きに記入済み） | 本体の同じ名前の枝のマージのあと |

まだ決められないもの: #479（RAID 5 の画面と文書が揃ってから、閉じるかを kenkendk に任せる）、#2816（文書で足りるかは kenkendk の判断）、#7627（`ISSUES.md`）。

## documentation

版の書き方は「From canary 2.4.1.104 (2026-12-05) and beta 2.4.2.0」（利用者の判断 12-06「beta を残す」）。

- 開いている PR（6 本）: 上の表の #79〜#82 と、[#78](https://github.com/duplicati/documentation/pull/78)（サービスへの移行の手順）、[#83](https://github.com/duplicati/documentation/pull/83)（`cmdline://` のページの版）。
- 今書けるもの（canary 2.4.2.102 に入った。まだ書いていない）:
  - 帯域: スケジュールのページの「制限は実行中の各タスクに別々に掛かる」は、2.4.2.102 からは誤り。#8400 で、サーバーの制限を実行中のタスクで分け合うようになった。
  - グループの予定（#8428・#8458・#8463、ngclient#1021）。
  - `--notify-when-no-backup-for`（#8537）。
  - PostgreSQL のページ: Docker のイメージにクライアント 14〜19 が入っている（32 ビットの ARM は 17 だけ、#8525）。
  - RAID 5（#8538）と、RAID 0 の画面（#8402、ngclient#1013）。
- 次の canary を待つ枝: `docs/mysql-source`（ef34b66a）と `docs/restore-to-storage`（ef36503e）。ngclient#1029・#1030 を同梱した canary が出たら、版 `X.X.X.X` を埋めて出す。後者では、WebDAV のページの「They are not written back to the server」の段落も新しい節へのリンクに直す（documentation#80 のマージ後）。

## リリースに合わせて出す知らせ（文面は利用者の承認を取る）

- 今出せる: #2775（閉じた Issue）。12-18 の知らせで「帯域はまだ分け合わない」と書いた #8400 が、canary 2.4.2.102 に入った。
- 次の canary: #7206（保存先へ直接の復元）。画面の ngclient#1030 が同梱されたら（理由: 報告者が知らせてほしいと書いた）。
- 次の stable:
  - #8326（MSI の無人アップグレードでサービスが消える）: #8341 が入ったら。
  - フォーラム [23113](https://forum.duplicati.com/t/23113/3)（必須スクリプトのメールと出力）: #7583 と #8517。
  - フォーラム [23072](https://forum.duplicati.com/t/23072/6)（2 つ目の宛先が消せない）: ngclient#954。
  - フォーラム [22865](https://forum.duplicati.com/t/22865/5)・[23089](https://forum.duplicati.com/t/23089/2)（OneDrive の `#`・`+` を含む名前）: #7204。
  - フォーラム [23192](https://forum.duplicati.com/t/23192/10)（Docker と OneDrive で遅い。kenkendk が対応中）: 索引（beta 2.4.2.1）と #8528（canary 2.4.2.102）が入ったら、止めている検査を元に戻せる。
  - フォーラム [23066](https://forum.duplicati.com/t/23066/3)（MSI が `preload.json` を消す）: #8127。
- 次の stable で中身を確かめる: `--snapshot-provider` の既定（Native）と help が合っているか（b8ff2066）。

## 利用者の操作が要る確認

- 復元したディスクからの OS の起動: 起動できる OS の入ったディスクが要る。
- 管理者権限で確かめるスクリプトは [`run-admin-checks.ps1`](probes/windows-admin/run-admin-checks.ps1)（隣の `svc` に `Duplicati.WindowsService`・`Duplicati.Server`・`Duplicati.Library.WindowsModules` を self-contained で publish して使う。`-Rehearse` は管理者権限なしの予行）。今、これで確かめるものは無い。

## 気をつけること

- **手元の Windows 11 で落ちるが、Duplicati のせいではないテスト**:
  - `Test_ImageFile_*_FAT32_RawBlocks_Async` の 6 件: Windows の BitLocker の機能が、バックアップの後に元のディスクへフォルダーを 4 つ作る（**検証済み**）。
  - `DifferentWrongContentUsesAllRetriesAsync`: 英語のエラー文を待つので、日本語の Windows では落ちる（**検証済み**）。
  - `Test_ImageFileRestore_FullDisk_VirtualDisk("disk.vhd")`: Docker のコンテナの作成の時間切れ（**推測**）。
- **2.4.1.102・103 の MSI はサービスとして入れると失敗する**（#7987。canary 2.4.1.104（11-28）で直った）。サービスの失敗の報告が来たら、まずこの件かを確かめる。
- **stable 2.4.1.1・2.4.1.2 の Jottacloud の help は既定を誤っている**: 古いアップロードが既定なのに "false" と書いてある。stable の枝にしか無いので、ここからは直せない。聞かれたら伝える。
- **ubuntu の `CompactAndRestoreWorkWithLinkedDownloads`** がまた揺れたら、自分で PR を出す（利用者の方針）。
- 手元の `../dup-buildws` は、ビルドの確認に使うので残す。
