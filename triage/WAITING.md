# 待っているもの（ブランチ以外）

ほかの人の返事やリリースを待っているもの、リリースされて手を付けられるものだけを書く。片付いたら行を消す（経過は残さない）。
GitHub の Issue・PR・タグの状態とフォーラムの最後の投稿は 12-12（canary 2.4.2.100 の後）に確かめた。ブランチと PR は `BRANCHES.md`。

## 出ている版（12-12 に確認）

| 版 | タグ | 中身 |
|---|---|---|
| canary 2.4.2.100（12-12） | `v2.4.2.100_canary_2026-12-12` | master 0507ae11（#8292 まで、128 件のマージ）。同梱の ngclient は 0.0.258。changelog は「前の canary は 2.4.1.105 のはずだった」と書く |
| canary 2.4.1.104（12-05） | `v2.4.1.104_canary_2026-12-05` | master 48403d3a（#8165 まで）。同梱の ngclient は 0.0.256 |
| beta 2.4.2.0（12-05） | `v2.4.2.0_beta_2026-12-05` | 上の canary と同じ master に、TarGzip・TarZstd を無効にするコミットを足したもの |
| stable 2.4.1.2（11-30） | `v2.4.1.2_stable_2026-11-30` | 2.4.1.1 に #7969・#8094・#8011 を足したもの |

- 同じ名前の canary 2.4.1.104 が 11-28 にもある。書くときは日付を添える。
- 12-12 の時点で、master@upstream はこの canary の版上げのマージだけで、canary に無い変更は無い。
- 「直った」の知らせは、canary か stable のタグにその修正が入ってから出す（中身で確かめる）。beta に入っただけでは知らせず、stable を待つ（利用者の判断 12-06）。documentation には beta も書く（同日）。

## 返事を待っている Issue・スレッド

