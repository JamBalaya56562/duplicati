# 調べた open の Issue と結論

open の Issue のうち、調べて「今はすることがない」と結論を出したもの。close を提案したものは `WAITING.md`、出さない・やらないと決めたものは `DECISIONS.md` にあり、ここには重ねて書かない。
着手やコメントの前に、その Issue の今の状態とコードを確かめる（どれも調べた日の結論）。11-29 と 12-01 に、閉じた Issue をすべて消した（12-01 は 22 件。triage が触れていた Issue の状態を GraphQL でまとめて取って確かめた）。

## 12-05 の #1521 のロードマップ（利用者の指示「ロードマップを計画し、最後の PR で close できるように」）

- **Issue の範囲**: 本文は「別のオプションと組み合わせたときだけ有効なオプションを単独で使っても、警告が出ない」。コメントなし。例の `--alternate-destination-marker` は #7798 で直った。close の条件は「ヘルプに依存が書かれた組み合わせを、静的に確かめられるものは全部警告する。確かめられないものは理由を書いて外す」とする。
- **洗い出し**: 全部の `Strings.cs` から「together with」「unless」「requires --」「is ignored」「has no effect」「only used」などを grep した（45 行、12-05）。分類は下のとおり（**検証済み**＝文言とオプションの定義を読んだ。各 PR に入る前に、オプションを読むコードで依存を確かめ直す）。
- **積み方**: 2 本目以降は 1 本目の仕組みを使うので、前の PR がマージされてから master で枝を作る（no-stacked-prs）。

| PR | 枝 | 中身 | Issue の書き方 |
|---|---|---|---|
| 1 | `feat/option-needs-another-warning`（push 済み、枠が空いたら出す） | 仕組み（`Options.OptionsThatNeedAnother` と Controller の警告）と、Main の 4 つ: `--retention-policy-minimum-versions`→`--retention-policy`、`--deleted-files`→`--changed-files`、`--sync-snapshot-disable-hardlinks`・`--sync-keep-snapshots`→`--sync-snapshot-folders` | `Related to #1521` |
| 2 | `feat/option-overridden-warning`（1 本目の上に積んで push 済み） | 実装したのは (b) の 3 組だけ（`--throttle-disabled-backends`／`--throttle-disabled`、`--truncate-before-delete`／`--soft-delete-prefix`、`--restore-sparse-files`／`--restore-preallocate-size`）。(a) と FTP とスケジューラーは外した（理由は BRANCHES の節）。計画時の文面: 形を 2 つ足す。(a)「どれか 1 つが要る」: `--disable-throttle-backends` は `--throttle-upload`・`--throttle-download`・2 つの `-schedule` のどれかが要る。(b)「別のオプションがあると効かない」: `--disable-throttle-backends` と `--disable-throttle`、`--truncate-before-delete` と `--soft-delete-prefix`、`--restore-sparse-files` と `--restore-preallocate-size`、FTP の `--ftp-passive` と `--ftp-regular`。あわせて `--run-skipped-on-ac-power`→`--disable-on-battery`（スケジューラーのオプション。Controller に届くか、届かないならサーバーのどこで確かめるかを先に調べる） | `Related to #1521` |
| 3（最後） | `feat/option-module-warnings`（2 本目の上に積んで push 済み） | 実装は通知モジュール 6 つと「全体設定の値は除く」（利用者の判断 12-05）。パリティは既に unsupported の警告が出るので宣言しない。計画時の文面: モジュールのオプション: 通知のモジュール（メール・HTTP・XMPP・Telegram・HTTP の状態報告）の各オプションが、宛先のオプション（`--send-mail-to` など、入る前にコードで確かめる）が無いと効かないこと、パリティの各オプションが `--parity-module` が無いと効かないこと。Main に名前を並べず、モジュールが自分で依存を宣言する形（任意のインターフェースなど、テストの偽物を壊さない形）にする。本文に、外したものとその理由（下）を書く | `Fixes #1521` |

- **外すもの（PR 3 の本文に書く）**: 実行時の相手の状態で決まるもの（FTP の `--ftp-absolute-path`・`--ftp-relative-path` は接続先の最初のフォルダー次第、GCS・S3 のバケット作成時だけのオプション、`--quota-warning-threshold` は宛先が容量を返すか次第、`--repair-refresh-lock-info` は宛先がロックに対応するか次第、サーバーの `--register-remote-control*` は登録済みか次第）。OS や送り元の種類で決まるもの（`--hardlink-policy`、`--prevent-empty-source`）。値の範囲の話（SMB のバッファーの 10000 未満は無視、範囲は #8165 の `ValueRange` の側）。既にエラーで止まるもの（`--restore-all-files` に `--restore-path` が無い、S3 の KMS キーに `aws:kms` が無い）。既に非推奨の警告が出るもの（`--use-http-client`、`--thread-priority`）。
- **決めること（その PR で利用者に聞く）**: PR 3 の通知のオプションは、サーバーの全体設定に入れた値が宛先を持たないジョブでも渡るので、毎回の警告になり得る（**検証済み** 12-05: `Scheduler.cs` が `GetCommonOptions` の上に `ApplyOptions` でジョブのオプションを重ねる）。12-05 に利用者が「全体設定の値は除く」と決め、3 本目で実装した。そうなら、警告を CLI だけにするか、全体設定から来た値を除くかを決める。`--run-when-destination-connected`・`--postpone-until-destination-connected` はローカルのフォルダーの宛先でしか効かない（文言から。宛先の種類での警告は別の形なので、PR 3 に入れるか外すかを利用者に聞く）。

