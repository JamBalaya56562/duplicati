# 調べた open の Issue と結論

open の Issue を調べた結論。返事を待っているものは `WAITING.md`、出さない・やらないと決めたものは `DECISIONS.md` にあり、ここには重ねて書かない。
着手やコメントの前に、その Issue の今の状態とコードを確かめる（どれも調べた日の結論）。12-11 に、open の Issue 124 件がどれもここか `WAITING.md`・`DECISIONS.md` にあることと、閉じた Issue を消したことを確かめた（GitHub の一覧と GraphQL で突き合わせた）。

## 進めている計画

### #2775 ジョブの並列実行（12-10 から、利用者の指示「大きく変える必要があるものでも、計画を立てて少しずつ実装」）

kenkendk（12-04）は「今なら可能だが、進捗と停止・一時停止が 1 ジョブ分しかなく、包み直しと UI の作り直しが要る」と書いた。各段階は、単独で入れても動きが変わらない順にした。並列数の設定は最後の段階まで既定 1 なので、それまでは今と同じ動き。ブランチと PR は `BRANCHES.md`。

1. **プロセス全体の設定を操作ごとに**: `--force-locale`・`--use-background-io-priority` はマージ済み（#8259）。`--log-http-requests`・`--log-socket-data` もマージ済み（#8285）。スナップショットは 12-12 に調べた（下の「段階 1 のスナップショット」）。SQLite の一時フォルダーは直さない（`DECISIONS.md`）。`--tempdir` は `TempFolder` が `AsyncLocal` で、すでに操作ごと（12-11 に確かめた）。
   - **段階 1 のスナップショット**（12-12 の調べ）:
     - VSS の作成そのもの: 直すものは無い。VSS は同時に 1 つしか作れないが、`VSS_E_SNAPSHOT_SET_IN_PROGRESS` は 3ec82404967dde59c123e226bc2565361d5ba104（10-31）で `--vss-timeout` まで 10 秒おきにやり直す。同じプロセスの 2 つのタスクでも同じ（**推測**、管理者の権限が無く実物の VSS では試していない）。Linux の LVM・macOS の名前は GUID でタスクごと。
     - **直した 1（`fix/snapshot-shared-process-state`）: `SeBackupPrivilegeScope`**（`WindowsModules/SeBackupPrivilegeScope.cs`）はプロセスのトークンの特権を有効にし、終わるときに「始めたときの状態」に戻す。トークンはタスクの間で共有なので、A・B の順に始めて A が先に終わると、B の途中で特権が切れる。**検証済み**（12-12、同じ API で SeShutdownPrivilege を使った手元の試し: 「A 終了後、B 実行中」で False）。影響は `--backupread-policy` を off 以外にし、特権のあるサーバー（サービス・管理者）で 2 つ以上を並べたとき（既定は off）。B のその後のファイルの開きが特権なしになる（**推測**）。直し方: プロセスで 1 つの参照カウント（最初が有効にし、最後が戻す）。
     - **直した 2（同じブランチ）: `--vss-use-mapping` のドライブ文字**（`Common/IO/DefineDosDevice.cs`）は空いている文字を探してから `DefineDosDevice` を呼ぶ。2 つのタスクがその間に同じ文字を選ぶと、2 つ目の定義が 1 つ目を覆い、1 つ目のタスクが別のスナップショットを読む。**検証済み**（12-12）: 同じ文字の 2 度目の定義は成功し、文字は後の先を指す。2 つのタスクが同じ文字を選ぶこと自体はタイミング次第（**推測**、錠が無いことはコードで確かめた）。直し方: 選んで定義するまでをプロセスの錠で囲み、`QueryDosDevice` で空きを確かめる。既定は off。
     - **macOS の APFS: 壊れる**。**検証済み**（12-12、利用者の Mac の実機、macOS 27.2.1、SIP 有効、フルディスクアクセスあり。CI は fork の Actions が 422「disabled」で使えなかった）: 同じボリュームで `create-apfs-snapshot.sh` を 2 つ同時に走らせると、3 回とも `tmutil localsnapshot` が同じ日時（同じ名前）を返し、スナップショットは 1 つしかできない。2 つ目の `mount_apfs` は `Resource busy` で失敗し、その後始末の `tmutil deletelocalsnapshots <日時>` が共有のスナップショットを消す。成功した側（rc=0）は、スナップショットも mount も無い空のフォルダーを手にする。約 2 秒ずらすと名前は別で、片方を消してももう一方は読めた。Duplicati が空の mount 先を読んだときの動きは試していない（**推測**: 元のファイルが全部無いように見え、消えたものとして記録されうる）。直した: `fix/apfs-snapshot-same-second`（作成を 1 つずつにし、前の作成と同じ秒に作らない）。利用者の Mac で変更前は赤・変更後は緑（12-12、**検証済み**、詳細は `BRANCHES.md`）。
     - 気づいたこと（直していない）: `remove-apfs-snapshot.sh` は名前が com.apple.TimeMachine.* でないと `tmutil deletelocalsnapshots <mount 先>` でボリュームのローカルスナップショットを全部消す。`MacOSSnapshot` は作成の出力に `snapshot_name` が無いと `duplicati-<GUID>` を渡すのでこの経路に入るが、作成に失敗したときは `SnapshotPath` が null で削除自体を呼ばない（コードを読んだ。**推測**）。
     - Linux の LVM: 名前は GUID で別。空きエクステントを最大 1000 取るので、同じ VG で 2 つ目は「空きが足りない」で失敗しうる（**推測**、失敗として出るだけでデータは混ざらない）。
