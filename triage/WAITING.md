# 待っているもの（ブランチ以外）

ほかの人の返事やリリースを待っているもの、リリースされて手を付けられるものだけを書く。片付いたら行を消す（経過は残さない）。
フォーラムの最後の投稿、PR・タグと、この表に出てくる Issue の状態は 12-17 に確かめた。ブランチと PR は `BRANCHES.md`。

## 出ている版（12-12 に確認）

| 版 | タグ | 中身 |
|---|---|---|
| beta 2.4.2.1（12-16） | `v2.4.2.1_beta_2026-12-16` | canary 2.4.2.100 の中身（master 0507ae11）に、#8127・#8243・#8244・#8303・#8307・#8341・#8342 を足したもの。TarGzip・TarZstd は無効のまま |
| canary 2.4.2.100（12-12） | `v2.4.2.100_canary_2026-12-12` | master 0507ae11（#8292 まで、128 件のマージ）。同梱の ngclient は 0.0.258。changelog は「前の canary は 2.4.1.105 のはずだった」と書く |
| canary 2.4.1.104（12-05） | `v2.4.1.104_canary_2026-12-05` | master 48403d3a（#8165 まで）。同梱の ngclient は 0.0.256 |
| beta 2.4.2.0（12-05） | `v2.4.2.0_beta_2026-12-05` | 上の canary と同じ master に、TarGzip・TarZstd を無効にするコミットを足したもの |
| stable 2.4.1.2（11-30） | `v2.4.1.2_stable_2026-11-30` | 2.4.1.1 に #7969・#8094・#8011 を足したもの |

- 同じ名前の canary 2.4.1.104 が 11-28 にもある。書くときは日付を添える。
- 12-17 の時点で master@upstream は 8d4626b5（#8365 まで）。canary 2.4.2.100 の後のマージ（#8296 以降）は、beta 2.4.2.1 に入った #8303・#8307・#8341 のほかは、まだどのタグにも無い。同梱の ngclient は 0.0.258 のままで、npm の最新も 0.0.258（12-11）。12-13 以降の ngclient のマージ（ngclient#1002〜#1004）はまだ公開されていない。
- 「直った」の知らせは、canary か stable のタグにその修正が入ってから出す（中身で確かめる）。beta に入っただけでは知らせず、stable を待つ（利用者の判断 12-06）。documentation には beta も書く（同日）。

## 返事を待っている Issue・スレッド