## 12-03 の Minio クライアントの廃止の検討（利用者の判断「廃止する PR を出したい」→「先に AWS を直す」→「AWS の修正に積んで削除を実装」）

- 経緯: `--s3-client=minio` は 2019 年に #3997（verhoek）で、#3979（AWS SDK が設定した地域を無視して us-east-1 で署名）の回避策として入った。既定は AWS。MinIO のサーバー（`minio/minio`）は 2026-04 に archived。.NET のライブラリ `minio/minio-dotnet` は archived ではない（最新 7.0.0、2025-11）。Duplicati は 6.0.0 に固定（理由は `reference/MINIO-VERSION-PIN.md`: 6.0.0 より後はアップロードの失敗を成功扱いにした #6489 で #6495 が差し戻し。上流の修正は 7.0.0 にだけ入り、7.0.0 は別の回帰を抱えたまま 13 か月リリースが無い）。
- 廃止の影響: サーバー（`S3Backend.cs`・`S3MinioClient.cs`・NuGet・文言・`help.txt`）、ngax（`EditUriBuiltins.js` のドロップダウン）、ngclient（`destination.config.ts` の 3 か所の「MinIO Library」と spec）、documentation（`s3-compatible-destination.md` の「Choosing the client」「Using non-AWS storage」、`restoring-from-a-point-in-time.md`）、テスト約 15 ファイル、`ci/s3-rustfs-tests`。
- 経過: 先に AWS クライアントを AWS 以外でも既定のまま動くようにした（#8140 は 12-03、`fix/s3-plain-upload-non-aws` の #8143 は 12-04 にマージ）。#3979（入れた理由）は 12-04 に kenkendk が重複として閉じた。
- 削除は `feat/s3-remove-minio-client`（#8153）。12-04 に kenkendk が承認し、マージ待ち。理由: minio-dotnet は 13 か月リリースが無くメンテナンスされていない、入れた理由（#3979）は直っている、保守が大変。ngax（`EditUriBuiltins.js` のドロップダウン）・ngclient の依頼・documentation の PR はこの PR のマージ後。

## 12-03 の #1374 の調査（保存先のサブフォルダー、利用者の判断「2 で一覧の上限の問題を先に調べる」）

- 要望（2015）はボリュームをサブフォルダーに分けて置くこと。PR #3873（BlueBlock の WIP）は 2020 年に放置で閉じた。kenkendk は 2025-05 に #6209 で「分けること自体は解決と思わない。全件の存在確認がフォルダーごとの一覧になり遅くなる。抜き取りでの確認なら」と書き、#1374 を参照先にした。実装は大きく見込みが低いので、しない。
- 進め方（利用者と合意）: 件数が多いと一覧が欠けたり失敗したりするバックエンドを 1 つずつ直す。PR は `Related to #1374`（`Fixes` にしない。サブフォルダーの要望そのものではなく、サーバー側の上限・一覧の遅さ・FAT32 などは残るため）。全部がリリースのタグに入ったら、直したものと残り（サーバー側の上限、リモートボリュームを大きくする回避策、kenkendk の考え）をまとめてクローズを提案するコメントを書く（投稿は承認後）。
- 28 個のバックエンドの一覧の読み取り（subagent、Box・OpenStack・Filejump・FTP は私がコードで確認）:
  - Box: offset の最大 9999（ドキュメント根拠）で 1 万件超が一覧できない → #8149 で直した（12-04 にマージ）。
  - FTP（Pure-FTPd）: **直すものは無い**（12-03、`stilliard/pure-ftpd:latest`（1.0.50）で検証済み）。`-L 50:8` で 120 件のフォルダーは LIST・NLST・MLSD のどれも 50 件で切られ、226 に「Output truncated to 50 matches」。ファイル名の先頭で絞る案（`LIST duplicati-b0*`）は、フォルダーの件数が上限を超えると 5 件にしか当たらない形でも「Out of memory during globbing」で 0 件（`-L 100` で 0 件、`-L 130` で 5 件）なので使えない。STAT も一覧を返さない。今の BackendTool の `list` は `PureFTPdTruncatedListing` で止まり、`--ignore-pureftpd-limit-issue=true` でも止まる（欠けた一覧で進まない）。回避はサーバーの `LimitRecursion` を上げるか、リモートボリュームを大きくするか（#1957）。#1374 のコメントでは、サブフォルダーが役に立つ例として挙げられる。
  - OpenStack Swift: `fix/openstack-list-paging`（#8154、12-04 にマージ）で直した（ページがちょうど埋まると 204 で失敗、サブフォルダーの行で終わらない）。subagent の「500 未満のページで終わる」はドキュメントどおりで問題ではなかった。
  - Filejump: `fix/filejump-list-paging`（#8155、12-04 にマージ）で直した（次のページがあっても短いページで終わる。Filejump が本当に絞るかは未検証）。
  - 問題なし: S3 互換・Azure・B2・Dropbox・Google Drive・GCS・OneDrive・AliyunOSS・TencentCOS・Internxt・DrimeCloud・Mega・Rclone。1 回の応答で全部（サーバー側の上限は避けられない）: WebDAV（#1374 の 2024 年の 1000 件）・SFTP・SMB・Jottacloud・pCloud・Filen・TahoeLAFS。S3 の Minio クライアントは 12-03 に chainguard/minio で 2,345 件置いて、Minio・AWS の両クライアントとも全件・重複なしで一覧に出た（検証済み、一時テストで確かめて消した。1 ページ 1000 件を超えてもたどれている）。SDK の中で不明: ・Storj・SharePoint（CSOM）。MovistarCloud はソースが無い（bin・obj だけ）。