2. **走っているタスクの一覧**（`IQueueRunnerService.GetActiveTasks()`、既定の本体は今のタスクを返す）。`RunImmediatelyAsync` で走るタスクは含めない。
   - 2a. 全タスクに効く操作（一時停止・再開、帯域の変更）: マージ済み（#8286）。
   - 2b. タスク ID で探す操作（`TaskQueueService`、MCP の `FindQueuedTask`）: `feature/active-tasks-stop-by-id`（2a の上）。
   - 2c. 「このバックアップは走っているか」の 8 か所: `feature/active-tasks-backup-running`（2b の上）。強制削除はサーバー全体を一時停止するので、段階 4 で扱う。
   - 2d. 「何か走っているか」（`UpdateInstallService`・`QueueCompletionActionService`・`SystemStatusService`・`StatusService`）: `feature/active-tasks-anything-running`（2c の上）。これで `GetCurrentTask()` を呼ぶのは待ち行列自身だけになる。
3. **タスクごとの進捗**: `feature/active-tasks-progress`（2d の上、12-12）。`IProgressStateProviderService` を TaskID ごとに。`/api/v1/progressstate` に taskid、serverstate に `ActiveTasks` を足す（`ActiveTask` はトレイ・ServerUtil・ngax が読むので残す）。systemstatus に一覧を足す。websocket の進捗はもともと TaskID を持つ。
4. **キューの並列数**（12-12）: 4a `feature/queue-concurrency`（設定・選び方・`Terminate`）、4b `feature/queue-share-speed-limits`（帯域の等分）。run-after は直すものが無い（後に走るバックアップは、前のバックアップが終わってから待ち行列に入るので重ならない）。4c `feature/queue-schedule-groups`（タグの予定は全ジョブの終わりで進める。タグの検索の修正 `fix/schedule-tag-lookup` が要る）。以下は当初の計画: サーバーの設定（既定 1）。同じ DB・同じバックアップのタスクは同時に走らせず、次に走れるものを選ぶ。`Terminate` は全部を待つ。サーバーの帯域の上限をタスクの間で分ける（今はタスクごとに上限まで、`Runner.cs:196-238`）。スケジューラーのタグのまとまり（最後のジョブで予定を進める、`Scheduler.cs:1112-1127`）と run-after を扱う。
5. **画面と文書**（12-12）: ngclient は依頼文 `ngclient-handoffs/2775-concurrent-tasks.md`（設定の欄、状態バーに全タスクと停止、ホーム、古いサーバーとの互換）。ngax は `feature/ngax-concurrent-tasks`（設定の欄とホーム。状態バーの複数の進捗はまだ）。documentation は `docs/concurrent-tasks`（731e9500d0879f521a7b3f78264c414b2201701c、fork に push、「Scheduling and running backups in order」に節を足した）。文書の PR は、サーバーの変更がタグに入って版が決まってから（本文の `<version> (<date>)` を埋める）。画面の説明と画像は ngclient が入ってから足す。