| 相手 | 何を待っているか |
|---|---|
| [#8378](https://github.com/duplicati/duplicati/issues/8378#issuecomment-7815094446) OneDrive を元にした同期（stable 2.4.1.2） | beta 2.4.2.1 で同期が通るか。12-18 に、原因は #7785 で直したもので stable には無いと返した |
| [#8247](https://github.com/duplicati/duplicati/issues/8247#issuecomment-7623908025) Drime の重複ファイル（tomillr、stable 2.4.1.2） | 復旧後の再実行の結果。12-11 の添付では、`delete` で重複が消えた（一覧 66,946 → 66,945 件）。新しい「Request failed: Server Error」は、バックアップ前の一覧の途中で Drime のサーバーが返したもので、5 回再試行して失敗した。報告者は Drime の障害を見つけている。重複の原因は未確定。Duplicati の再送は新しい名前を使い（`PutOperation.cs`）、同じ名前の 2 回目のアップロードは一時テストで 0 回だった。推測では、1 回のアップロードが Drime 側で 2 つになった。また起きて、ログで送信が 1 回だけなら、Drime に報告するか、アップロード後に同じ名前の複製を消す処理を検討する |
| [#6209](https://github.com/duplicati/duplicati/issues/6209#issuecomment-7861095273) WebDAV で 504（kaixin1995） | 報告者の返事。12-19 に投稿（利用者の承認）: 504 は WebDAV の手前のプロキシのタイムアウトなので、その時間を延ばすか、ボリュームを大きくする。既存のバックアップで `--dblock-size` を上げると 50 MB のボリュームが全部「小さい」扱いになり、compact で作り直されるので、`--small-file-size` も下げる。WebDAV のソフトを尋ねた |
| [#2049](https://github.com/duplicati/duplicati/issues/2049#issuecomment-7861455067) 2016 年のバックアップが止まる（DaBozzz、2.0.1.22、FTP） | 返事か close。12-19 に close を提案（利用者の承認）: beta 2.1.2.0 から通信が `--read-write-timeout`（30 秒）進まなければ失敗する。再現はできず原因とは言い切れないと明記（ISSUES の「報告者の情報待ち」の行から外した。利用者の判断）。再試行されるかは確かめていない |
| [#8261](https://github.com/duplicati/duplicati/issues/8261#issuecomment-7728263443) Apprise の通知（sibaar） | 要望者の返事（12-15 に、ntfy なら今の HTTP の通知とひな形で直接送れると返した）。組み込みは、Python の同梱か 90 以上のサービスの作り直しになるので作らない（12-11、利用者と相談）。今ある HTTP の通知で Apprise API に送れることを回答した（`caronc/apprise` のイメージで検証済み）。組み込みを望むなら、メンテナーの判断を待つ |
| [#8372](https://github.com/duplicati/duplicati/issues/8372#issuecomment-7801691716) 110 万ファイルでメモリ不足（darkvovich、stable 2.4.1.2、Linux） | beta 2.4.2.1 でのメモリのピーク（12-17 に、計測結果と beta を試す依頼を投稿、利用者の承認）。master では直すものが見つからず PR なし。**検証済み**（12-17、Windows の CLI、小さいファイル 10 万個）: 復元のピーク stable 385 MB → master 135 MB、修復（DB 再作成）214 MB → 135 MB。stable には #7653・#7893・#8028・#8034・#8048・#8035 が無く、beta 2.4.2.1 にはある。返事でまだ多いと分かったら、Profiling のログでステップを特定する。未検証: PurgeFiles、サーバー経由、Linux、報告者の規模。別件の「master の復元が stable より遅い」は `ISSUES.md` の「復元の遅さ」 |
| フォーラム [23094](https://forum.duplicati.com/t/23094/2) | 2.4.1.2 の GUI の MSI を `FORSERVICE=true ADDLOCAL=ALL REMOVE=…ShortCut…` で入れると巻き戻る件。12-04 に、2.4 から `ADDLOCAL=ALL` がサービスと TLS 証明書の機能も含むことを案内し、`installer.log` の最初の `Return value 3` の前の行を頼んだ。原因は未確認。ログが来たら読み、MSI の不具合なら直す |
| フォーラム [22649](https://forum.duplicati.com/t/22649/42) | SulfurRacoon の比較の結果（Jottacloud の公式の Linux クライアントのベータで試すかもしれない、と 12-04 に書いた）。12-05 に #8160 が canary 2.4.1.104 に入ったと知らせた |
| フォーラム [22346](https://forum.duplicati.com/t/22346/12)（`:` だけの名前のフォルダーが除外されない、smallla） | smallla の返事。12-13 に「まだバックアップされる」と書き、12-16 に kenkendk が、今のビルドでは除外されたと答えて、版・除外の後に作った版に入っているか・`run-script-before` の有無を聞いた。返事で 2.4.0.0 以降でも起きると分かったら調べる |
| フォーラム [22782](https://forum.duplicati.com/t/22782/4)・[22369](https://forum.duplicati.com/t/22369/6)・[22861](https://forum.duplicati.com/t/22861/4)・[22796](https://forum.duplicati.com/t/22796/2)・[22797](https://forum.duplicati.com/t/22797/4)・[22753](https://forum.duplicati.com/t/22753/2)・[22734](https://forum.duplicati.com/t/22734/2) | 案内のあとの返事（どれも最後の投稿はこちら、12-17 に確認）。22797 の報告者の提案 #1（クラッシュのダイアログの文字のコピー）は手を付けていない |

## documentation の開いている PR（12-17 に open を確かめた。fork の main は 12-16 に upstream と同じ 14df3a25）

書き方は「From canary 2.4.1.104 (2026-12-05) and beta 2.4.2.0」（利用者の判断 12-06「beta を残す」）。#60・#61・#63・#64・#65・#67・#68 は 12-13 にマージされ、ブランチは消した。

- [#62](https://github.com/duplicati/documentation/pull/62)（canary 2.4.1.104 12-05 の分）。12-13 に main へ rebase した（#61 が足した「Restoring from archive storage」の前に、#62 の restore の 2 段落を置いて衝突を解消）。API の `/tasks/stop`（#8102）・`combined-log`（#8152）は書いていない。理由: documentation にサーバー API の説明ページがない。
- [#66](https://github.com/duplicati/documentation/pull/66)（2.4.2.100 のセキュリティ 7 項目、12-13 に rebase）。API の変更 #8275 は API の文書がないので書いていない。
- [#71](https://github.com/duplicati/documentation/pull/71)（12-19、#1996 のディスク容量のページ、`Fixes duplicati/duplicati#1996`。利用者「docsの方はもうPRを出して下さい」。#62・#66・#69・#70 と衝突しないことを merge-tree で確認）。
- [#72](https://github.com/duplicati/documentation/pull/72)（12-19、#2030 の Size limit の節に画面の欄と近づいたときの警告、`Fixes duplicati/duplicati#2030`、GitHub も閉じる Issue として認識。`docs/keep-size-ui`。利用者の指示「PR を作る」）
- [#69](https://github.com/duplicati/documentation/pull/69)（12-14、`--s3-web-identity-token-file`、#8196。S3 のページの「Assuming an IAM role」の節。利用者の指示で別のセッションが出した。関係する Issue #4199 は #8196 で閉じているので `Fixes` は無し。#62・#66 とは別のファイル）
- PR のない枝: `docs/concurrent-tasks`（#2775 の並列実行、12-13 に rebase）。下の「リリースを待っている」を参照。

## マージで動けるようになった続き


## タグに入って出せる知らせ・作業（canary 2.4.2.100、12-12）

- documentation の 2.4.2.100 の残り（ほかの開いている PR と同じ所を変えるので、それがマージされてから出す）:
  - `--postpone-while-offline`（#8227）と `--notify-before-scheduled-run`（#8252）: スケジュールのページの、#62 が足す節の隣。#62 のマージ待ち
  - `test-filters` のファイルの種類（#8230、#8250）: フィルターのページ。#62 のマージ待ち

## canary 2.4.2.101（12-18）で出せるようになったもの（12-19 に確認、**検証済み**、タグの中身で）

2.4.2.101 は master 26f8484f（#8396 の ngclient 0.0.259 まで）。#8304・#8305・#8315・#8380・#8382〜#8386・#8388・#8390・#8391・#8301 が入っている。同梱の ngclient 0.0.259 には ngclient#1002・#1003・#1004・#1008・#1009・#1011 が入り、#1012（従量制の画面）は入っていない。

- 「直った」の知らせ: 12-19 に 8 件投稿した（利用者の承認「8 つとも投稿」）。#8310・#8293・#8294・#8371・#2030・#2467・#3710・#2775（下書きは scratchpad の notice101）。#2775 には、ngclient 0.0.259 の設定の説明が「上限を分け合う」と書くのに #8400 が未マージであることも書いた。
- documentation（12-19）: RAID 0（#8388）とユーザーのホーム（#8385）は [documentation#70](https://github.com/duplicati/documentation/pull/70)（12-19、`docs/canary-2.4.2.101-raid0-user-homes`、#62・#66・#69 と衝突しないことを merge-tree で確認）。並列実行（`docs/concurrent-tasks`）・ネットワークごとの速度制限（#8384）・従量制での一時停止（#8391）は、#62 が変えるスケジュールのページに書くので #62 のマージ待ち（理由: 衝突する PR を同時に開かない。`docs/concurrent-tasks` は #62 と merge-tree で衝突した）。`docs/concurrent-tasks` を出すときに直すこと: 版を 2.4.2.101 (2026-12-18) で埋める。速度上限を分け合う段落は #8400 がマージされるまで外す。「複数のバックアップの予定は全部が終わってから次へ進む」は 4c（未マージ）なので外す。

## リリースを待っている知らせ・作業

- #8326（MSI の無人アップグレードでサービスが消える。報告者 mobrien118、12-16 に閉じた）: #8341 が beta 2.4.2.1 に入った。stable のタグに入ったら「直った」と短く知らせる文を利用者に見せる（理由: beta に入っただけでは知らせない、の決まり）。
- フォーラム [23072](https://forum.duplicati.com/t/23072/6)（2 つ目の宛先が消せない）: 報告者は stable を待つ（12-05）。ngclient#954 を含む ngclient が stable のタグに入ったら、入ったと短く知らせる。
- フォーラム [22865](https://forum.duplicati.com/t/22865/5)・[23089](https://forum.duplicati.com/t/23089/2)（OneDrive の `#`・`+` を含む名前）: 12-05 に「#7204 は canary にあり、stable に入ったら知らせる」と返信した。#7204 は beta 2.4.2.0 に入ったが、stable にはまだ無い。23089 は、消しても続く `FolderMissingException` のログの行を頼んでいる。
- #2775 の並列実行（キューの並列数、段階 4）がタグに入ったら: documentation の `docs/concurrent-tasks` の `From canary <version> (<date>)` を埋め、ngclient の画面が入っていれば説明と画像を足して PR を出す。2.4.2.100 に入ったのは段階 1 と 2a だけで、使える機能はまだ無い。理由: 文書は出ている版の振る舞いを書く。
- `--snapshot-provider`: stable 2.4.1.0 の help は「Vanara が既定」と誤っている。直したコミット b8ff2066 は beta 2.4.2.0 に入った。次の stable で、既定の Native と help の両方が入ったかを中身で確かめる。コードで直すものは無い。
- 「直った」の知らせを stable まで待つもの（23066 などの canary の知らせを出した後）: stable のタグに入ったら、それぞれ短く知らせるかを利用者と決める。

## 決めてほしいこと（利用者に聞く）


## 利用者の操作が要る確認

管理者権限の要る確認（サービス、#1739、VSS の同時作成、管理者権限の要るテスト）は 12-16 に済んだ。結果は `BRANCHES.md` の各ブランチ。スクリプトは [`run-admin-checks.ps1`](probes/windows-admin/run-admin-checks.ps1)（`svc` に `Duplicati.WindowsService`・`Duplicati.Server`・`Duplicati.Library.WindowsModules` を self-contained で publish して使う。`-Rehearse` は管理者権限なしの予行）。

| 確かめること | ブランチ | 見るもの |
|---|---|---|
| 復元したディスクからの OS の起動 | master | 起動できる OS の入ったディスクが要る。復元とマウントは仮想ディスクのテストで合格 |

## 気をつけること

- **手元の Windows 11 で `Test_ImageFile_*_FAT32_RawBlocks_Async` の 6 件が落ちるのは Duplicati のせいではない**（12-16、**検証済み**、master でも同じ）: バックアップの後に Windows の BitLocker の機能が、元のディスクの System Volume Information に 4 つのフォルダー（`FveDecryptedVolumeFolder`・`ClientRecoveryPasswordRotation`・`AadRecoveryPasswordDelete`・`ResumeProtectionFolder`）を作る。6 件とも違いは 16 バイトの行で 49 行、その 4 つのフォルダーと、それに伴う FAT・空き容量の値だけ。テストは直さない（理由: CI は合格していて、復元も正しい）。
- **2.4.1.102・103 の MSI はサービスとして入れると失敗する**（#7987、私たちの #7753 が原因。#7988 で直り、canary 2.4.1.104（11-28）から入っている）。サービスの失敗の報告が来たら、まずこの件かを確かめる。
- **stable の Jottacloud の help は既定を誤っている**（Issue なし、12-02 に見つけた）: stable 2.4.1.1・2.4.1.2 は stable だけのコミット 45939712d で古いアップロードが既定なのに、help の既定は "false" のまま。stable の枝にしか無いので、ここからは直せない。聞かれたら伝える。
- **`ImageFileRestoreTests.Test_ImageFileRestore_FullDisk_VirtualDisk("disk.vhd")` が手元で失敗することがある**（11-18・12-11）: Docker（Testcontainers）の qemu のコンテナの作成の時間切れ（推測）。待ち行列は使わない。再現したら、どの要求が切れるかを見てから直す。
- **ubuntu の `CompactAndRestoreWorkWithLinkedDownloads`** がまた揺れたら、自分で PR を出す（利用者の方針）。

## 片付けを待っているもの（消すのは利用者の指示があってから）

- 手元のフォルダー: `../dup-buildws`（全ブランチのビルド確認に使うので残す）。
