# 調べた open の Issue と結論

open の Issue を調べた結論。返事を待っているものは `WAITING.md`、出さない・やらないと決めたものは `DECISIONS.md` にあり、ここには重ねて書かない。
着手やコメントの前に、その Issue の今の状態とコードを確かめる（どれも調べた日の結論）。12-17 に、open の 106 件がどれもここか `WAITING.md`・`DECISIONS.md` にあることを確かめた（GitHub の一覧と突き合わせ。#8378 だけが新しく、下に足した）。閉じた Issue はその日に消した。

## 進めている計画

### #2775 ジョブの並列実行（12-10 から、利用者の指示「大きく変える必要があるものでも、計画を立てて少しずつ実装」）

kenkendk（12-04）は「今なら可能だが、進捗と停止・一時停止が 1 ジョブ分しかなく、包み直しと UI の作り直しが要る」と書いた。各段階は、単独で入れても動きが変わらない順にした。並列数の設定は最後の段階まで既定 1 なので、それまでは今と同じ動き。ブランチと PR は `BRANCHES.md`。

1. **プロセス全体の設定を操作ごとに**: `--force-locale`・`--use-background-io-priority` はマージ済み（#8259）。`--log-http-requests`・`--log-socket-data` もマージ済み（#8285）。スナップショットは 12-12 に調べた（下の「段階 1 のスナップショット」）。SQLite の一時フォルダーは直さない（`DECISIONS.md`）。`--tempdir` は `TempFolder` が `AsyncLocal` で、すでに操作ごと（12-11 に確かめた）。
   - **段階 1 のスナップショット**（12-12 の調べ）:
     - VSS の作成そのもの: 直すものは無い。VSS は同時に 1 つしか作れないが、`VSS_E_SNAPSHOT_SET_IN_PROGRESS` は 3ec82404967dde59c123e226bc2565361d5ba104（10-31）で `--vss-timeout` まで 10 秒おきにやり直す。同じプロセスの 2 つのタスクでも同じ（**推測**、管理者の権限が無く実物の VSS では試していない）。Linux の LVM・macOS の名前は GUID でタスクごと。
     - **直した 1（#8298 でマージ済み、12-13）: `SeBackupPrivilegeScope`**（`WindowsModules/SeBackupPrivilegeScope.cs`）はプロセスのトークンの特権を有効にし、終わるときに「始めたときの状態」に戻す。トークンはタスクの間で共有なので、A・B の順に始めて A が先に終わると、B の途中で特権が切れる。**検証済み**（12-12、同じ API で SeShutdownPrivilege を使った手元の試し: 「A 終了後、B 実行中」で False）。影響は `--backupread-policy` を off 以外にし、特権のあるサーバー（サービス・管理者）で 2 つ以上を並べたとき（既定は off）。B のその後のファイルの開きが特権なしになる（**推測**）。直し方: プロセスで 1 つの参照カウント（最初が有効にし、最後が戻す）。
     - **直した 2（同じブランチ）: `--vss-use-mapping` のドライブ文字**（`Common/IO/DefineDosDevice.cs`）は空いている文字を探してから `DefineDosDevice` を呼ぶ。2 つのタスクがその間に同じ文字を選ぶと、2 つ目の定義が 1 つ目を覆い、1 つ目のタスクが別のスナップショットを読む。**検証済み**（12-12）: 同じ文字の 2 度目の定義は成功し、文字は後の先を指す。2 つのタスクが同じ文字を選ぶこと自体はタイミング次第（**推測**、錠が無いことはコードで確かめた）。直し方: 選んで定義するまでをプロセスの錠で囲み、`QueryDosDevice` で空きを確かめる。既定は off。
     - **macOS の APFS: 壊れる**（直した。#8299 でマージ済み、12-13）。**検証済み**（12-12、利用者の Mac の実機、macOS 27.2.1、SIP 有効、フルディスクアクセスあり。CI は fork の Actions が 422「disabled」で使えなかった）: 同じボリュームで `create-apfs-snapshot.sh` を 2 つ同時に走らせると、3 回とも `tmutil localsnapshot` が同じ日時（同じ名前）を返し、スナップショットは 1 つしかできない。2 つ目の `mount_apfs` は `Resource busy` で失敗し、その後始末の `tmutil deletelocalsnapshots <日時>` が共有のスナップショットを消す。成功した側（rc=0）は、スナップショットも mount も無い空のフォルダーを手にする。約 2 秒ずらすと名前は別で、片方を消してももう一方は読めた。Duplicati が空の mount 先を読んだときの動きは試していない（**推測**: 元のファイルが全部無いように見え、消えたものとして記録されうる）。直した: `fix/apfs-snapshot-same-second`（作成を 1 つずつにし、前の作成と同じ秒に作らない）。利用者の Mac で変更前は赤・変更後は緑（12-12、**検証済み**、詳細は `BRANCHES.md`）。
     - `remove-apfs-snapshot.sh` の「ローカルスナップショットを全部消す」分岐は直さない（12-16）。理由: 通常の流れでは入らない。`create-apfs-snapshot.sh` は名前が分からなければ exit 1 で終わり、`MacOSSnapshot` はそのとき削除を呼ばない（コードを読んだ。`man tmutil` ではマウント先を渡すとそのディスクの分を全部消す。実行はしていない）。
     - Linux の LVM: 名前は GUID で別。空きエクステントを最大 1000 取るので、同じ VG で 2 つ目は「空きが足りない」で失敗しうる（**推測**、失敗として出るだけでデータは混ざらない）。
2. **走っているタスクの一覧**（`IQueueRunnerService.GetActiveTasks()`、既定の本体は今のタスクを返す）。`RunImmediatelyAsync` で走るタスクは含めない。
   - 2a. 全タスクに効く操作（一時停止・再開、帯域の変更）: マージ済み（#8286）。
   - 2b. タスク ID で探す操作（`TaskQueueService`、MCP の `FindQueuedTask`）: マージ済み（#8296、12-13）。
   - 2c. 「このバックアップは走っているか」の 8 か所: マージ済み（#8311、12-15）。強制削除はサーバー全体を一時停止するので、段階 4 で扱う。
   - 2d. 「何か走っているか」: マージ済み（#8337、12-16）。これで `GetCurrentTask()` を呼ぶのは待ち行列自身だけになる。
