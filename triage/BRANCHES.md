# ブランチ（duplicati）

duplicati 側の、マージされていないブランチの正本。状態（commit・PR・土台）は下の表で、`tools/branches.py` が jj と GitHub から作り直す。手で直さない。各ブランチの説明は表の下にある。マージされたブランチは、説明ごと消す。

## 出す順と注意

- **PR の枠**: 開いている PR が 1 本マージされるたびに 1 本出し、3 本までを目安にする（利用者の指示 11-14）。利用者が本数や「出せるものは出す」を指示したらそれに従う（12-11 の「メンテナの PR と衝突するかもしれないが、今出せる PR は出す」で 5 本を出した）。
- **`Closes` の Issue が先に閉じられた枝**: kenkendk が PR なしで閉じたものは、利用者の判断「Closes を外して残す」（12-05）で、コミットと PR の下書きを `Related to` に替えた（各枝の節）。
- **rebase の範囲**: 利用者が「全ブランチを rebase」と言ったら、PR の開いているブランチと `probe/` も含めて全部 rebase して push する（利用者の指示 12-08「前も言いましたがこれらも含めて」）。その前に PR のコミットが自分のものだけか確かめる。指示が無いときに自分から rebase するのは PR の無いブランチだけ（12-05）。
- **出す前**: 最新の master に rebase し、そのブランチのテストを流し直し、警告を確かめる。PR の本文は `pr-drafts/` にあるものを使う。
- **出す順**: 積んだ枝の土台 → `Fixes #N` のある修正 → Issue の無い修正 → テストだけの枝（`Closes` の付くものが先。12-07 の時点で、PR の無いテストの枝はどれも Issue が先に閉じたので `Related to`）。サーバーと ngclient の対はサーバーを先に出す。本数に合わせるための修正はしない（利用者の指示 11-20）。
- **`test/system-volume-information-excluded`**: 修正（#7258）が stable に入るのを待つ（canary 2.4.1.104 と beta 2.4.2.0 には入っている。stable 2.4.1.2 には無い。12-06 に確認）。
- **`Closes` の Issue が先に閉じられたら**: その枝の `Closes` を外すか、出さない。
- **`codex/` のブランチ**（ngclient 側のセッションが作るもの）: 今はなし。rebase と push は同じに扱い、マージ済みのものを消すときに誤って消さない（利用者の指示 11-18）。

- **ngclient**: ngclient の作業の正本は JamBalaya56562/ngclient の `triage` ブランチ（`triage/tasks.md`、別のセッションが管理）。

## 状態

<!-- status:start -->

25 本（PR が開いているもの 9 本、PR の無いもの 16 本）。`tools/branches.py` が作った表。手で直さない。