## #866（ネットワークごとの速度制限）

- 従量制の接続での延期は #8145 で入った（#1705 は閉じた）。#866 はネットワークの見分け（SSID・ゲートウェイ）が別に要るので、手を付けていない（12-03 の調査）。

## 12-03 の #519 の調査（スリープから起こしてバックアップ、利用者の依頼「実現できるか」）

- **要望**（2011 年）: 定時のバックアップのために PC をスリープから起こし、終わったらまたスリープに戻す。起きていた PC は寝かせない。2017 年のコメントの「example code」は CodeProject の記事で、Windows の `SetWaitableTimer`（再開フラグ付き）を使う。2016 年のコメントは回避策（BIOS や タスク スケジューラで起こす）
- **今のコード**（検証済み、12-03）: 起こす仕組みは無い（`WaitableTimer`・`WakeSystem`・`rtcwake` などは検索で無し）。バックアップ中は `SetThreadExecutionState(ES_SYSTEM_REQUIRED)` でスリープを防いでいる（`ProcessController.cs:163`）
- **作れるか**: Windows は作れる（ドキュメント根拠、試していない）。サーバーが次の定時の少し前に再開フラグ付きの待機タイマーを持てば、タスク スケジューラの「タスクを実行するためにスリープを解除する」と同じ仕組みで起きる。起こした後は、利用者の操作が無ければ Windows が自分でまたスリープに戻す（無人で起きたときの短い待ち時間）ので、「起きていた PC は寝かせない」は OS が満たす（推測）。条件: 電源オプションの「スリープ解除タイマーの許可」が有効であること。この PC は AC・DC とも「無効」で、モダンスタンバイ（S0）なので、ここでは試せない（設定は変えない）。Linux は systemd のタイマーの `WakeSystem=` か `rtcwake`、macOS は `pmset schedule wake` で、どれも root が要る
- **案**: (1) Windows だけのオプション（例 `--wake-to-run`）をサーバーに足す。試すには、スリープ解除タイマーが許可された PC で、利用者がスリープさせる必要がある。(2) #519 に今の回避策（タスク スケジューラの「スリープを解除する」タスクを定時の数分前に置く）を案内する。12-03 に利用者の判断で「調査まで」。作らず、#519 への返信もしない

## 12-03 の #479 の調査（RAID バックエンド、利用者の依頼「どう思うか」）

- **要望**（2011 年、kenkendk 自身の案、👍 8）: 複数の宛先をまとめて 1 つの大きな宛先にする（無料の小さな容量を束ねる）。置き方は「全部に複製」「分散」「埋まったら次へ」の 3 通りが挙がり、のちのコメントは主に「同じバックアップを 2 か所へ」（CrashPlan のような形）。重複としてまとめられたもの: #547。11 月の見直しでは「大きすぎる」とだけ記録していた
- **複製の部分は実装済み**（検証済み、12-03）: 2 つ目以降の宛先（`AdditionalTargetURLs`、ea6d94b03・efc0b183a、2026-02）。バックアップのあとに `RemoteSynchronizationModule` が同じファイルを写す（毎回・回数ごと・間隔ごと）。beta 2.2.1.0・stable 2.3.0.0 から入っている（`git tag --contains`）。同じ要望の #234 は kenkendk が 2026-10-25 に「stable に入っている」と閉じた（#1265 はその重複）。2 つ目の宛先からの復元は #7929
- **束ねる部分は無い**: 1 つのバックアップのファイルを複数の宛先に振り分ける仕組みは無い。代わりに rclone の union を Duplicati の rclone のバックエンドで使える（2024 年に ts678 が案内。そのとき挙がった不具合 #4748・#4553 は閉じた）
- **意見**: 束ねる形を Duplicati に作るのは勧めない。宛先が 1 つ消えるとバックアップ全体が壊れる（2012 年のコメントの指摘のとおり）、一覧・検証・圧縮を複数の宛先にまたがって正しく扱う必要があり大きい、rclone の union でできる、無料の容量を束ねるのは事業者の規約に触れうる（ts678 の指摘）。#479 は「複製は 2 つ目以降の宛先で、束ねるのは rclone の union で」と書いて閉じてよいか聞くのがよい（下書きを 12-03 に利用者に見せた。利用者の判断で投稿は保留、理由の指定なし）

## 12-03 の #191 の調査（シャットダウンの前にバックアップ、利用者の依頼「実装済みか」）

