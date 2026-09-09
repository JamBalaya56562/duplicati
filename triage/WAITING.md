# 待っているもの（ブランチ以外）

ほかの人の返事やリリースを待っているものだけを書く。片付いたら行を消す（経過は残さない）。
Issue・PR・フォーラムの状態は 12-05 01:30（JST）に全部確かめ直した。ブランチと PR は `BRANCHES.md`。

## 返事を待っている Issue・スレッド

- フォーラム [23094](https://forum.duplicati.com/t/23094/2)（2.4.1.2 の GUI の MSI を 2.3.0.4 のころの `FORSERVICE=true ADDLOCAL=ALL REMOVE=…ShortCut…` で入れると巻き戻る）: 12-05 に利用者の承認で返信した。2.4 から `ADDLOCAL=ALL` が `DuplicatiServiceFeature`・`DuplicatiTlsCertsFeature` も含むこと（2.3.0.4 と 2.4.1.2 のタグの `Duplicati.wxs` で確認）と、ドキュメントの「Automated installation with a service」の例を案内した。巻き戻しの原因は未確認で、2.3.0.4 で手で入れた「Duplicati」サービスが残っている（同じ名前の ServiceInstall）という推測を書き、`installer.log` の最初の `Return value 3` の前の行を頼んだ。ログが来たら読み、MSI の不具合なら直す。
- フォーラム [23080](https://forum.duplicati.com/t/23080/2)（Debian 13 で全ディスクを選ぶと `/dev/sda` の Permission denied）: 12-05 に利用者の承認で返信した。root で動くパッケージのサービス（`duplicati.service` に `User=` が無い）を `systemctl enable --now duplicati` で使うよう案内し、Linux のディスクのイメージにはスナップショットが無い（VSS は Windows だけ）ので PostgreSQL は `pg_dump` でも取るよう勧めた。返事があれば読む。
- **フォーラムの確認（12-04 夕方、ログインした内蔵ブラウザで 1.5 秒の間隔、回数制限なし）**: 追っている 33 本を全部読んだ。私たちの投稿のあとの返事は 23072 #4（stenp のお礼、リリース待ちはそのまま）・22962 #3（Eni_Ki のお礼、11-16、することなし）・22649 #38（kenkendk、`--jottacloud-legacy-upload` の既定の説明）と #39（SulfurRacoon、公式 CLI の解析。利用者の判断で 3 番を #8160 で直し、12-04 に #40 で知らせた。返事があれば読む）。12-01 以降の新しいスレッドで返事の無いものは 12-05 の時点で無い（23080・23094 に返信した）。23089 は 12-05 に返信した（下の「リリースを待っている知らせ」の 22865 の行）。

- フォーラム [22782](https://forum.duplicati.com/t/22782/4)（2 つ目以降の宛先からの復元、#7929・ngclient #839/#884 を案内）: 12-02 に投稿。返事があれば読む
- フォーラム [22346](https://forum.duplicati.com/t/22346/10)（`:` を含むフォルダー、2.4.0.0 で直ったと案内）: 12-02 に投稿。返事があれば読む
- フォーラム [22369](https://forum.duplicati.com/t/22369/6)（状態アイコン、#7331 が stable 2.4.1.0 に入ったと案内。アイコンは試していない）: 12-02 に投稿。返事があれば読む
| 相手 | 何を待っているか |
|---|---|
| [#611](https://github.com/duplicati/duplicati/issues/611#issuecomment-7439626713) | kenkendk の答え。12-05 に `--pause-schedule`（#8132・ngclient#970）が canary に入ったと知らせ、足りないものが無いか・閉じてよいかを聞いた。旧 UI（ngax）には欄が無い |
| [#3710](https://github.com/duplicati/duplicati/issues/3710#issuecomment-7439625462) | こちらからすることはない（12-05 に削除ボタン #8131・ngclient#969 を知らせた。キューの並べ替えが残るので開いたまま） |
| [#7740](https://github.com/duplicati/duplicati/issues/7740) | 報告者の確認。canary 2.4.1.102（11-14）と stable 2.4.1.1（11-26、#7753・#7988）に入ったと知らせた。102・103 の MSI は使わない（`MSI-1939` の件、下） |
| [#7665](https://github.com/duplicati/duplicati/issues/7665) | 夜間の結果の報告。11-26 に #7744 が stable 2.4.1.1 と linuxserver の ls320 に入ったと知らせた |
| [#7270](https://github.com/duplicati/duplicati/issues/7270)・[#5830](https://github.com/duplicati/duplicati/issues/5830) | こちらからすることはない（#7270 は kenkendk のコメントで質問ではない。#5830 は kenkendk が報告者にログを頼んだ） |
| フォーラム [22861](https://forum.duplicati.com/t/22861/4)・[22796](https://forum.duplicati.com/t/22796/2)・[22797](https://forum.duplicati.com/t/22797/2)・[22753](https://forum.duplicati.com/t/22753/2)・[22734](https://forum.duplicati.com/t/22734/2)・[22649](https://forum.duplicati.com/t/22649/37) | 返事。22797 は 12-02 に #8122（警告と起動エラーへの注記）を知らせた（/22797/3）。報告者の提案 #1（クラッシュのダイアログの文字のコピー）は未着手。22649 は 12-04 に #8160（割り当てのやり直し）を #40 で知らせた。#8160 は 12-04 にマージ（入った知らせは「リリースを待っている知らせ」）。報告者の返事を待つ |

## ngclient のセッションに渡すのを待っている依頼

12-02 から利用者が ngclient のセッションに依頼できる。条件（サーバーの PR のマージなど）がそろったものから文を渡す。

- #1152 のバックアップのログ画面にサーバーのログを混ぜる: ngclient 側は [ngclient#972](https://github.com/duplicati/ngclient/pull/972)（12-04、`codex/combined-backup-log`）で出ている。サーバー #8152 は 12-04 にマージ、旧 UI は #8169。12-05 にサーバー側のマージを ngclient のセッションに伝えた（利用者が依頼文を渡した）。

## マージされて取りかかれる作業

- `feat/more-option-value-ranges`（`--cpu-intensity` などの範囲）: #8165 は 12-05 にマージされ、master 9c6333cf に rebase 済み。同じテストを流し直して PR を出す（枠が空いたら）（本文は `pr-drafts/more-option-value-ranges.md`）。ngclient のセッションには 12-05 に依頼を渡した（利用者経由。範囲が 12 個に増えること、`Maximum` の無い範囲があること、`ValueRange` を一般的に読む入力検証を作ってほしいこと）。ngclient#126 は ngclient 側で検証が動いてから閉じる。
- Minio クライアントの廃止（#8153、12-05 にマージ）の続き: ngax は [#8188](https://github.com/duplicati/duplicati/pull/8188)（12-06）。ngclient は引き継ぎ文 `ngclient-handoffs/remove-minio-client.md` を利用者が渡すのを待つ。documentation（S3 のページの `--s3-client` と Minio の説明、`restoring-from-a-point-in-time.md` の「AWS client が要る」）は **#8153 の入った canary が出てから**直す（理由: ドキュメントは出ている版の振る舞いを書く。canary 2.4.1.104（12-05）には入っていない）。documentation の #61 の「`--s3-client=aws` で」の言い回しも、そのときに見直す。

## リリースを待っている知らせ

- **canary 2.4.1.104（12-05、タグ `v2.4.1.104_canary_2026-12-05`、GitHub のプレリリース 09:58 UTC）が出た**。master 48403d3a（#8165 まで）の上の版上げで、12-05 10:29 UTC 以降にマージされた #8153・#8167〜#8176 は入っていない（タグの log で確認）。#8126・#8128・#8131・#8132・#8152・#8156・#8160 は入っている（同）。同梱の ngclient は 0.0.256 で、#908・#940・#954・#969・#970 を含む（compare で確認）。Issue 14 件・フォーラム 6 件の知らせの下書きは `issue-drafts/canary-notices-1205.md`（12-05、利用者の承認待ち。出したものから下の行を消す）。documentation への追記は別に進める。
- 12-05 にマージされた #8153・#8167〜#8176 の分（次のタグに入ったら）: #7664（#8174、別のデータフォルダーの警告）に知らせる。#1152 の旧 UI（#8169）は ngclient#972 と合わせて知らせる。#2663・#2825・#3085・#5102 はテストだけの PR で閉じたので知らせない。documentation の S3 のページから Minio クライアントの説明を外す（#8153）。

- Nextcloud / ownCloud の宛先: ngclient [#956](https://github.com/duplicati/ngclient/pull/956) が 12-03 にマージされ、kenkendk が #616・#4628 を閉じた。入った canary が出たら、documentation の宛先の一覧に足す。旧 UI 側は #8156 で 12-04 にマージされた。
- 「直った」の知らせは、canary か stable のタグにその修正が入ってから出す（中身で確かめる）。canary 2.4.1.104（11-28）の分は 11-28 に、canary 2.4.1.104（12-05）の分は 12-05 に出した（Issue 14 件・フォーラム 6 件、下書きは `issue-drafts/canary-notices-1205.md`）。
- documentation の `configuretool.md`（#8128、canary 2.4.1.104（12-05）に入った）: 表に `--secret-provider`・`--secret-provider-pattern` を足す。フォーラム 22792 には 12-05 に知らせた。
- フォーラム [23066](https://forum.duplicati.com/t/23066/2)（MSI の更新で preload.json が消える）: #8127 がマージされ、canary か stable のタグに入ったら「入った」と短く知らせる。
- Movistar Cloud（#8059、#6835）: 11-29 にマージ。canary に入ったら、ドキュメント（`movistar-cloud-destination.md`・`destination-overview.md`・`SUMMARY.md`・CLI と backendtester の一覧）に「canary X から無い」と書く。
- documentation（12-01 にマージされた #8085〜#8092 の分）: canary に入ったら足す。`--auto-recreate-missing-database`（#8089）をオプションの説明に、`.duplicati-ignore`・`--exclusion-file`（#8086）をフィルターのページに、`--purge-damaged-volumes`（#8090）を purge-broken-files のページに、ServerUtil の `export-log`（#8092）を ServerUtil のページに。#8088（復元を待っているタスクより前に）と `/tasks/stop`（#8102、12-01 にマージ）は API の説明に要るかを確かめる
- documentation の list のオプション（#8100、canary 2.4.1.104（12-05）に入った）: `--list-missing-from-source` を足す。#2669 には 12-05 に知らせた。
- #8102（全部停止、Part of #3179）・#8103（旧 UI の版の一覧、Part of #72）・#8105（段階の文、Refs #4121）: 12-01 にマージ。#3179 と #72 は ngclient 側の PR が閉じる（ngclient 側は利用者が渡した）。canary に入ったら、documentation の API の説明に `/tasks/stop` を足すか確かめる。
- documentation（12-02 にマージされた分、canary 2.4.1.104（12-05）に入った）: 報告モジュールのページ（Prometheus、#8108）、`--skip-existing-files`（復元のオプション、#8101）、`--run-when-destination-connected`（スケジューラー、#8098）、`--throttle-upload-schedule`・`--throttle-download-schedule`（帯域、#8099）を足す。#3362・#6304・#2921 には 12-05 に知らせた。
- documentation [#60](https://github.com/duplicati/documentation/pull/60)（12-02、stable 2.4.1.2 の分）: 一時ファイルの権限（#8094）の節を足し、Jottacloud の stable の既定の注記を 2.4.1.2 にも広げた。canary だけと書いた 20 行は、タグの中身と cherry-pick された PR で、どれも stable 2.4.1.2 に無いのを確かめた（直さない）。**#8094 が canary に入ったら**、一時ファイルの節を「from canary X and stable 2.4.1.2」に直す。#60 がマージされるのを待つ。
- documentation [#61](https://github.com/duplicati/documentation/pull/61)（12-02、`unfreeze` コマンド、canary 2.4.1.104）: CLI のページに「Restoring from archive storage」を足し、S3・Azure の「復元の前に手で戻す」を直した。マージを待つ。#8123 は 12-02 にマージされた。**canary に入ったら**、`pr-drafts/docs-restore-unfreeze.md` の段落をその canary の版で足す。
- ローカル DB の版 23（#8075、`BlocklistHash` の `Hash` の索引）: 11-30 にマージ。canary に入ったら、documentation の `technical-details/database-versions.md` に「Version 23: canary X」を足す（今は Version 22: 2.4.1.0 まで）。
- stable 2.4.1.2（11-30 にタグ）は 2.4.1.1 に #7969・#8094・#8011 の 3 つだけを足したもの（12-01、タグ間の log と差分で確認）。この節のほかの知らせ（#8065・#8066・#8072・#8077・#7204・Movistar・DB 版 23・snapshot-provider の help）はどれも入っていないので、次の canary・stable を待つ
- フォーラム [22865](https://forum.duplicati.com/t/22865/5)（OneDrive から `#` を含む名前を読むと FileMissingException。12-05 に利用者の承認で、#7204 は canary にあり stable 2.4.1.1・2.4.1.2 には無い、stable に入ったら知らせると返信した）と [23089](https://forum.duplicati.com/t/23089/2)（2.4.1.2 の OneDrive への sync で `#`・`+` を含む名前が失敗）: #7204 が stable に入ったら知らせる。#7204 はファイル名もエンコードする（`ToUrlPath`、テスト `ARemoteNameIsEncodedToo`）。23089 には 12-05 に、canary 2.4.0.100 から直っていて stable に入ったら知らせると返信し、消しても続く `FolderMissingException` はログのエラーの行（パス）を頼んだ。返事が来たら読む。stable 2.4.1.1・2.4.1.2 には無い（中身で確認、12-01）。
- `--snapshot-provider` の help: stable 2.4.1.0 の help は「Vanara が既定」と誤っている。master と canary は b8ff2066 で直っている。次の stable で、既定の Native と help の両方が入ったかを中身で確かめる。コードで直すものは無い。
- ドキュメント: stable に入ったものは「canary X と stable Y から」と両方を書く（利用者の判断 11-26）。stable が出たら、canary だけの記述が stable に入ったかを中身で確かめて足す。documentation の開いている PR はこちらの #60・#61（マージ待ち）。

## close を提案して返事を待っている Issue（2 件、12-05 01:30（JST）に open を確認）

kenkendk が閉じるのを待つ。`test/` のブランチで `Closes` を付けている Issue が先に閉じられたら、`Closes` を外すか、その PR を出さない。

- 全部: #2620（07-17、--read-write-timeout などの共通の時間切れ）・#2263
- 出さないものと理由は `DECISIONS.md`。

## 気をつけること

- **2.4.1.102・103 の MSI はサービスとして入れると失敗する**（#7987、私たちの #7753 が原因。#7988 で直り、canary 2.4.1.104 から入っている。102・103 だけの問題）。サービスの失敗の報告が来たら、まずこの件かを確かめる。
- **`ImageFileRestoreTests.Test_ImageFileRestore_FullDisk_VirtualDisk("disk.vhd")` が手元で失敗したことがある**（11-18）: Docker（Testcontainers）への要求の 100 秒の時間切れと見ている（推測）。再実行では成功。再現したら、どの要求が切れるかを見てから直す。
- **ubuntu の `CompactAndRestoreWorkWithLinkedDownloads` の揺れ**は #7858 で直った（11-16）。マージ後も揺れたら自分で PR を出す（利用者の方針）。

## 片付けを待っているもの（消すのは利用者の指示があってから）

- fork のプローブの枝 `probe/macos-integration-crash`（12-02、#8119 の macOS のクラッシュの確認用。#8119 は 12-03 にマージされたので、消してよいか聞く）
- fork のプローブの枝 `probe/preload-upgrade`・`probe/preload-upgrade-fix`・`probe/preload-late-rep`・`probe/preload-opt2`（12-02〜03、フォーラム 23066 と #8127 の MSI の確認用。late-rep は `RemoveExistingProducts` を後ろに移すとリリース版からの WiX ビルドへのアップグレードでファイルのほとんどが消えた結果、opt2 は採用した案 2 の 17 ジョブ。#8127 がマージされたら消してよいか聞く）
- Docker のイメージ（12-03、#8137 の S3 互換の確かめ用。利用者の許可でダウンロード）: `chainguard/minio:latest`・`rustfs/rustfs:1.0.6`・`dxflrs/garage:v2.1.0`・`chrislusf/seaweedfs:latest`・`localstack/localstack:latest`（最新版はアカウントのトークンが要り使えなかった）・`stilliard/pure-ftpd:latest`（12-03、#1374 の FTP の確かめ用）。コンテナ `minio-rm`（chainguard/minio、12-03、Minio クライアントの削除の確かめ用）は停止して残してある（`pftp`・`minio-list` は 12-03 の夕方には既に無かった）。コンテナは片付け済み。消してよいか聞く
- 手元のフォルダー: `../dup-buildws`（全ブランチのビルド確認、残す）。
- 11-29 の速さの調べの残り（試しの change は 11-29 に捨てた）: scratchpad の `exprec`（データと記録で 3GB 超）、`exprec/tools` の dotnet-trace（55MB）。