### #2030 容量でバックアップの版を消す（12-10 から、#2775 と同じ進め方）

kenkendk（2016）: 容量は足した後でしか分からない。古い版を消しても新しい版が使うデータは空かないので、空けるには compact が要る。mahadi（2021）: 上限に近づいたら通知が欲しい。`--quota-size` は保存先の容量の報告用で、版は消さない。

1. **`--keep-size`**: マージ済み（#8267）、canary 2.4.2.100（12-12）に入った。バックアップと `delete` の後、推定が上限に収まるまで古い版を消す。最新の版は残す。
2. **消した分を空ける**: マージ済み（#8287）、canary 2.4.2.100 に入った。上限に収まるまで、空く量の多いボリュームから compact する（既定の `--threshold` では、無駄のあるボリュームが 2 個以上ないと compact しない）。
3. **上限に近づいたときの警告**: `feature/keep-size-near-warning`（master の上、12-12）。最新の版だけで上限に近づいたら警告する（`--quota-warning-threshold` と同じ式）。消して収まる限り推定は毎回上限の近くになるので、推定全体ではなく最新の版で見る。
4. **画面と文書**（12-12）: ngclient は ngclient#1002（12-12、ngclient のセッションが出した）。ngax は `feature/ngax-keep-size`。documentation は [documentation#65](https://github.com/duplicati/documentation/pull/65)（12-12、「Retention settings」に「Size limit」の節）。画面の欄と警告が版に入ったら足す。

### #5166 Nullable 対応（1 つの PR でライブラリ 2 つずつ、kenkendk の段取り）

#8288（`SQLiteHelper`・`Backends`）と #8289（`UsageReporter`・`ResultSerialization`）は 12-12 にマージされた。`OAuthHelper`・`Encryption` は `chore/nullable-oauthhelper-encryption`、`Compression`・`DynamicLoader` は `chore/nullable-compression-dynamicloader`、`Logging`・`Common` は `chore/nullable-logging-common`、`Modules.Builtin`・`Snapshots` は `chore/nullable-modules-snapshots`（12-12）、`RestAPI`・`Interface` は `chore/nullable-restapi-interface`（12-13）（どれも PR は出さない、利用者の指示）。残るライブラリ（02e29afe の時点で `#nullable enable` の無いファイルの数）は、`Utility` 37、`Main` 71。csproj で有効にしたら、ファイルごとの `#nullable enable` の行も消す（kenkendk）。

### #1374 保存先のサブフォルダー（12-03、利用者の判断「一覧の上限の問題を先に」）

- サブフォルダーそのものは作らない。kenkendk は 2025-05 に #6209 で「分けること自体は解決と思わない。全件の確認がフォルダーごとの一覧になり遅くなる」と書いた。
- 件数が多いと一覧が欠けるバックエンドを直した（Box #8149、OpenStack #8154、Filejump #8155。どれも canary 2.4.1.104（12-05）と beta 2.4.2.0 に入っている）。close の提案は `WAITING.md`。
- FTP（Pure-FTPd）は直すものが無い（12-03、`stilliard/pure-ftpd` 1.0.50 で検証済み）。サーバーの `LimitRecursion` で一覧が切られ、ファイル名で絞る案も「Out of memory during globbing」で使えない。BackendTool の `list` は `PureFTPdTruncatedListing` で止まる。回避は、サーバーの上限を上げるか、リモートボリュームを大きくするか。
- 28 個のバックエンドの一覧の読み方を確かめた（subagent。Box・OpenStack・Filejump・FTP は私がコードで確認）。
  - 問題なし: S3 互換（Minio・AWS の両クライアントとも 2,345 件を確認）・Azure・B2・Dropbox・Google Drive・GCS・OneDrive・AliyunOSS・TencentCOS・Internxt・DrimeCloud・Mega・Rclone。
  - 1 回の応答で全部を返す（サーバー側の上限は避けられない）: WebDAV・SFTP・SMB・Jottacloud・pCloud・Filen・TahoeLAFS。
  - SDK の中で不明: Storj・SharePoint。MovistarCloud はソースが無い。

## 調べて「作らない・今はしない」としたもの

