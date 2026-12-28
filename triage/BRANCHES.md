# ブランチ（duplicati）

マージされていないブランチの正本。状態（commit・PR・土台）は下の表で、`tools/branches.py` が jj と GitHub から作り直す。手で直さない。マージされたブランチは、説明ごと消す。

## 出す順と注意

- **完成した枝は、開いている全 PR（ほかの人のものも）と、一緒に出す枝どうしを `git merge-tree` で合わせ、競合しなければすぐ PR を出す**。競合するものと、マージされていない枝の上に積んだものは出さない（利用者の指示 12-27「merge conflictが起きないなら出して下さい。出そうなものはCIが勿体無いから出さないで下さい」。理由: CI が無駄になる）。
- **出す前**: `WAITING.md` の「`Fixes` を付け忘れない」の表を見る。最新の master に rebase し、そのブランチのテストを流し直し、警告を確かめる。
- **出す順**: 積んだ枝の土台 → `Fixes #N` のある修正 → Issue の無い修正。サーバーと ngclient の対はサーバーを先に出す。
- **PR の開いているブランチを push するのは、master と衝突したときと、レビューや不具合で直すときだけ**（直しは 1 回の push にまとめる。理由: push のたびに 1 時間を超える CI が走る。kenkendk の依頼、12-16、[コメント](https://github.com/duplicati/duplicati/pull/8343#issuecomment-7767890548)）。「全ブランチを rebase」は PR のないブランチを指す。push する前に、PR のコミットが全部自分のものか確かめる。
- fork の枝がこの jj で追跡されていないと push が断られる。そのときは `jj rebase --ignore-immutable -r <枝> -d master@upstream` → `jj bookmark track <枝>@origin` → 競合した bookmark を `jj bookmark set <枝> -r <新しい commit> --allow-backwards` で直す → push。署名は jj の設定（`signing.behavior = "own"`）で自動で付く。
- **Issue が先に閉じられた枝**: コミットと PR の下書きの `Closes` を `Related to` に替えて残す（利用者の判断 12-05）。
- ngclient の枝と PR は別のセッションが見る（利用者の指示 12-26。ここからは触らない）。

## 状態

<!-- status:start -->

39 本（PR が開いているもの 25 本、PR の無いもの 14 本）。`tools/branches.py` が作った表。手で直さない。

| ブランチ | commit | PR | 土台 |
|---|---|---|---|
| `fix/change-list-path-not-full` | e244bf91 | [#8757](https://github.com/duplicati/duplicati/pull/8757) |  |
| `fix/download-stall-timeout-more-backends` | 300c72ec | [#8770](https://github.com/duplicati/duplicati/pull/8770) |  |
| `fix/login-kept-when-reloaded-during-refresh` | b75e41b7 | [#8764](https://github.com/duplicati/duplicati/pull/8764) |  |
| `fix/lvm-snapshot-with-sources-outside-lvm` | 747f132a | [#8753](https://github.com/duplicati/duplicati/pull/8753) |  |
| `fix/move-for-put-permissions` | ab0e602b | [#8741](https://github.com/duplicati/duplicati/pull/8741) |  |
| `fix/openstack-folder-marker-in-listing` | d7f74021 | [#8746](https://github.com/duplicati/duplicati/pull/8746) |  |
| `fix/recompress-unused-new-passphrase` | 71086aac | [#8749](https://github.com/duplicati/duplicati/pull/8749) |  |
| `fix/restore-file-with-missing-data` | dfcc3f52 | [#8778](https://github.com/duplicati/duplicati/pull/8778) |  |
| `fix/retention-interval-equal-to-timeframe` | f8bffd9c | [#8752](https://github.com/duplicati/duplicati/pull/8752) |  |
| `fix/setting-saved-while-server-stops` | ee4b5d35 | [#8760](https://github.com/duplicati/duplicati/pull/8760) |  |
| `fix/tgz-compression-level-help` | bece0d9e | [#8755](https://github.com/duplicati/duplicati/pull/8755) |  |
| `fix/webdav-download-stall-timeout` | dd90ed09 | [#8767](https://github.com/duplicati/duplicati/pull/8767) |  |
| `chore/nullable-unittest` | cb2a5c30 | [#8796](https://github.com/duplicati/duplicati/pull/8796) |  |
| `chore/wmi-system-management` | 5112d4fb | [#8759](https://github.com/duplicati/duplicati/pull/8759) |  |
| `test/backup-with-stalled-upload` | f9b096a3 | [#8754](https://github.com/duplicati/duplicati/pull/8754) |  |
| `test/first-backup-interrupted` | ed06edd2 | [#8780](https://github.com/duplicati/duplicati/pull/8780) |  |
| `test/microsoft-graph-slow-upload` | b5ebdc57 | [#8756](https://github.com/duplicati/duplicati/pull/8756) |  |
| `test/ngax-theme-tests-wait-before-reload` | 749d3645 | [#8761](https://github.com/duplicati/duplicati/pull/8761) |  |
| `test/postgresql-source-on-real-server` | f4b80fcf | [#8797](https://github.com/duplicati/duplicati/pull/8797) |  |
| `feature/disable-tls-option` | 9fa1ece9 | [#8782](https://github.com/duplicati/duplicati/pull/8782) |  |
| `feature/dscp-option` | 97dd2b36 | [#8779](https://github.com/duplicati/duplicati/pull/8779) |  |
| `feature/gcs-endpoint` | 01e8cf1a | [#8745](https://github.com/duplicati/duplicati/pull/8745) |  |
| `feature/keep-versions-with-label` | 8b85b48c | [#8750](https://github.com/duplicati/duplicati/pull/8750) |  |
| `feature/recovery-restore-from-remote` | 052513da | [#8783](https://github.com/duplicati/duplicati/pull/8783) | `feature/recovery-index-from-remote` の上 |
| `feature/restricted-login` | 0aed4ee2 | [#8672](https://github.com/duplicati/duplicati/pull/8672) |  |
| `chore/mstest-4` | d3ce6dbb | PR なし | `chore/testcontainers-4` の上 |
| `chore/nunit-5` | 6d9abe5d | PR なし |  |
| `chore/remove-unused-packages` | 7d02c88e | PR なし | `chore/mstest-4` の上 |
| `chore/testcontainers-4` | 68f9af1b | PR なし | `chore/nunit-5` の上 |
| `probe/parallel-fixture-pilot` | a7eb2328 | PR なし |  |
| `feature/option-value-labels` | 3542f1cb | PR なし |  |
| `feature/recovery-index-from-remote` | f59a2b7d | PR なし |  |
| `feature/tls-by-default` | d9d95f08 | PR なし | `feature/tls-not-chosen-warning` の上 |
| `feature/tls-ngax-checkbox` | d319c336 | PR なし | `feature/tls-stored-destinations` の上 |
| `feature/tls-not-chosen-warning` | 7ecf0569 | PR なし | `feature/disable-tls-option` の上 |
| `feature/tls-stored-destinations` | 111ff288 | PR なし | `feature/tls-by-default` の上 |
| `feature/two-factor-login` | ae75db45 | PR なし |  |
| `feature/two-factor-ngax` | 48b9b369 | PR なし | `feature/two-factor-login` の上 |
| `feature/two-factor-serverutil` | 6763aaa7 | PR なし | `feature/two-factor-login` の上 |

<!-- status:end -->

## まだ出していない枝

合わせて試すときの注意: 先に `Executables/Duplicati.WindowsModulesLoader` をビルドする（理由: UnitTest は WindowsModules をビルドせず、出力フォルダーに残った古い DLL を写す）。

未提出の枝は、提出前に最新の master と開いている PR との競合を再確認する。

提出前の確認事項（01-02）

- `chore/nunit-5`: #8796・#8752・#8736 との競合が解消するまで提出を待つ。後続 `chore/testcontainers-4`、`chore/mstest-4`、`chore/remove-unused-packages` は順に出す。rebase のたびに UnitTest をビルドする（理由: master に入った新しいテストが古い書き方を使う）。
- `feature/two-factor-login`: #8672 と競合する。その上の `feature/two-factor-serverutil` と `feature/two-factor-ngax` は、土台の PR がマージされてから出す。
- `pr-drafts/` に本文の案が無いもの: `chore/nunit-5` とその上の3本。

**検証済み**（12-31、Windows、master `e4f702e5` に rebase 後）: NUnit 系の最終枝で WindowsModules・UnitTest・LiveTests のビルド成功、master に新しく入ったテストのクラス 145 件のうち 143 件合格・2 件スキップ。二要素認証の枝は 89 件合格。`chore/nullable-unittest` はビルド成功。**ビルド用の作業フォルダーで Windows のテストを流す前に、`Duplicati.Library.WindowsModules.csproj` を自分でビルドする**（理由: UnitTest のビルドはこの dll を写すだけで作り直さない。12-31 に古い dll のせいで `APrivilegeNamedInAnotherCaseIsTheSamePrivilege` が落ちた）。そのあと master `a411d24d`（#8703、テスト 1 ファイルだけの変更）に載せ直した: 競合なし、NUnit 系の先頭で WindowsModules と UnitTest のビルド成功、`DownloadVerificationRetryTests` 3 件合格。二要素認証の枝はこの載せ直しのあとビルドしていない（理由: 変わったのは関係のないテスト 1 ファイルだけ）。枝を替えたら WindowsModules は restore からやり直す（理由: wmi の枝の復元結果が残ってビルドが落ちた）。CI の全件は回さない。

## 各ブランチ

### `fix/tgz-compression-level-help`

- PR [#8755](https://github.com/duplicati/duplicati/pull/8755)（12-31）。自分で見つけたもの（#3689 のドキュメントを書く途中）。Issue は無い。
- 内容: `--tgz-compression-level` のヘルプが「9 で最大」と書いていたが、値は 0〜3。文を 0・1・3 に直した（`Duplicati/Library/Compression/Strings.cs`）。
- テスト `CompressionLevelHelpTests`（zip・tgz・tzstd の 3 件）: ヘルプ文に出てくる数字がすべて有効な値で、最大の値が出ていること。
- **検証済み**（12-31、Windows）: 修正ありで 3 件成功。`Strings.cs` を master に戻すと tgz の 1 件が失敗（`Expected: subset of < "0", "1", "2", "3" >`、`But was: < "1", "9" >`）。master の CLI で `--tgz-compression-level=9` は警告 `OptionValidationError`、終了コード 2。
- 開いている PR 75 本と競合なし（`git merge-tree`）。
- 未検証: Linux・macOS での実行（文字列だけのテスト。CI で確認する）。

### `test/microsoft-graph-slow-upload`

- PR [#8756](https://github.com/duplicati/duplicati/pull/8756)（12-31、`Fixes #3819`）。Issue から。テストだけで、コードの変更は無い。
- 背景: #3819（2019 年）は、操作全体にかかる `--http-operation-timeout` のせいで、遅い回線だと既定のボリュームが送り切れなかった報告。このオプションは無くなり（canary 2.1.0.119）、今のアップロードは進みが止まった時間（`--read-write-timeout`）で切る。帯域からの自動設定（要望の案）は作っていない（理由: 原因が無くなったので要らない）。
- テスト `MicrosoftGraphSlowUploadTests`（2 件: 1 回の要求で送る 1 MiB、アップロードセッションで送る 5 MiB）: 各タイムアウト 2 秒、要求 1 つを 30 回に分けて 100 ms おきに受ける。全バイトが届き、要求がタイムアウトより長くかかったことを見る。
- **検証済み**（12-31）: Windows で 2 件成功（約 7 秒、2 回）、Linux コンテナで 2 件成功。`PutAsync` 全体に `--short-timeout` の制限を仮に入れると 2 件とも `TaskCanceledException` で失敗（入れた行は戻した）。
- 開いている PR 76 本と競合なし（`git merge-tree`）。
- 未検証: 実物の OneDrive での遅い回線（理由: アカウントが無い）。
- Linux 用のコンテナのボリューム `dup-sdk-src` に、このテストのファイルが残っている（理由: コンテナ内の削除コマンドが安全確認で止められた）。

### `fix/change-list-path-not-full`

- PR [#8757](https://github.com/duplicati/duplicati/pull/8757)（12-31）。自分で見つけたもの（#3862 を調べる途中）。Issue は無い。
- 内容: `--changed-files-list` の行は「印 `E`/`R` の直後にフルパス」。`E /data/a.txt` のように空白を入れるとフルパスでなくなり、「ソースの外」として黙って無視され、その変更がバックアップから抜ける。フルパスでない行を `InvalidChangeListEntry` で失敗にした（`ChangeListReader.cs`）。ソースの外のフルパスは今までどおり無視する。
- **検証済み**（12-31）: master の CLI で、空白入りの一覧だと変更・追加・削除が 0/0/0、空白なしだと 1/1/1。新しいテスト `PathThatIsNotFull_FailsRunAsync`（4 件）は修正なしで失敗、修正ありで成功。Windows で `ChangedFilesListTests` 41 件成功・4 件スキップ、`ChangeTrackingServiceTests` 成功。Linux コンテナ（root）で 39 件成功。そこで落ちる 3 件（読み取り権限を外すテスト）は master でも同じく落ちる。
- 開いている PR 77 本と競合なし（`git merge-tree`）。

### `feature/two-factor-login`

- Issue #4622（Issue から。利用者の判断 12-31）。サーバー側の TOTP: `auth/login` と `auth/issuesignintoken` に任意の `TotpCode`、`auth/totp` の 4 つの API、設定 `totp-secret`（guarded・暗号化）、復旧用の `--webservice-disable-totp`。**PR はまだ出さない**（理由: #8672 と `LoginProvider.cs`・`Auth.cs` の同じ行が競合する。12-31 に `git merge-tree` で確認、ほかの 77 本は競合なし）。#8672 のマージ後に rebase し、制限付きパスワードにもコードを求めるかを決めて出す。本文は `pr-drafts/feature-two-factor-login.md`。
- 確かめたこと（12-31、Windows）: 関係するテスト 48 件が通る。コードの確認を弱めると `ALoginNeedsTheCodeWhenTwoFactorIsOn_Async` が落ちる。起動したサーバーで、別実装（Node）のコードで登録とログイン、暗号化ありで DB に平文が無いこと、再起動後のログイン、復旧オプションを確認。未検証: Linux と macOS（CI）、本物の認証アプリでの読み取り（画面がまだ無い）。
- 12-31 に master `e4f702e5` へ rebase（競合なし）。UnitTest のビルド成功、関係するテスト 89 件合格。

### `feature/two-factor-serverutil`

- Issue #4622。`feature/two-factor-login` の上（理由: その API が無いとビルドもテストもできない）。ServerUtil の `--totp-code` と、端末での入力。**PR はまだ出さない**（理由: 土台の PR がマージされていない）。本文は `pr-drafts/feature-two-factor-serverutil.md`。
- 確かめたこと（12-31、Windows）: `ServerUtilLogsInWithATwoFactorCode_Async` と既存の `ServerUtilSavesUsesAndRevokesTheLogin_Async` が通る。コードを送らないと落ちる。未検証: 端末での入力、Linux と macOS。
- 12-31 に master `e4f702e5` へ rebase（競合なし）。UnitTest のビルド成功、関係するテスト 89 件合格。

### `feature/two-factor-ngax`

- Issue #4622。`feature/two-factor-login` の上（理由: 同上）。`login.html` のコード欄と ngax の設定。**PR はまだ出さない**（理由: 土台の PR がマージされていない。#8672 とも `settings.html` が競合する）。本文は `pr-drafts/feature-two-factor-ngax.md`。
- 確かめたこと（12-31、Windows、インストール済みの Edge）: `loginPages`（12 件）と `ngaxTwoFactor`（3 件）、`ngaxSettingsSaveWaitsForLoad` が通る。スタブなしの通し（設定で有効化 → 別セッションのログインで誤ったコードは失敗、正しいコードで成功）も通る。未検証: CI の Chromium、QR コード（無い）。
- 12-31 に master `e4f702e5` へ rebase（競合なし）。画面のテストは rebase 後にやり直していない（理由: master の変更は画面に関係しない）。

### `fix/setting-saved-while-server-stops`

- 自分で見つけたもの（CI の失敗、12-31）。[#8760](https://github.com/duplicati/duplicati/pull/8760)。Issue は無い。
- #8753 の ubuntu の単体テストが、5,441 件すべて合格したあと「Test host process crashed」で赤になった。更新確認のスレッドが `LastUpdateCheck` を保存したとき、サービスがもう破棄されていて、`SignalSettingsChanged` の `ObjectDisposedException` がそのスレッドで未処理になった（`Program` は Web サーバーを止めてから更新確認のスレッドに停止を伝える）。
- **直し方**: `SignalSettingsChanged` で、サービスの取得の `ObjectDisposedException` を無視する（理由: 設定はもう保存済みで、知らせる相手がいない）。
- **検証済み**（12-31、Windows）: `SettingsSavedDuringShutdownTests` は修正なしで同じ例外で落ち、修正ありで合格。同じメソッドを通る 4 クラスと合わせて 39 件合格。**未検証**: 動いているサーバーでのクラッシュの再現（例外の再現だけ）。
- #8796 のマージ後に新しいテストの `#nullable enable` を外す。
- #8753 の赤はこの 1 件だけ。再実行の権限は無いので、そのままにしてある。

### `test/ngax-theme-tests-wait-before-reload`

- 自分で見つけたもの（CI の揺れ、12-31）。[#8761](https://github.com/duplicati/duplicati/pull/8761)。Issue は無い。テストのファイルだけを変える。
- #8756（単体テスト 1 ファイルだけの PR）の Playwright で `ngaxPages.spec.ts` のテーマのテストが落ちた。2 回目の再読み込みのあと、ログイン画面へ飛ばされていた。ngax は読み込みのたびにログインのトークンを取り直し、サーバーは古いものを無効にする。その応答の前に再読み込みすると、古いトークンが残る。
- **直し方**: 再読み込みのあと通信が終わるまで待つ `reloadNgax` を足し、テーマのテスト 3 本の再読み込み 4 か所で使う。
- **検証済み**（12-31、手元の Debug サーバーと Edge）: 更新の要求が出た直後に再読み込みする probe は 12 回中 12 回、CI と同じ形で落ちる。master のままのテストは 12 回とも合格（偶然の失敗は手元で起こせなかった）。修正後は `ngaxPages.spec.ts` の 12 件合格、テーマの 3 本は 5 回ずつ合格。
- #8756 の赤はこの 1 件だけ。再実行の権限は無いので、そのままにしてある。

### `fix/login-kept-when-reloaded-during-refresh`

- 自分で見つけたもの（#8761 の原因、12-31）。[#8764](https://github.com/duplicati/duplicati/pull/8764)。Issue は無い（開いている Issue を 4 通りの語で検索した）。
- ngax で再読み込みを約 0.2 秒あけて 2 回押すと、ログイン画面に戻る。トークン更新の応答は cookie（ブラウザが保存）と nonce（ページが保存）に分かれていて、要求の途中でページが消えても cookie だけは保存される。次のページは「新しい cookie と古い nonce」を送り、サーバーが 401 を返す。
- **検証済み**（12-31、手元の Debug サーバーと Edge）: 修正前の ngax は 175〜400ms の 32 回中 11 回ログアウトし、11 回とも拒否された要求は「新しい cookie と古い nonce」だった。ngclient は 0〜800ms の 94 回で 0 回（同じ二段階なので窓が狭いだけ、というのは推測）。API を直接呼ぶと、応答を 1 回失うのは 200、この組み合わせは 401。
- **決めたこと**: 更新で作るトークンに、クライアントが使った nonce のハッシュ（`pnc`）を入れ、`MaxRefreshTokenDriftSeconds`（30 秒）の間だけその nonce も受け付ける。#5508 の「1 つ古いトークンを 30 秒許す」と同じ失われた応答の残り半分（理由: どちらの組も古い nonce が要るので、攻撃者に新しくできることは増えない）。DB に持つ案は PR でメンテナに選んでもらう。`LoginProvider` は 1 行だけ変えた（理由: #8672 と同じ行を触らないため、既存の `CreateRefreshToken` の引数は増やさず `CreateNextRefreshToken` を足した）。
- **検証済み**（Windows）: HTTP の試験 `ARefreshCookieThatArrivedWithoutItsNonceIsAccepted_Async` は修正を外すと `Unauthorized` で落ちる。`RefreshTokenPreviousNonceTests` 4 件と合わせ、関係する 18 件合格。修正入りのサーバーで ngax の F5 を 60 回、ログアウト 0 回（うち 9 回は新しい cookie と古い nonce で 200）。CI で落ちた形の probe も 12 回中 12 回合格。**未検証**: Linux・macOS、Edge 以外のブラウザ。
- #8796 のマージ後に新しいテストの `#nullable enable` を外す。

### `test/first-backup-interrupted`

- Issue から（#4832、利用者の指定 01-01「テストを作る」: 周りのテストで Issue を閉じる）。[#8780](https://github.com/duplicati/duplicati/pull/8780)（`Fixes #4832` と `Fixes #4908`、利用者の承認 01-01。#4908 は利用者の提案で本文に足した: 原因は #5120 で直っていて、この PR は「失敗が報告されたあとエンジンが立ち直る」側のテスト、と本文に書いた）。出す前に、開いている PR 81 件と衝突なしを確かめた。
- 報告: Storj への最初のバックアップが途中で失敗すると、やり直しても失敗する（2.0.6.104、2022 年）。エラーの文面は一度も書かれていない。
- 隙間: 既存の `DisruptionTests` は、1 回成功したあとのアップロードを壊すものだけ。「リモートにファイル一覧がまだ無い最初のバックアップの失敗」のテストは無かった。
- 内容: `FirstBackupInterruptedTests`（`Disruption`）。3 つ目のデータのボリュームを 3 通りに失敗させる（届かない / 届いたが返事が無い / その後は後始末も含めて全部失敗）。同じバックアップをもう一度流し、警告なしの成功、全件の検証、復元して元と一致、保存先だけからの DB の作り直しを確かめる。
- **検証済み**（01-01、Windows）: master で 3 件成功、3 回続けて。`FilelistProcessor` の「アップロード中のまま見つからないボリュームを削除予定にする」処理を一時的に外すと 3 件とも失敗（`The missing remote volume ... is in uploading state and strict mode is on`）。ビルド警告なし。
- **未検証**: 本物の Storj（アカウントが要る。手元の `storj-up` は Docker イメージのダウンロードが要るので、利用者は今回は選ばなかった）、Linux と macOS、CI。報告の原因がエンジンの側だったのか Storj のライブラリの側だったのかは分からない。

### `feature/disable-tls-option`

- Issue #5205（メンテナーの提案、6 段階）の段階 1・2 と、段階 3 の半分。利用者の指示（01-01）で実装。9fa1ece9、master a8d7b5bc の上。
- 内容: `--disable-tls` を S3・WebDAV・Tahoe-LAFS（と IMAP のソース）に追加。`--use-ssl` より優先。警告 2 つ（`UseSslAndDisableTls`、`UseSslFalseDeprecated`）を Controller のオプション検査で 1 回だけ出す。既定は変えていない。
- 入れなかったもの: `--use-ssl=true` に「外して」と案内する警告（既定が TLS なしのうちは、従うと暗号化が切れる）。段階 4〜6（既定の変更、末尾の `s`、設定の移行、画面）は「壊すか猶予期間か」の判断待ち。FTP は対象外（`--ftp-encryption-mode` がある）。
- テスト: `DisableTlsOptionTests` 38 件が通る。適用する 2 行を外すと 6 件が落ちる。周辺の 212 件も通る（Windows）。ビルドの警告なし。
- PR: [#8782](https://github.com/duplicati/duplicati/pull/8782)（`Part of #5205`、利用者の承認 01-01）。Issue へのコメントは出さない（利用者の指示 01-01:「コメントは投稿しなくていい」）。
- **未検証**: Linux と macOS、ngclient が `--use-ssl=false` を書き込むかどうか。

### `feature/tls-not-chosen-warning`

- #5205 の続き（猶予期間の案）。**#8782 の上に積んである**（利用者の指示 01-01:「マージされる前提で積み重ねて実装、PR はまだ出さない」）。7ecf0569。
- 内容: `--use-ssl` も `--disable-tls` も無く、URL でも決まっていない（`webdavs://` や `s3-server-name` が URL の場合を除く）とき、警告 `TlsNotChosen`（「将来は TLS が既定。今すぐ暗号化するなら `--use-ssl=true`、暗号化なしを続けるなら `--disable-tls=true`」）を 1 回出す。
- テスト: `DisableTlsOptionTests` など 63 件が通る（Windows）。
- PR は #8782 のマージ後。メンテナーが「猶予期間なし」を選んだら、このブランチは捨てて次を直接出す。

### `feature/tls-by-default`

- #5205 の段階 3 の残りと段階 4。**`feature/tls-not-chosen-warning` の上に積んである**。d9d95f08。PR はまだ出さない（同じ指示）。
- 内容: S3・WebDAV・Tahoe-LAFS・IMAP のソースで、TLS を既定にする。`--disable-tls=true` か `--use-ssl=false` で切れる。`--use-ssl` は非推奨のオプションとして宣言（既存の `DeprecatedOption` の警告が出る）。`webdavs://` などの末尾の `s` には警告 `LegacyTlsScheme`。`TlsNotChosen` と `UseSslFalseDeprecated` は不要になるので消した。
- 途中で見つけた点: S3 は `s3-server-name=host:port` も URL として読めてしまい、TLS なしに倒れていた。スキームを書いたときだけ端点が決めるように直した。
- 既定の変更で落ちた既存テスト 17 件（WebDAV・Tahoe・IMAP・StalledUpload）を新しい既定に合わせた。LiveTests の WebDAV にも `disable-tls=true` を足した（**未検証**、コンテナのテストは走らせていない）。
- テスト: 直したあと、関係する 148 件が通る。その前の広い実行（441 件）で落ちたのは上の 17 件と自分のテスト 1 件だけ（Windows）。
- **未検証・残り**: `MaskingUnmaskingTest` など `webdav://` を文字列として使うほかのテスト、Linux と macOS、コンテナを使うテスト。PR の前に CI で確かめる。
- **これだけを出すと壊れる**: 画面で作った設定は `use-ssl=true` を持つので毎回 `DeprecatedOption` の警告が出るし、`use-ssl` 無しで動いていた設定は TLS になって失敗する。設定の移行（段階 5）と画面（段階 6）と同じリリースに入れる必要がある。

### `feature/tls-stored-destinations`

- #5205 の段階 5（設定の移行）。**`feature/tls-by-default` の上に積んである**。PR はまだ出さない（利用者の指示 01-01）。
- 内容: サーバーの起動時に 1 回だけ、保存済みの URL を書き換える（`Connection.RewriteLegacyTlsOptions`、済みの印は設定 `tls-options-rewritten`。`RewriteRawFileNames` と同じ形）。対象はバックアップの保存先、追加の保存先（`BackupTargetUrl`）、リモートのソース（`@名前|url`）、接続文字列。TLS を頼んでいたもの（`use-ssl=true`、`webdavs://`）はその書き方を外し、頼んでいなかったものには `disable-tls=true` を足すので、どちらも前と同じ接続になる。読む順は実行時と同じ: 全バックアップ共通のオプション → バックアップのオプション → 追加の保存先自身のオプション → URL。バックアップの `--use-ssl` は、そのバックアップの URL がすべて `disable-tls` を持つ種類のときだけ消す（FTP は `use-ssl` を別名として読むので、混ざっていれば残す）。設定の暗号化キーが合わないときは何も変えず、警告を出して次の起動でやり直す。
- SQL のスクリプトにしなかった理由: `TargetURL` は暗号化されているので SQL からは読めない。
- テスト: `LegacyTlsOptionRewriteTests` 38 件が通る（Windows）。追加の保存先のオプションの読み込みと、ソースの種類の確認を外すと 4 件が落ちることを確かめた。暗号化された DB での読み書きもテストにある。
- **入れていないもの**: 追加の保存先の `Options`（JSON）の中の `use-ssl` は残す（値ごとに暗号化されていて書き換えの危険が大きい。残っても動きは同じで、非推奨の警告が出るだけ）。全バックアップ共通の `--use-ssl` も残す。コマンドラインだけで使っている設定、エクスポートしたファイル、Agent の設定は移行できないので、ドキュメントと警告で知らせる。
- **未検証**: 実際のサーバーの DB（古い版で作ったもの）での起動、Linux と macOS。

### `feature/tls-ngax-checkbox`

- #5205 の段階 6 の ngax（古い画面）の分。**`feature/tls-stored-destinations` の上に積んである**。PR はまだ出さない（同じ指示）。ngclient は別セッションの担当。
- 内容: `disable-tls` を持つ保存先では、SSL のチェックボックスが既定でオン。オンなら何も保存せず、オフなら `disable-tls=true` を保存する。読み込みでは `disable-tls` と古い `use-ssl=false` のどちらでもオフになる。Yandex Disk は `use-ssl=true` を書かなくなる。Playwright の 3 つの spec（Nextcloud、リモートのソース、Yandex Disk）の期待値を新しい保存形式に合わせた。
- 検証（01-01、Windows、このブランチでビルドしたサーバー、Playwright を Edge で）: 3 つの spec の 15 件のうち 14 件が通り、1 件（IMAP のソースの編集）は「オプションなし = TLS なし」という古い意味に頼っていたので `disable-tls=true` を付けた URL に直した。足した「ngax stores only a cleared SSL checkbox」（読み込み 5 通りと、チェックを外す操作）と合わせて、直したあとの 2 件も通る。
- **未検証**: 足したテストが master の ngax で落ちること、S3 と IMAP の画面でチェックを外す操作、ほかの ngax の spec、Linux と macOS（CI）。
- ローカルでの実行の注意: Playwright 用の Chromium はこの PC にもう無いので、`channel: "msedge"` で実行した。

### `feature/dscp-option`

- Issue から（#4734、利用者の指定 01-01「実装する」「既定は付けない」）。PR #8779（01-01、`Part of #4734`。理由: WebDAV だけなので Issue は閉じない）。出す前に、開いている PR 80 件と衝突なしを確かめた。Issue #4734 に、入るものと残るものを書いた（01-01）。
- 内容: `--dscp`（0〜63 か LE・CS0〜CS7・AF11〜AF43・EF）。指定したときだけ、接続のパケットに DSCP の印を付ける。共通部分は `Utility/Options/DscpOptionsHelper.cs`、最初の対応先は WebDAV。印は接続前のソケットに設定する。`HttpClientHandler` は接続を自分で開けないので、指定時だけ `SocketsHttpHandler`（`ConnectCallback`）を使い、証明書・クライアント証明書・認証を同じに設定する。指定しないときのコードは字下げ以外変えていない。
- **検証済み**（実装前の実測）: Linux（.NET 10 のコンテナー）は IPv4・IPv6 とも、ソケットに付けた値が SYN に載る。兼用ソケットは IPv4 用と IPv6 用の両方の設定が要る（片方だけだと、もう一方の宛先は印なし）。Windows 11（build 26300、QoS ポリシー無し、ドメイン不参加）は IPv4 で、利用者が管理者で取った `pktmon` のキャプチャ（Wi-Fi）に値が載り、ルーターの返事にも載った。
- **検証済み**（01-01）: Windows で `DscpOptionTests` と `WebDav*` の 124 件成功、触れたファイルに警告なし。Linux のコンテナーで `DscpOptionTests` と `WebDavClientCertificateTests` の 31 件成功（受信側が `TCP_SAVED_SYN` で SYN の DSCP を読む。127.0.0.1・[::1]・localhost）。印を付ける 1 行を外すと Linux で 4 件失敗（Expected: 1, But was: 0）。実際の CLI（Windows → WSL の受信側）: `--dscp=le` は DSCP 1、`cs1` は 8、指定なしは 0。`help webdav` に説明が出る。
- **検証済み**（01-02、Windows）: `AResolvedIPv4DestinationUsesAnIPv4SocketForTheMark` は修正前に InterNetworkV6 で失敗。修正後は DscpOptionTests と WebDav 関連 126 件が成功。macOS は接続前に名前解決し、宛先と同じアドレスファミリーでソケットを作る。
- **未検証**: Windows の IPv6（WSL へ IPv6 で届かず測れなかった）、macOS（IPv6 のオプション番号 36 はヘッダーの値）、Windows 10、統合認証・ダイジェスト認証と `--dscp` の組み合わせ。
- 続き: ほかのバックエンド（`HttpClientHelper.CreateClient()` を使うもの、S3 と Azure の SDK、FTP、SSH）は別の PR で 1 つずつ。最後の PR に `Fixes #4734`。documentation は canary に入ってから。

### `fix/restore-file-with-missing-data`

- Issue から（#8772、利用者の指定 01-01「#8772 を実装する」）。[#8778](https://github.com/duplicati/duplicati/pull/8778)（`Fixes #8772`、利用者の承認 01-01）。開いている PR 79 件と衝突なし（01-01、`git merge-tree`。#8726 と #8720 は master とも衝突するもの）。
- 不具合: ボリュームを失ったあとに作り直したデータベースは、ブロックの無いファイルを持つ。復元はブロックが 0 個のファイルを空のファイルとして扱い、0 バイトで書き、`--overwrite` では無事なファイルを空にして、成功と報告する。一部だけ欠けた場合は `--overwrite` で無事なファイルを書き換えてからハッシュの不一致を報告する。
- 直し: `FileProcessor.cs` で、ブロックのサイズの合計とファイルの長さを比べ、違えば復元先に触れずに失敗として報告する（ログ ID `FileDataMissing`、17 行）。
- **検証済み**（01-01、Windows）: `RestoreWithLostBlocksTests` 6 件は、修正を外すと 4 件失敗（0 バイトで書いてエラーなし、無事なファイルが 0 バイト、無事なファイルの 131 バイト目から違う）、修正後は 6 件通る。復元の既存テスト 18 クラス 161 件と、シンボリックリンクの復元 45 件が通る。触れたファイルに警告なし。
- **検証済み**（実際の CLI、Issue の手順）: 修正前は終了コード 0 で `f2` が 0 バイト、`--overwrite=true` で無事な `f2` が 0 バイト。修正後はどちらも終了コード 3「Failed to restore 1 local files」で、`f2` は書かれず、元の場所の `f2` は 3000000 バイトのまま。対照（ボリュームを失わない）は前後で同じ。
- **未検証**: Linux と macOS、CI。`--restore-legacy=true` は変えていない（全部欠けた場合はエラーを報告することを一時的な出力で見た。一部欠けた場合に別フォルダーへ不完全なファイルを残すのは別の話で、手を付けていない）。

### `fix/download-stall-timeout-more-backends`

- 自分で見つけたもの（#8767 の調査の続き、利用者の指定 12-31「調べる」）。[#8770](https://github.com/duplicati/duplicati/pull/8770)（利用者の承認 01-01。Issue が無いので `Fixes` なし）。pCloud・Internxt・Filen は本物のサービスで確かめられないことを PR の本文に書いた。
- 不具合: pCloud・Internxt・Filen・Azure Blob のダウンロードは、時間切れの見張りが保存先のストリーム（`ObserveWriteTimeout`、Gap）にだけ付いている。Gap は次の書き込みのときに報告するので、サーバーが送るのをやめると `--read-write-timeout` では終わらない。
- 直し: `Utility.WithDownloadTimeout` を足した（`WithUploadTimeout` の対）。見張りの `TimeoutToken` でダウンロードを取り消し、`TimeoutException` にする。4 つのバックエンドは 2 行ずつの変更。
- **検証済み**（12-31、Windows）: `StalledDownloadTests` の pCloud・Azure Blob と `InternxtBackendTests.ADownloadThatStallsTimesOut` は、3 つの修正を外すと 20 秒の見張りで失敗、修正後は 2〜3 秒で `TimeoutException`。Filen は master と同じ書き方にした一時テストが 20 秒で失敗、修正後 2 秒。既存テストと合わせて 174 件成功（`StalledDownloadTests`、`InternxtBackendTests`、`PCloud*`、`Filen*`、`AzureBlob*`、`StalledUploadTests`）。触ったファイルにビルド警告なし。開いている PR 78 本と競合なし。
- **検証済み**（本物のサーバー、Azurite 3.38.0、19 MiB のボリュームの検証ダウンロード中に `docker pause`、`--read-write-timeout=10s --number-of-retries=2`）: master の CLI は 1371 秒後に「Retry failed after 4 tries」で終わる（Azure SDK 自身の 100 秒の時間切れと内部の再試行 3 回が、Duplicati の試行 3 回ぶん重なる）。修正後は 44 秒後に「The operation has timed out」。
- **検証済み**: FTP は master のままで打ち切られる（SFTPGo の FTP を `docker pause`、再試行 2 回のあと FluentFTP の `TimeoutException`、開始から 76 秒）。変更していない。
- **検証済み**: Gap の見張りは、間が時間切れを超えたあとの次の書き込みで `TimeoutException` を出す（一時テスト）。だから Filen のように 1 チャンクを全部受けてから書くものでも、修正で新しく失敗する条件は増えない（報告が早くなるだけ）。
- **未検証**: pCloud・Internxt・Filen の本物のサービス、Linux と macOS、CI。Filen のテストは `FilenBackend.GetAsync` を通していない（バックエンドにテスト用の入口が無い。クライアントの呼び出しを同じ形で包んでいる）。

### `fix/webdav-download-stall-timeout`

- Issue から（#4709、利用者の指定 12-31）。[#8767](https://github.com/duplicati/duplicati/pull/8767)（`Fixes #4709`、利用者の承認 12-31）。
- 報告: OneDrive へのバックアップが、アップロード後の検証のダウンロードで止まったまま終わらない（2022 年）。ログは `Get - Started` で終わる。
- OneDrive（Microsoft Graph）は今の master で時間切れになる。テストが無かったので `MicrosoftGraphStalledDownloadTests` を足した。**検証済み**: 2 秒で `TimeoutException`。`MicrosoftGraphBackend.GetAsync` の `ObserveReadTimeout` を一時的に外すと 30 秒の見張りで失敗する。
- テストを書く途中で見つけた不具合（自分で見つけたもの）: WebDAV の `GetAsync` は時間切れの見張りが保存先のストリーム（`ObserveWriteTimeout`、Gap）に付いていて、サーバーが送るのをやめると次の書き込みが来ないので打ち切られない。応答ヘッダー待ちには時間切れが無かった。直し: ヘッダー待ちを `--short-timeout`、応答ストリームを `--read-write-timeout`（`ObserveReadTimeout`、Call）で見張る。
- **検証済み**（12-31、Windows）: `BackupWithStalledDownloadTests` の「途中で止まる」は master で 90 秒の見張りで失敗、修正後は 2 ケースとも 6〜13 秒で `TimeoutException`（3 回）。WebDAV を通る既存テスト 170 件成功。本物のサーバー（SFTPGo の WebDAV、Docker、`docker pause`）: master の CLI は 150 秒待っても再試行も時間切れも出ない。修正後は再試行 2 回のあと「The operation has timed out」、終了コード 100、開始から 85 秒。再開後のバックアップは 10 サンプルの検証つきで成功し、復元した 120 MB のファイルは元と一致。
- **未検証**: 本物の OneDrive、Linux と macOS。
- 同じ形のほかのバックエンド（pCloud・Internxt・Azure Blob・Filen・FTP）は `fix/download-stall-timeout-more-backends` で調べて直した。

### `test/backup-with-stalled-upload`

- Issue から（#3683、利用者の指定 12-31）。[#8754](https://github.com/duplicati/duplicati/pull/8754)（`Fixes #3683`）。テストの追加だけ。
- 報告: Jottacloud へのアップロードの途中で、エラーも再試行もなく永久に待つ（2019 年）。今は、動かないアップロードを `--read-write-timeout` が打ち切る（e2c8880f と 12e6318f、canary 2.4.1.104・beta 2.4.2.0 から。Jottacloud の 2 つのアップロード経路も含む）。バックエンド単位のテスト（`StalledUploadTests`）はあったが、バックアップ全体のテストが無かった。
- 足したもの: `BackupWithStalledUploadTests`。一覧には答え、アップロードはヘッダーのあと読むのをやめる WebDAV サーバーにバックアップし、`TimeoutException` で終わることを確かめる。
- **検証済み**（12-31）: Windows で 3 回、Linux のコンテナで 2 回合格（11〜21 秒）。`Utility.WithUploadTimeout` の打ち切りを一時的に外すと、90 秒の見張りで失敗する。本物のサーバー（RustFS 1.0.6、S3）でも確認: 38 MiB のボリュームのアップロード中に `docker pause` すると、master の CLI は 154 秒後に「The operation has timed out」、終了コード 100 で終わる（`--read-write-timeout=10s --number-of-retries=2`）。再開後は後始末なしで次のバックアップが成功し、復元したファイルは元と一致。**未検証**: 本物の Jottacloud、macOS。
- **決めたこと**: `Fixes` で閉じる（利用者の判断 12-31）。Issue のコメントには別の原因の話もあり、それは対象外だと PR の本文に書いた。開いている PR 74 本と競合なし。
- Issue のコメントにある別の原因を今の master の CLI で確かめた（12-31、Windows）。**検証済み**: 排他で開かれたソースファイルは「Excluding path due to file locked」の警告で飛ばされ、バックアップは 4 秒で終わる（終了コード 2）。**検証済み**: バックアップ中のスリープ（モダン スタンバイ S0、250 秒、Kernel-Power の 506 と 507 で確認）のあと、スリープをまたいだアップロードは再試行なしで終わり、バックアップは成功（終了コード 0）、復元した 286 MiB のファイルは元と一致。保存先は内蔵ディスクのフォルダー。**未検証**: USB ディスクへの保存、休止状態、S3 スリープ（理由: この PC に USB ディスクが無く、スリープは S0 だけ）。「例外で全体が待ち続ける」は種類の話で、残っていないとは確かめられない（推測）。

### `fix/lvm-snapshot-with-sources-outside-lvm`

- Issue から（#3671、利用者の指定 12-31）。[#8753](https://github.com/duplicati/duplicati/pull/8753)（`Fixes #3671`）。
- 不具合: LVM に載っていないソース（`/boot` など）が 1 つでもあると、`LinuxSnapshot` のコンストラクターが例外になり、`required` はバックアップが止まり、`on` と `auto` はスナップショットを 1 つも作らない。
- 直し: 装置が見つからないパスは警告（`PathNotOnLvmVolume`、原因の例外つき）を出して直接読み、LVM にあるパスはスナップショットから読む。1 つも LVM に無いときは今までどおり失敗。入れ子のときは近いほうのソースで決める。**決めたこと**: `required` でも止めずに警告にした。理由: 報告者の期待がそれで、LVM に無いパスにはスナップショットを作る手段が無い。メンテナが別の考えなら PR で決める。
- **検証済み**（12-31、`mcr.microsoft.com/dotnet/sdk:10.0` のコンテナ、Linux）: 新しい `LinuxSnapshotMixedVolumesTests` 3 件と `LvmScriptExitCodeTests`・`SnapshotLookup`・`SourceProviderFactorySnapshotOwnershipTests` の計 22 件が合格。master の `LinuxSnapshot.cs` に戻すと新しい 2 件が失敗（`unable to determine volume group`）。テストは本物の LVM スクリプトを、LVM コマンドの代役と一緒に動かす。修正後の CLI で、代役つきの混在ソースを `required` と `on` でバックアップすると警告つきで成功（終了コード 2）し、復元で 2 ファイルとも中身が一致。修正前の CLI は `required` が終了コード 100。
- **検証済み**（12-31、特権付きコンテナ、本物の `lvm2`）: loop 装置に作った論理ボリュームのパスで `find-volume.sh` は `device="duptestvg/data"` を返し、LVM でないパスでは終了コード 255。代役の出力はこの形に合わせてある。
- **検証済み**（12-31、WSL の Ubuntu 26.04、カーネル `6.18.64.2-microsoft-standard-WSL2`、本物の `lvm2` と `dm-snapshot`、root の実行は利用者）: `required` で、混在ソースは master の CLI が終了コード 100、修正後は警告つきで成功（終了コード 2）し、`lvcreate --snapshot`・`mount`・`umount`・`lvremove` が 1 回ずつ呼ばれ、復元で 2 ファイルとも一致。LVM だけのソースは成功（終了コード 0）、LVM に無いソースだけは今までどおり終了コード 100。どの実行のあともスナップショットとマウントは残らない。Docker Desktop のカーネル（`7.0.14-linuxkit`）は `CONFIG_DM_SNAPSHOT` が無く、そこでは確かめられない。**未検証**: macOS。
- 開いている PR 73 本と競合なし（12-31）。macOS のスナップショット（`MacOSSnapshot`）は同じ作りだが触っていない（理由: 報告の範囲外で、ここでは確かめられない）。

### `fix/retention-interval-equal-to-timeframe`

- 自分で見つけたもの（12-31、#8750 のテストを書いていて `1s:1s` が断られた）。[#8752](https://github.com/duplicati/duplicati/pull/8752)。Issue は無い。
- 間隔が期間と同じ保持ポリシー（`1W:1W` など）が「間隔が期間より大きい」という文面で断られる。検査は最初から `>=` で、文面は最初から「大きい」（2018 年より前は「期間が小さい」）。
- 直し: 大きいときだけ断る（`>`）。同じ文面の中の綴り `occoured` も直した（HelpID は変えていない）。**決めたこと**: 文面ではなく検査を直した。理由: 「その期間に 1 つ残す」という意味がはっきりしていて、削除の処理は今のままで正しく扱える。これまで通っていたポリシーは全部そのまま通る。
- **検証済み**（12-31、Windows）: `RetentionPolicyValidationTests` と `DeleteHandlerTests` の 18 件が合格。master の `Options.cs` では新しい 4 件が失敗（`1h:1h` の削除は断られる）。開いている PR 72 本と競合なし。**未検証**: Linux と macOS、画面（ngclient・ngax）に同じ検査があるか。
- CLI の `Strings.cs` の「An error occured」は直していない（理由: 翻訳のキーなので、変えると今ある翻訳が外れる）。

### `feature/keep-versions-with-label`

- Issue から（#8748、12-31）。[#8750](https://github.com/duplicati/duplicati/pull/8750)、本文は `Part of #8748`（要望のピンそのものではないので Fixes ではない）。
- 追加: `--keep-versions-with-label`（既定は off）。付けると `--keep-versions` `--keep-time` `--retention-policy` `--keep-size` はラベルの無いバージョンだけを消す。`--version` で名指ししたものはラベルがあっても消す。残したバージョンは `KeepingVersionsWithLabel` の情報メッセージに出る。
- **検証済み**（12-31、Windows）: `KeepVersionsWithLabelTests` 9 件と `DeleteHandlerTests` 11 件が合格。オプションを付けた 4 件は master の `DeleteHandler` で失敗。開いている PR 70 本と競合なし。**未検証**: Linux と macOS。
- #8796 のマージ後に新しいテストの `#nullable enable` を外す。文書は canary に入ってから。

### `fix/recompress-unused-new-passphrase`

- Issue から（#8747 の主張を確かめる中で見つけた。12-31）。[#8749](https://github.com/duplicati/duplicati/pull/8749)、本文は `Part of #8747`（ウィザードの要望そのものは直していないので Fixes ではない）。
- 不具合: `RecoveryTool recompress` は `--new-passphrase` を `--reencrypt` か `--add-encryption` と一緒のときしか使わない。無いと黙って無視し、`--reupload` があると暗号化を外して上げ直す。
- 直し方: その組み合わせを、ダウンロードの前に終了コード 100 で断る。`--reupload` で `--reencrypt` が無く暗号化が外れるときは件数つきの警告を出す。help.txt に書く。
- **検証済み**（12-31、Windows）: `RecompressSaysWhenTheEncryptionIsLostAsync` の 2 件が master の製品コードで失敗し、修正ありで recompress のテスト 14 件が合格。開いている PR 69 本と競合なし。**未検証**: Linux と macOS。
- 文書（`duplicati/documentation` の RecoveryTool のページ）は canary に入ってから。

### `fix/openstack-folder-marker-in-listing`

- 自分で見つけたもの（エミュレーターを使う CI の案 3 で、本物の Swift に BackendTester を回して見つけた。12-30）。[#8746](https://github.com/duplicati/duplicati/pull/8746)。Issue は無い。
- 不具合: #8469（他の人の PR、canary 2.4.2.102 に入っている）から、フォルダーを作ると目印のオブジェクト `folder/` を書く。Swift はそれをフォルダーの中のオブジェクトと一緒に返すので、名前が空のファイルとして一覧に出る。既存のスタブは目印を `subdir` として返していたので、テストでは見えなかった。
- 直し方: 一覧で、prefix を除いた名前が空のものを飛ばす。スタブを Swift と同じ答え方に直し、単体テスト 2 件を足す。`OpenStackSwiftTests`（`ghcr.io/cscfi/docker-keystone-swift:2026.9.0`、Keystone v3）と、Azurite のジョブを写したジョブを足す。テストは、起動後にコンテナの中の `openstack endpoint set` で Swift の公開 URL を割り当てられたポートに書き換える（理由: イメージの URL は `http://0.0.0.0:8080` で固定）。
- **検証済み**（12-30、Windows、Docker Desktop）: 修正なしで単体テスト 2 件が失敗、修正ありで OpenStack 関連 19 件合格。`OpenStackSwiftTests` は修正なしで失敗（`Remote folder contains 1 file(s), aborting`）、修正ありで合格（41 秒）。本物の Swift の一覧の応答を curl で記録した（PR の本文）。開いている PR 68 本と競合なし。**未検証**: 新しいジョブ（fork の PR では skip）。Keystone v2。本物の事業者。
- fork の PR 用ジョブに `OpenStackSwiftTests` を足す。

### `feature/gcs-endpoint`

- 自分で見つけたもの（エミュレーターを使う CI の案 3、利用者の指示 12-30）。[#8745](https://github.com/duplicati/duplicati/pull/8745)。Issue は無い。`--gcs-endpoint` を足し（`--azure-blob-endpoint` と同じ考え方）、fake-gcs-server 1.56.1 のコンテナで BackendTester を回すテスト `GCSEmulatorTests` と、Azurite のジョブを写したジョブを足す。
- **決めたこと**: URL を組み立てる `WebApi.GoogleCloudStorage` の各メソッドの先頭に endpoint の引数を足す（`null` は Google。理由: 既定値のある引数は使わない決まり）。認証のオプションは今のまま要る（テストは、エミュレーターが見ない `--gcs-access-token` を渡す）。fork の PR 用ジョブに `GCSEmulatorTests` を足す。
- **検証済み**（12-30、Windows、Docker Desktop）: `GCSEmulatorTests` 合格（1 件、29 秒）。単体テストは GCS 関連 26 件合格。開いている PR 67 本と競合なし。**未検証**: 新しいジョブ（fork の PR では skip される）。本物の GCS での実行。
- 文書: `--gcs-endpoint` の説明は、canary に入ってから documentation に足す。

### `test/postgresql-source-on-real-server`

- PostgreSQL の実サーバーに対してバックアップを 2 世代作成し、別のデータベースに各世代を復元して内容を比較する。
- テスト 1 ファイルと、ジョブの matrix に PostgreSQL 18 と 19 を足す（クライアントは PostgreSQL のパッケージリポジトリから）。**決めたこと**（利用者、12-30）: 14 などの古い版は回さない（理由: 古い書式 1.14・1.15 は `PostgreSQLSourceProviderTests` が保存したダンプで読んでいる。18 と 19 は同じ書式 1.16。版ごとにジョブが 1 本増える）。サーバーはイメージの自己署名の証明書で TLS を有効にし、既定の `sslmode=require` で繋ぐ。
- **検証済み**（01-02、Linux、SDK 10.0.405、`f4b80fcf`）: `ADatabaseIsBackedUpAndRestoredAsync` が PostgreSQL 18（クライアント 18.7）と 19（クライアント 19.0）でそれぞれ合格。**未検証**: GitHub Actions のジョブ。

Linux でテストを回す方法（クライアントのプログラムをこの PC に入れない）: `mcr.microsoft.com/dotnet/sdk:10.0` のコンテナに `/var/run/docker.sock` を付けて起動し、`jj file list` で列挙した管理ファイルの tar を標準入力で渡してビルドする。テストには `TESTCONTAINERS_HOST_OVERRIDE=host.docker.internal` と `TESTCONTAINERS_RYUK_DISABLED=true` が要る（理由: 付けないと、コンテナの中からサーバーのポートに届かない）。ボリューム `dup-sdk-src`・`dup-sdk-nuget` にソースと NuGet のキャッシュが残っている。

### `fix/move-for-put-permissions`

- フォーラムの報告から（[23236](https://forum.duplicati.com/t/23236)、12-30、利用者の指示「再現して直す」「修正を足す」）。[#8741](https://github.com/duplicati/duplicati/pull/8741)、2 コミット（Windows、Linux と macOS）。Issue は無い。メンテナの #8094 が一時ファイルを本人だけが読めるようにし（Windows は継承なしの権限、Linux と macOS はモード 600）、ファイルの保存先がそのファイルを移動や複製で受け取ると、その権限のまま残った。
- 起きる条件: Windows は `--use-move-for-put` で一時フォルダーと保存先が同じボリュームのとき。Linux は `--use-move-for-put`（別のファイルシステムでも）と `--disable-streaming-transfers`（理由: .NET の複製はモードも写す）。
- 修正: Windows は、権限を継承していないファイルだけ、フォルダーから継承する形に戻す（`SystemIOWindows.FileSetPermissionInherited`）。Linux と macOS は、モードが 600 のファイルだけ、新しいファイルのモードにする。
- **決めたこと**: 権限を戻せなくてもアップロードは失敗にせず、警告を保存先ごとに 1 回だけ出す（理由: ファイルはもう保存先にある）。umask は、一時フォルダーにファイルを 1 つ作ってモードを見て知る（プロセスで 1 回。理由: umask を変えずに読む呼び出しが無い）。
- **検証済み**（12-30、Windows 11、NTFS、master `15a263eb`）: `FileMoveForPutPermissionTests` は、修正なしで `--use-move-for-put` ありだけ失敗し、なしは合格。修正ありで両方合格。`--use-move-for-put` を使うほかのテストと合わせて 32 件合格。触ったファイルに警告なし。
- **検証済み**（12-30、WSL の Ubuntu 26.04、ext4、linux-x64 の自己完結ビルドの CLI）: master は、ストリームが 644、`--use-move-for-put`（同じファイルシステム・tmpfs の `/tmp`）と `--disable-streaming-transfers` が 600。修正後は 4 通りとも 644。umask 027 では master が 640／600、修正後は全部 640。
- **未検証**: Linux と macOS 用のテスト `FileMoveForPutModeTests`（Windows ではスキップされるので、最初の実行は CI。PR にそう書いた）。macOS。ネットワーク共有の保存先。stable 2.4.1.2 での実行（コードは同じ）。
- Linux で確かめる方法: Windows で `dotnet publish Executables/Duplicati.CommandLine -c Release -r linux-x64 --self-contained` し、出力を WSL のホームに写して `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` で実行する（WSL に dotnet も ICU も要らない。`/mnt/c` の上ではモードが正しく出ないので、保存先と一時フォルダーは WSL 側に置く）。
- #8796 のマージ後に新しいテストの `#nullable enable` を外す。

### `chore/wmi-system-management`

- [#8759](https://github.com/duplicati/duplicati/pull/8759)（12-31）。待っていた #8683 がマージされ、開いている 67 本と競合しなくなったので出した。rebase の競合は WindowsModules の csproj の 1 か所（#8683 が Vanara の行を消した分）。rebase 後（master `e4f702e5`）: WindowsModules と UnitTest のビルド成功、変えたファイルの警告 0、関係する 6 クラス 53 件合格。Hyper-V の実機確認は 12-26 のままで、rebase 後はやり直していない。
- WMI の部品を `Microsoft.Management.Infrastructure` から `System.Management` に替える（利用者の判断 12-26。理由: 今の部品は 2023-11 の 3.0.0 から正式版が出ておらず、`System.Management` は .NET と一緒に更新される。Google のライブラリが既に引き込んでいるので依存も 1 つ減る）。Issue なし。
- メンテナーが #7244 で逆向きに替えたので、PR では理由を説明する（下書きに書いた）。
- **検証済み**（12-26、Windows 11 の Hyper-V）: 仮想マシンとファイルの一覧、親ディスク、失敗時のエラー文、ボリューム、電源の結果が変更前と完全に一致。登録は 3 通り（元の隣への写し、元を消したあとの写し、元の場所）とも正しい。ネットワークの切断も両方の部品で同じ。シャドウコピーの作成・読み取り・削除も管理者で確認（10.0.0 の時点。ほかは 10.0.16 で確認し直した。元を消したあとの写しと元の場所への登録は 10.0.0 のみ）。関係するテスト 139 件合格、全体のビルドはエラー 0、変えたファイルの警告 0。
- **未検証**: Windows Server、電池のある PC。

### `feature/restricted-login`

- Issue から（[#2901](https://github.com/duplicati/duplicati/issues/2901)、12-25、利用者の指示「サーバーから実装」「画面も実装」）。サーバーと ngax の 2 コミット。2 つ目のパスワードを設定でき、Read・Backup・Restore の段階で使える操作を絞る。API は `/api/v2/restricted-login`、ServerUtil は `set-restricted-login` と `remove-restricted-login`。
- **決めたこと**: 許可の印（`AllowRestrictedLogin`）がない API は全部断る（理由: 後から増えた API が開いたままにならない）。復元先は元の場所か指定したフォルダーだけで、オプションは渡せない（理由: スクリプトの実行などができてしまう）。宛先は種類だけ、設定は空で返す（理由: パスワードを伏せても、ユーザー名と場所が URL に残る）。使えるバックアップを絞る機能は入れていない（理由: 要望になく、通知・タスク・WebSocket まで絞る必要がある）。
- 取り消したログインで API を呼ぶと 401 でなく 500 になる、もとからの不具合も一緒に直した（理由: 画面がログインに戻れない）。
- 画面: 設定に項目を足し（オン・変更・削除）、制限付きログインでは使えないページとボタンを隠す。通知はその窓で隠すだけ（理由: サーバーの通知を消すと、管理者にも見えなくなる）。`skip-existing-files` だけは復元で渡せる（理由: 復元の画面にある選択で、スクリプトを動かせない）。
- ngclient は JamBalaya56562/ngclient の `feature/restricted-login`（PR なし）。本体の PR がマージされてから出す（理由: 本体に無いと使えず、API がレビューで変わることもある）。`Fixes` は ngclient の PR に書く。
- 後で合わせるもの: ngclient の「Storage destination」（ngclient#1030）が先に入った。ngclient の `feature/restricted-login` で、制限付きログインではそれを出さないようにし、`options.restricted-login.spec.ts` に `storageRestoreModules` を足す（理由: 本体は `@` で始まる復元先を断る。合わせると、このテストの 3 件が落ちる。**検証済み**、12-26）。ngclient のセッションの作業。
- 残り: 文書（理由: 機能が canary に入ってから書く）。通知とタスクのエラー文には、宛先の情報が入ることがある。
- **検証済み**（12-25、Windows と Linux、本物のサーバーを使ったテスト）: ログインが要る全 API を 3 つの段階で呼び、許可したもの以外は断られる。制限の仕組みを外すとこのテストは落ちる。画面は Windows の本物のサーバーで、ngax と ngclient を Chromium で操作し、断られる API を呼ばないことを確かめた（ngclient は 3 つの段階、ngax は Read と Restore）。**未検証**: macOS、Chromium 以外。

- **12-28 (#8672)**: master の WebSocket System.Text.Json を維持して統合。RestrictedLogin / LoginAttemptThrottleTests 22件合格、変更対象の新規警告0。Linux・macOSは未検証。ngclient は本体 #8672 のマージ待ち。

- **検証済み**（12-28、Windows）: #8672 の Playwright が既存バックアップ件数を1件と仮定して失敗したため、対象バックアップの表示と直接復元・設定インポートの非表示を個別に確認する。実サーバー・Chromiumで1件と4件の両方に合格。共通のUnixテスト修正 #8680 のマージ後、12-29に master `bd1c6bea` へ rebase、署名付き `0aed4ee2` を force-with-lease で push。2コミットとも Verified、差分維持、CI待ち。

### `chore/nullable-unittest`

- UnitTest で nullable を有効にし、ファイルごとの `#nullable enable` を外す。
- **決めたこと**: オプションの辞書は `Dictionary<string, string?>`。値が `string` の辞書を受ける API（メタデータ、`SetDbOptionsAsync`、AES、シークレットなど）に渡すものは `string` のまま。`!` には必ずコメントを付ける。
- **検証済み**（01-02、Windows、master `4112b6eb`）: UnitTest の nullable 警告は 20 件から 0 件。CA1416 は 6 件。対象 9 クラスの集計は 95 件合格、失敗 0 件、スキップ 2 件。MySQL・MariaDB と Linux/macOS 専用の symlink テスト、全件実行は未検証。

### `chore/nunit-5`

- nunit 4.6.1→5.0.0。`Assert.ThrowsAsync`・`CatchAsync`・`DoesNotThrowAsync` を全部 `await` にし、それを含むメソッドを `async Task` に。`StringAssert`・`CollectionAssert` の別名を `NUnit.Framework` に。`Has.*.Matches` の述語に null の確認。
- **検証済み**（01-02、master `4112b6eb`）: 公開 PR 72 本の変更ファイルを照合し、重なる 24 本を jj で仮マージ。#8796（Issue1282、PurgeTesting、QueryTimerLoggingTests、RunScriptTests、SendTelegramMessageTests、SyncHandlerTests）、#8752（RetentionPolicyValidationTests）、#8736（SMBShareConnectionTransferTimeoutTests）と競合。提出前に再確認する。
- **検証済み**（Windows）: NUnit 5 単体で UnitTest ビルドはエラー 0、警告 31。関連 8 クラスは 107 件合格、5 件スキップ。全件実行は未検証。

### `chore/testcontainers-4`

- Testcontainers 3.10.0→4.17.0（UnitTest と LiveTests）。`chore/nunit-5` の上。SFTP の一覧のテストは、自前の Docker クライアントをやめて `container.PauseAsync` に。
- **検証済み**（12-19、Windows、Docker Desktop）: ビルドのエラー 0。Prometheus と HashiCorp Vault のテスト、LiveTests の FTP 2・SSH 3・WebDAV 2・S3 1 件が合格。SMB は、Windows が 445 番を使っていて手元では動かない（master でも同じ）。CI で確かめる。**未検証**: ディスクイメージの qemu のテスト（コンテナー内で apk の取得が要る）。
- **検証済み**（01-02、Windows、4 本を積んだ先端）: LiveTests・TrayIcon・UnitTest ビルド成功。Dovecot のバックアップと復元 2 件合格。MySQL・MariaDB はスキップで未検証。

### `chore/mstest-4`

- LiveTests の MSTest 2.2.10→4.5.3、Microsoft.NET.Test.Sdk 17.14.2→18.13.0。`chore/testcontainers-4` の上。コードの変更なし。
- **検証済み**（12-19）: ビルドのエラーと警告 0。CI と同じ形で SSH 3・WebDAV 2・S3 1・FTP 2 件が合格。AzureTests（資格情報なし）と PreliminaryTests（Testcontainers Desktop/Cloud でない）の失敗は master と同じ。

### `chore/remove-unused-packages`

- 17 の csproj から、使っていないパッケージの参照を 23 本消す（Newtonsoft.Json、SMBLibrary.Win32、AWSSDK.SecretsManager.Caching、TestContainers.Container.Abstractions など）。非推奨の 2 つもこれで無くなる: `Avalonia.Diagnostics`（12-26 に追加。Debug だけの参照で、呼び出すコードが無い）と、TestContainers.Container.Abstractions が引き込む `Microsoft.Extensions.Logging.Console` 2.2.0。`chore/mstest-4` の上。
- **選び方**: 全 165 本の参照について、パッケージの公開名前空間を各プロジェクトのソースと突き合わせた。版の固定のための参照と、Storj の SQLite の残りは残した。Storj の `SQLitePCLRaw.lib.e_sqlite3` は 12-26 に消した（理由: 今の sqlite-net-pcl 1.11.285 はこれを引き込まない。消しても他の版は変わらず、入る SQLite は `SQLite` 3.55.0 のまま）。Common の `System.IO.FileSystem.AccessControl` 5.0.0 も 12-26 に消した（理由: .NET 本体に同じものがある）。
- **検証済み**（12-19）: ビルドのエラー 0、警告は master と同じ。全 deps.json の前後の比較で、消えたのは上の後ろ 3 つとその依存だけ。SMB・SecretProvider・ReportModuleTests の 97 件が合格。12-26 の追加分は TrayIcon のビルドがエラー 0 で、非推奨の表示も無し。
- 12-31 の rebase: Dropbox と OpenStack の csproj が #8674 と競合（Newtonsoft.Json の行は master で先に消えていたので、master の形で解消）。Server・TrayIcon・LiveTests・UnitTest のビルド成功。

### `feature/recovery-index-from-remote`

#5242 の 1 段目（Issue から。`Part of #5242`）。`index <remoteurl>` が保存先の dindex を読み、`download` → `index <localfolder>` と同じ索引を、dblock を落とさずに作る。既存の `index <localfolder>` は変えていない（フォルダーが実在すればフォルダーとして扱う）。

- 守り: どの dindex にも載っていない dblock は落として中を読む（理由: dindex は復元に使われないので、無くなっても壊れても気づかれない）。dindex が指す dblock が保存先に無いときは警告を出し、索引には入れない。dindex から読んだ名前は、保存先の一覧にあるファイルを引くためだけに使う。読めない dindex は終了コード 200 にし、その dblock は直接読む。暗号化されていてパスフレーズが無いときは 100。
- 索引の行は復号後のファイル名（`download` が付ける名前）で書くので、今の `restore` がそのまま読める。
- 既存の `index <localfolder>` は dblock の中の `manifest` も 1 行として書く（害は無い）。新しい経路は書かない。既存の方は範囲の外なので変えていない。
- **検証済み**（Windows）: 新しい `RecoveryToolRemoteIndexTests` 8 件と既存の `RecoveryToolTests` 29 件が通る。保存先から作った索引は、全部落として作った索引（`manifest` の行を除く）と一致し、その索引で復元した内容が元と同じ。dindex を 1 個または全部消した場合、dblock を消した場合、dindex を壊した場合も一致。
- **未検証**: ヘルプの変更後のテストの再実行（ヘルプはコードに関わらない）、ローカル以外のバックエンド、大きいバックアップでの時間とメモリー、Linux と macOS。
- PR はまだ出さない。理由: これだけでは `restore` が手元の dblock を要るので、利用者の得が小さい。2 段目（`feature/recovery-restore-from-remote`）をこの上に積み、2 つをまとめて PR #8783 にした（利用者の判断 01-01）。このブランチ自体の PR は出さない。#8783 がマージされたら消す。

### `feature/recovery-restore-from-remote`

PR [#8783](https://github.com/duplicati/duplicati/pull/8783)（01-01、1 段目のコミットも含む）。open の PR で同じファイルを触るのは #8749 だけで、衝突しない（`git merge-tree`）。

#5242 の 2 段目（Issue から。`Fixes #5242`）。`feature/recovery-index-from-remote` の上に積んである（理由: 1 段目の `DownloadAndDecrypt` と索引が無いと動かない）。`restore <remoteurl> [version] --indexfile=<indexfile>` が、その版の dlist と、復元するファイルに要る dblock だけを落とす。

- 落とした dblock は一時フォルダーに置き、キャッシュが閉じたときに消す。同時に持つのは `--max-open-archives`（既定 200）個まで。閉じた後にまた要れば落とし直す。
- 索引から読んだ名前は、保存先の一覧にあるファイルを引くためだけに使う。一覧に無い名前は「保存先に無い」というエラーにし、そのブロックを使うファイルだけが失敗する。
- 壊れた暗号化 dblock は、`download` と同じく復号できた部分を使う。
- 版の指定（番号、ファイル名、時刻）は一覧の名前から選び、選んだ dlist だけを落とす。
- `list <remoteurl>` は作っていない（Issue に無い）。
- **検証済み**（Windows）: 新しい `RecoveryToolRemoteRestoreTests` 7 件を含む、名前に RecoveryTool を含むテスト 52 件が通る（1 件は Linux 専用で飛ばされる）。全ファイルの復元（暗号化あり・なし）で内容が一致し、各 dblock は 1 回だけ落とされ、一時フォルダーが残らない。1 ブロックのファイルだけを `--include` で戻すと、落とす dblock は 1 個。版の番号での指定。`--max-open-archives=1` でも内容が一致。保存先から dblock が消えている場合は、要るファイルだけが失敗。
- **未検証**: ローカル以外のバックエンド、大きいバックアップでの時間・メモリー・ディスク、開けるファイル数が足りないときの動き（テストは Linux 専用）、Linux と macOS。

### `feature/option-value-labels`

- #5421 の一部。ヘルプで `--cpu-intensity` の値ごとの意味を表示し、REST API でもラベルを返す案。ドキュメント根拠は 3542f1cb の説明。動作は未検証。

### `probe/parallel-fixture-pilot`

- 並列テストのローカル試作。提出しない。調査結果は `ISSUES.md`。