| 相手 | 何を待っているか |
|---|---|
| [#8247](https://github.com/duplicati/duplicati/issues/8247#issuecomment-7623908025) Drime の重複ファイル（tomillr、stable 2.4.1.2） | 復旧後の再実行の結果。12-11 の添付では、`delete` で重複が消えた（一覧 66,946 → 66,945 件）。新しい「Request failed: Server Error」は、バックアップ前の一覧の途中で Drime のサーバーが返したもので、5 回再試行して失敗した。報告者は Drime の障害を見つけている。重複の原因は未確定。Duplicati の再送は新しい名前を使い（`PutOperation.cs`）、同じ名前の 2 回目のアップロードは一時テストで 0 回だった。推測では、1 回のアップロードが Drime 側で 2 つになった。また起きて、ログで送信が 1 回だけなら、Drime に報告するか、アップロード後に同じ名前の複製を消す処理を検討する |
| [#8261](https://github.com/duplicati/duplicati/issues/8261#issuecomment-7596702078) Apprise の通知（sibaar） | 要望者の返事。組み込みは、Python の同梱か 90 以上のサービスの作り直しになるので作らない（12-11、利用者と相談）。今ある HTTP の通知で Apprise API に送れることを回答した（`caronc/apprise` のイメージで検証済み）。組み込みを望むなら、メンテナーの判断を待つ |
| [#611](https://github.com/duplicati/duplicati/issues/611#issuecomment-7439626713) | kenkendk の答え。12-05 に `--pause-schedule`（#8132・ngclient#970）が canary に入ったと知らせ、足りないものが無いか・閉じてよいかを聞いた。旧 UI（ngax）には欄が無い |
| [#7740](https://github.com/duplicati/duplicati/issues/7740) | 報告者の確認。canary 2.4.1.102 と stable 2.4.1.1（#7753・#7988）に入ったと知らせた。102・103 の MSI は使わない（下の「気をつけること」） |
| [#7665](https://github.com/duplicati/duplicati/issues/7665) | 夜間の結果の報告。11-26 に #7744 が stable 2.4.1.1 と linuxserver の ls320 に入ったと知らせた |
| フォーラム [23094](https://forum.duplicati.com/t/23094/2) | 2.4.1.2 の GUI の MSI を `FORSERVICE=true ADDLOCAL=ALL REMOVE=…ShortCut…` で入れると巻き戻る件。12-04 に、2.4 から `ADDLOCAL=ALL` がサービスと TLS 証明書の機能も含むことを案内し、`installer.log` の最初の `Return value 3` の前の行を頼んだ。原因は未確認。ログが来たら読み、MSI の不具合なら直す |
| フォーラム [22649](https://forum.duplicati.com/t/22649/40) | SulfurRacoon の返事。12-04 に #8160（割り当てのやり直し、canary 2.4.1.104（12-05）に入った）を知らせた |
| フォーラム [22782](https://forum.duplicati.com/t/22782/4)・[22346](https://forum.duplicati.com/t/22346/10)・[22369](https://forum.duplicati.com/t/22369/6)・[22861](https://forum.duplicati.com/t/22861/4)・[22796](https://forum.duplicati.com/t/22796/2)・[22797](https://forum.duplicati.com/t/22797/3)・[22753](https://forum.duplicati.com/t/22753/2)・[22734](https://forum.duplicati.com/t/22734/2) | 案内のあとの返事（どれも最後の投稿はこちら、12-11 に確認）。22797 の報告者の提案 #1（クラッシュのダイアログの文字のコピー）は手を付けていない |

## close を提案して返事を待っている Issue（12-11 に open を確認）

kenkendk が閉じるのを待つ。出さないものと理由は `DECISIONS.md`。

- #2620（07-17、--read-write-timeout などの共通の時間切れ）
- [#1374](https://github.com/duplicati/duplicati/issues/1374#issuecomment-7446970657)（12-06、利用者の承認で投稿。一覧の修正 #8149・#8154・#8155 が canary 2.4.1.104（12-05）と beta 2.4.2.0 に入ったこと、残りはサーバー側の上限でリモートボリュームを大きくすれば避けられること、サブフォルダーそのものは kenkendk の #6209 の考えを案内した）

## documentation の開いている PR（どれもこちらので、12-12 の時点でマージ待ち。fork の main は 12-12 に upstream（67e0ea4c）に合わせた）

書き方は「From canary 2.4.1.104 (2026-12-05) and beta 2.4.2.0」（利用者の判断 12-06「beta を残す」）。

- [#60](https://github.com/duplicati/documentation/pull/60)（stable 2.4.1.2 の分）
- [#61](https://github.com/duplicati/documentation/pull/61)（`unfreeze` コマンド、`--unfreeze`（#8123）の段落を含む）
- [#62](https://github.com/duplicati/documentation/pull/62)（canary 2.4.1.104 12-05 の分）。API の `/tasks/stop`（#8102）・`combined-log`（#8152）は書いていない。理由: documentation にサーバー API の説明ページがない。
- [#63](https://github.com/duplicati/documentation/pull/63)（12-12、Minio の S3 クライアントの削除、#8153。#8143 の chunk encoding の既定も書いた。Minio の画面のスクリーンショットを外した）
- [#64](https://github.com/duplicati/documentation/pull/64)（12-12、AlphaVSS・Vanara の削除、#8190。`Wmic` は `Wmi` に、ほかは `Native` に）
- [#65](https://github.com/duplicati/documentation/pull/65)（12-12、`--keep-size`、#8267・#8287。画面の欄と段階 3 の警告は版に入っていないので書いていない。入ったら足す）
- [#66](https://github.com/duplicati/documentation/pull/66)（12-12、2.4.2.100 のセキュリティ 7 項目。API の変更 #8275 は API の文書がないので書いていない）
- [#67](https://github.com/duplicati/documentation/pull/67)（12-12、2.4.2.100 の注意すべき変更 4 項目。効かないオプションの警告は、警告が理由を言うので書いていない）
- [#68](https://github.com/duplicati/documentation/pull/68)（12-12、2.4.2.100 の新機能 4 項目。残りは上の「出せる作業」）
- #61 と #62 は CLI ページの「Restore」の節で衝突する（12-12 に確認、#61 の 12-12 のコミットの前から）。後にマージされる方を rebase する。#63〜#68 はどれとも衝突しない
- #61 には 12-12 に「unfreeze が AWS クライアントを要るのは 2.4.2.100 より前」のコミットを足した（cf6af36a）。#63 と同じファイルには触れていない

## マージで動けるようになった続き

- #3710 の待ち行列の並べ替え: ngclient は ngclient#1004（`Part of duplicati/duplicati#3710`、ngclient のセッションが 12-12 に出した）、ngax は #8302（`Fixes #3710`）。#8302 のマージで Issue が閉じる。理由: 利用者の判断（12-12）「ngax の PR で fixes に」。
- ngclient の画面（どれも ngclient のセッションが 12-12 に出し、マージ待ち。12-12 に open を確かめた）: ngclient#1002（#2030 の容量の上限の欄）、ngclient#1003（#2467 の拡張子ごとのサイズの集計）、ngclient#1004（#3710 の並べ替え）。#2467・#2030 の知らせは、画面（ngclient#1003・ngclient#1002・#8301）が版に入ってから出す。理由: 利用者の判断（12-12）「フロントエンドがマージされていないので、購読者が確かめられない」。下書きは消した（そのときの版で書き直す）。

## タグに入って出せる知らせ・作業（canary 2.4.2.100、12-12）

- documentation の 2.4.2.100 の残り（ほかの開いている PR と同じ所を変えるので、それがマージされてから出す）:
  - `--postpone-while-offline`（#8227）と `--notify-before-scheduled-run`（#8252）: スケジュールのページの、#62 が足す節の隣。#62 のマージ待ち
  - `test-filters` のファイルの種類（#8230、#8250）: フィルターのページ。#62 のマージ待ち
  - `--s3-web-identity-token-file`（#8196）: S3 のロールの節。#63 のマージ待ち

## リリースを待っている知らせ・作業

- フォーラム [23072](https://forum.duplicati.com/t/23072/6)（2 つ目の宛先が消せない）: 報告者は stable を待つ（12-05）。ngclient#954 を含む ngclient が stable のタグに入ったら、入ったと短く知らせる。
- フォーラム [22865](https://forum.duplicati.com/t/22865/5)・[23089](https://forum.duplicati.com/t/23089/2)（OneDrive の `#`・`+` を含む名前）: 12-05 に「#7204 は canary にあり、stable に入ったら知らせる」と返信した。#7204 は beta 2.4.2.0 に入ったが、stable にはまだ無い。23089 は、消しても続く `FolderMissingException` のログの行を頼んでいる。
- #2775 の並列実行（キューの並列数、段階 4）がタグに入ったら: documentation の `docs/concurrent-tasks` の `From canary <version> (<date>)` を埋め、ngclient の画面が入っていれば説明と画像を足して PR を出す。2.4.2.100 に入ったのは段階 1 と 2a だけで、使える機能はまだ無い。理由: 文書は出ている版の振る舞いを書く。
- `--snapshot-provider`: stable 2.4.1.0 の help は「Vanara が既定」と誤っている。直したコミット b8ff2066 は beta 2.4.2.0 に入った。次の stable で、既定の Native と help の両方が入ったかを中身で確かめる。コードで直すものは無い。
- 「直った」の知らせを stable まで待つもの（23066 などの canary の知らせを出した後）: stable のタグに入ったら、それぞれ短く知らせるかを利用者と決める。

## 決めてほしいこと（利用者に聞く）

今は無い。

## 気をつけること

- **2.4.1.102・103 の MSI はサービスとして入れると失敗する**（#7987、私たちの #7753 が原因。#7988 で直り、canary 2.4.1.104（11-28）から入っている）。サービスの失敗の報告が来たら、まずこの件かを確かめる。
- **stable の Jottacloud の help は既定を誤っている**（Issue なし、12-02 に見つけた）: stable 2.4.1.1・2.4.1.2 は stable だけのコミット 45939712d で古いアップロードが既定なのに、help の既定は "false" のまま。stable の枝にしか無いので、ここからは直せない。聞かれたら伝える。
- **`ImageFileRestoreTests.Test_ImageFileRestore_FullDisk_VirtualDisk("disk.vhd")` が手元で失敗することがある**（11-18・12-11）: Docker（Testcontainers）の qemu のコンテナの作成の時間切れ（推測）。待ち行列は使わない。再現したら、どの要求が切れるかを見てから直す。
- **ubuntu の `CompactAndRestoreWorkWithLinkedDownloads`** がまた揺れたら、自分で PR を出す（利用者の方針）。

## 片付けを待っているもの（消すのは利用者の指示があってから）

- 手元のフォルダー: `../dup-buildws`（全ブランチのビルド確認に使うので残す）。