### #519 スリープから起こしてバックアップ（12-03、利用者の判断「調査まで」。作らず、返信もしない）

起こす仕組みは無い（検索で確認）。バックアップ中は `SetThreadExecutionState(ES_SYSTEM_REQUIRED)` でスリープを防いでいる（`ProcessController.cs:163`）。Windows なら、再開フラグ付きの待機タイマーで作れる（ドキュメント根拠、試していない）。ただし電源オプションの「スリープ解除タイマーの許可」が要る。この PC はそれが無効で、モダンスタンバイなので試せない。Linux は `rtcwake` などで root が要る。回避策は、タスク スケジューラの「スリープを解除する」タスク。

### #479 RAID バックエンド（12-03、利用者の依頼「どう思うか」）

- 複製の部分は実装済み: 2 つ目以降の宛先（`AdditionalTargetURLs`、stable 2.3.0.0 から）。2 つ目の宛先からの復元は #7929。
- 束ねる部分は作るのを勧めない。宛先が 1 つ消えるとバックアップ全体が壊れる。一覧・検証・compact を宛先をまたいで扱う必要がある。rclone の union でできる。
- 「複製は 2 つ目以降の宛先で、束ねるのは rclone の union で」と書いて閉じてよいかを聞く下書きは、12-03 に利用者の判断で投稿を保留した（理由の指定なし）。

### #191 シャットダウンの前にバックアップ（12-03、利用者の依頼「実装済みか」）

- 今あるもの: サーバーの `QueueCompletionAction`（Shutdown など）と、ngclient の「Start all backups」のダイアログ。canary 2.4.1.103 から入っている。stable にはまだ無い。
- 無いもの: OS の終了に割り込む形（`WM_QUERYENDSESSION` などは無い）。確実に動く形にはならないので、作るのは勧めない（推測）。作るなら Windows のサービスの preshutdown が一番現実的。
- 「Start all backups で後からシャットダウンできる。閉じてよいか」と聞く下書きは 12-03 に見せたが、投稿の返事は無い（未投稿）。出すかは `DECISIONS.md` の #191・#2769 の行。

### #866 ネットワークごとの速度制限

従量制の接続での延期は #8145 で入った。#866 はネットワークの見分け（SSID・ゲートウェイ）が別に要るので、手を付けていない（12-03）。

## Issue ごとの結論（ここに無い open の Issue は `DECISIONS.md` か `WAITING.md`）

「要望・未実装」はどれも、コードに無いことを grep で確かめた（11-28、canary 2.4.1.104・stable 2.4.1.1）。