| ブランチ | commit | PR | 土台 |
|---|---|---|---|
| `fix/apfs-snapshot-same-second` | c70aeee9 | [#8299](https://github.com/duplicati/duplicati/pull/8299) |  |
| `fix/delete-version-count` | 1f8e738c | [#8305](https://github.com/duplicati/duplicati/pull/8305) |  |
| `fix/dlist-verify-memory` | e45c0a3f | [#8304](https://github.com/duplicati/duplicati/pull/8304) |  |
| `fix/schedule-tag-lookup` | 68eb756b | [#8300](https://github.com/duplicati/duplicati/pull/8300) |  |
| `fix/snapshot-shared-process-state` | ef5402a9 | [#8298](https://github.com/duplicati/duplicati/pull/8298) |  |
| `feature/active-tasks-stop-by-id` | cd4d465a | [#8296](https://github.com/duplicati/duplicati/pull/8296) |  |
| `feature/keep-size-near-warning` | f50bce10 | [#8297](https://github.com/duplicati/duplicati/pull/8297) |  |
| `feature/ngax-keep-size` | 2ec67d9e | [#8301](https://github.com/duplicati/duplicati/pull/8301) |  |
| `feature/ngax-queue-order` | 7ea9ed60 | [#8302](https://github.com/duplicati/duplicati/pull/8302) |  |
| `fix/combined-log-test-leftover-targets` | d850c789 | PR なし |  |
| `chore/nullable-compression-dynamicloader` | b983721f | PR なし |  |
| `chore/nullable-logging-common` | efa80584 | PR なし |  |
| `chore/nullable-modules-snapshots` | 3708cfac | PR なし |  |
| `chore/nullable-oauthhelper-encryption` | d2004f83 | PR なし |  |
| `chore/nullable-restapi-interface` | 0d6d759d | PR なし |  |
| `chore/remove-filearchivedirectory` | 9f5a7ba9 | PR なし | `chore/nullable-compression-dynamicloader` の上 |
| `chore/remove-multipartitem` | ae09bdd2 | PR なし | `chore/nullable-oauthhelper-encryption` の上 |
| `test/system-volume-information-excluded` | 26e50d7f | PR なし |  |
| `feature/active-tasks-anything-running` | 82c6a302 | PR なし | `feature/active-tasks-backup-running` の上 |
| `feature/active-tasks-backup-running` | f27553ec | PR なし | `feature/active-tasks-stop-by-id` の上 |
| `feature/active-tasks-progress` | 2e765c5d | PR なし | `feature/active-tasks-anything-running` の上 |
| `feature/ngax-concurrent-tasks` | c232e5d5 | PR なし | `feature/queue-schedule-groups` の上 |
| `feature/queue-concurrency` | afd3827e | PR なし | `feature/active-tasks-progress` の上 |
| `feature/queue-schedule-groups` | f09bb155 | PR なし | `feature/queue-share-speed-limits` の上 |
| `feature/queue-share-speed-limits` | d5030a8a | PR なし | `feature/queue-concurrency` の上 |

<!-- status:end -->

## 開いている PR

#8296（2b）・#8297（#2030 の段階 3）・#8298（段階 1 の Windows）を 12-12 に出した（利用者の選択「Open three」）。続けて、利用者の指示「他の既に準備していて出せるPRがあれば、出して下さい」で #8299（APFS）・#8300（タグの予定の検索）・#8301（ngax の容量の欄）を出した。開いている PR とも、メンテナーの開いている PR とも、ファイルは重ならない（12-12 に確かめた）。出せずに残ったもの: 2c〜4c と ngax の並列の枝は #8296 の上（積み重ね）、`test/system-volume-information-excluded` は #7258 の stable 待ち。#8300 は Issue を検索したが該当なし（`Fixes` なし）。その前の 8 本（#8284〜#8289・#8291・#8127）は 12-12 にマージされた。出すときに、#8296 の本文の「It must go after that PR」を消し、#8298 のコミットを全 SHA のリンクにした。

- **rebase**（12-12）: マージされた 8 本のブランチを手元と origin から消し（どれも中身は master の祖先）、fork master を c235766b にした。残り 14 本を全部、衝突なしで新しい master に rebase して push した（2b〜4c と ngax の積み重ねは 2b ごと動かした）。ビルドで、`fix/apfs-snapshot-same-second` の `MacOSSnapshotConcurrencyTests.cs` と `fix/snapshot-shared-process-state` の `SnapshotSharedStateTests.cs` に CS8632 の警告（`#nullable` が無いのに `?` を使っていた）が見つかったので、それぞれのコミットに `#nullable enable` を足した。
- **確かめたこと**（12-12、**検証済み**）: 全ブランチのビルドで、エラーと自分のファイルの警告は 0（master の `RcloneArgumentInjectionTests.cs` の CA1416 は除く）。積み重ねの先（4c）で関係する 123 件が緑。`feature/keep-size-near-warning` で `KeepSizeTests` 13 件、`fix/snapshot-shared-process-state` で 2 件が緑（最初の赤は、リフレクションで読む `WindowsModules` の古い dll。slnx を作り直して緑）。master の #8244 が ngax の websocket を「最初のメッセージでトークン」に変えたので、`ngaxConcurrentTasks`・`ngaxQueuedRun`・`ngaxStopAll`・`ngaxUrlTokens`・`ngaxProgressCount`・`ngaxKeepSize` などを各ブランチで流して緑。

### `feature/keep-size-near-warning`

- **内容**: #2030 の段階 3（12-12、利用者の指示「#2030の段階3を実装してください」）。`--keep-size` は上限に収まるよう古い版を消すので、「推定が上限の何割を超えたら」ではほぼ毎回警告になる。そこで、最新の版だけで上限に近づいたとき（上限までの余りが最新の版の `--quota-warning-threshold`％（既定 10）より小さい）に警告 `NewestVersionNearSizeLimit` を出す。割り当ての容量（`AssignedQuotaNear`）と同じ式。超えたときの既存の警告 `NewestVersionOverSizeLimit` とは重ならない。新しいオプションは作らず、`--quota-warning-threshold` の help に一文を足した。
- **確かめたこと**: **検証済み**（12-12、Windows）: `KeepSizeTests` 13 件が緑（新しい 4 件: 近いと警告、余りがちょうど 10% なら警告しない、超えたときは超えた警告だけ、本物のバックアップで警告が 1 回）。新しい警告を外すと、警告を見る 2 件が赤。既存のバックアップのテスト（1.5〜3.5 MB の上限）は警告があると落ちる `AssertResults` を通るので、既定の 10% で余計な警告は出ない。ビルドの警告 0。
- **PR**: [#8297](https://github.com/duplicati/duplicati/pull/8297)（12-12、利用者の選択「Open three」）。

### `feature/active-tasks-stop-by-id`

- **内容**: #2775 の段階 2b（`feature/active-tasks-pause-and-throttle` の上に積んである）。`TaskQueueService` のタスク情報・待ち行列の一覧・停止・中止・全停止と、MCP の `FindQueuedTask` を、`GetActiveTasks()` の全部から探すようにした。全停止は、走っているタスクを並べて止める。
- **確かめたこと**: **検証済み**（12-11、Windows）: `ActiveTasksTests` に足した 3 件は、変更前は赤（2 つ目のタスクが「No such task found」、全停止で止まらない）、変更後は緑。関係するテスト 78 件が緑。slnx は NU1903 のほかに警告なし。
- **PR**: [#8296](https://github.com/duplicati/duplicati/pull/8296)（12-12、利用者の選択「Open three」）。

### `feature/active-tasks-backup-running`

- **内容**: #2775 の段階 2c（`feature/active-tasks-stop-by-id` の上）。拡張メソッド `GetActiveTaskForBackup` を足し、「このバックアップは走っているか」の 8 か所を、走っているタスクの全部から探すようにした。テストのため `ExecuteGetIsActive`・`ExecuteDelete`・`ExecuteMakePrimary` を `internal` にした。
- **確かめたこと**: **検証済み**（12-11、Windows）: `ActiveTasksTests` に足した 4 件は、変更前は赤（2 つ目のタスクのバックアップが「走っていない」扱い）、変更後は緑。関係する群の 476 件のうち 475 件が緑。赤の 1 件 `Test_ImageFileRestore_FullDisk_VirtualDisk("disk.vhd")` は、手元で qemu の Docker コンテナの作成がタイムアウトしたもので、待ち行列を使わない。slnx は NU1903 のほかに警告なし。
- **PR**: 2b のマージ後に出す。本文の案は `pr-drafts/feature-active-tasks-backup-running.md`（`#<2b>` を直す）。

### `feature/active-tasks-anything-running`

- **内容**: #2775 の段階 2d（`feature/active-tasks-backup-running` の上）。サーバー状態、システム状態の進捗、待ち行列が空になったときの動作、更新のインストールが「何か走っているか」を `GetActiveTasks()` で判断するようにした。これで `GetCurrentTask()` を呼ぶのは待ち行列自身だけになった。
- **確かめたこと**: **検証済み**（12-11、Windows）: 新しいテスト 4 件（待ち行列の枠は空で、横でタスクが走っている状態）は、変更前のサービスのコードでは赤、変更後は緑。関係するテスト 110 件が緑（3 件スキップ）。slnx は NU1903 のほかに警告なし。
- **PR**: 2c のマージ後に出す。本文の案は `pr-drafts/feature-active-tasks-anything-running.md`（`#<2c>` を直す）。

### `feature/active-tasks-progress`

- **内容**: #2775 の段階 3（`feature/active-tasks-anything-running` の上）。進捗の元（`IProgressStateProviderService`）に TaskID ごとの登録を足した。Runner が待ち行列から走るタスクの始まりで登録し、終わりで外す。`GenerateProgressState`（最後に始まったタスク、終わっても残る）はそのまま。`/api/v1/progressstate` に省略できる `taskid`、serverstate に `ActiveTasks`（`ActiveTask` はその先頭のまま）、systemstatus に `TaskProgress`。MCP のタスクの道具が待つ進捗は、聞いたタスクのものになった。タスクが 1 つなら応答は前と同じ。
- **確かめたこと**: **検証済み**（12-12、Windows）: `TheRunnerReportsTheProgressOfEachRunningTask`（2 つのカスタムタスクを `Runner.RunAsync` で並べて走らせる）は、変更前の Runner では赤（Expected: 2 But was: null）、変更後は緑。`ActiveTasksTests`・`TaskWaitServiceTests`・`EarlyStopRequestTests` の 35 件が緑。変えたファイルに新しい警告なし。**未検証**: 実サーバーでの応答（並列数が 1 のうちは 2 つ同時に走らない）。
- **PR**: 2d のマージ後に出す。本文の案は `pr-drafts/feature-active-tasks-progress.md`（`#<2d>` を直す）。

### `feature/queue-concurrency`

- **内容**: #2775 の段階 4a（`feature/active-tasks-progress` の上）。サーバーの設定 `max-concurrent-tasks`（未設定・正の数でないときは 1）だけ、待ち行列のタスクを同時に走らせる。同じバックアップ・同じローカル DB のタスクは同時に走らせず、後ろの別のバックアップのタスクを先に始める（待つタスクは場所を保つ）。バックアップも DB も無いタスク（カスタムタスク）はひとりで走り、その後ろは始めない。設定を上げると `Connection.SignalSettingsChanged` から `StartWaitingTasks()` で待つタスクを始める。`Terminate(true)` は全部を待つ。`GetCurrentTask()` は最初に始まったタスク。設定の画面は段階 5。
- **確かめたこと**: **検証済み**（12-12、Windows）: `QueueConcurrencyTests`（本物の `QueueRunnerService` と、開始で止まる偽のタスク）のうち、2 つ同時に走る必要がある 4 件は変更前の待ち行列では赤、変更後は緑。関係するテスト 133 件が緑。変えたファイルに新しい警告なし。**未検証**: 実際のバックアップを 2 つ同時に走らせること（段階 1 の VSS の同時作成は未調査。SQLite の一時フォルダーは `DECISIONS.md`）。
- **PR**: 段階 3 のマージ後に出す。本文の案は `pr-drafts/feature-queue-concurrency.md`（`#<step 3>` を直す）。

### `feature/queue-share-speed-limits`

- **内容**: #2775 の段階 4b（`feature/queue-concurrency` の上）。サーバーの帯域の上限を、走っているタスクで等分する（タスク自身の `--throttle-*` が低ければそちら）。`IQueuedTask.ThrottleShares`（既定の実装は 1 で何もしない）を足し、`RunnerData.UpdateThrottleSpeedsAsync` がサーバーの上限を割る。待ち行列はタスクの始まりと終わりに全タスクの分け前を設定し直す。タスクが 1 つなら前と同じ。
- **確かめたこと**: **検証済み**（12-12、Windows）: `ThrottleShareTests` の 2・3 分割と、`QueueConcurrencyTests.TheRunningTasksShareTheServerSpeedLimitsAsync` は、変更前のコードでは赤、変更後は緑。関係するテスト 165 件が緑。新しい警告なし。
- **PR**: 4a のマージ後に出す。本文の案は `pr-drafts/feature-queue-share-speed-limits.md`。

### `fix/apfs-snapshot-same-second`

- **内容**: #2775 の段階 1 の残り（master の上、12-12、利用者の選択「Yes, fix it」）。`ApfsSnapshotPacer` で、プロセスの APFS スナップショットの作成を 1 つずつにし、前の作成が終わった秒より後の秒に始める（待ちは最大 2 秒、時計が戻されたら待たない）。`MacOSSnapshot.SnapShot.CreateSnapshotVolume` から呼ぶ。
- **確かめたこと**: **検証済み**（12-12、Windows）: `ApfsSnapshotPacerTests` 5 件が緑。作成をそのまま呼ぶだけの版（前と同じ）では、待ちと順番を見る 3 件が赤。スナップショットのテスト 45 件が緑。新しい警告なし。**検証済み**（12-12、利用者の Mac、macOS 27.2.1、root、SDK 11.0.101 でビルドしランタイム 10.0.14）: 変更後は `MacOSSnapshotConcurrencyTests` と `ApfsSnapshotPacerTests` の 6 件が緑（実物のテストは 27 秒、marker.txt を両方のスナップショットから読む）。変更前は 1 回目で赤（`mount_apfs: Resource busy`、後始末が日時でスナップショットを消す）。どちらの後もスナップショット・mount・フォルダーは残らなかった。
- **PR**: [#8299](https://github.com/duplicati/duplicati/pull/8299)（12-12、利用者の指示「他の既に準備していて出せるPRがあれば、出して下さい」）。

### `fix/snapshot-shared-process-state`

- **内容**: #2775 の段階 1 の残り（master の上、12-12、利用者の選択「Fix both」）。`SeBackupPrivilegeScope` を特権ごとの参照カウントに（最初が有効にし、最後が元に戻す）。`DefineDosDevice` の空き文字の選択と定義を錠で 1 つにし、`QueryDosDevice` で定義済みの文字を飛ばす。テストのために `SeBackupPrivilegeScope(string)` と `WindowsShimLoader.NewPrivilegeScope`（internal）を足した。
- **確かめたこと**: **検証済み**（12-12、Windows、管理者でない）: `SnapshotSharedStateTests` 2 件は変更前は赤（特権: SeShutdownPrivilege で `Expected: True But was: False`、ドライブ: 6 つの同時の割り当てが全部 `D:`）、変更後は緑（5 回続けて緑）。スナップショットのテスト 50 件が緑。新しい警告なし。本物の SeBackupPrivilege と VSS は昇格が要るので試していない。
- **PR**: [#8298](https://github.com/duplicati/duplicati/pull/8298)（12-12、利用者の選択「Open three」）。

### `fix/delete-version-count`

- **内容**: #8294（master の上、12-12、2 コミット）。単独の削除は削除前のリモート一覧で統計を埋め、削除もそのあとの compact も更新しなかった。サーバーはその版の数・サイズ・ファイル数をカードに写す。1 つ目（版の数と dlist 数だけ直す）のあと、利用者の指示「カードのサイズとファイル数も直して下さい」で 2 つ目を足し、削除か compact で転送先が変わったときにリモートを一覧し直す方式に替えた（バックアップが削除後にしているのと同じ）。dry run と何も消さない削除は一覧し直さない。#8297 と同じ `DeleteHandler.cs` だが行は重ならない。
- **確かめたこと**: **検証済み**（12-12）: `DeleteVersionCountTests`（削除 2 件は compact あり／なし、dry run 1 件。版の数、dlist 数、ファイル数、サイズを転送先の実ファイルと比べる）は、master で赤（Expected 1, But was 3）、1 つ目だけでも赤（ファイル数 7/5 に対して 9）、2 つ目で緑。単独の削除を使うテストのクラス 13 個（80 件）も緑。DisruptionTests・Par2・Prometheus（コンテナ）は回していない。新しい警告なし。
- **PR**: [#8305](https://github.com/duplicati/duplicati/pull/8305)（12-12、`Fixes #8294`、本文を 2 コミットに合わせて更新済み） Issue に PR の連絡を投稿済み（12-12、利用者の承認あり、[コメント](https://github.com/duplicati/duplicati/issues/8294#issuecomment-7651135475)）。「直った」の連絡はリリースのタグに入ってから。

### `fix/dlist-verify-memory`

- **内容**: #8293（master の上、12-12、利用者の判断「改善として実装する」）。dlist の照合で、DB 側のファイルセットを一時テーブル `CmpTable-…` に写すのをやめた。dlist 側の表を `("Path","Seq") WITHOUT ROWID` にして別の索引を無くし、一致した dlist の行の `Seq` だけを整数の表に入れて余分のチェックに使う。比べ方（NULL の扱い、同じパスが 2 回でも余分にしない）は同じ。
- **確かめたこと**: **検証済み**（12-12）: 新しい `DlistVerificationTests` 6 件（差分なし、欠落、余分、変更、3 種同時、同じパス 2 回）は変更前の SQL でも変更後でも緑。20 万件の合成データ（本番の pragma と ANALYZE）で SQLite のメモリーの最大値は 121.9 → 55.6 MiB（2 回とも同じ）、照合の時間は 0.75/0.71 → 0.98/0.86 秒（DB 側を 2 回読むため）。触ったファイルに新しい警告なし。同じファイルを触る開いた PR は無かった。
- **PR**: [#8304](https://github.com/duplicati/duplicati/pull/8304)（12-12、`Fixes #8293`） Issue に PR の連絡を投稿済み（12-12、利用者の承認あり、[コメント](https://github.com/duplicati/duplicati/issues/8293#issuecomment-7651135144)）。「直った」の連絡はリリースのタグに入ってから。

### `feature/ngax-queue-order`

- **内容**: #3710 の ngax（段階 3、master の上、12-12、利用者の指示「まだ、ngaxでこれが実装されていないなら、今実装してPRを出して下さい。そのPRでfixesにしてくれたらいいです」）。ホームの「Queued to run」の横に Move up・Move down・Remove from queue。位置は `SchedulerQueueIds`（待っているタスク）の順で、`/task/{id}/move?position=N` と `/task/{id}/stop` を呼ぶ。サーバーが `v1:task:move-waiting`・`v1:task:remove-waiting` を返すときだけ出す。CSS は変えていない。
- **確かめたこと**: **検証済み**（12-12、手元のサーバーと Chromium）: 新しい `ngaxQueueOrder.spec.ts` の移動と削除のテストは、master の ngax で赤（リンクが無い）、変更後は緑（`/serverstate` の順を毎回確かめる）。拡張の無い古いサーバーでリンクを出さないテストも緑。`ngaxQueuedRun`・`ngaxStopAll`・`ngaxPages`・`ngaxAppName` の 17 件も緑。画面をスクリーンショットで確かめた。
- **PR**: [#8302](https://github.com/duplicati/duplicati/pull/8302)（12-12、`Fixes #3710`。利用者の判断で、ngclient#1004 は `Part of` のまま、この ngax の PR で閉じる）。本文のテストの数を出した直後に直した（「新しいものを含めて 17」→「17」）。

### `feature/ngax-keep-size`

- **内容**: #2030 の段階 4 の ngax（master の上、12-12、利用者の指示「#2030の段階4も実装してください」）。編集画面の「バックアップの保持期間」の下に、チェックボックス「Limit the size to:」とサイズの欄（`--skip-files-larger-than` と同じ作り、名前は `--keep-size`）。チェックを入れると 100GB が入る。詳細オプションに入っていた `--keep-size` は欄に移して詳細オプションからは消す（二重にしない）。0 以下は保存しない。サイズの制限があるときは「Nothing will be deleted」の説明を出さない。CSS は変えていない。
- **確かめたこと**: **検証済み**（12-12、手元の Playwright、Chromium headless shell 1255）: 新しい `ngaxKeepSize.spec.ts` 2 件（欄で 20 GB にすると `--keep-size=20GB` を保存、`5gb` のバックアップは欄に出て詳細オプションに出ず、外すと保存しない）は master の ngax で赤（欄が無い）、変更後は緑。関係する `ngaxEditKeepsMetadata`・`ngaxAdvancedOptionsOrder`・`ngaxS3Client` も緑（計 7 件）。プレビューで見た目を確かめた（長い文言は折り返したので短くした）。
- **PR**: [#8301](https://github.com/duplicati/duplicati/pull/8301)（12-12、利用者の指示「他の既に準備していて出せるPRがあれば、出して下さい」）。

### `feature/ngax-concurrent-tasks`

- **内容**: #2775 の段階 5 の ngax（`feature/queue-schedule-groups` の上）。設定画面に「Tasks that run at the same time」（`max-concurrent-tasks`、1 未満や数でない値は 1 で保存）、`ServerStatus` に `activeTasks`（`ActiveTasks` が無いサーバーでは `ActiveTask` から作る）、ホームは走っている全バックアップを「Running」にする。状態バーの進捗は先頭のタスクのまま（複数の進捗の表示は ngclient の依頼文 `ngclient-handoffs/2775-concurrent-tasks.md` と合わせて後で）。`ngaxQueuedRun.spec.ts` は `ActiveTask` だけを偽っていたので `ActiveTasks` も偽るように直した（このサーバーは両方を送り、ページは一覧を使う）。
- **確かめたこと**: **検証済み**（12-12、手元のサーバーと Playwright）: 新しい `ngaxConcurrentTasks.spec.ts` 2 件は、変更前の ngax では赤（設定の欄が無く時間切れ、2 つ目のバックアップが Running にならない）、変更後は緑。関係する ngax の spec（QueuedRun・SettingsSaveWaitsForLoad・AutoInstallUpdates・StopAll）を合わせて 8 件が緑。
- **PR**: 4c のマージ後。本文は `Part of #2775`。

### `feature/queue-schedule-groups`

- **内容**: #2775 の段階 4c（`feature/queue-share-speed-limits` の上）。タグで複数のバックアップを入れる予定は、最後に入れたジョブが終わると予定を進めていた。並べて走ると先に終わりうるので、`Scheduler` に `ScheduleGroup` を足し、全ジョブが終わる（待ち行列から外される、予定から外れて飛ばされる、を含む）まで進めない。1 つのバックアップの予定は前と同じ。
- **確かめたこと**: **検証済み**（12-12、Windows、`fix/schedule-tag-lookup` を一時的に当てて）: `TheScheduleWaitsForEveryRunWhenTheLastQueuedRunFinishesFirst` は変更前の Scheduler では赤（予定が 1 日進む）、変更後は緑。`TheScheduleMovesOnWhenTheLastRunOfTheGroupFinishesLast` は前後とも緑（1 つずつの順序のまま動く）。Scheduler と待ち行列のテスト 251 件が緑。新しい警告なし。
- **PR**: 4b と `fix/schedule-tag-lookup` のマージ後に出す（テストがタグの検索の修正を要るので、この枝だけでは CI が赤）。本文の案は `pr-drafts/feature-queue-schedule-groups.md`。

### `fix/schedule-tag-lookup`

- **内容**: タグの予定のバックアップの検索（`Connection.GetBackupIDsForTags`）が 0b735d79ff1174719f462b290d29c490b4a5af53（2025-04）から動いていなかった。パラメーターを足してから `SetCommandAndParameters` を呼び（パラメーターが消える）、`?` を使っていた（Debug では例外）。名前付き `@Tag0`… にして、クエリの後に設定する。`ID=<n>` ひとつの予定は近道を通るので、画面で作った予定には影響が無かった。利用者の判断（12-12）「直してから 4c」。Issue なし。
- **確かめたこと**: **検証済み**（12-12、Windows）: `ScheduleTagLookupTests` 2 件（検索そのもの、タグの予定が該当する 2 つのバックアップだけを入れる）は、変更前は例外で赤（テストのホストが落ちる）、変更後は緑。Scheduler のテスト 183 件が緑。新しい警告なし。**推測**: Release では例外にならずパラメーターが無いまま走り、失敗するか何も返さない（Release では試していない）。
- **PR**: [#8300](https://github.com/duplicati/duplicati/pull/8300)（12-12、利用者の指示「他の既に準備していて出せるPRがあれば、出して下さい」）。

### `chore/nullable-oauthhelper-encryption`

- **内容**: #5166 の次（master の上、12-12、利用者の指示「#5166 Nullable の次の PRをお願い致します。ただ、PRは出さないで下さい。実装だけ進めておいて下さい」）。`OAuthHelper` と `Encryption` の csproj で nullable を有効にし、ファイルごとの `#nullable enable` を消した。呼び出し側（Box・Dropbox・OneDrive）に出た警告は、AuthID と `Retry-After` を null 可にして直した。
- **確かめたこと**: **検証済み**（12-12、Windows）: 2 つのプロジェクトの警告は 0、ソリューション全体で新しい警告は 0（残るのは master の `RcloneArgumentInjectionTests.cs` の CA1416）。届くテスト 11 クラス 113 件が緑（スキップ 0）。
- **PR**: 出さない（利用者の指示）。出すときの本文の案は `pr-drafts/chore-nullable-oauthhelper-encryption.md`。

### `chore/remove-multipartitem`

- **内容**: `chore/nullable-oauthhelper-encryption` の上。使われていない `MultipartItem` を消す（3fd663e923153bee42bde45053cc6a4ccdfe7437 の Box の書き換え（2025-03）から使うところが無い。リポジトリ全体を grep して確認）。
- **確かめたこと**: **検証済み**（12-12）: 消した状態でソリューションのビルドの新しい警告とエラーは 0。
- **PR**: 土台の nullable の PR がマージされてから（積んだ PR は出さない）。本文の案は `pr-drafts/chore-remove-multipartitem.md`。

### `chore/nullable-compression-dynamicloader`

- **内容**: #5166 の次（master の上、12-12、利用者の指示「#5166 の次のライブラリも実装して下さい」。前回と同じく PR は出さない）。`Compression` と `DynamicLoader` の csproj で nullable を有効にし、ファイルごとの `#nullable enable` を消した。ローダーの戻り値を null 可にし、オプションを `Dictionary<string, string?>` にした。null のバックエンドを包んで後で落ちていた 3 か所（宛先のテストと一覧の API、`BackendManager.Handler` のプール）は `Backend not supported` を投げる。`chore/nullable-oauthhelper-encryption` と同じファイルには触れていない（`jj diff --name-only` で確認）ので、2 つは別々に出せる。
- **確かめたこと**: **検証済み**（12-12、Windows）: 2 つのプロジェクトの警告は 0、ソリューション全体（`--no-incremental`）で新しい警告は 0。届くテスト 19 クラス 176 件と、BackendManager・暗号化の 50 件が緑。新しいテスト `DestinationTestReportsAnUnsupportedSchemeV2_Async` は、変更前の `SharedRemoteOperation.cs` では赤（`error`、NullReferenceException）、変更後は緑。
- **PR**: 出さない（利用者の指示）。本文の案は `pr-drafts/chore-nullable-compression-dynamicloader.md`。

### `chore/remove-filearchivedirectory`

- **内容**: `chore/nullable-compression-dynamicloader` の上。使われていない `FileArchiveDirectory`（デバッグ用）を消す。リポジトリ全体を grep して、作るところが無いことを確認。
- **確かめたこと**: **検証済み**（12-12）: 消した状態でソリューションのビルドの新しい警告とエラーは 0。
- **PR**: 土台の nullable の PR がマージされてから（積んだ PR は出さない）。本文の案は `pr-drafts/chore-remove-filearchivedirectory.md`。

### `chore/nullable-logging-common`

- **内容**: #5166 の次（master の上、12-12、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`Logging` と `Common` の csproj で nullable を有効にし、ファイルごとの `#nullable enable` を消した。ログのメッセージ ID・例外・引数を null 可にし、`ISystemIO` の `GetSymlinkTarget`・`PathGetDirectoryName`・`GetPathRoot` を `string?` にした。注釈で見つかった不具合を 2 つ直した。
  - `WriteInformationMessage(tag, id, null, "…", …)` の 3 か所（`SourceEntrySkipped`、Hyper-V と MS SQL の snapshot policy）で、本文が null になり「Error while formating」と記録されていた。
  - Windows の `PathGetDirectoryName` がドライブ直下で NullReferenceException になっていた。
- **他のブランチとの関係**: 他の 2 つの nullable ブランチと同じファイルには触れていない（`jj diff --name-only` で確認）。
- **確かめたこと**: **検証済み**（12-12、Windows）。
  - 2 つのプロジェクトの警告は 0。ソリューション全体（`--no-incremental`）でも新しい警告は 0。
  - 届くテスト 19 クラス 196 件が緑（スキップ 2 はテスト自身のプラットフォーム条件）。
  - `TestPathGetDirectoryNameOfARootIsNull`（新規）と `SkippedEntryIsInformationNotAWarning`（文言の全体を確かめる形に変更）は、変更前の 2 ファイルでは赤、変更後は緑。
- **未検証**: `GetPathRoot` に付けた同じガードが効く入力。
- **PR**: 出さない（利用者の指示）。本文の案は `pr-drafts/chore-nullable-logging-common.md`。

### `chore/nullable-modules-snapshots`

- **内容**: #5166 の次（master の上、12-12、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`Modules.Builtin` と `Snapshots` の csproj で nullable を有効にし、ファイルごとの `#nullable enable` を消した。オプションを `IDictionary<string, string?>` で受ける。値の無いオプションで落ちていたものを 2 つ直した。
  - `--send-http-accept-specified-ssl-hash` を値なしで渡すと `Configure` で NullReferenceException。
  - `--vss-exclude-writers` を値なしで渡すと snapshot の作成で NullReferenceException。
- **他のブランチとの関係**: master の上。`chore/nullable-logging-common` がマージされると `ISystemIO.GetSymlinkTarget` が `string?` になるので、rebase のとき Snapshots の override も `string?` に合わせる。
- **確かめたこと**: **検証済み**（12-12、Windows）。
  - 2 つのプロジェクトの警告は 0。ソリューション全体（`--no-incremental`）でも新しい警告は 0。
  - 届くテスト 26 クラスが緑（270 件 + 新しい 2 件。スキップ 1 はテスト自身のプラットフォーム条件）。
  - `CertificateHashOptionWithoutAValueIsAccepted` と `ExcludeWritersOptionWithoutAValueIsAccepted`（どちらも新規）は、変更前のファイルでは NullReferenceException で赤、変更後は緑。
- **未検証**: `Process.Start` が null を返すときの `InvalidOperationException`（テストなし）。Linux と macOS の snapshot のコードはビルドだけで、動かしていない。
- **PR**: 出さない（利用者の指示）。本文の案は `pr-drafts/chore-nullable-modules-snapshots.md`。

### `chore/nullable-restapi-interface`

- **内容**: #5166 の次（master の上、12-13、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`RestAPI` と `Interface` の csproj で nullable を有効にし、ファイルごとの `#nullable enable` を消した。`Interface` は全ライブラリが使うので、実装がすでに返している値に合わせて注釈した（結果の下位結果・ラベル・サイズ・メタデータ、コマンドライン引数の既定値など、Web モジュールのオプションと戻り値は `string?`、コールバックの結果と例外）。他ライブラリ・サーバー・proprietary・テストの実装と呼び出し側も合わせた。注釈で見つかった不具合を 1 つ直した。
  - メタデータの無い一時バックアップ（メタデータの無い設定のインポート）を登録すると、`Backup.Clone()` で ArgumentNullException になっていた。
- **他のブランチとの関係**: `chore/nullable-modules-snapshots` と 3 ファイル（`PrometheusReport.cs`・`HttpReportStatus.cs`・`PrometheusReportTests.cs`）、`chore/nullable-logging-common` と 2 ファイルが重なる。`PrometheusReport` の `Configure` の行とテストは同じ変更にそろえた。**検証済み**（12-13）: 3 ブランチの試しのマージ（`jj new` 3 親、捨てた）は衝突なし。マージ後のビルドは未検証。
- **確かめたこと**: **検証済み**（12-13、Windows）。
  - 2 つのプロジェクトの警告は 0。ソリューション全体（`--no-incremental`、proprietary を含む）でも新しい警告は 0。
  - 届くテスト 36 クラス 425 件が緑。1 件（`McpTokenIsLimitedToItsScope_Async`）は同じ実行の `TheCombinedLogHoldsTheBackupLogAndTheServerLogOfTheBackup_Async` が `duplicati_testdata/other-target` をファイルとして残したため赤。ファイルを scratchpad に移して単独で緑。master のテストどうしの順序依存で、この変更とは関係ない（CombinedLog は終了時にファイルを消さず、Mcp はフォルダーしか消さない）。
  - `TemporaryBackupWithoutMetadataIsListed`（新規）は、変更前の `Backup.cs` では ArgumentNullException で赤、変更後は緑。
- **未検証**: 更新通知の表示名が無いときの空文字、`SetServerFile` のフォルダー無しのパス（どちらもテストなし）。
- **PR**: 出さない（利用者の指示）。本文の案は `pr-drafts/chore-nullable-restapi-interface.md`。

### `fix/combined-log-test-leftover-targets`

- **内容**: master のテストの順序依存（master の上、12-13、利用者の選択「直して」）。`TheCombinedLogHoldsTheBackupLogAndTheServerLogOfTheBackup_Async` が `duplicati_testdata` に `failing-target` と `other-target` をファイルとして残し、同じ名前をフォルダーに使う `McpTokenIsLimitedToItsScope_Async` が次の実行で `IOException`（フォルダーを作れない）で赤になっていた。CombinedLog のテストが、始まるときに加えて終わるときにも 2 つ（ファイルでもフォルダーでも）を消すようにした。Issue なし（`gh pr list` で既存の修正なしを 12-13 に確認）。
- **確かめたこと**: **検証済み**（12-13、Windows）: master で CombinedLog → MCP の順に流すと MCP が上の例外で赤になり、2 つのファイルが残る。変更後は同じ順で両方緑で、何も残らない。新しい警告なし。
- **PR**: まだ出さない。開いている PR が 9 本あるため（PR の枠、11-14 の指示）。出す順は「Issue の無い修正」。本文の案は `pr-drafts/fix-combined-log-test-leftover-targets.md`。

## 待つ枝

### `test/system-volume-information-excluded`

- **内容**: Related to #4045（12-05 に kenkendk が PR なしで閉じたので、利用者の判断「Closes を外して残す」で PR の下書きの `Closes` を `Related to` に替えた。コミットには Issue の行が無い）。テストだけ（直したのは #7258）。ドライブ直下の System Volume Information（隠し・システム）を列挙前に外し、同じ名前のふつうのフォルダーと下の階層のものは残す。Windows のみ。**#7258 は stable 2.4.1.2 にも入っていない**（canary 2.4.1.104 には入っている）ので、stable に入るまで出さない
- **確かめたこと**: **検証済み**（11-22）: 除外を無効にすると赤（`Expected: False But was: True`）、master で緑（2 件）