3. **タスクごとの進捗**: マージ済み（#8358、12-17）。`IProgressStateProviderService` を TaskID ごとに。`/api/v1/progressstate` に taskid、serverstate に `ActiveTasks` を足す（`ActiveTask` はトレイ・ServerUtil・ngax が読むので残す）。systemstatus に一覧を足す。websocket の進捗はもともと TaskID を持つ。
4. **キューの並列数**（12-12）: 4a `feature/queue-concurrency`（設定・選び方・`Terminate`、[#8382](https://github.com/duplicati/duplicati/pull/8382)、12-18 にマージ）、4b `feature/queue-share-speed-limits`（帯域の等分）。run-after は直すものが無い（後に走るバックアップは、前のバックアップが終わってから待ち行列に入るので重ならない）。4c `feature/queue-schedule-groups`（タグの予定は全ジョブの終わりで進める。要るタグの検索の修正は #8300 でマージ済み）。以下は当初の計画: サーバーの設定（既定 1）。同じ DB・同じバックアップのタスクは同時に走らせず、次に走れるものを選ぶ。`Terminate` は全部を待つ。サーバーの帯域の上限をタスクの間で分ける（今はタスクごとに上限まで、`Runner.cs:196-238`）。スケジューラーのタグのまとまり（最後のジョブで予定を進める、`Scheduler.cs:1112-1127`）と run-after を扱う。
5. **画面と文書**（12-12）: ngclient は [ngclient#1009](https://github.com/duplicati/ngclient/pull/1009)（12-18、利用者の指示で #8382 より先に出した。並列数の欄は 12-18 の #8382 のマージで効くようになった）。依頼文は `ngclient-handoffs/2775-concurrent-tasks.md`（設定の欄、状態バーに全タスクと停止、ホーム、古いサーバーとの互換）。ngax は `feature/ngax-concurrent-tasks`（設定の欄とホーム。状態バーの複数の進捗はまだ）。documentation は `docs/concurrent-tasks`（686a59431902（12-13 に main へ rebase）、fork に push、「Scheduling and running backups in order」に節を足した）。文書の PR は、サーバーの変更がタグに入って版が決まってから（本文の `<version> (<date>)` を埋める）。画面の説明と画像は ngclient が入ってから足す。

### #2030 容量でバックアップの版を消す（12-10 から、#2775 と同じ進め方）

kenkendk（2016）: 容量は足した後でしか分からない。古い版を消しても新しい版が使うデータは空かないので、空けるには compact が要る。mahadi（2021）: 上限に近づいたら通知が欲しい。`--quota-size` は保存先の容量の報告用で、版は消さない。

1. **`--keep-size`**: マージ済み（#8267）、canary 2.4.2.100（12-12）に入った。バックアップと `delete` の後、推定が上限に収まるまで古い版を消す。最新の版は残す。
2. **消した分を空ける**: マージ済み（#8287）、canary 2.4.2.100 に入った。上限に収まるまで、空く量の多いボリュームから compact する（既定の `--threshold` では、無駄のあるボリュームが 2 個以上ないと compact しない）。
3. **上限に近づいたときの警告**: マージ済み（#8297、12-13）。最新の版だけで上限に近づいたら警告する（`--quota-warning-threshold` と同じ式）。消して収まる限り推定は毎回上限の近くになるので、推定全体ではなく最新の版で見る。
4. **画面と文書**（12-12）: ngclient は ngclient#1002（12-13 にマージ）。ngax はマージ済み（#8301、12-13）。documentation は [documentation#65](https://github.com/duplicati/documentation/pull/65)（12-13 にマージ済み、「Retention settings」に「Size limit」の節）。画面の欄と警告が版に入ったら足す。
5. **残り**: 実装は無い。どの PR も `Part of #2030` だったので自動では閉じない。12-18 に canary 2.4.2.101 の知らせを投稿済み（close の打診は書いていない）。close を尋ねるコメントは出さずに待つ（利用者の判断 12-19、理由の指定なし。知らせを出した翌日だったため）。 代わりに、古くなった「Size limit」の節（UI に欄が無いと書いていた）と近づいたときの警告を直す [documentation#72](https://github.com/duplicati/documentation/pull/72)（12-19、`Fixes duplicati/duplicati#2030`）を出した。マージで閉じる。

### #8308 IMAP・CalDAV・CardDAV をバックアップ元に（12-14、WebDAV の部分を実装、PR は控えている）

- kenkendk の返事（12-14、[コメント](https://github.com/duplicati/duplicati/issues/8308#issuecomment-7693315584)）: オープンソースの貢献（IMAP・CalDAV・MariaDB など）はオープンソースのまま受け入れ、商業上の理由では断らない。これを受けて利用者の指示で WebDAV をバックアップ元にする部分を作った（`feature/webdav-folder-source`、`BRANCHES.md`）。PR は控えている（開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。IMAP は `feature/imap-source`（12-14、利用者の指示、PR は出さない）。
- 作業中に見つけた別件 2 つ（リモートのソースを Windows で復元すると出る日時の警告、sync が書き込み先のフォルダーを作らない）は #8351・#8352 で直った（12-16・12-17 にマージ）。

- 返信済み（12-13、[コメント](https://github.com/duplicati/duplicati/issues/8308#issuecomment-7672242890)）: 有料機能と重なるので MIT に入れるかはメンテナーの判断、と分けて書いた。Radicale での結果、足りないもの、IMAP は新しいソースが要ること。メンテナーが望めば WebDAV をバックアップ元にする部分を作ると申し出た。

- 要望: IMAP（メール）・CalDAV（予定）・CardDAV（連絡先）を、Microsoft 365・Google と同じようにバックアップ元にしたい（mnaiman、12-12、コメントなし）。同じ要望の Issue は無い（`IMAP`・`CalDAV OR CardDAV` で検索）。
- 今の作り（コードで確認）:
  - Microsoft 365・Google Workspace のソースは `proprietary/` にあり、Duplicati Inc のライセンス（本番利用にはサブスクリプション）。だから「同じものを MIT で作るか、有料の側に入れるか」はメンテナーの判断になる。
  - MIT の側でバックアップ元になれるのは `SourceProvider/Builtin`（PostgreSQL・MSSQL・Hyper-V）と、`IFolderEnabledBackend` を持つ保存先（File・S3・SMB・SFTP・Box・Dropbox・Google Drive・OneDrive・iDrive e2）。`SourceProviderLoader.CreateSourceProviderAsync` がそれを `BackendSourceProvider` で包む。
  - WebDAV の保存先は `IFolderEnabledBackend` を持たないので、今はバックアップ元にできない。CalDAV・CardDAV は WebDAV の拡張で、予定と連絡先は 1 件ずつ `.ics`・`.vcf` のリソースになる。WebDAV に `IFolderEnabledBackend`（`ListAsync(path)` と `GetEntryAsync(path)`）を足せば、Nextcloud などのファイルと一緒に、予定と連絡先もファイルとして取れる見込み。
  - IMAP には保存先もソースも無い。MailKit は送信モジュール（`Modules.Builtin`）がすでに使っていて、`ImapClient` も同じパッケージに入っている。新しい依存は要らない。
- **検証済み**（12-13、`tomsquest/docker-radicale` latest、master の BackendTool）: Radicale に予定 2 件と連絡先 1 件を入れ、今の WebDAV の保存先で次ができた。
  - `list`: 利用者の下でカレンダーとアドレス帳がフォルダー（`cal/`・`book/`）として、その中で `event-1.ics`・`event-2.ics`・`contact-1.vcf` がファイルとして見える。
  - `get`: 中身はそのままの iCalendar・vCard。
  - `put`: 新しい `.ics` を置くと 201 で入り、CalDAV の `calendar-query` で VEVENT として返る（戻す方向も使える）。
- 足りないもの（コードで確認）: WebDAV の `IFolderEnabledBackend`。バックエンドへの復元は `RestoreDestinationProviderLoader` で TODO のまま（WebDAV に限らない）。カレンダーの表示名や色などコレクションの属性はファイルにならず、無いカレンダーへ戻すときは先に作る必要がある（**推測**）。
- IMAP は別の話で、ソースを新しく作る必要がある（MailKit の `ImapClient`）。有料の Microsoft 365・Google と並ぶ機能なので、MIT で作るかはメンテナーの判断。

### #6621・#4753 UTF-8 でないファイル名（Linux）（12-15、利用者の判断「完全な案で対応したい」、B 案で実装済み、#8387）
- 経緯: 11-28 は「今は直さない」。12-15 に他者の PR #8322（漏れた名前に警告を出すだけ）をレビューして、除外フィルターに掛かる名前でも警告が出る点をコメントした。 #8322 は、フィルターに掛かる名前では警告しないよう直されて 12-15 にマージされた。
- WSL で確かめたこと（12-15、**検証済み**、Latin-1 の名前 `M`+0xFC+`ller`）: .NET の一覧は U+FFFD になり `File.Exists` は False。不正なバイトを単独のサロゲート（U+DCFC）にしても .NET は `EF BF BD` に変えるので見つからない。libc の `open()` で開いたハンドルを `FileStream` に渡すと読める。Microsoft.Data.Sqlite も Newtonsoft の JSON（UTF-8 で読み戻し）も単独のサロゲートを U+FFFD にする。
- 方針: B（完全な案）。不正なバイトを元に戻せる印付きの文字列にして DB と dlist に保存し、ファイルへのアクセスは libc 経由。保存形式が変わるので #6621 で設計を相談してから実装する。
- A 案の未検証点（12-15、利用者の指示「UIDVALIDITY 以外の A 案の未検証点を検証して」）:
  - 同じパスの 2 件（**検証済み**、Windows、同じパス `M\uFFFDller.txt` で中身の違う 2 件を返すテスト用ソース）: バックアップは「Warning」で `DuplicatePath`（`FileEnumerationProcess.cs:518`、`known.Add(r.Path)` が先の 1 件だけを通す）。後の 1 件は入らない。2 回目のバックアップも同じ警告で、変更 0。一覧・復元とも先の 1 件の中身。つまり A でも 2 件目は黙って消えず、警告になる。
  - どちらが「先」か（**検証済み**、WSL）: .NET は Latin-1 の 2 つの名前を同じ `M U+FFFD ller.txt` で 2 件返す。readdir の順は ext4 では作った順に関係なく同じ（ハッシュ順）、tmpfs では新しい順。どちらが残るかはファイルシステム次第。
  - 復元した名前（**検証済み**、WSL の ext4）: .NET で U+FFFD の名前を書くと `4d ef bf bd 6c 6c 65 72…`（U+FFFD の UTF-8）になる。元のバイト列には戻らない。
  - ついでに見えたこと（**検証済み**）: .NET の `Directory.Delete(recursive)` は UTF-8 でない名前を含むフォルダーを消せない（`Directory not empty`）。
  - A で置き換える呼び出し（**検証済み**、grep で数えた）: `SnapshotBase`・`NoSnapshotLinux` のパスを受けるもの 14 個（一覧 2、存在 2、属性、サイズ、更新・作成時刻、open、シンボリックリンク先、メタデータ、特殊ファイル、ハードリンク ID）。エントリーに生のバイト列を持たせて、これらを libc で呼ぶ形になる（**推測**）。
- B 案の検証（12-15、利用者の指示「B を検証する」、スクラッチパッドのプローブ `codec/probe.cs`）:
  - 試した符号化: UTF-8 として正しくないバイトを U+EF00+バイト（U+EF80〜U+EFFF、私用領域）にする。本物の名前にこの範囲の文字があれば、その 3 バイトを同じように 1 つずつ逃がす。こうするとどのバイト列にも文字列の形が 1 つだけ決まる。
  - 往復（**検証済み**）: ランダムなバイト列 30 万件（28.7 万件が UTF-8 として不正）で「バイト→文字列→バイト」「文字列→バイト→文字列」の失敗 0。正しい UTF-8 の名前（ウムラウト、日本語、絵文字、Cygwin・SFM の私用文字 U+F001）は今と同じ文字列のまま。
  - 衝突（**検証済み**）: Latin-1 の `M`+0xFC と `M`+0xF6 は `M U+EFFC ller` と `M U+EFF6 ller` で別になる。本物の `M U+EFFC ller`（バイト `ee bf bc`）は `M U+EFEE U+EFBF U+EFBC ller` で、Latin-1 の名前とぶつからない。
  - 互換の穴（**検証済み**）: 今までのバックアップに本物の U+EF80〜U+EFFF の名前があると、新しい読み方では Latin-1 のバイトとして読まれ、違う名前で復元される。新しい形式のバックアップに印を付けて、印のあるものだけを読み替える必要がある（設計で決めること）。
  - SQLite・JSON（**検証済み**）: 符号化した名前は Microsoft.Data.Sqlite と Newtonsoft（UTF-8 で読み戻し）のどちらでもそのまま残る（私用領域の文字は正しい Unicode なので）。
  - 今の版で復元したとき（**検証済み**、Windows、master 7b141ba2 の CLI）: `M U+EFFC ller.txt` などの名前は、バックアップも復元もそのままの名前・中身で通る。つまり古い版で新しい形式のバックアップを復元すると、私用領域の文字の入った名前（Linux では `ee bf bc` のような正しい UTF-8、**推測**）で中身は正しく出てくる。
  - 見ていないこと: Windows の NTFS の名前に入りうる対になっていないサロゲート（同じ種類の問題、**未検証**）。
- 設計の相談を投稿した（12-15、利用者の承認あり、[コメント](https://github.com/duplicati/duplicati/issues/6621#issuecomment-7707133060)）。聞いたこと: 印は dlist の manifest の新しい項目でよいか（`Version`・`Encoding` を変えると古い版が読まない、`VolumeBase.VerifyManifest`）、U+EF80〜U+EFFF の範囲でよいか、まず Linux だけでよいか。
- kenkendk の答え（12-15）: 方針・範囲とも了承。版の番号は上げず manifest の印で。`PathString` を先に別の PR で、性能の測定つきで。Linux と macOS を同時に、Windows は後。→ `PathString` は #8343 で出し、その旨と今後の方針（manifest の印は `"PathEncoding": 1`、macOS も対象）を返信した（12-16、利用者の承認あり、[コメント](https://github.com/duplicati/duplicati/issues/6621#issuecomment-7743102947)）。本体は `feature/raw-byte-file-names`（中身とやり直すことは BRANCHES.md の同名の節）。

### #1724 Duplicati の再起動（12-16 に kenkendk が「fixed」で閉じた）

- API は #8312、ngax のボタンは #8347 でマージ済み。ngclient のボタンは [ngclient#1008](https://github.com/duplicati/ngclient/pull/1008)（12-18、子セッション、CI 緑）。残りはと documentation の API の説明（documentation にサーバー API のページが無いので保留）。

### #5166 Nullable 対応（1 つの PR でライブラリ 2 つずつ、kenkendk の段取り）

マージ済み: #8288・#8289・#8353・#8354。残りは全部 `chore/nullable-*` のブランチにあり（中身と土台は `BRANCHES.md`）、PR は出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。これで #5166 の対象は全部。csproj で有効にしたら、ファイルごとの `#nullable enable` の行も消す（kenkendk）。

### #1374 保存先のサブフォルダー（12-03、利用者の判断「一覧の上限の問題を先に」）

- サブフォルダーそのものは作らない。kenkendk は 2025-05 に #6209 で「分けること自体は解決と思わない。全件の確認がフォルダーごとの一覧になり遅くなる」と書いた。
- 件数が多いと一覧が欠けるバックエンドを直した（Box #8149、OpenStack #8154、Filejump #8155。どれも canary 2.4.1.104（12-05）と beta 2.4.2.0 に入っている）。12-06 に close を提案した（[コメント](https://github.com/duplicati/duplicati/issues/1374#issuecomment-7446970657)）。
- 12-16 に kenkendk が「#6209 と同じ話」とコメントした。close の提案への答えは無いので、こちらからはこれ以上出さない（理由: 判断はメンテナーに渡した）。
- 12-07 に mebtte（1,000 件しか返さない WebDAV）が close の提案に 👎。12-19 に追加のコメントを投稿（[issuecomment-7861158541](https://github.com/duplicati/duplicati/issues/1374#issuecomment-7861158541)、利用者の承認）: その場合はボリュームを大きくしても約 250 GB で天井に当たり、close の提案は誤りだったと認めた。#6209 の比較は「長い一覧が終わる場合」の話で、件数の上限や時間切れでは終わらないので、サブフォルダーは 1 回ごとの一覧を上限内に収める意味がある、と書いた（kenkendk の見立てへの一部反論、利用者の確認済み）。サーバー名を尋ねた。mebtte とメンテナーの返事待ち。
- 12-19 WebDAV のサービスの調査（各社の資料を読んだ範囲、動かしていない）。サブフォルダー自体は標準（MKCOL、Duplicati も使っている）で、標準に無いのは一覧のページ送り。Duplicati の WebDAV の一覧は 1 回きり（Depth: 1、ページ送りなし）。
  - 1 回の応答に上限: 坚果云 750 件（[help](https://help.jianguoyun.com/?p=2064)、ページ送りありとあるが方法は書かれていない。超えると一覧が欠けるはず、未検証）、Stalwart の maxResults（超えると 507）。
  - ページ送りの方法が公開: Yandex Disk の `?offset=&amount=`（[資料](https://yandex.ru/dev/disk/doc/en/reference/propfind-folder-contents.md)）。一覧が切れた報告は見ていない。
  - 1 フォルダーの件数に上限: MyDrive 1,000（2010）、web.de 3,000（2024、Zotero のフォーラム）。SharePoint は「リストビューのしきい値」で 413。
  - 上限が 1 回の応答の型で、ページ送りがあるなら、サブフォルダーより WebDAV の一覧のページ送りの対応が筋。mebtte の 1,000 件のサーバーは不明（返事待ち）。
  - 返事が来たら（利用者 12-19）: この調査を根拠に、上限の種類（1 回の応答・1 フォルダー・ゲートウェイ）とページ送りの方法がサービスごとに違うので、WebDAV 全体で統一的に直すのは難しい旨を伝える。下書きは利用者の承認を取る。
- FTP（Pure-FTPd）は直すものが無い（12-03、`stilliard/pure-ftpd` 1.0.50 で検証済み）。サーバーの `LimitRecursion` で一覧が切られ、ファイル名で絞る案も「Out of memory during globbing」で使えない。BackendTool の `list` は `PureFTPdTruncatedListing` で止まる。回避は、サーバーの上限を上げるか、リモートボリュームを大きくするか。
- 28 個のバックエンドの一覧の読み方を確かめた（subagent。Box・OpenStack・Filejump・FTP は私がコードで確認）。
  - 問題なし: S3 互換（Minio・AWS の両クライアントとも 2,345 件を確認）・Azure・B2・Dropbox・Google Drive・GCS・OneDrive・AliyunOSS・TencentCOS・Internxt・DrimeCloud・Mega・Rclone。
  - 1 回の応答で全部を返す（サーバー側の上限は避けられない）: WebDAV・SFTP・SMB・Jottacloud・pCloud・Filen・TahoeLAFS。
  - SDK の中で不明: Storj・SharePoint。MovistarCloud はソースが無い。

### 復元の遅さ（Issue なし、12-17 に #8372 の調べで見つけた、利用者「調べる」）

二分探索で、段差は 2 つと分かった（12-17〜18、**検証済み**）。計り方: Windows の CLI、小さいファイル 10 万個、各ビルドで repair してそのビルドの DB を作り、復元だけを 1 回計る。Defender が約 2 コア使う中で、揺れは ±50 秒ほど（master は 552 秒と 501 秒）。

| ビルド | 秒 |
|---|---|
| stable の土台 23faaeab・11-16 の 0d0109cd4・11-27 の #8028 | 278・282・257 |
| #8084（#8085 の直前） | 258 |
| **#8085**（restore-to-temporary-name、私たちの PR） | 439 |
| #8362（#8368 の直前） | 423 |
| **#8368**（kenkendk の more-robust-out-folder-restore） | 496 |
| #8343・master 8d4626b5 | 503〜505・501 |

- **#8085（+約 180 秒）**: 元の場所に無いファイルごとに、出力先にあるかの確認（`FileProcessor.cs` 436 行）と、終わったときの名前の変更（`RenameFile`、出力先の確認 `VerifyPath` を 2 回）を足した。出力先の確認を外した（`--allow-restore-outside-target-directory=true`）測り方でも 137 → 219 秒で、ファイル操作だけで約 80 秒、残りの約 95 秒は足した `VerifyPath` 3 回分。あるかの確認は、`VerifyTargetBlocksAsync` と retarget（343 行）ですでに調べたことの繰り返しなので省ける（**推測**。省くブランチは下の #8383）。
- **#8368（+約 70 秒）**: `IsPathInsideTarget` が、出力先から書くパスまでの全部の段を 1 つずつ調べてリンクをたどるようにした（前は最後にある段だけ）。リンクのすり替えへの守りで、意図した強化（コメントに「フォルダーは途中で変わりうるので、次のパスに使い回さない」）。
- 出力先の確認はもともと重い: #8054 でも確認ありの 262 秒が、確認なしでは 137 秒。
- #8085 の重複した確認を消すブランチ `perf/restore-reuse-target-exists`（[#8383](https://github.com/duplicati/duplicati/pull/8383)、12-18 にマージ）: 新しいファイルごとの存在確認が 3 回から 2 回になる。テストは RestoreToTemporaryNameTests など 20 本通り、足したテストは「別名にした後に存在を不明に戻す行」を消すと落ちる（**検証済み**）。ただし 10 万ファイルの時間は fix 532・487 秒、master 518・510 秒で、揺れの中に埋もれて速くなったとは言えない（**検証済み**）。PR 本文にもそう書いた。
- #8368 の重さは今は kenkendk に知らせない（12-18 利用者「今は知らせない」。意図したセキュリティ強化で、約 70 秒増は計測の揺れ ±50 秒に近く、まだ軽くする案もない）。retarget の判定（343 行）にも同じ存在確認の重複がある（#8085 より前からある）。

## 調べて「作らない・今はしない」としたもの

### #519 スリープから起こしてバックアップ（12-03、利用者の判断「調査まで」。作らず、返信もしない）

起こす仕組みは無い（検索で確認）。バックアップ中は `SetThreadExecutionState(ES_SYSTEM_REQUIRED)` でスリープを防いでいる（`ProcessController.cs:163`）。Windows なら、再開フラグ付きの待機タイマーで作れる（ドキュメント根拠、試していない）。ただし電源オプションの「スリープ解除タイマーの許可」が要る。この PC はそれが無効で、モダンスタンバイなので試せない。Linux は `rtcwake` などで root が要る。回避策は、タスク スケジューラの「スリープを解除する」タスク。

### #479 RAID バックエンド（12-03、利用者の依頼「どう思うか」）

- 複製の部分は実装済み: 2 つ目以降の宛先（`AdditionalTargetURLs`、stable 2.3.0.0 から）。2 つ目の宛先からの復元は #7929。
- 束ねる部分は作るのを勧めない。宛先が 1 つ消えるとバックアップ全体が壊れる。一覧・検証・compact を宛先をまたいで扱う必要がある。rclone の union でできる。
- 12-16 に close してよいかを聞いた。12-17 に kenkendk が[返信](https://github.com/duplicati/duplicati/issues/479)した: 閉じない。宛先を包むバックエンドで、まず RAID 0（ストライピング）と RAID 1（ミラー）。RAID 1 は追加の宛先と重なるが、RAID 0 は今は無い。その先に RAID 5。
- **RAID 0 を実装**（12-18、利用者「#479 RAID 0」）: [#8388](https://github.com/duplicati/duplicati/pull/8388)（`Part of #479`、12-18 にマージ。ngax の欄は [#8402](https://github.com/duplicati/duplicati/pull/8402)、ngclient は ngclient#1013）。Issue で先に相談せず、決めたこと（置き場所は名前の SHA-256、一覧は和集合で場所を覚える、知らないファイルは置き場所→一覧し直し、重複は 1 つにして警告、宛先が欠けたら失敗、宛先の URL はパスワード扱い）は PR 本文に書いた（理由: メンテナーは Issue にあまり答えないので、実装して PR で話す）。Windows 9 件・WSL 16 件合格、CLI でのバックアップ・復元・再作成・全検証・削除を確認（**検証済み**）。残り: 画面（ngclient・ngax）と documentation は形が決まってから。RAID 1 は追加の宛先と重なるので作らない。RAID 5 は後。

## Issue ごとの結論（ここに無い open の Issue は `DECISIONS.md` か `WAITING.md`）

「要望・未実装」はどれも、コードに無いことを grep で確かめた（11-28、canary 2.4.1.104・stable 2.4.1.1）。

| Issue | 結論 |
|---|---|
| #8261 Apprise の組み込み（実際の要望は ntfy への通知） | kenkendk（12-14）は Apprise の同梱を見送る考え（.NET の良いライブラリが無い、サイドカーが要る、需要に見合わない）。**ntfy へは今の機能で送れる**（12-15、**検証済み**、ntfy 2.38.4 の Docker と Duplicati CLI）: `--send-http-json-urls` に ntfy のテンプレート（`?tpl=yes&t=…&m=…`、ハイフンを含む項目は `{{index .Extra "backup-name"}}`）を付けると、題「Duplicati Backup: Success」で届く。70 KB の本文も通る。`--send-http-url`（フォーム）は `message=…` のまま表示され、テンプレート無しの JSON は 4 KB を超えて 400。`--send-http-json-urls` は stable 2.4.1.2 から、`--send-http-headers` は beta 2.4.2.0 から（タグの中身で確認）。トークンのヘッダーは**未検証**。設定例の返信を投稿した（12-15、利用者の承認あり、[コメント](https://github.com/duplicati/duplicati/issues/8261#issuecomment-7728263443)）。プレーンテキスト送信や ntfy 専用モジュールは作らない（テンプレートで足り、保守が増えるため）。ドキュメントへの追記は利用者が見送った（12-15、返信の下書きだけを選んだ）。返事を待つ。 |
| #8295 Nobara 44 で起動時にスタックオーバーフロー | 返事を待つ。わかっていること（12-17）: 落ちるのは ICU の中（native の呼び出し履歴は libcoreclr → `udat_open_77` → `DateFormatSymbols::createForLocale` → `assignArray` で SEGV）。報告者の環境では `LANG=C` でも `TZ=Australia/Sydney` でも落ち（139）、`TZ=UTC` では落ちない。ICU・.NET の環境変数なし、libicu は Fedora の 77.1-3、`/etc/localtime` は Sydney へのリンク。**再現しない**（**検証済み**）: Docker の `fedora:44`（libicu 77.1-3・77.1-4、12-12）と WSL（ICU 78.2、`/etc/localtime` とスタックの大きさと KDE 風の `LC_*` を変えて、12-16・12-17）。Duplicati の不具合とは見ていない（**推測**）。12-17 に `env -i` での実行、`LANG`/`LC_` の一覧、`TZ=Europe/London`、invariant での `--help` を頼んだ（利用者の承認、[コメント](https://github.com/duplicati/duplicati/issues/8295#issuecomment-7802917049)）。`env -i` で 0 ならセッションの変数が原因で、一覧から絞る。Fedora 44 で試し直すにはイメージと RPM のダウンロードが要る。wslc は使わない（利用者の指示 12-12、動きが不安定なため）。 |
| 同期のアップロードのサイズが -1（Issue なし、12-18 に #8378 の再現で見つけた） | DB に記録しないアップロードはサイズも -1 のままで、ログが「-1 バイト」、`--list-verify-uploads` では全ファイルが失敗する（**検証済み**、master の CLI）。[#8386](https://github.com/duplicati/duplicati/pull/8386) で直した（12-18） |
| #8378 OneDrive を元にした同期がすぐ失敗する（12-17、Debian 13・stable 2.4.1.2） | **原因は分かった**（12-18）。同期が元（`@mount|url`）の根を宣言の文字列のまま `GetEntryAsync` に渡す（#7783 と同じ、#7785 で直した）。OneDrive はその文字列をフォルダー名として Graph に問い合わせ、`|` で 400 になる（ログと一致、**推測**）。stable 2.4.1.2 のタグから作った CLI で `file://` の元を同期すると「Source folder could not be resolved」で 0 件、master では 2 件写る（**検証済み**）。#7785 は canary 2.4.1.104（12-05）以降と beta 2.4.2.1 に入っていて、stable 2.4.1.2 には無い。12-18 に返信した（beta 2.4.2.1 を試す頼み、`WAITING.md`）。OneDrive そのものでは試していない |
| #520 アイドル時だけ実行 | サービスとして動くサーバーからは操作の有無が見えない（`GetLastInputInfo` はログオン中のセッションだけ）。OS ごとに別の実装が要る（12-02） |
| #525 友人間のバックアップ（12-19 に「既存の保存先・メッシュ VPN・複数の保存先で足りる。閉じてよいか」と投稿、issuecomment-7861047328、利用者「投稿する」。返事か close 待ち）・#2689 snap・#6182 ディストリのリポジトリ・#4494 WD MyCloud・#5649 FreeBSD・#5599・#5662 インストールスクリプト | 配布の仕組みか大きな新機能で、ここからは作れない。#6182 には 12-07 に RPM のリポジトリの要望が足された |
| #5675 macOS の Agent の権限 | OS ごとの仕組みが要り大きい |
| #1740 コマンドラインのバックエンド | 設定の形から決める新しいバックエンドで、設計が大きい |
| #1775・#3255・#5554 可変長ブロック | 要望・未実装。#5554 は `DECISIONS.md` |
| #1918 Yandex Disk | WebDAV のプリセットとして ngclient に頼む（依頼文 `ngclient-handoffs/1918-yandex-webdav-preset.md`、12-19、利用者「依頼文を作る」）。公式の REST API は OAuth だけで、Duplicati のチームのアプリ登録が要るので対象外。実アカウントが無いので接続は試せない。ngclient#1016 になった（12-19）。最初は unit-tests が赤（既存の destinationconfig.state.spec.ts が WebDAV の選択肢を完全一致で見ていた）。期待値に yandex を足して amend され（613f7a85）、unit-tests と production-build が緑（12-19、**検証済み**: CI）。ngax（EditUriBuiltins.js に Nextcloud のプリセットがある）にも足した（`feature/ngax-yandex-disk`、12-19、利用者「ngax にも足す」。PR は #8402 のあと） |
| #1922 openSUSE（OBS） | OBS での配布はリリースの仕組みでここからは作れない。追記の「libappindicator が無いと言われる」は今は起きない（12-19、**検証済み**: 2.4.1.2 stable の GUI 用 RPM を Leap 15.6 と Tumbleweed の Docker で zypper で入れた。依存に libappindicator は無く、CLI のバックアップと復元、サーバー、Xvfb 上のトレイが動いた）。その旨を投稿済み（12-19、issuecomment-7859563702）。OBS での配布はメンテナーの判断待ち |
| #3688 mail.ru・#3583 ADLS Gen2・#6058 Oracle Cloud・#6365 Terabox | 試せるアカウントが無い。mail.ru の WebDAV は有料の契約だけ（推測）。Oracle は新しい SDK が要る |
| #1969 詳細オプションの別ページ・#1970 型付きのオプション | 要望・未実装。#1970 も保留（12-19、利用者「これも後回しにしましょう」。理由: 内部の作り直しで、テスト以外の 75 ファイルに 701 個の定義がある。Options.cs の照合では、定義の型と読み取りのずれは 0 件（**検証済み**）で、効き目は予防。保留中の nullable 8 本と同じファイルに触れるので、やるならそのあと、仕組みと小さなバックエンド 1 つの試作 PR から）。#1969 は保留（12-19、利用者「対応する良い案が出てきてからにします」）。調べたこと: ドキュメントの全 .md に名前が出るのは help advanced の 245 個中 111 個（**検証済み**）。同じような一覧ページ community-docs-advanced-options は、消えたオプションが残っていたので documentation#51 で消した（10-19 マージ）。作るなら、手書きではなくコードから作り直せる形が条件。案は、ICommandLineArgument から本体・バックエンド・モジュールの全オプションを Markdown に書き出すツール（A: duplicati に置く、PR 2 本）か、一度だけ生成（B: 古くなる）。Help.cs の %ALLOPTIONS% はどこからも使われていない。#1970 は全オプションの作り直し。値が要るオプションに値が無いと知らせる部分は、`CommandLineArgumentValidator.ValidateOptionValue` がすでに警告している |
| #2012 暗号の鍵ファイル・#2991 鍵ラップでのパスワード変更 | 鍵の作り方を決めることになり、間違えると復元できなくなる。メンテナーの判断が要る。#2012 には「無人で動くのでキーファイルは長いランダムなパスフレーズ以上の強さを足さない。シークレットプロバイダーと --gpg-encryption-recipient で足りる。足りない使い方が無ければ閉じてよい」と投稿した（12-19、issuecomment-7860996029、利用者「投稿する」）。返事か close 待ち |
| #2149 他人の共有フォルダー | Google 側の仕様 |
| #2189 検証用 JSON に MD5・SHA1 | 送ったときのハッシュを DB に持つ必要があり、スキーマの変更が要る |
| #2229 Windows 10 で遅い | 2017 年からの漠然とした報告で、再現の手順が無い |
| #2238 バックアップのグループ | 主な作業が画面（ngclient）。順次実行は run-after で一部できる |
| #2267 macOS の /Volumes | 画面の要望で、macOS が無いと確かめられない |
| #2317 アーカイブの中身で重複排除・#3671 部分スナップショット・#3862 ZFS・#4032 MySQL のソース | 要望・未実装 |
| #2346 dlist に結果の要約・#2365 ログを別の DB に | 置き場所の設計の変更で、kenkendk も形を決めていない |
| #2466 ブロックサイズの提案 | kenkendk も「釣り合いが難しい」としている。AutoTune（#6925）は復元の並列数だけ |
| #2583 スパースファイルの残り（読むときに穴を飛ばす） | 復元側は #8130 で入った。バックアップ側（穴を飛ばす）は**作らない**（理由: 12-18 の計測で効果がほぼ無い）。4 GiB のうちデータ 32 MiB のスパースファイル（Windows、NTFS）の Release CLI のバックアップは約 16 秒。内訳は、ファイル全体の SHA256 が約 12 秒（ゼロも含めて必ず全部通す）、穴の読み取りが約 1.1 秒。ブロックのハッシュはファイルのハッシュと並行に動いているので、ゼロのブロックのハッシュを使い回す試作でも master と同じ（交互に 4 回ずつ、15.6〜17.9 秒、**検証済み**、負荷の無いとき）。穴を飛ばして減らせるのは読み取りの約 1 秒（約 7%）だけで、OS ごとの穴の問い合わせ（FSCTL_QUERY_ALLOCATED_RANGES・SEEK_HOLE、スナップショットのストリーム）に見合わない |
| #2633 ローテーションするドライブ | スクリプトの引数は `--run-script-with-arguments` でできる |
| #2653 トレイから開くとタブが増える | kenkendk が「開いているタブを確実に見分ける方法が無い」と答えている |
| #2667 モバイル・#2901 権限レベル・#5421 System.CommandLine・#5440 RTL・#5457 画面の比較テスト・#5594 Passkey・#4622 TOTP | 要望・未実装で、大きい |
| #2816 一時ファイルをメモリに | Jojo-1000 の試作が 2024-01 に延期 |
| #2885 設定の取り込みで DB のパスを使う | kenkendk が「意図した動き」と答えている。サーバー・ngax・ngclient の 3 つに手が要る |
| #3013 PostgreSQL・MariaDB を DB に | SQLite 前提の SQL が全体にある |
| #3081 バックアップをフォルダーとしてマウント | FUSE・WinFsp の実装が無く、大きい |
| #3478 メモリで圧縮の並列数を決める | **作らない**（理由: 今はメモリがボリュームの大きさで増えない）。ボリュームは圧縮しながら一時ファイルに書く（`VolumeWriterBase`、既定の zip は `ZipArchiveMode.Create`）。12-18 の計測（**検証済み**、Windows、master の Release CLI、ランダムな 1.2 GB、プロセスの最大ワーキングセット）: zip で 50 MB×1 が 117 MB、500 MB×1 が 123 MB、50 MB×4 が 128 MB、500 MB×4 が 114 MB。SharpCompress 500 MB×4 が 140 MB、tgz 500 MB×4 が 132 MB。tzstd だけ並列数で増える（×1 で約 180 MB、×4 で約 250 MB、ボリュームの大きさでは変わらない）。既定の並列数は今は CPU 数の半分。close を頼むコメントを投稿した（12-18、利用者の承認あり、[コメント](https://github.com/duplicati/duplicati/issues/3478#issuecomment-7826635204)） |
| #3536・#5830・#7270 | 候補にしなかった（#3536 は 11-12 にコメント済み、#7270 の起動メディアは大きい） |
| #3539 SQLite の排他ロック | DB を複数のスレッドから使っているので、排他ロックでは成り立たない |
| #3689 xz | 書き込める .NET のライブラリの追加が要る。tar+gzip・tar+zstd はある |
| #3819 帯域に応じた自動設定 | 要望・未実装 |
| #4734 DSCP | 依頼者の Windows はグループ ポリシーが無いとアプリが付けた TOS を捨てる（ドキュメント根拠）。`HttpClientHandler` には `ConnectCallback` が無い。依頼者は Windows の QoS ポリシーで解決している |
| #5092 バックアップを消したら OAuth のトークンを取り消す | ts678 が「1 つの AuthID を複数のジョブで使うのは正当」と反対。形が決まっていない |
| #5205 `use-ssl` の廃止 | 既定を TLS ありに変えるとコマンドラインの利用者が壊れる。kenkendk が「壊すか猶予期間か」を選んでいない |
| #5242 dindex から直接復元 | #7985 は脇の部分だけ |
| #5482 従量制の回線で止める | 延ばすのは #8145 で入った。実行中のバックアップを止める部分は、kenkendk の最初の一歩（サーバーの一時停止・再開）として [#8391](https://github.com/duplicati/duplicati/pull/8391) で入った（12-18 にマージ）。ngax のチェックボックスは [#8401](https://github.com/duplicati/duplicati/pull/8401)、ngclient は ngclient#1012（どちらも 12-18）。ngclient は依頼文 `ngclient-handoffs/5482-479-metered-raid0.md` で子セッションに頼んだ（12-18）。documentation は、#8391 の形が決まってから（理由: 設定の名前や動きが変わると作り直しになる）。本物の従量制の回線では試していない（理由: この PC で切り替えるとシステムの設定を変えることになる） |
| #5677 OpenStack の接続テスト | Swift のフォルダーは接頭辞だけで、作る対象が無い。コンテナが無いときは 404 で `FolderMissingException`（コードから。本物の Swift では未検証） |
| #5759 トークンの family | TrayIcon と ServerUtil の作り直しが要る |
| #5915 LIST の結果を DB に流しながら書く | BackendManager の一覧を `IAsyncEnumerable` で返す作り直しが要り、kenkendk も「そうなってから見直す」 |
| #6152 DB 再作成を途中から続ける | 再作成の途中の状態を保存する仕組みが要り、大きい（12-10 に利用者と話した） |
| #6305 インデックスの生成を BackendManager へ | kenkendk が「先に DB アクセスをスレッドセーフに」と書いた大きな作り直し |
| #6578 WAL・自動修復・サービス | WAL とサービスは済み（11-13 にコメント）。残りの壊れた DB の自動修復は、作り直しを勝手に始めるのが危ないので作らない |
| #7627 N 時間成功していない警告 | kenkendk は「外から見張る Console の役目」と答えた（却下はしていない） |
| #1996 DB と一時フォルダーを置くディスクの勧め | documentation#71 に書いた（12-19、利用者「測って書く」）。測定（**検証済み**、master 26f8484f の Release CLI、暗号化あり、ローカルフォルダー、`--asynchronous-upload-limit=4`）: バックアップ中の一時フォルダーの最大は約 400 MB（(4+4)×50MB の式どおり）、一時フォルダーへの書き込みは暗号化ありで元の約 2 倍（なしで 1 倍）。DB は 5 万ファイル 1 GB で 44 MB、512 MB×6 で 1 MB。復元中の最大は、大きいファイルで約 0.5 GB、小さいファイルでほぼバックアップ全体（1.0 GB）。`--restore-volume-cache-hint=200mb` で 339 MB になるが、取り直しで書き込みは 1.9→4.0 GB に増える |
| #5605 OneDrive の WebDAV | 認証が非標準で、どのクライアントでも失敗する |
| #6557 Docker Hub の署名 | kenkendk が 2025-10-31 に保留 |
| #2272・#3683・#4832・#4845・#4908・#5944 | 報告者の情報待ち。再現できず、原因と修正の関係は推測でしかない（#2272 の OneDrive は Graph に置き換わった） |
| #5793 Linux・Docker で Storj が落ちる | uplink の segfault。別プロセスにするのは大きい |

## フォーラムで手を付けないもの（12-02 に見直した。済んだものは消した）

- 22798（OneDrive の根を元にすると BadRequest）: OneDrive のアカウントが無く試せない。
- 22506（2.3.0.3 で S3 の資格情報が使われない）・22554（OneDrive で compact 中に止まる）・22560（macOS で 2.3.0.4 が起動時に落ちる）: 古く、再現の手がかりが無い。
- 22998（Pop!_OS でトレイのアイコンが 2 つ）・22873（e_sqlite3.dll の中でクラッシュ）・22970（トレイからブラウザーが開かない）: kenkendk が対応中。ここに Linux のデスクトップは無い。
- 23032・22982・22871・22855: kenkendk が「次の版で直す」と答え済み。