| Issue | 結論 |
|---|---|
| #8295 Nobara 44 で起動時にスタックオーバーフロー | **再現しない**（12-12、**検証済み**、Docker Desktop の `fedora:44`、2.4.1.2 の cli RPM、`/etc/localtime` を Australia/Sydney、`LANG=en_AU.UTF-8`）。libicu 77.1-4（今の updates）でも、報告者と同じ 77.1-3（koji から入れた）でも `duplicati-server --help` は exit 0。Duplicati 側でここに届くのは `TimeZoneHelper.GetTimeZones()`（`Server/Program.cs:2025` の `--webservice-timezone` の値の一覧、`SystemInfoProvider.cs:481`）で、全時刻帯の `DisplayName` を ICU で作る。2.4.1.0 の落ち方は ICU の `udat_open`（日付の書式）の中で、時刻帯に限らない。素の Fedora 44 では起きないので、Nobara 固有の何か（別の ICU・ICU_DATA など）と見る（**推測**）。Duplicati の不具合とは見ていない。報告者に環境の情報（ICU の環境変数・ライブラリ、`LANG=C`・`TZ=UTC` での結果）を頼む返信を投稿した（12-12、利用者の承認あり、[コメント](https://github.com/duplicati/duplicati/issues/8295#issuecomment-7651302359)）。返事を待つ。wslc は使わない（利用者の指示、12-12、動きが不安定なため）。 |
| #520 アイドル時だけ実行 | サービスとして動くサーバーからは操作の有無が見えない（`GetLastInputInfo` はログオン中のセッションだけ）。OS ごとに別の実装が要る（12-02） |
| #525 友人間のバックアップ・#2689 snap・#3949 flatpak・#6182 ディストリのリポジトリ・#1922 openSUSE・#4494 WD MyCloud・#5649 FreeBSD・#5599・#5662 インストールスクリプト | 配布の仕組みか大きな新機能で、ここからは作れない。#6182 には 12-07 に RPM のリポジトリの要望が足された |
| #1724・#5912 再起動（Web UI・API） | 自分を起動し直す仕組みが無い。キューやスケジューラーが Web サーバーの DI の中にあり（`Program.cs` 334〜341 行）、Web サーバーだけを作り直せない。画面は ngclient |
| #1739 サービスのユーザー・#5675 macOS の Agent の権限 | OS ごとの仕組みが要り大きい |
| #1740 コマンドラインのバックエンド | 設定の形から決める新しいバックエンドで、設計が大きい |
| #1775・#3255・#5554 可変長ブロック | 要望・未実装。#5554 は `DECISIONS.md` |
| #1845 復元のハッシュ不一致の再試行 | 復元の処理の設計の変更で大きい |
| #1918 Yandex・#3688 mail.ru・#3583 ADLS Gen2・#6058 Oracle Cloud・#6365 Terabox | 試せるアカウントが無い。Yandex は WebDAV を絞っている（2022 年のコメント）。mail.ru の WebDAV は有料の契約だけ（推測）。Oracle は新しい SDK が要る |
| #1969 詳細オプションの別ページ・#1970 型付きのオプション | 要望・未実装。#1970 は全オプションの作り直し。値が要るオプションに値が無いと知らせる部分は、`CommandLineArgumentValidator.ValidateOptionValue` がすでに警告している |
| #2012 暗号の鍵ファイル・#2991 鍵ラップでのパスワード変更 | 鍵の作り方を決めることになり、間違えると復元できなくなる。メンテナーの判断が要る |
| #2149 他人の共有フォルダー | Google 側の仕様 |
| #2189 検証用 JSON に MD5・SHA1 | 送ったときのハッシュを DB に持つ必要があり、スキーマの変更が要る |
| #2229 Windows 10 で遅い | 2017 年からの漠然とした報告で、再現の手順が無い |
| #2238 バックアップのグループ | 主な作業が画面（ngclient）。順次実行は run-after で一部できる |
| #2267 macOS の /Volumes | 画面の要望で、macOS が無いと確かめられない |
| #2317 アーカイブの中身で重複排除・#3671 部分スナップショット・#3862 ZFS・#4032 MySQL のソース | 要望・未実装 |
| #2346 dlist に結果の要約・#2365 ログを別の DB に | 置き場所の設計の変更で、kenkendk も形を決めていない |
| #2466 ブロックサイズの提案 | kenkendk も「釣り合いが難しい」としている。AutoTune（#6925）は復元の並列数だけ |
| #2583 スパースファイルの残り（読むときに穴を飛ばす） | 復元側は #8130 で入った。穴を飛ばしても、ファイル全体のハッシュはゼロのバイトも通す必要があり、減るのはブロックのハッシュと読み取りの分だけ（推測、未計測）。計測してから決める |
| #2633 ローテーションするドライブ | スクリプトの引数は `--run-script-with-arguments` でできる |
| #2653 トレイから開くとタブが増える | kenkendk が「開いているタブを確実に見分ける方法が無い」と答えている |
| #2667 モバイル・#2901 権限レベル・#4389 Linq2Db・#5421 System.CommandLine・#5440 RTL・#5457 画面の比較テスト・#5594 Passkey・#4622 TOTP | 要望・未実装で、大きい |
| #2816 一時ファイルをメモリに | Jojo-1000 の試作が 2024-01 に延期 |
| #2885 設定の取り込みで DB のパスを使う | kenkendk が「意図した動き」と答えている。サーバー・ngax・ngclient の 3 つに手が要る |
| #3013 PostgreSQL・MariaDB を DB に | SQLite 前提の SQL が全体にある |
| #3081 バックアップをフォルダーとしてマウント | FUSE・WinFsp の実装が無く、大きい |
| #3150 言語と日付の書式 | en-GB で dd/mm と 24 時間で出る。ISO の日時の表示は ngclient #953 で入った。言語と書式を分けるのは ngclient の設定の追加 |
| #3478 メモリで圧縮の並列数を決める | 2018 年の作りでの報告。今の圧縮がボリュームをメモリに持つかは確かめていない（推測では一時ファイル） |
| #3536・#5830・#7270 | 候補にしなかった（#3536 は 11-12 にコメント済み、#7270 の起動メディアは大きい） |
| #3539 SQLite の排他ロック | DB を複数のスレッドから使っているので、排他ロックでは成り立たない |
| #3689 xz | 書き込める .NET のライブラリの追加が要る。tar+gzip・tar+zstd はある |
| #3819 帯域に応じた自動設定 | 要望・未実装 |
| #4734 DSCP | 依頼者の Windows はグループ ポリシーが無いとアプリが付けた TOS を捨てる（ドキュメント根拠）。`HttpClientHandler` には `ConnectCallback` が無い。依頼者は Windows の QoS ポリシーで解決している |
| #4798 macOS 12.5 で復元の一覧が undefined | 2022 年の Mono 版の報告で、macOS をここで試せない |
| #5092 バックアップを消したら OAuth のトークンを取り消す | ts678 が「1 つの AuthID を複数のジョブで使うのは正当」と反対。形が決まっていない |
| #5205 `use-ssl` の廃止 | 既定を TLS ありに変えるとコマンドラインの利用者が壊れる。kenkendk が「壊すか猶予期間か」を選んでいない |
| #5242 dindex から直接復元 | #7985 は脇の部分だけ |
| #5482 従量制の回線で止める | 延ばすのは #8145 で入った。残りは実行中のバックアップを止めることで、作っていない |
| #5663 パッケージ ID の osx→macos | NginxL が 12-05 に作業を名乗った |
| #5677 OpenStack の接続テスト | Swift のフォルダーは接頭辞だけで、作る対象が無い。コンテナが無いときは 404 で `FolderMissingException`（コードから。本物の Swift では未検証） |
| #5759 トークンの family | TrayIcon と ServerUtil の作り直しが要る |
| #5915 LIST の結果を DB に流しながら書く | BackendManager の一覧を `IAsyncEnumerable` で返す作り直しが要り、kenkendk も「そうなってから見直す」 |
| #6152 DB 再作成を途中から続ける | 再作成の途中の状態を保存する仕組みが要り、大きい（12-10 に利用者と話した） |
| #6305 インデックスの生成を BackendManager へ | kenkendk が「先に DB アクセスをスレッドセーフに」と書いた大きな作り直し |
| #6578 WAL・自動修復・サービス | WAL とサービスは済み（11-13 にコメント）。残りの壊れた DB の自動修復は、作り直しを勝手に始めるのが危ないので作らない |
| #7627 N 時間成功していない警告 | kenkendk は「外から見張る Console の役目」と答えた（却下はしていない） |
| #1996 DB と一時フォルダーを置くディスクの勧め | documentation 側の話 |
| #5605 OneDrive の WebDAV | 認証が非標準で、どのクライアントでも失敗する |
| #6557 Docker Hub の署名 | kenkendk が 2025-10-31 に保留 |
| #2049・#2272・#2468・#3683・#4216・#4832・#4845・#4908・#5944・#6051 | 報告者の情報待ち。再現できず、原因と修正の関係は推測でしかない（#2272 の OneDrive は Graph に置き換わった。#2468 の一覧のクエリの形は残るが、速さは未計測） |
| #5793 Linux・Docker で Storj が落ちる | uplink の segfault。別プロセスにするのは大きい |

## フォーラムで手を付けないもの（12-02 に見直した。済んだものは消した）

- 22798（OneDrive の根を元にすると BadRequest）: OneDrive のアカウントが無く試せない。
- 22506（2.3.0.3 で S3 の資格情報が使われない）・22554（OneDrive で compact 中に止まる）・22560（macOS で 2.3.0.4 が起動時に落ちる）: 古く、再現の手がかりが無い。
- 22998（Pop!_OS でトレイのアイコンが 2 つ）・22873（e_sqlite3.dll の中でクラッシュ）・22970（トレイからブラウザーが開かない）: kenkendk が対応中。ここに Linux のデスクトップは無い。
- 23032・22982・22871・22855: kenkendk が「次の版で直す」と答え済み。
