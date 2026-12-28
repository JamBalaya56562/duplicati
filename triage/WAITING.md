# 待っているもの（ブランチ以外）

ほかの人の返事・マージ・リリースを待っているものと、リリースされて手を付けられるものだけを書く。片付いたら行を消す。
Issue・フォーラムの最後の投稿と PR の状態は 01-01 に確かめた。ブランチと自分の PR は `BRANCHES.md`。close を提案して返事を待つ古い要望は `ISSUES.md` の表。

## 出ている版（12-30）

| 版 | タグ | 中身 |
|---|---|---|
| canary 2.4.2.102（12-26） | `v2.4.2.102_canary_2026-12-26` | master（590079a1）の中身。同梱の ngclient は 0.0.260（ngclient#1027 まで。#1028〜#1030 は入っていない） |
| beta 2.4.2.2（12-30） | `v2.4.2.2_beta_2026-12-30` | beta 2.4.2.1 の上に、12-26 ごろまでの master の PR（#8631 まで）と #8662〜#8667・#8678 を cherry-pick したもの（コミットの件名で確認）。canary 2.4.2.102 は祖先ではない。ngax の #8402（RAID 0）と #8463（グループの予定）は revert されている。同梱の ngclient は 0.0.260。TarGzip・TarZstd は無効。入っていないもの（中身で確認）: #8400（帯域の分け合い）、#8428・#8458（グループの予定）、#8537（`--notify-when-no-backup-for`）、#8538（RAID 5）、RAID 0、`cmdline://` の保存先 |
| beta 2.4.2.1（12-16） | `v2.4.2.1_beta_2026-12-16` | canary 2.4.2.100（12-12）の中身（master 0507ae11）に、#8127・#8243・#8244・#8303・#8307・#8341・#8342 を足したもの。TarGzip・TarZstd は無効 |
| stable 2.4.1.2（11-30） | `v2.4.1.2_stable_2026-11-30` | 2.4.1.1 に #7969・#8094・#8011 を足したもの |

- canary 2.4.1.104 は 11-28 と 12-05 の 2 つがある。書くときは日付を添える。
- 「直った」の知らせは、canary か stable のタグにその修正が入ってから出す（中身で確かめる）。beta だけでは知らせない（利用者の判断 12-06）。documentation には beta も書く（同日）。

## ほかの人の PR（レビュー済み）