- **要望**: PC を終了するときにバックアップを動かし、終わってから終了させる（Windows Update のような形）。重複: #867（2013 年に #191 へまとめられた）。近いもの: #162・#429（バックアップ後に電源を切る、1.x で閉じた）
- **今あるもの**（検証済み、12-03）: サーバーの `QueueCompletionAction`（None・Shutdown・Reboot・RunScript、89dc0074a、11-17）と、ngclient の「Start all backups」のダイアログ（b856d9ce4）。選んだバックアップを順に動かし、キューが空になったら「Shut down the computer」などをする。サーバー側は canary 2.4.1.103・104 に入り（`git tag --contains`）、ngclient 側も 2.4.1.103 の ngclient 0.0.251 に入っている（版を上げた commit の祖先）。stable にはまだ無い
- **無いもの**: OS の終了に割り込む形。コードに `SessionEnding`・`WM_QUERYENDSESSION`・`ShutdownBlockReason`・サービスの preshutdown は無い（検索で確認）。Linux の logind の inhibitor は「sleep」だけ（`ProcessController.cs:318`、スリープを防ぐ）
- **作れるか**（推測、試していない）: Windows のトレイなら終了の画面に理由を出して待たせられるが、利用者は「強制的に終了」を押せ、ネットワークが先に切れることがある。サービスの preshutdown は待てる時間に上限がある。Linux の logind は「delay」が数秒、「block」は終了そのものを断るので、終わってから自動で終了させるにはならない。macOS は手段が無い。確実に動く形にはならないので、作るのは勧めない
- **ほかのアプリの作り方**（12-03、ウェブ検索、ドキュメント根拠）: 「終了時にバックアップ」を持つ OSS のバックアップアプリは検索で見つからなかった（全部を調べたわけではない）。実例は次の形: (1) Windows のグループポリシーのシャットダウンスクリプト（既定で最大 600 秒待つ、管理者が設定）。(2) Windows のサービスの preshutdown（Raymond Chen によればサービスは進み具合を報告しながら終了を待たせ続けられる。ウィンドウの `ShutdownBlockReasonCreate` はそのセッションだけで、利用者が押し切れる）。(3) Linux で restic・borg の利用者が自分で作る systemd のユニット（`ExecStop=` でバックアップ、`TimeoutStopSec`、再起動でも動く・ネットワークの順番などの落とし穴が多い）。(4) Linux の「更新して電源を切る」は systemd の offline updates（`/system-update` を作って特別なターゲットで起動し直し、終わったら電源を切る。PackageKit が使う。更新専用の仕組み）。作るなら Windows のサービスの preshutdown が一番現実的（推測、試していない）
- **案**: #191 に「canary 2.4.1.103 から、新しい UI の Start all backups でバックアップのあとにシャットダウンできる。OS の終了に割り込む形は無い。これで閉じてよいか」と聞く（下書きを 12-03 に利用者に見せた。投稿するかの返事はまだ無く、未投稿）

## 12-02 のフォーラムの見直し（4 回目、7〜10 月の残り 25 件）

コードで直す候補は無かった。メンテナーが直したのにスレッドで知らされていないものが 2 件で、12-02 に利用者の承認で投稿した（22568/2・22346/10）。