| PR | 待っているもの |
|---|---|
| [#8559](https://github.com/duplicati/duplicati/pull/8559#pullrequestreview-6506155895) ユーザー名なしのパスワードの URL | 作者の修正 → 再レビュー。`QuerystringMasking` の `Mask` と `Remove` が `ssh://:pw@host` のパスワードを隠さない（**検証済み**） |
| [#8695](https://github.com/duplicati/duplicati/pull/8695) S3 の Sync が既存のバケットで `BucketAlreadyOwnedByYou`（#8694） | 作者の直し → 再レビュー。こちらは承認したが（12-29）、メンテナが「狭すぎる」と直しを求めた（12-30）: 処理を `S3AwsClient.AddBucketAsync` に移して IDrive e2 にも効かせ、`BucketAlreadyExists` も成功として扱い、`AccessDenied` のときはバケットがあるかを確かめる。次に似た PR を見るときは、同じ呼び出しを使うほかのバックエンドと、ほかの返事の種類も見る |
| [#8762](https://github.com/duplicati/duplicati/pull/8762#pullrequestreview-6573471721) ディスクイメージの LVM 論理ボリュームの中を見る（ほかの作者の機能追加、12-31 に利用者がレビューを依頼） | 作者かメンテナの返事。コメントレビューを投稿した（12-31、利用者の承認）: 問題なし、実際のバックアップが残すブロックだけで見るテストを足す提案。`c2f153bd` で問題なし。**検証済み**: Windows 71 成功・6 スキップ、Linux コンテナ（mke2fs あり）で LVM と論理パーティションのテスト 15 成功・スキップなし、サーバーのテスト 3 本成功。探りテスト: `LvmFilesystem` が残す 27 中 14 ブロックだけで両ボリュームが見つかり 4 ファイル一致（PR のテストは全ブロックを渡すので、この組み合わせは無い）。**未検証**: lvm2 製のボリュームグループを実際のバックアップ経由で見ること（特権コンテナと lvm2 の導入が要る。頼まれていないので未実施）、PR の CI（待ち行列だった） |
| [#8765](https://github.com/duplicati/duplicati/pull/8765#pullrequestreview-6573472277) ディスクイメージの XFS の中を見る（同じ作者、#8762 のコミットを含む、12-31 に利用者がレビューを依頼） | 作者かメンテナの返事。コメントレビューを投稿した（12-31、利用者の承認）: 問題なし。CI が終わったら、Ubuntu のジョブのスキップ数を見る。`ff39e0e2`。**検証済み**: Linux で ext 側は 41 成功（共通部分の移動で変化なし）、Windows でビルドと警告なし。**ドキュメント根拠**: カーネルの `xfs_format.h`・`xfs_log_format.h` とオフセット・ビットが一致。XFS のテストは使い捨ての SDK コンテナに xfsprogs を入れて（利用者の許可 12-31、`mkfs.xfs` 6.6.0）43 成功・スキップなし（無いと 17 本スキップ）。CI は全部成功し、Ubuntu の単体テストで XFS のテストは飛ばされていない（**検証済み** 01-01: #8762 は成功 7170・スキップ 359、#8765 は成功 7186・スキップ 359。足された 17 本のうち 16 本が成功に入り、スキップは増えていない。残り 1 本は Integration の区分）。質問の答えは出たので、こちらから足すことは無い。**未検証**: カーネルが書いた XFS（マウントに root が要る） |
| バグ修正のレビュー | master で不具合が再現するかを確認する。外部サービスを模したテストだけでは再現の根拠にならないので、実サービスでの結果を求める。 |
| 再現を確認してコメント済み | #8709 #8719 #8722 #8723 #8727 #8730 #8724 #8725 #8728 #8729 はメンテナの判断待ち。 |
| Google の 5 本は実物の API で確かめて書き直し済み（12-30、個人アカウントに OAuth 2.0 Playground から手で要求を送信）: #8713（38 件のリストで既定は 20 件と続きのトークン）、#8716（Google のタスク画面で完了にすると `hidden: true` になり既定の一覧から消える）、#8731（空の `driveId` は 403 `teamDriveIdRequiresTeamDriveCorpora`、`\` を 1 つのまま検索すると 400）、#8721（`readMask` なしは 400）、#8717（型なしの Word は Word のまま、型を付けると Google ドキュメント） | #8713 #8716 はマージ（メンテナの判断）。#8731 #8721 は求めた結果をこちらで出したが、変更要求の状態は残っている（取り下げは権限が無く拒否された。そのまま置く: 承認を出せば消えるが、確かめたのは不具合が本物かどうかで、修正コードの中身までは保証できないため。本文には依頼が残っていないと書いてある）。#8717 は変更要求のまま: Duplicati の復元そのものは Workspace の管理者権限が要り、ここでは動かせないので作者に求めている。API Explorer はどちらのブラウザーでも使えない（ページごとに別ウィンドウの許可が開く） |
| 作者が実物で結果を出した（12-30、作者の fork の GitHub Actions。ログを読んで作者の表と一致、**検証済み**）: #8711 #8712（管理者権限、`fsutil usn createjournal` で作った NTFS ジャーナル。master では 3 件と 2 件のテストが失敗し、コマンドラインでもファイルが入らない。修正後は通る）、#8720（`mdadm` 4.5 の 0.90・1.0・1.2。復元後に違うバイトが master は約 5,220 万、修正後は 0）、#8736（Samba 4.23.15 を `docker pause`。タイムアウトの報告が master は再開時、修正後は 10 秒後。master で誤った結果は出ていない） | #8711 #8712 #8720 は承認した（12-31、利用者の了承）。#8737 も作者の実行ログ（OpenSSH 10.2）を読んで承認した: 権限のないフォルダーへのバックアップは基準 3.1 秒、最初の修正 52.7 秒、新しいコミット 2.4 秒。`--number-of-retries=0` で接続が 1 回切れた復元が 3 件中 0 件で止まるようになった点はメンテナ向けに書いた。#8736 は承認していない（理由: 報告が早くなるだけで、master の誤動作は示されていない）。あとはマージ（メンテナの判断） |
| 作者が更新した PR | #8715、#8717、#8720、#8737 の確認事項は同じ表の各項目を参照。 |
| 変更要求のまま、作者の実物での結果を待つもの（12-30） | #8714（Microsoft 365）・#8732（Dropbox）・#8733（OneDrive）・#8738（Filen）は、作者が実物で動かしていないと認めた（#8732 は Dropbox の API 仕様書を根拠に出したが、`error_summary` の文面は載っていない）。#8734（GCS）は「修正ではなく予防」と題名と説明を書き直した（`done: false` とトークンの実例は出ていない）。Google の分で求めているもの: #8717 どの API エラーでも「変換できなかった」扱いになる点の限定（確かめられたのは 400 `conversionUnsupportedConversionPath`） |
| [#8715](https://github.com/duplicati/duplicati/pull/8715#issuecomment-8212561634) Gmail | 作者は `ff289804` で `IncludeSpamTrash` を足した（上の行）。実アカウントでの復元は誰も動かしていない。ゴミ箱（迷惑メール）にしか無いメールは今も復元のたびに重複する、とコメントした（12-30）。**検証済み**（実際の Gmail API、APIs Explorer）: ゴミ箱のメールは `q=rfc822msgid:` だけでは 0 件、`includeSpamTrash=true` か `labelIds=TRASH` を付けると 1 件 |
| 実物のサーバーで確かめてコメント済み（12-30、Docker）: #8737（SFTPGo で、権限のないフォルダーの一覧が master では `FolderMissingException`、修正後は `UserInformationException`。切断とタイムアウトは未確認）、#8726（実 WebDAV サーバーで、master の WebDAV バックエンドにフォルダー名を渡して削除するとフォルダーごと消える。同期全体は未実行）、#8735（Samba 4.25.4 は無いフォルダーへのアップロードに `NT_STATUS_OBJECT_PATH_NOT_FOUND` を返す。SMB バックエンド自体は未接続）、#8739（実物は未実行、master のコードで原因を確認） | マージ（メンテナの判断）。Windows では 445 番ポートをシステムが使い、SMB バックエンドにポートのオプションが無いので、ここから Samba のコンテナーにはつなげない |


## 返事を待っている Issue・スレッド

| 相手 | 何を待っているか |
|---|---|
| [#8514](https://github.com/duplicati/duplicati/issues/8514#issuecomment-8094919320) Hyper-V の変更ブロックの追跡（RCT） | 試すブランチができた知らせ。実装は提案者に任せ、テストを手伝うと書いた。ファイル全体のハッシュの扱いはメンテナーの返事待ちなので、こちらからは決めない。この PC で変更範囲が返るかは**未検証**（理由: 仮想マシンを作る前に利用者に確かめる） |
| [#8436](https://github.com/duplicati/duplicati/issues/8436#issuecomment-7877175322) バックアップ後のテストが、変わっていないファイルを `Modified` と報告 | 報告者のメモリテストの結果（本人が RAM の故障を疑っている）。こちらから返事は要らない |
| [#8247](https://github.com/duplicati/duplicati/issues/8247#issuecomment-7623908025) Drime の重複ファイル | 再実行の結果。Duplicati は同じ名前を 2 回送っていない（**検証済み**、一時テスト）ので、Drime 側で 2 つになったと見ている（**推測**）。また起きて、ログで送信が 1 回だけなら、Drime に報告するか、アップロード後に複製を消す処理を検討する |
| [#6209](https://github.com/duplicati/duplicati/issues/6209#issuecomment-7861095273) WebDAV で 504 | 報告者の返事。手前のプロキシのタイムアウトと説明し、WebDAV のソフトを尋ねた |
| [#8261](https://github.com/duplicati/duplicati/issues/8261#issuecomment-7728263443) Apprise の通知 | 要望者の返事。ntfy へは今の機能で送れると答えた（`ISSUES.md`） |
| [#2049](https://github.com/duplicati/duplicati/issues/2049#issuecomment-7861455067)・[#2149](https://github.com/duplicati/duplicati/issues/2149#issuecomment-7868888892)・[#2229](https://github.com/duplicati/duplicati/issues/2229#issuecomment-7869462195) | close。根拠を付けて提案した（12-19〜20）。#2149 の注意: 新しい OAuth サーバーの AuthID は、`--oauth-url` を付けないと「No such key」になる |
| [#8420](https://github.com/duplicati/duplicati/issues/8420) ディスクイメージの復元テスト | close。提案者が「閉じてよい」と書いた |
| フォーラム [22646](https://forum.duplicati.com/t/22646/17) stable 2.4.1.2 の Linux でスワップに約 2GB 残る | 報告者が次の stable に上げた後の結果。#8035 で変わると答え（12-29）、報告者は「本番なので次の stable を待って上げ、6 台の数値を知らせる」と書いた（12-29）。こちらから返事は要らない。#8035 が stable に入ったら知らせる（下の「次の stable」） |
| フォーラム [23236](https://forum.duplicati.com/t/23236/2) `--use-move-for-put` で、バックアップのファイルが保存先フォルダーの権限を継がない | [#8741](https://github.com/duplicati/duplicati/pull/8741) のマージと canary。再現したと答えて PR を知らせた（12-30）。stable 2.4.1.2 も該当、Linux でも起きて修正に含めた、`icacls` のコマンドと macOS は**未検証**、と書いた（Linux の結果は同日に投稿を書き直して入れた）。修正が canary に入ったら、このスレッドに知らせる（文面は利用者の承認を取る） |
| フォーラム [23221](https://forum.duplicati.com/t/23221/4) 自動更新でサービスの環境のショートカットと TrayIcon の自動起動が消える | 修正を含む canary。不具合と認めて PR を知らせた（12-29）。報告者は、MSI をもう一度実行して Change を選ぶとショートカットが戻ると確かめ（12-29、報告者の確認）、直った版で結果を知らせると書いた。修正が canary に入ったら、このスレッドに知らせる（文面は利用者の承認を取る） |
| フォーラム [23233](https://forum.duplicati.com/t/23233/2) 会社の書類の共有フォルダーの設定の相談 | 相談者の返事。保持・Object Lock・検証・データベースの 4 点に答えた（12-30）。Object Lock は RustFS 1.0.6 で試した結果を書いた（**検証済み**: ロックが付く、ロック中の版の削除は 403、ロック中は版を消さない、切れた後に消してコンパクトする、バージョニングのあるバケットでは古い版が残る）。AWS の S3・compliance モード・`--remote-point-in-time` での復元は**未検証** |
| フォーラム [23192](https://forum.duplicati.com/t/23192/13) Docker と OneDrive で遅い | 報告者の次のバックアップの結果（時間と検査したファイル数）。報告者は `--backup-test-samples=2` を足し、`--backup-test-percentage=0` は残した（12-30）。接続エラーは別のスレッド 23239 に分かれた（下の行） |
| フォーラム [23239](https://forum.duplicati.com/t/23239/2) OneDrive への接続で `SocketException (11): Resource temporarily unavailable` | 報告者の確認の結果（コンテナ内の `resolv.conf`、`getent hosts`、失敗の時刻）。原因は名前解決と答えた（12-31）。**検証済み**（`mcr.microsoft.com/dotnet/sdk:10.0` のコンテナに届かない DNS `192.0.2.1` を指定）: 同じ文面・同じコード 11・同じ `ConnectToTcpHostAsync` の行が 10.2 秒後に出て、スタックに `System.Net.Dns` も `NameResolution` も出ない。接続拒否はコード 111 になる。23192 で「スタックに `System.Net.Dns` があれば DNS」と書いたのは誤りだったので、この返信で訂正した。**未検証**: DNS サーバーがエラーを返す場合の時間、Synology の DSM 側の設定。12-31 に別の利用者が同じ再現結果（名前解決）を書いた。報告者の返事はまだ無い |
| フォーラム [23119](https://forum.duplicati.com/t/23119/3) 英語とドイツ語が混ざる | 報告者の返事。毎回起きるのは、Firefox が終了時にサイトのデータを消す設定のため（**推測**）。違えば調べ直す |
| フォーラム [23094](https://forum.duplicati.com/t/23094/2) `ADDLOCAL=ALL` の MSI が巻き戻る | 報告者の `installer.log`。来たら読み、MSI の不具合なら直す |
| フォーラム [22649](https://forum.duplicati.com/t/22649/42) Jottacloud の 429 | 報告者の比較の結果 |
| フォーラム [22797](https://forum.duplicati.com/t/22797/4) 2.4.0.1 に上げた感想 | 報告者の返事。提案 #1（クラッシュのダイアログの文字のコピー）は手を付けていない |

### まだ返信していないもの（返信の文面は利用者の承認を取る）

なし（12-31）。

## `Fixes` を付け忘れない（利用者の指示 12-26）

**左の Issue の最後の PR には、必ず `Fixes` を書く**（ほかのリポジトリでは `Fixes duplicati/duplicati#N`）。画面の PR を ngclient と ngax の組で出すときは、**いつも ngclient の方に `Fixes`** を書く（理由: 「後の方に書く」と決めると忘れる）。canary が出たら、まずこの表を見る。

| Issue | `Fixes` を書く PR | 状態 |
|---|---|---|
| #5944 Storj で「N 個のファイルが無い」 | uplink.NET の修正（[uplink.net#58](https://github.com/TopperDEL/uplink.net/pull/58)）が入った版にパッケージを上げる Duplicati の PR | uplink.net#58 のマージと NuGet の新しい版を待つ。まだ PR なし |
| #8772 データの無いファイルの復元 | [#8778](https://github.com/duplicati/duplicati/pull/8778) | マージ待ち（`Fixes` 付き） |
| #4734 DSCP の印 | 最後のバックエンドの PR（まだ無い） | #8779（WebDAV と共通部分）は `Part of` |
| #4832 最初のバックアップの失敗、#4908 Storj のバックアップが壊れる | #8780 | テストの追加で両方閉じる |
| #5092 OAuth のトークンの取り消し | [documentation#92](https://github.com/duplicati/documentation/pull/92) | マージ待ち（`Fixes` 付き）。ドキュメントだけで閉じる（利用者の判断 01-01） |
| #5205 `use-ssl` の廃止 | 最後の段階の PR（まだ無い） | #8782 は `Part of`（段階 1〜3 の一部） |
| #3688 mail.ru | ngclient のプリセットの PR（まだ無い。2027-01-07 に返事が無ければ作る） | 待ち。ngax は `Part of` |
| #4622 二要素認証（TOTP） | ngclient の画面の PR（まだ無い。別セッション） | サーバー（`feature/two-factor-login`、#8672 待ち）・ngax・ServerUtil は `Part of` |
| #8308 IMAP・CalDAV・CardDAV | [documentation#80](https://github.com/duplicati/documentation/pull/80) | マージ待ち（`Fixes` 付き） |
| #5482 従量制の回線 | [documentation#81](https://github.com/duplicati/documentation/pull/81) | マージ待ち（`Fixes` 付き） |
| #2346 失敗したファイルの記録 | [documentation#82](https://github.com/duplicati/documentation/pull/82) | マージ待ち（`Fixes` 付き） |
| #2991 パスワードの変更 | [documentation#79](https://github.com/duplicati/documentation/pull/79) | マージ待ち（`Fixes` 付き） |
| #3255 VM のディスクイメージ | [documentation#85](https://github.com/duplicati/documentation/pull/85) | マージ待ち（`Fixes` 付き） |
| #3539 SQLite の排他ロック | [documentation#88](https://github.com/duplicati/documentation/pull/88) | マージ待ち（`Fixes` 付き） |
| #3689 xz | [documentation#89](https://github.com/duplicati/documentation/pull/89) | マージ待ち（`Fixes` 付き） |
| #3862 ZFS | [documentation#90](https://github.com/duplicati/documentation/pull/90) | マージ待ち（`Fixes` 付き） |
| #5166 nullable | [#8796](https://github.com/duplicati/duplicati/pull/8796) | `Fixes` 記載済み、マージ待ち |
| #2901 権限を絞ったログイン | ngclient の `feature/restricted-login`（下書きに記入済み） | 本体の [#8672](https://github.com/duplicati/duplicati/pull/8672) のマージのあと |

まだ決められないもの: #479（RAID 5 の画面と文書が揃ってから、閉じるかを kenkendk に任せる）、#2816（文書で足りるかは kenkendk の判断）、#7627（`ISSUES.md`）。

## documentation

- DatabaseTool cleanup が canary に収録されたら、databasetool.md の Verify and Cleanup に追加保存先の同期DB・dbpath・読み取り失敗時の保護を反映する。
- `--azure-blob-endpoint` が canary に収録されたら、Azure Blob のページにオプションと Azurite での使い方を書く。
- beta の表記は、1 件ずつタグの中身で確かめてから足す（理由: beta は cherry-pick で作られていて、canary のタグは beta の祖先ではない）。canary 2.4.2.102 までの変更が beta 2.4.2.2 にあるかは、上の「出ている版」の表。

版の書き方は「From canary 2.4.1.104 (2026-12-05) and beta 2.4.2.0」（利用者の判断 12-06「beta を残す」）。

- 開いている PR（9 本）: 上の表の #79〜#82・#85、[#83](https://github.com/duplicati/documentation/pull/83)（`cmdline://` のページの版。beta には無いので canary だけ）、[#86](https://github.com/duplicati/documentation/pull/86)（main にあった canary 2.4.2.100・101 の表記に beta を足す。25 ファイル 36 行。12-30 に 1 行を戻した: 並行実行は beta 2.4.2.2 に無い）、[#87](https://github.com/duplicati/documentation/pull/87)（canary 2.4.2.102 の分。下）。どれもレビューはまだ無い（12-30）。
- [#88](https://github.com/duplicati/documentation/pull/88)（12-31、`docs/sqlite-settings`、新しいページ「SQLite settings of the local database」と `SUMMARY.md`）: 既定の pragma、環境変数 `CUSTOMSQLITEOPTIONS_DUPLICATI` の書式、排他ロックの結果。新しいページにした理由: 「The local database」の最後の行を #86 が変えていて、同じページに足すと競合する。**検証済み**（master `15a263eb` の Release の CLI、Windows）: `journal_mode=DELETE;cache_size=-2000` で `-wal` が出ず、知らない名前は黙って無視される。**未検証**: サーバーから始めたバックアップ、Linux と macOS。
- [#89](https://github.com/duplicati/documentation/pull/89)（12-31、`docs/compression-modules`、新しいページ「Compression modules」と `SUMMARY.md`）: `zip`・`tgz`・`tzstd` の形式と拡張子、オプションと値、途中でモジュールを変えられること、`tar` での開き方。`Fixes duplicati/duplicati#3689`。開いている文書の PR 9 本と競合なし。
- [#90](https://github.com/duplicati/documentation/pull/90)（12-31、`docs/change-lists`、新しいページ「Change lists」、`SUMMARY.md`、file-system-watcher.md の関連オプション）: 一覧ファイルの書式、印の使い分け、一覧を信用する注意、スクリプトからの渡し方、併用できないオプション。`Fixes duplicati/duplicati#3862`。開いている文書の PR 10 本と競合なし。[duplicati#8757](https://github.com/duplicati/duplicati/pull/8757) がマージされたら「フルパスでない行は失敗する」を足す。
- [#87](https://github.com/duplicati/documentation/pull/87)（12-30、3 ファイル、`docs/canary-102-features`）: 帯域の共有（#8400）、グループとその予定（#8428・#8458・#8463、ngclient#1021）、`--notify-when-no-backup-for`（#8537）、RAID 5（#8538）と RAID 0 の画面（#8402、ngclient#1013）、Docker のイメージの PostgreSQL クライアント（#8525）。ほかの 7 本と `git merge-tree` で競合なし（**検証済み**）。`Fixes` は付けていない（理由: どの Issue もこの文書で閉じるものではない）。
  - 記述は canary 2.4.2.102 のタグのコードと、同梱の ngclient 0.0.260 の画面の文言で確かめた（**検証済み**）。canary を実際に動かしてはいない（**未検証**。PR にそう書いた）。画面の画像は無い。
  - beta 2.4.2.2 にもあるもの（タグの中身で確認）: タグとグループ表示・「Run group」（ngclient 0.0.260 が同梱されているため）、Docker のイメージの PostgreSQL クライアント。無いもの: 並行実行（`max-concurrent-tasks` は画面の設定欄だけで、C# のファイルには 1 つも無い。画面のファイルに当たった検索を「ある」と読み違えていた。beta にあるかは C# のファイルだけで検索する）、グループの予定の API、RAID、帯域の共有、`--notify-when-no-backup-for`、古い画面（ngax）のグループ。
  - 帯域は、#8400 の説明（等分）より後の実装に合わせて「合計が上限に収まる」と書いた（理由: 2.4.2.102 では、サーバーと同じプロセスのタスクは 1 つの上限を共有し、別プロセスのタスクだけが等分。`Runner.cs` の `m_sharesServerThrottle`）。
- 次の canary を待つ枝: `docs/mysql-source`（ef34b66a）と `docs/restore-to-storage`（ef36503e）。サーバー側は canary 2.4.2.102 と beta 2.4.2.2 にあるが、画面が同梱されていない。ngclient#1029・#1030 を同梱した canary が出たら、版 `X.X.X.X` を埋めて出す。後者では、WebDAV のページの「They are not written back to the server」の段落も新しい節へのリンクに直す（documentation#80 のマージ後）。

## リリースに合わせて出す知らせ（文面は利用者の承認を取る）

- 今出せる: なし（#2775 には 12-30 に帯域の共有を知らせた。beta 2.4.2.2 では同時に実行しないことも書いた）。
- 次の canary: #7206（保存先へ直接の復元）。画面の ngclient#1030 が同梱されたら（理由: 報告者が知らせてほしいと書いた）。
- 次の stable:
  - #8326（MSI の無人アップグレードでサービスが消える）: #8341 が入ったら。
  - フォーラム [23113](https://forum.duplicati.com/t/23113/3)（必須スクリプトのメールと出力）: #7583 と #8517。
  - フォーラム [23072](https://forum.duplicati.com/t/23072/6)（2 つ目の宛先が消せない）: ngclient#954。
  - フォーラム [22865](https://forum.duplicati.com/t/22865/5)・[23089](https://forum.duplicati.com/t/23089/2)（OneDrive の `#`・`+` を含む名前）: #7204。
  - フォーラム [23192](https://forum.duplicati.com/t/23192/10)（Docker と OneDrive で遅い。kenkendk が対応中）: 索引（beta 2.4.2.1）と #8528（canary 2.4.2.102）が入ったら、止めている検査を元に戻せる。
  - フォーラム [23066](https://forum.duplicati.com/t/23066/3)（MSI が `preload.json` を消す）: #8127。
  - フォーラム [22646](https://forum.duplicati.com/t/22646/17)（Linux でスワップに残る）: #8035。報告者は次の stable で上げると書いた。
- 次の stable で中身を確かめる: `--snapshot-provider` の既定（Native）と help が合っているか（b8ff2066）。

## 利用者の操作が要る確認

- 復元したディスクからの OS の起動: 起動できる OS の入ったディスクが要る。
- 管理者権限で確かめるスクリプトは [`run-admin-checks.ps1`](probes/windows-admin/run-admin-checks.ps1)（隣の `svc` に `Duplicati.WindowsService`・`Duplicati.Server`・`Duplicati.Library.WindowsModules` を self-contained で publish して使う。`-Rehearse` は管理者権限なしの予行）。今、これで確かめるものは無い。

## 次の定期実行を待つもの

- `stale` は定期実行のみなので、v11 を使った最初の実行の結果を確かめる。

## 気をつけること

- `CompactDisruptionTests` の `…5184Async` の注意: ファイルの大きさ（42,500 バイト）は、1 ボリュームに入るブロックの数に合わせてある。CPU が 3 個以下だとファイルが順に処理され、大きさが合わないとコンパクトが起きない。この辺りを変えたら `DOTNET_PROCESSOR_COUNT=3` でも流す（**検証済み**、Windows: 41,000〜44,000 で動き、40,500 以下と 44,971 では動かない）。
- **手元の Windows 11 で落ちるが、Duplicati のせいではないテスト**:
  - `Test_ImageFile_*_FAT32_RawBlocks_Async` の 6 件: Windows の BitLocker の機能が、バックアップの後に元のディスクへフォルダーを 4 つ作る（**検証済み**）。
  - `Test_ImageFileRestore_FullDisk_VirtualDisk("disk.vhd")`: Docker のコンテナの作成の時間切れ（**推測**）。
- **2.4.1.102・103 の MSI はサービスとして入れると失敗する**（#7987。canary 2.4.1.104（11-28）で直った）。サービスの失敗の報告が来たら、まずこの件かを確かめる。
- **stable 2.4.1.1・2.4.1.2 の Jottacloud の help は既定を誤っている**: 古いアップロードが既定なのに "false" と書いてある。stable の枝にしか無いので、ここからは直せない。聞かれたら伝える。
- **ubuntu の `CompactAndRestoreWorkWithLinkedDownloads`** がまた揺れたら、自分で PR を出す（利用者の方針）。
- ほかの spec の `page.reload()` 14 か所は触らない（12-31。理由: どれも、ページ経由の API 呼び出しや表示の確認のあとで再読み込みしていて、更新の途中ではない（読んで確かめただけ）。#8764 が入れば、途中の再読み込みもサーバーが受け付ける）。#8764 が入らずに同じ形で揺れたら、`networkidle` を待つ形にする。
- 手元の `../dup-buildws` は、ビルドの確認に使うので残す。

## エミュレーターを使う CI

利用者の方針（12-30）: エミュレーターで確かめられるものは CI に入れて、毎回確かめたい。

残っている作業と判断

- PostgreSQL の実サーバーを使うテストは `BRANCHES.md` の `test/postgresql-source-on-real-server` を参照。
- **接続先を変えられない保存先にオプションを足して、エミュレーターで試す。** GCS（fake-gcs-server）。→ GCS は [#8745](https://github.com/duplicati/duplicati/pull/8745)（12-30、マージ待ち）。OpenStack は [#8746](https://github.com/duplicati/duplicati/pull/8746)（12-30、マージ待ち。`ghcr.io/cscfi/docker-keystone-swift:2026.9.0` を使う。本物の Swift で一覧の不具合を 1 つ見つけて、同じ PR で直した。イメージの選び方と落とした候補は `BRANCHES.md` とこの下）。
   - 落とした候補と理由: `openstackswift/saio`（公式。認証が tempauth の v1 だけで、Duplicati は Keystone の v2 と v3 しか話せない）、`bouncestorage/swift-aio`（tempauth。2021 年で止まっている）、`jeantil/openstack-keystone-swift`（2018 年）、`romnikit/openstack-keystone-swift`（2020 年）、`sohonet/swift-keystone`（2018 年のリリースが土台）。
- S3 互換のサーバーを増やす。→ **見送り**（利用者の判断 12-30。S3 は RustFS だけでよい）。理由: SeaweedFS や Garage は RustFS と同じ「自前の S3 実装」で、足しても見える面が変わらない。MinIO は公式のリリースが終わっている。AWS 公式の S3 のローカル版は見つからない（公式にあるのは DynamoDB Local など）。LocalStack は 2026-03-23 から起動に認証トークンが要るので、fork の PR で動かせない。特定のサーバーだけで起きる不具合の報告が来たら、そのサーバーを足すことを考える。

エミュレーターが無いもの（本物のアカウントが要る）: Google Drive、OneDrive、SharePoint、Dropbox、Box、pCloud、Jottacloud、Mega、B2 の独自 API、Aliyun OSS、Tencent COS、Filen、Internxt。

## 自分の PR の CI（01-02）

- #8779 は macOS の IPv4・IPv6 両方で DSCP の設定と読み取りを CI で確認する。
- #8756 の Playwright の赤は ngax のテーマのテスト（`ngaxPages.spec.ts:167`）。#8761 が直す。そのまま。
- #8753 の Unit tests (ubuntu) の赤はテストホストの異常終了（`Connection.SignalSettingsChanged` で破棄済みの `IServiceProvider`）。#8760 が直す。そのまま。


## #8776 のレビュー（01-01、他の人の PR、Issue #8774）

- 01-01 利用者の指示: PR を出す前に必ずテストを通すことを、理由つきで丁寧に伝える（PR が 80 件、初めての投稿者の CI は自動で走らない、ランナーを他の PR と分け合う、出す人の責任）。[投稿済み](https://github.com/duplicati/duplicati/pull/8776#issuecomment-8269353832)（新しいコメント、利用者の承認 01-01。#8777 も同じと 1 文で触れた）。作者の返事待ち。**検証済み**（01-01）: 開いている PR は 80 件、この PR の実行は承認待ち（`action_required`）、待ち行列に 15 件。
- 01-01 3 回目（利用者の依頼）: 作者が db36f48a で、既定値を外し、メタデータだけに非 ASCII の名前があるテストに置き換え、説明を「単純な大文字化」に直した。作者は fork の Actions が無効でテストを流せていないと書いている。**検証済み**（Windows）: ビルド成功、触れたファイルに警告なし、`DirectListHandlerTests.SearchEntries*` 12 件成功。`BuildMetadataCondition` の 2 行を `LOWER()` に戻すと新しいテストだけ失敗する（テストは該当の行を通っている）。[投稿済み](https://github.com/duplicati/duplicati/pull/8776#pullrequestreview-6580125689)（承認せずコメントのレビュー、利用者の承認 01-01。理由: 作者自身のテスト実行がまだ無い、Linux と macOS は未検証）。コードの指摘は残っていない。fork の Actions を有効にして `Tests` を流し、リンクを付けるよう頼んだ。作者の返事待ち。
- 01-01 再レビュー（利用者の依頼）: 作者が 7e6ae489 で提案 2 つを入れた（大文字化、メタデータ検索のテスト）。**検証済み**（Windows）: ビルド成功、`DirectListHandlerTests.SearchEntries*` 11 件成功、変更ファイルに警告なし。[投稿済み](https://github.com/duplicati/duplicati/pull/8776#pullrequestreview-6579816636)（利用者の承認 01-01）。作者の返事待ち。内容: テストのローカル関数に既定値つきの引数がある（AGENTS.md に反する）。利用者の指示で、テストを通してから push すること、SDK が無ければ fork で `Tests` を `workflow_dispatch` で流すことを頼む（理由: テストしていない実装のレビューは負担が大きい。初回の投稿者は CI が自動で走らない）。
- [投稿済み](https://github.com/duplicati/duplicati/pull/8776#pullrequestreview-6579677371)（コメントのレビュー、利用者の承認 01-01）。作者かメンテナーの返事待ち。止めない提案 2 つ: 大文字化ならギリシャ語の語末シグマも拾える、`searchMetadata: true` のテスト。
- **検証済み**（Windows、265ec20e）: master にテストだけ足すと `SearchEntries_CaseInsensitiveFoldsNonAsciiAsync` が失敗（`*ZOË*` が 0 件）、PR では `DirectListHandlerTests.SearchEntries*` 11 件が成功。不具合は本物。メタデータ検索（`searchMetadata: true`）は PR のテストに無いので手で流し、同じ結果で SQL エラーなし。100 万行で `LOWER` 1.2〜1.4 秒に対し新しい関数 2.3〜3.3 秒。`ΟΔΟΣ` と `οδος` は小文字化では一致せず、大文字化なら一致する。
- **未検証**: Linux と macOS、PR の CI（確認時は未開始）。

## #8777 のレビュー（01-01、他の人の PR、Issue #8775）

- テストを fork の CI で通してから出す依頼は、ここには書かない（利用者の判断 01-01）。理由: 同じ作者の #8776 に「今回と今後の PR」として書いたので片方で足りる。作者が指摘に対応して再レビューするときに、テストを流したかを見て、流していなければそのとき伝える。
- [投稿済み](https://github.com/duplicati/duplicati/pull/8777#pullrequestreview-6579773031)（コメントのレビュー、利用者の承認 01-01）。作者かメンテナーの返事待ち。止めない指摘 2 つ: CLI の `SuffixArgWithAsterisk` とワイルドカード入りのパスで扱いが違う、復元まで通すテスト。
- **検証済み**（Windows、b9dca53c）: `Controller.RestoreAsync` にフォルダーのパス 1 つを渡すと、master は Warning・0 ファイル、PR は Success・2 ファイル（`restore-legacy` とデータベース無しの 4 通り）。`AFolderPathCoversItsContents` は master で失敗、PR で `RestoreFilterTests`・purge・選択フィルターの 28 件が成功。
- purge への影響: CLI は `SuffixArgsWithAsterisk` で、ngclient は `toExpression` で、ngax は `[<folder>.*]` で、既に中身まで広げている。変わるのは MCP と REST をそのまま呼ぶ場合だけ。
- **未検証**: Linux と macOS、MCP ツールそのもの、PR の CI（確認時は未開始）。