- [22568](https://forum.duplicati.com/t/22568)（2 つ目の宛先のあるジョブを取り込めない、2.3.0.4、返事なし）: d0d6eb6d2（06-17、`TargetUrlEntryCreator`）で直り、stable 2.4.0.0 から入っている。master で報告と同じ形の書き出しファイル（`AdditionalTargetURLs` 付き）を `Serializer.Deserialize<ImportExportStructure>` で読めることを一時テストで確認（検証済み、テストは消した）。取り込み全体は試していない。 12-02 の私たちの投稿（#2）の GitHub のリンクは、末尾の `:` が URL に入って開けない。12-04 に直そうとしたが、#2 は編集の期限切れで編集できなかった（`can_edit: false`、trust level 1）。利用者の判断で、新しい投稿はせずこのままにした（修正の中身は報告者に伝わっていて、リンクのためだけに通知を飛ばさない）。
- [22346](https://forum.duplicati.com/t/22346)（`:` を含むフォルダーを除外できない）: kenkendk が 406903ddd（07-20「Improve filter parsing」、stable 2.4.0.0）で、サーバーから動くジョブのフィルターを `:` で分けないようにした。付いたテスト `SingleStringConstructorDoesNotSplitOnPathSeparator`・`MultiStringConstructorDoesNotSplitEntries` は master で緑（検証済み）。コマンドラインとスクリプトでは今も `:` で区切る。
- 済み・メンテナーが扱った: 22676（libc_wrapper、2.4.0.1）・22718（ドキュメントを直した）・22509（canary で解決と報告者）・22497（報告者が閉じた）・22617（解決）・22495（新しい UI は速い）・22528（#3040 と同じ。f690297d1 で実行中の DB を断る）・22567（preload の既定の場所を外した、22797 と同じ流れ）・22683（インストール先の問題、kenkendk が答えた）・22622・22634・22539・22532・22507・22645・21512（kenkendk・ts678 が答えた）。
- 見送り（理由つき）: 22506（2.3.0.3 で S3 の資格情報が使われない、返事なし）は古く、続報もなく、AWS のアカウントも無い。22554（OneDrive で compact 中に止まる、返事なし）・22560（macOS で 2.3.0.4 が起動時に落ちる、返事なし）は再現の手がかりが無い。22594（SMB の「Not enough credits」）は SMB ライブラリの話で、報告者は旧 UI で解決。22582（/tmp の空き）は設定の相談。22612（逃したバックアップが動かない）はやり取りが続いている。22736（同期の改善）は kenkendk が受け取った。

## 12-02 のフォーラムの見直し（3 回目、8〜9 月と古いスレッドの残り 26 件）

コードで直す候補は無かった。返事で答えられる 2 件は 12-02 に利用者の承認で投稿した（22602/2・22369/6）。

- [22602](https://forum.duplicati.com/t/22602)（新しい復元で一時フォルダーにファイルがたまる、08-07 から返事なし）: 仕様。新しい復元はほかのファイルが使うブロックのためにボリュームを一時フォルダーに残す。2.4.0.0 から既定は上限なしで、一時フォルダーの空きが 1GB を切ると古い順に消す（`--restore-volume-cache-min-free`、e7b998f90）。`--restore-volume-cache-hint` で上限、0 で残さない（Options.cs の help、コード根拠）。
- [22369](https://forum.duplicati.com/t/22369)（フォルダーの状態アイコンが出ない、kenkendk が 09-07 に「2.4 でもまだ」）: #7331「Fix Windows Shell Overlay」（09-17、canary 2.4.0.102）で直され、stable 2.4.1.0 にも中身が入っている（FolderStatusService の足された行を stable で grep して確認）。シェル拡張はサーバーの `/api/v1/folderstatus` から状態を読み、`status_v2` のファイルはもう使わない（master に `status_v2` の記述なし）。アイコンが出るかは試していない（推測）。
- 済み・メンテナーが扱った: 22364（2 つ目の宛先への同期を止められない）は 6c2ad59eb（11-16、canary 2.4.1.103）で同期に停止の合図を渡す。SMB ライブラリが合図を無視する件は別で、kenkendk は別プロセスで動かす設定を案内した。22605（preload の `/` が抜ける）は #7284 の修正（DataFolderManager.cs:168）。22616（中身の無い警告）・22627（同じ名前で始まるファイルとフォルダー、#7190）・22561（壊れたメタデータの修復の繰り返し）・22704（2.4.1.0 で解決と報告者）・20926（通知の数、kenkendk が 2.1.0.125 で変えた）は直し済み。
- 解決・答え済み・環境の話: 22512・22628・22673・22732・22720・22685・22694・22559・22618・21874（kenkendk が再試行が足りないと答えた）・22675（kenkendk と ts678 が調べている）・22597（ts678 が GitHub の Issue にした）・21698（報告者が作り直して解決）・21601（翻訳は Transifex の側）・22647（報告者が諦めた）・22601（kenkendk が答えた）・22621（kenkendk が確認を頼んで返事なし）。

## 12-02 のフォーラムの見直し（2 回目、10 月〜11 月の残りの 27 スレッド）

- [22792](https://forum.duplicati.com/t/22792)（ConfigureTool の `https show` が SettingsKeyMismatch）: #8128 で直した（12-03 にマージ、知らせは `WAITING.md`）。
- 済み・メンテナーが直した: [22830](https://forum.duplicati.com/t/22830)（dblock-size を変えられない、5a547ba21「Allow changing `--dblock-size` again」）・[22816](https://forum.duplicati.com/t/22816)（復元で store-task-config の警告、02828a681、canary 2.4.1.100 から）・[22760](https://forum.duplicati.com/t/22760)（`--add-encryption`、canary 2.4.1.100）。
- 解決・環境の話: 22750（Drime 側）・22787（証明書）・22862（B2 側）・22897（サービスなしで入れ直して解決）・22898（解決と報告者）・22980（自分で解決）・22867（共有の権限）・22785（ロックされたファイル）・22839（RAID の作り直し）。
- 答え済みの質問: 22845・22986・22997・22808・22791（ts678 が UI の Issue を出した）・22900（11-08 に私たちが答えた）・22827（2.4 の警告の説明）・22826（kenkendk が移行の説明）。
- 見送り（理由つき）: [22798](https://forum.duplicati.com/t/22798)（OneDrive の根を元にすると BadRequest）は OneDrive のアカウントが無く試せない。[22782](https://forum.duplicati.com/t/22782)（同期ジョブに復元のメニュー、エラーが見えない、1 つ目の宛先が無いと復元できない）: 同期の警告が見えないのは kenkendk が canary 2.4.0.104 で直した。同期ジョブを復元の一覧から外すのは ngclient（5460a7070）の restore.component.ts:101 で済み。残りの「1 つ目の宛先が無いと 2 つ目以降から復元できない」は、12-02 に調べた: 当時（2.4.0.1）は復元がいつも主な宛先を読んでいた。2 つ目以降の宛先から復元する仕組みはサーバー #7929（12fbd1837、canary 2.4.1.103）と ngclient #839（11-23）・#884（11-27）で入った。stable 2.4.1.2 には無い（`copytotemp-destination` を grep して 0 件）。canary 2.4.1.104 に ngclient 側が入っているかは確かめていない。コードの修正は要らない。12-02 に利用者の承認で返事を投稿した（22782/4）。[22781](https://forum.duplicati.com/t/22781)（マシン名でリンクが切れた）はコンソール側。[22873](https://forum.duplicati.com/t/22873)（e_sqlite3.dll の中でクラッシュ）は kenkendk が調べている。[22970](https://forum.duplicati.com/t/22970)（トレイからブラウザーが開かない）は kenkendk が手順を案内中。[22756](https://forum.duplicati.com/t/22756)（宛先のパスの読み替え）は要望で、kenkendk が「UI でパスを変えれば」と答え、報告者はバックアップを捨てた。

## 12-02 のフォーラムの見直し（10-01 以降のスレッド。GitHub の要望は大きいものしか残っていないため）

既に triage にあるスレッド（22649・22734・22753・22796・22797・22853・22861・22865）は除いた。

- [23070](https://forum.duplicati.com/t/23070)（`--exclude-files-attributes` の値 "" の警告）: #8126 で直した（12-02 にマージ、知らせは `WAITING.md`）。
- [23066](https://forum.duplicati.com/t/23066)（Windows のアップグレードでインストール先の preload.json が消える）: `fix/msi-keep-preload-on-upgrade`（#8127、マージ待ち、詳細は `BRANCHES.md`）。
- [23072](https://forum.duplicati.com/t/23072)（2 つ目の宛先が消せない）: ngclient #954 で直った（12-03 にマージ、知らせは `WAITING.md`）。
- [22998](https://forum.duplicati.com/t/22998)（Pop!_OS でスリープ復帰後にトレイのアイコンが 2 つ）: 11-30 に報告者が kenkendk の質問に答えた（アイコンは 2 つとも動く、deb のパッケージ）。kenkendk の返事待ち。Linux のデスクトップがここに無い。
- [23060](https://forum.duplicati.com/t/23060)（WebDAV で 400）: 3 つのうち 1 つのジョブだけで、情報が足りない。
- [23032](https://forum.duplicati.com/t/23032)（「暗号化あり」と常に出る）・[22982](https://forum.duplicati.com/t/22982)（同期ジョブで send-http-level が効かない）・[22871](https://forum.duplicati.com/t/22871)（複数の宛先で毎回送り直す、時間帯）・[22855](https://forum.duplicati.com/t/22855)（en-US が送られない）: kenkendk が「次の版で直す」と答え済み。
- [22962](https://forum.duplicati.com/t/22962): 11-12 に私たちが答え、報告者が解決と返事した。

## 12-02 の要望の見直し（👍 の多い順に、作れるものを探した）

- #3040（バックアップ中にログを見ると database is locked）: kenkendk が 07-11 の f690297d1「Server database lock」で、実行中のタスクが使う DB へのすぐの呼び出し（ログ・復元の一覧）を、わざと断る形にした（読むと実行中のバックアップが失敗することがあったため）。今は分かりやすいロックのエラーになる。読めるようにするのはメンテナーの設計を戻すことになるので候補にしない。
- #3710（待ち行列の管理）: 待っているタスクを 1 件ずつ外すのは #8131（サーバー、12-03）と ngclient #969（12-04）で入った（どちらもリリース前、知らせは `WAITING.md`）。残りは順番の入れ替えで、作っていない。
- #2365（ログを別の DB に）・#2346（dlist に結果の要約）: dlist やログの置き場所の設計の変更で、kenkendk も形を決めていない。候補にしない。
- #2689（snap）・#3949（flatpak）・#1673（無人の自動更新）・#3081（マウント）・#525（友人間）・#2816（一時ファイルをメモリに、Jojo-1000 が延期）: 配布の仕組みや大きな新機能で、ここからは作れない。
- #2775（ジョブの並列実行）: kenkendk が「SSL の証明書の上書きなどプロセス単位の状態があり、包み直しと状態報告の作り直しが要る」と 2017 年に答えた。キューの設計ごと変わるので候補にしない（12-02）。12-04 に kenkendk が「今なら可能だが、進捗の報告と停止・一時停止が 1 ジョブ分しかなく、包み直しと UI の大きな作り直しが要る」と答えた。サーバー側で 1 ジョブ前提なのは `QueueRunnerService` の実行枠 `_current`（1 つ）、`IProgressStateProviderService.GenerateProgressState`（1 つの関数）、状態 API の `ActiveTask`（1 件）、`GetCurrentTask()` の呼び出し 29 か所（検証済み、grep）。API の形を決めないと ngclient 側も作れず、ngclient は触れないので、kenkendk が形を示すまで候補にしない（12-05）。
- #1152（ログを 1 つの画面に、kenkendk の要望）: 計画（12-03、利用者の判断「General に混ぜる案」）は 3 段階。先の修正 #8142 は 12-04 にマージ。段階 1（サーバーの `GET /backup/{id}/combined-log`）は #8152（12-04 にマージ）。段階 2（ngclient の General タブ）は ngclient の fork の `codex/combined-backup-log`。段階 3（ngax）は `feat/ngax-combined-backup-log`。
- #4199（MinIO の OpenID・STS）: Keycloak でのログインを毎回のバックアップでどう取るか（対話か oidc-agent か）が決まっておらず、手元に Keycloak 付きの MinIO も無い（12-02）。12-04 に kenkendk が「Minio は保守されていないが、今 OpenID で認証するサービスはあるか」と聞き、12-05 に利用者の承認で [返信](https://github.com/duplicati/duplicati/issues/4199#issuecomment-7415675178)した（RustFS・Ceph RGW・AWS STS が `AssumeRoleWithWebIdentity` に対応、ドキュメント根拠。SeaweedFS は非公式のミラーの説明しか見つからず書かなかった。残る設計はトークンの得方で、`AWS_WEB_IDENTITY_TOKEN_FILE` のようなファイルを例に挙げた）。kenkendk の返事を待つ。
- #2583（スパースファイル）: 復元側は #8130（`--restore-sparse-files`、既定は off、Part of #2583）で 12-03 にマージ。残りは読むときに穴を飛ばすこと（SEEK_HOLE・FSCTL_QUERY_ALLOCATED_RANGES）で、作っていない（未計測）。
- #3150（言語と日付の書式）: ngclient に English (en-GB) があり dd/mm と 24 時間で出る。ISO の日時の表示の設定は ngclient #953 で入った（12-03 にマージ）。残る要望（言語と書式を分ける）は ngclient の設定の追加で、ここからは作らない。
- #520（アイドル時だけ実行）: アイドルの判定はサービスとして動くサーバーからは見えない（Windows の GetLastInputInfo はログオン中のセッションだけ）、OS ごとに別の実装が要る。kenkendk は 2011 年に優先度を idle にするよう案内したが、今の `--thread-priority` は非推奨（Options.cs:536）。候補にしない（12-02）。
- #2466（ブロックサイズの提案）: AutoTune（#6925、stable 2.4.0.0）は復元の並列数を調べる道具で、ブロックサイズは扱わない。ソースを読んで勧める値を出すのは、kenkendk も「釣り合いが難しい」としていて、候補にしない（12-02）。

## 12-01 に見て手を付けなかったもの（どれも理由つき）

- `--restore-test-sample-percent=NaN`（Issue なし、#8082 のレビューで気づいた）: 範囲の確認（`percent < 0 || percent > 100`）を NaN がすり抜け、`RandomSize` の対象が 0 バイトになるはず（推測、未実行）。オプションの検証（`decimal.TryParse`）で警告は出る。わざわざ NaN を書く人はまずいないので直さない。
- #7627（N 時間成功していない警告）: kenkendk が「外から見張る Console の役目で、中に作っても使いどころは少ない」と答えている。
- #2189（検証用 JSON に MD5・SHA1）: 送ったときのハッシュを別に DB に持つ必要があり、スキーマの変更が要る。
- #2030（容量で古い版を消す）: 消した版で空く量の見積もりと compact を挟む設計が要る（kenkendk の 2016 年のコメントのとおり）。
- #2885（設定の取り込みで DB のパスを使う）: kenkendk が「意図した動き」と答えているうえ、サーバー・ngax・ngclient の 3 つに手が要る。調べる途中で見つけた ngax の不具合は #8109 で直した（12-01 にマージ、#2885 は閉じない）。

- #6578（WAL・自動修復・サービスの提案）: 11-13 に、WAL（2.2.1.0 beta・2.3.0.0 stable）とサービス（2.4.0.0）は済み、1.2 に近いのは `--auto-cleanup` と書いた。閉じるかは聞いていない。残りは壊れたローカル DB（malformed）を自動で直すことで、DB の作り直しを勝手に始めるのは危ないので候補にしない（12-01）。


- **stable の Jottacloud の help が既定を誤る（Issue なし、12-02 に見つけた）**: stable 2.4.1.1・2.4.1.2 は stable だけのコミット 45939712d で `m_legacyUpload = true`（古いアップロードが既定）なのに、help の既定は "false" のまま（タグの Jottacloud.cs:389、検証済み）。master は既定 false でコードと help が合う。stable の枝にしか無いので、ここからは直せない（stable の枝へ PR を出すのはメンテナーの領分）。聞かれたら伝える

## 11-30 に見て手を付けなかったもの（どれも理由つき）

- #5205（`use-ssl` の廃止、kenkendk の段階案）: 段階 3 の「`use-ssl=true` は外すよう勧める」は既定を TLS ありに変えてからでないと成り立たず、既定を変えるとコマンドラインの利用者が壊れる。kenkendk 自身が「壊すか猶予期間か」を選んでいないので、maintainer の判断待ち（12-01）。

- #6152（DB 再作成を途中から続ける）: 大きすぎる。再作成の処理の途中の状態を保存する仕組みが要る。
- #5482（従量制の回線で止める）: 定時のバックアップを従量制の間は延ばすのは #8145（`--postpone-on-metered-connection`、12-04 にマージ）で入った。残りは実行中のバックアップを止めることで、作っていない。
- #4798（macOS 12.5 で復元の一覧が undefined）: 2022 年の Mono 版の報告で、今は .NET。macOS をここで試せない。報告書の `TempFile.Path` の NOT NULL は、run script で報告書が作られなかったときの分を `ab365f89c`（11-22）で避けているが、この報告の原因が同じかは推測。
- #3013（PostgreSQL・MariaDB を DB に）: 大きすぎる。SQLite 前提の SQL が全体にある。
- #2229（Windows 10 で遅い）: 2017 年からの漠然とした報告で、再現の手順が無い。
- #479（RAID バックエンド）: 大きすぎる。新しいバックエンドの設計から要る。（12-03 に調べ直した。上の「#479 の調査」）
- #5912（API で Web サーバーを再起動、kenkendk の要望）・#1724（Web UI から再起動）: 今の Duplicati には自分を起動し直す仕組みが無い（昔の自動更新の終了コードの仕組みは無くなった）。Web サーバーだけ作り直すには DI のサービス（キュー・スケジューラー）ごと作り直す必要があり、トレイ・サービス・Agent の起動のされ方ごとに違う。設計から要るので見送り。

## 11-28 の見直し（canary 2.4.1.104・stable 2.4.1.1 で確かめた）

### 要望で未実装（コードに無いことを grep で確認）

#519（スリープからの復帰）・#520（アイドル時だけ実行）・#525（友人間のバックアップ）・#866（ネットワークごとの速度制限）・#1673（無人の自動更新、クリックでの更新は canary 104 から）・#1724（Web UI から再起動）・#1739（サービスのユーザー）・#1740（汎用コマンドのバックエンド）・#1775・#3255（可変長ブロック）・#1845（復元のハッシュ不一致の再試行）・#1918（Yandex のプリセット）・#1922（openSUSE のパッケージ）・#1969（詳細オプションの別ページ）・#1970（型付きの選択肢）・#2012（鍵ファイル）・#3081（バックアップをフォルダーとしてマウント、FUSE・WinFsp の実装なし。subagent の報告から抜けていたので私が読んだ）・#2030（容量で古い版を消す）・#2149（他人の共有フォルダー、Google 側の仕様）・#2189（MD5・SHA1 の出力）・#2238（グループ化、順次実行は canary 104 の run-after で一部）・#2267（macOS の /Volumes）・#2317（アーカイブの中身で重複排除）・#2346（dlist に結果の要約）・#2365（ログを別 DB に）・#2466（推奨値の提示）・#2467（拡張子ごとの集計）・#2633（ローテーションするドライブ、スクリプトの引数は `--run-script-with-arguments` で可）・#2653（トレイからの二重タブ、kenkendk が確実な検出が無いと 2017 年）・#2667（モバイル）・#2689（snap、代わりに AppImage）・#2816（Jojo-1000 の試作は 2024-01 に延期）・#2885（取り込みで DBPath を捨てる）・#2901（権限レベル）・#2991（鍵ラップでのパスワード変更）・#3040（バックアップ中にログを見る、今は分かりやすいロックのエラーになるだけ）・#3150（言語と日付の書式の分離、en-GB で dd/mm は可）・#3478（メモリ基準の並列数）・#3539（locking_mode=EXCLUSIVE、設計判断）・#3551（バックアップ前の OS 通知）・#3583（ADLS Gen2）・#3671（LVM 外の /boot を外した部分スナップショット）・#3688（mail.ru）・#3689（xz、tar+gzip・tar+zstd はある）・#3819（帯域に応じた自動設定）・#3862（ZFS）・#3949（flatpak）・#4032（MySQL のソース）・#4199（S3 の WebIdentity）・#4389（Linq2Db 等の導入）・#4494（WD MyCloud のパッケージ）・#4622（TOTP）・#4710（Google Drive API v3）・#4734（DSCP）・#5092（ジョブ削除で OAuth を失効、共有と衝突）・#5166（Nullable、112 中 57）・#5205（use-ssl の廃止）・#5242（dindex から直接復元、#7985 は脇の部分だけ）・#5421（System.CommandLine）・#5440（RTL）・#5457（画面の比較テスト）・#5553（ネットワーク・待機の検出）・#5594（Passkey）・#5599（インストールスクリプト）・#5649（FreeBSD）・#5662（Agent のインストールスクリプト、register は済み）・#5663（パッケージ ID の osx→macos）・#5675（macOS の Agent の権限昇格）・#5759（トークンの family）・#5912（API での再起動）・#5915（LIST をメモリにまとめる）・#5992（Docker で自分を除く）・#6058（Oracle、S3 互換で可能かは推測）・#6182（ディストリのリポジトリ）・#6305（dindex の生成を backend manager へ）・#6365（Terabox）・#7627（N 時間成功していない警告、kenkendk は Console を案内したが却下はしていない）。

### 外部の都合・設計

#1996（DB と一時フォルダーを置くディスクの勧め、ドキュメント側。the-local-database のページに無い）・#5605（OneDrive の WebDAV は認証が非標準で、どのクライアントでも失敗）・#6557（Docker Hub の署名方式の文書待ち、kenkendk が 2025-10-31 に保留）

### 報告者の情報・確認待ち（再現できず、原因と修正の関係は推測でしかない）

#2049（2015〜2016 年のハング）・#2272（OneDrive の速度、Graph に置き換わった）・#2468（一覧のクエリの形は残る、速度は未計測）・#3683（Jottacloud のハング）・#4216（Google Drive の待ち、DB を外して直ったという回答のみ）・#4832（Storj の初回の失敗）・#4845（S3 の SigV4 の速度）・#4908（dindex を消して解決、原因不明。stale の候補）・#5944（Storj、報告者の再確認なし）・#6051（kenkendk がバグ報告の DB を頼んで返事なし）。

## それより前の調査（10〜11 月、元の資料の行を縮めたもの）

別の行やほかの Issue をまとめた行が当たっていることがある。

| Issue | 調べた日 | 結論 |
|---|---|---|
| [#5793](https://github.com/duplicati/duplicati/issues/5793) Storj causes crashes on Linux/Docker | 2026-10-31 | EXTERNAL / NOT-A-BUG / NO-INFO ／ #5793（uplink の segfault、別プロセス化は大）・#5605・#5677・#6051・#5944・#2049・#2641 |
