# ブランチ（duplicati）

マージされていないブランチの正本。状態（commit・PR・土台）は下の表で、`tools/branches.py` が jj と GitHub から作り直す。手で直さない。マージされたブランチは、説明ごと消す。

## 出す順と注意

- **新しい PR は止めている**（利用者の指示 12-25「ちょっとPRを出し過ぎているから、PRは出さずに続きの実装をお願い致します」）。実装して push し、本文の案を `pr-drafts/` に置く。利用者が頼んだものだけは出す。CI の直しも、利用者の合図まで出さない。下の決まりは再開した後のもの。
- **PR を出すか**（利用者の指示 12-23）: 開いている PR と衝突せず（`git merge-tree` で見る）、マージされていない枝の上に積んでいないものは出してよい。10 本は目安で、上限ではない（12-15）。
- **出す前**: `WAITING.md` の「`Fixes` を付け忘れない」の表を見る。最新の master に rebase し、そのブランチのテストを流し直し、警告を確かめる。
- **出す順**: 積んだ枝の土台 → `Fixes #N` のある修正 → Issue の無い修正。サーバーと ngclient の対はサーバーを先に出す。
- **PR の開いているブランチを push するのは、master と衝突したときと、レビューや不具合で直すときだけ**（直しは 1 回の push にまとめる。理由: push のたびに 1 時間を超える CI が走る。kenkendk の依頼、12-16、[コメント](https://github.com/duplicati/duplicati/pull/8343#issuecomment-7767890548)）。「全ブランチを rebase」は PR のないブランチを指す。push する前に、PR のコミットが全部自分のものか確かめる。
- **Issue が先に閉じられた枝**: コミットと PR の下書きの `Closes` を `Related to` に替えて残す（利用者の判断 12-05）。
- ngclient の枝と PR は別のセッションが見る（利用者の指示 12-26。ここからは触らない）。

## 状態

<!-- status:start -->

41 本（PR が開いているもの 7 本、PR の無いもの 34 本）。`tools/branches.py` が作った表。手で直さない。

| ブランチ | commit | PR | 土台 |
|---|---|---|---|
| `fix/aws-secret-content` | bfee2577 | [#8593](https://github.com/duplicati/duplicati/pull/8593) |  |
| `fix/certificate-key-files` | 0c8a0ed7 | [#8594](https://github.com/duplicati/duplicati/pull/8594) |  |
| `fix/hyperv-restored-machines` | 1bed0ac2 | [#8577](https://github.com/duplicati/duplicati/pull/8577) |  |
| `fix/report-extra-parameters` | 231fc40b | [#8591](https://github.com/duplicati/duplicati/pull/8591) |  |
| `fix/run-script-output` | 3e3a2bd2 | [#8592](https://github.com/duplicati/duplicati/pull/8592) |  |
| `fix/zip-volume-size` | 60f4822f | [#8590](https://github.com/duplicati/duplicati/pull/8590) |  |
| `chore/server-system-text-json` | 4198f1f7 | [#8579](https://github.com/duplicati/duplicati/pull/8579) |  |
| `fix/certificate-hash-spaces` | a1d1c434 | PR なし |  |
| `fix/extended-boolean-options` | 768c908d | PR なし |  |
| `fix/listings-in-job-log` | a12a06c8 | PR なし |  |
| `fix/local-secret-providers` | 5fe80aa8 | PR なし |  |
| `fix/localization-threads` | 30e452c6 | PR なし |  |
| `fix/monthly-schedule-local-date` | cc637772 | PR なし |  |
| `fix/raid5-throttle` | ccd9974c | PR なし |  |
| `fix/report-delivery` | 78d8d34b | PR なし |  |
| `fix/restore-all-files-unique-legacy` | 62097aa6 | PR なし |  |
| `chore/actions-major-versions` | 5779a39a | PR なし |  |
| `chore/b2-system-text-json` | 2af8ae54 | PR なし |  |
| `chore/backends-system-text-json` | fe6d9c91 | PR なし |  |
| `chore/credential-manager-without-package` | 91b6011d | PR なし | `chore/vault-without-vaultsharp` の上 |
| `chore/mega-totp-without-package` | 97022eda | PR なし |  |
| `chore/mstest-4` | 94510628 | PR なし | `chore/testcontainers-4` の上 |
| `chore/ngax-less-to-css` | d085e9d4 | PR なし |  |
| `chore/nullable-main` | a145ba86 | PR なし |  |
| `chore/nullable-unittest` | 8b871ab8 | PR なし | `chore/nullable-main` の上 |
| `chore/nunit-5` | b7fef5ba | PR なし |  |
| `chore/oauth-backends-system-text-json` | 76171d73 | PR なし | `chore/b2-system-text-json` の上 |
| `chore/remote-control-without-websocket-client` | c77754b9 | PR なし |  |
| `chore/remove-unused-packages` | d7b486f3 | PR なし | `chore/mstest-4` の上 |
| `chore/remove-whole-block-stream` | 9c5f25cb | PR なし |  |
| `chore/report-system-text-json` | ec6b4662 | PR なし |  |
| `chore/testcontainers-4` | bbd531dd | PR なし | `chore/nunit-5` の上 |
| `chore/toasts-without-toolkit` | bc1e0eef | PR なし |  |
| `chore/tools-system-text-json` | 77443688 | PR なし |  |
| `chore/vault-without-vaultsharp` | 7d4bc30e | PR なし |  |
| `chore/windows-api-without-vanara` | f4f73c69 | PR なし |  |
| `chore/wmi-system-management` | 296cc97b | PR なし | `fix/hyperv-restored-machines` の上 |
| `feature/import-keep-database` | 6b07aa16 | PR なし |  |
| `feature/ngax-mysql-source` | d33395ab | PR なし |  |
| `feature/recovery-tool-times-and-folders` | 1347500f | PR なし |  |
| `feature/restricted-login` | 03b46987 | PR なし |  |

<!-- status:end -->

## CI の結果を見る PR（12-27 に直して push した）

- [#8590](https://github.com/duplicati/duplicati/pull/8590)（macOS）と [#8593](https://github.com/duplicati/duplicati/pull/8593)（Windows）: 落ちていたのはテストだけの問題。新しい CI が通ったら、この節は消す。
- `CompactDisruptionTests` の `…5184Async` の注意: ファイルの大きさ（42,500 バイト）は、1 ボリュームに入るブロックの数に合わせてある。CPU が 3 個以下だとファイルが順に処理され、大きさが合わないとコンパクトが起きない。この辺りを変えたら `DOTNET_PROCESSOR_COUNT=3` でも流す（**検証済み**、Windows: 41,000〜44,000 で動き、40,500 以下と 44,971 では動かない）。

## 次に出す候補（12-27）

PR の無い枝は、別の PR の上に積んだ 2 本（下の「待つもの」）を除いて、最新の master（590079a1）の上にある。

- **検証済み**（12-27、Windows）: 枝を 4 組に分けて合わせ、UnitTest とその依存のビルドはエラー 0、関係するテストに枝が原因の失敗は 0。**未検証**: 枝それぞれの単独のビルド、Linux、`feature/ngax-mysql-source` と `chore/ngax-less-to-css` の画面（rebase 後）。
- 合わせて試すときの注意: 先に `Executables/Duplicati.WindowsModulesLoader` をビルドする（理由: UnitTest は WindowsModules をビルドせず、出力フォルダーに残った古い DLL を写す）。

すぐ出せるもの:

- 不具合の修正: `fix/extended-boolean-options`・`fix/report-delivery`・`fix/certificate-hash-spaces`・`fix/monthly-schedule-local-date`・`fix/localization-threads`・`fix/raid5-throttle`・`fix/listings-in-job-log`。
- 機能: `feature/import-keep-database`・`feature/restricted-login`・`feature/recovery-tool-times-and-folders`・`feature/ngax-mysql-source`。
- 整理: `chore/nullable-main`・`chore/ngax-less-to-css`・`chore/actions-major-versions`・`chore/remove-whole-block-stream`・`chore/toasts-without-toolkit`・`chore/windows-api-without-vanara`・`chore/vault-without-vaultsharp`・`chore/mega-totp-without-package`・`chore/remote-control-without-websocket-client`・`chore/b2-system-text-json`・`chore/backends-system-text-json`・`chore/tools-system-text-json`・`chore/report-system-text-json`。
- `pr-drafts/` に本文の案が無いもの: `feature/ngax-mysql-source`・`chore/ngax-less-to-css`・`chore/nunit-5` とその上の 3 本。

一緒に出さない組（csproj の隣の行などで衝突する。後から出す方で直す）:

- `chore/toasts-without-toolkit` と `chore/windows-api-without-vanara` と `chore/wmi-system-management`。
- `feature/restricted-login` と #8579（`WebsocketAccessor.cs`）。
- `chore/nunit-5` からの 4 本と、`chore/vault-without-vaultsharp`・`chore/backends-system-text-json`。
- `chore/remove-unused-packages` と、`chore/mega-totp-…`・`chore/oauth-backends-…`・`chore/report-…`・`chore/wmi-…`・#8579。

待つもの:

- `fix/local-secret-providers`: #8617 のマージのあと（理由: pass の警告を同じファイルで直している。マージされたら、こちらの同じ部分を消す）。
- `fix/restore-all-files-unique-legacy`: #8587 のマージのあと（その上に積んである）。
- `chore/wmi-system-management`: #8577 のマージのあと（その上に積んである）。
- `chore/credential-manager-without-package`: `chore/vault-without-vaultsharp` のあと。`chore/oauth-backends-system-text-json`: `chore/b2-system-text-json` のあと。
- `chore/nunit-5`: #8563・#8583 のマージのあと（理由: NUnit 5 では await の無い `Assert.ThrowsAsync` などが何も検査せずに通り、衝突としても出ない）。直す所は `(?<!await )Assert.(ThrowsAsync|CatchAsync|DoesNotThrowAsync)` で探す。後続 3 本は順に出す。
- `chore/nullable-unittest`: `chore/nullable-main` のあと。master にテストが足されるたびに `#nullable` の行と警告が増えるので、2 本とも出す前に数え直す。

## 各ブランチ

### `fix/aws-secret-content`

AWS Secrets Manager の保管先。中に数値が 1 つでもあると（AWS がデータベース用に作るものは `port` が数値）読めず、値を保存すると中身を空とみなして、ほかの値を全部消していた。上書きしない指定でも消えた。数値と真偽値を読み、ほかの値を残す。JSON のオブジェクトでないものには保存しない（理由: 残せないため）。

- 検証済み（12-26、手元の偽サーバー）: Windows の master で 6 件失敗、修正後は Windows と Linux で合格。**未検証**: 本物の AWS。

### `fix/local-secret-providers`

環境変数（大文字と小文字だけ違う名前が 2 つあると、Linux と macOS で全部読めない）、pass（gpg の警告を失敗とみなす）、ファイル（書けなかった値を保存済みとして返す。暗号化より先にファイルを空にする）の 3 件。

- 検証済み（12-26）: master で環境変数は Linux、pass は両方、ファイルは Windows で失敗し、修正後は合格。**未検証**: 本物の pass、macOS。
- 直していないもの: ファイルへの書き込みの途中で電源が落ちると壊れる（理由: 別のファイルに書いて置き換えると、利用者が付けたアクセス権やリンクが変わる）。

### `fix/extended-boolean-options`

`--s3-ext-…` などの拡張オプションの真偽値。値なしは黙って無視され、`1`・`yes`・`off` は例外で止まった。ほかのオプションと同じ読み方にする。

- 検証済み（12-26、Windows）: master で 7 件失敗、修正後は合格。

### `fix/run-script-output`

`--run-script-before` の出力。Windows で LF だけの改行を分けず 1 つのオプションにまとめていた。スクリプトが別のプログラムを動かしたまま終わると、出力を全部捨てていた。操作を止めたときに、後のスクリプトへ操作名・保存先・元のパスを渡していなかった。

- 検証済み（12-26）: Windows の master で 3 件失敗、修正後は合格。Linux は修正後の合格だけ確かめた。

### `fix/report-extra-parameters`

`--send-http-extra-parameters` などの JSON に数値があるか、書き間違いがあると、バックアップが始まる前に失敗していた。数値と真偽値はそのまま使い、読めない JSON は警告にする。

- 検証済み（12-26、実際のバックアップで）: master で失敗、修正後は完了。Linux は修正後の合格だけ確かめた。

### `fix/report-delivery`

レポートの宛先と文字の欠け。引用符の中にカンマのある名前（`"Sample, Peter" <…>`）のメール宛先を 2 つに分けていた。XMPP はカンマの後に空白がある 2 人目に送らなかった。HTTP は本文を 2048 文字ごとに変換し、境目の絵文字が壊れた。SMTP のログの末尾に NUL が付いた。

- 検証済み（12-26）: Windows の master で 4 件失敗、修正後は関係する 85 件合格。Linux は修正後の合格だけ確かめた。

### `fix/certificate-key-files`

Windows で、HTTPS のサーバーを起動するたびに秘密鍵の写しが利用者の鍵置き場（`%APPDATA%\Microsoft\Crypto\Keys`）に残っていた。`PersistKeySet` を外すだけでは足りず、証明書を破棄しないまま終わると残るので、サーバーが止まるときに破棄する。

- 検証済み（12-26、本物のサーバーを起動して停止）: master は 1 回ごとに 2〜3 個残り、修正後は 0 個。HTTPS の応答は両方 200。テストは Windows と Linux で合格。
- 残ること: 以前の版が残したファイルは消さない（どれが Duplicati のものか、ファイル名から分からないため）。強制終了のときは残る。macOS とトレイアイコンの起動は未検証。

### `fix/certificate-hash-spaces`

`--accept-specified-ssl-hash` に複数の値をカンマと空白で並べると、2 つ目からを受け入れなかった。

- 検証済み（12-26）: Windows の master で 3 件失敗、修正後は合格。Linux は修正後の合格だけ確かめた。

### `fix/monthly-schedule-local-date`

スケジュールが別の時刻や日に動いたまま戻らない不具合を 2 つ直す。次の回を現地の日付と時刻から計算する。

- 夏時間が始まる日に存在しない時刻（ベルリンの 02:30 など）の毎日のバックアップが、その日から 01:30 のままになっていた。修正後はその日だけ 03:30 に動かし、翌日から 02:30 に戻す（利用者の判断、12-26）。
- 31 日の月次が、2 月の後はずっと 28 日になっていた。修正後は短い月だけ月末に動かし、次は 31 日に戻す。
- 動かした回を保存するときだけ、元の日と時刻を `Rule` に `MovedFrom=31T02:30:00@<その回の Unix 時刻>` として残す。時刻が編集されると無視される。`Rule` を省いて保存しても消えないように `BackupPutDelete.cs` も直した。データベースの形は変わらない。
- 検証済み（12-26）: 時計だけを偽った本物のサーバー（Linux、ニューヨーク、途中で再起動あり）で、夏時間と月末をまたいで正しい時刻に実行され、master は両方ずれた。Windows は関係する 189 件、Linux は 139 件合格。
- 直していないこと: すでにずれたスケジュールは、元の時刻が分からないので戻らない。画面で設定し直す必要がある。曜日を限った月次は、許した曜日へ送られた日がそのまま次の基準になると見られる（コードを読んだだけ）。

### `fix/restore-all-files-unique-legacy`

`--restore-legacy` では `--restore-all-files=unique` が効かず、同じ内容のファイルも毎回復元された。#8587 のレビュー中に自分で見つけた（Issue は無い）。

- 原因: 旧来の復元は、元から正しい内容だったファイルだけに印を付け、自分で書いたファイルには付けていなかった。
- 検証済み（12-26、Windows）: `RestoreAllFilesTests` 17 件合格、修正を外すと新しい 4 件のうち 2 件が失敗。旧来の復元の場合を含むほかの復元テスト 109 件も合格。Linux と macOS は未検証。

### `fix/raid5-throttle`

RAID 5 の保存先で帯域制限と進み具合の表示が効かなかった。自分で見つけた（Issue は無い）。

- RAID 0 と同じ直し方はしない（理由: 分割と検査に一時ファイルを挟むので、制限は一時ファイルの読み書きにだけ掛かり、通信は全速のまま）。代わりに、保存先が自分のストリームを制限で包める任意のインターフェイス `IStreamWrappingBackend` を足した。パリティも制限に数える。
- 残した制限: `--raid5-rebuild` の埋め直しには制限が掛からない（理由: 一覧の中で動くため）。
- 検証済み（12-26、Windows）: `Raid5BackendTests` と、RAID 0・共有の制限・接尾辞のテスト 30 件が合格。無効にすると新しいテストが失敗。Linux と macOS は未検証（理由: fork の Actions が無効）。

### `chore/remove-whole-block-stream`

SharpAESCrypt の不具合を避けるための `WholeBlockStream` を消す。自分で決めた整理（Issue は無い）。

- 検証済み（12-26、Windows）: 3.0.0 のまま消すと `EncryptWhileWritingTests` の 12 件中 3 件が失敗し、テストが不具合を見つけられる。3.0.1 では 12 件とも合格し、ほかの暗号化のテスト 76 件も合格。Linux と macOS は未検証（理由: fork の Actions が無効）。

### `fix/zip-volume-size`

既定の zip ライブラリで、書きかけのボリュームの大きさに末尾の一覧が 1 件分しか入らず、小さいブロックが多いと `--dblock-size` を超えた。

- 検証済み（12-26）: 1 KB のブロックと 1 MB のボリュームで、master は 1,134,398 バイト、修正後は上限＋最後のブロックのヘッダー（1 KB 以内）。Linux は修正後の合格だけ確かめた。

### `fix/localization-threads`

翻訳の一覧を、ロックなしで複数のスレッドから書き換えていた。違う言語の要求が同時に来ると例外になりうる。

- 検証済み（12-26）: 16 スレッドのテストが Windows の master で例外、修正後は合格。Linux は修正後の合格だけ確かめた。実際のサーバーで起きた例は確かめていない。

### `fix/hyperv-restored-machines`

- 復元した Hyper-V の仮想マシンの登録（`--register-restored-items`、2026-10-11 の canary 2.4.0.104 から。beta 2.4.2.1 にも入っている）と、クライアント版 Windows で集めるファイルの不具合を直す。実機で試して自分で見つけたもの（12-26、Issue なし）。
- **検証済み**（12-26、Windows 11 の Hyper-V、変更前）: 写しのチェックポイントが元の仮想マシンのディスクを指し、写しを消すと元のチェックポイントのディスクが消えた（`.vmrs` の不足だけを直した状態で確認）。`.vmrs` が無いので写しの登録は 2 台とも失敗。3 段の差分ディスクの土台が集まらない。
- **検証済み**（変更後）: 元の隣への写し、元を消したあとの写し、元の場所への復元の 3 通りとも、差分 3 段の 1 台とチェックポイント 2 つの 1 台が正しいディスクで登録され、写しを消しても元は無事。既存のテスト 55 件合格。
- **未検証**: Windows Server、動いている仮想マシン、スナップショット経由の本物のバックアップ（管理者権限が要る）、復元した仮想マシンの起動。自動テストは無い（理由: 本物の Hyper-V が要る）。

### `chore/wmi-system-management`

- WMI の部品を `Microsoft.Management.Infrastructure` から `System.Management` に替える（利用者の判断 12-26。理由: 今の部品は 2023-11 の 3.0.0 から正式版が出ておらず、`System.Management` は .NET と一緒に更新される。Google のライブラリが既に引き込んでいるので依存も 1 つ減る）。Issue なし。
- メンテナーが #7244 で逆向きに替えたので、PR では理由を説明する（下書きに書いた）。
- **検証済み**（12-26、Windows 11 の Hyper-V）: 仮想マシンとファイルの一覧、親ディスク、失敗時のエラー文、ボリューム、電源の結果が変更前と完全に一致。登録は 3 通り（元の隣への写し、元を消したあとの写し、元の場所）とも正しい。ネットワークの切断も両方の部品で同じ。シャドウコピーの作成・読み取り・削除も管理者で確認（10.0.0 の時点。ほかは 10.0.16 で確認し直した。元を消したあとの写しと元の場所への登録は 10.0.0 のみ）。関係するテスト 139 件合格、全体のビルドはエラー 0、変えたファイルの警告 0。
- **未検証**: Windows Server、電池のある PC。

### `feature/ngax-mysql-source`

- ngax に MySQL・MariaDB の入力欄を足す。サーバーに MySQL のソースが無ければ、種類に出ない。`Related to #4032`（#4032 は ngclient#1029 で閉じた）。
- **検証済み**（12-23、WSL の MariaDB 11.8.6 と MySQL のソースのサーバー、共通の部品に移したあと）: 接続テスト（必須・CA の確認・名前の確認。間違った CA は失敗）、保存、バックアップ（8 項目、警告なし）、伏せたパスワードのままの編集。Playwright の 2 件も合格。
- ngclient にあって ngax に無いもの: `mysql://` の接続文字列の読み取り、件数と権限の表示、復元先としての MySQL（理由: 依頼はソースの入力欄だけ）。

### `feature/restricted-login`

- Issue から（[#2901](https://github.com/duplicati/duplicati/issues/2901)、12-25、利用者の指示「サーバーから実装」「画面も実装」）。サーバーと ngax の 2 コミット。2 つ目のパスワードを設定でき、Read・Backup・Restore の段階で使える操作を絞る。API は `/api/v2/restricted-login`、ServerUtil は `set-restricted-login` と `remove-restricted-login`。
- **決めたこと**: 許可の印（`AllowRestrictedLogin`）がない API は全部断る（理由: 後から増えた API が開いたままにならない）。復元先は元の場所か指定したフォルダーだけで、オプションは渡せない（理由: スクリプトの実行などができてしまう）。宛先は種類だけ、設定は空で返す（理由: パスワードを伏せても、ユーザー名と場所が URL に残る）。使えるバックアップを絞る機能は入れていない（理由: 要望になく、通知・タスク・WebSocket まで絞る必要がある）。
- 取り消したログインで API を呼ぶと 401 でなく 500 になる、もとからの不具合も一緒に直した（理由: 画面がログインに戻れない）。
- 画面: 設定に項目を足し（オン・変更・削除）、制限付きログインでは使えないページとボタンを隠す。通知はその窓で隠すだけ（理由: サーバーの通知を消すと、管理者にも見えなくなる）。`skip-existing-files` だけは復元で渡せる（理由: 復元の画面にある選択で、スクリプトを動かせない）。
- ngclient は JamBalaya56562/ngclient の `feature/restricted-login`（PR なし）。本体の PR がマージされてから出す（理由: 本体に無いと使えず、API がレビューで変わることもある）。`Fixes` は ngclient の PR に書く。
- 後で合わせるもの: ngclient の「Storage destination」（ngclient#1030）が先に入った。ngclient の `feature/restricted-login` で、制限付きログインではそれを出さないようにし、`options.restricted-login.spec.ts` に `storageRestoreModules` を足す（理由: 本体は `@` で始まる復元先を断る。合わせると、このテストの 3 件が落ちる。**検証済み**、12-26）。ngclient のセッションの作業。
- 残り: 文書（理由: 機能が canary に入ってから書く）。通知とタスクのエラー文には、宛先の情報が入ることがある。
- **検証済み**（12-25、Windows と Linux、本物のサーバーを使ったテスト）: ログインが要る全 API を 3 つの段階で呼び、許可したもの以外は断られる。制限の仕組みを外すとこのテストは落ちる。画面は Windows の本物のサーバーで、ngax と ngclient を Chromium で操作し、断られる API を呼ばないことを確かめた（ngclient は 3 つの段階、ngax は Read と Restore）。**未検証**: macOS、Chromium 以外。

### `feature/import-keep-database`

- Issue から（[#2885](https://github.com/duplicati/duplicati/issues/2885)、12-25、利用者の指示「画面のチェックボックスまで」）。設定の取り込みで、ファイルに書かれたローカルデータベースをそのまま使える。既定はオフ。サーバーの API、ngax のチェックボックス、ServerUtil の `--keep-database-path` と `--database-path`。
- ngclient は JamBalaya56562/ngclient の `feature/import-keep-database`（PR なし）。本体の PR がマージされてから出す（理由: 本体に無いとチェックボックスが出ず、API がレビューで変わることもある）。`Fixes` は ngclient の PR に書く（理由: 新しい画面が揃って要望が満たされる）。
- **決めたこと**: データベースが無い・別のバックアップが使っている（`--dbpath` も見る）ときは、新しく作らずに断る（理由: 選んだのに別の物になると気づけない）。ngclient では取り込み後に宛先を変えても選択を残す（理由: パスワード抜きで書き出すと、宛先を必ず直すことになる）。
- **検証済み**（12-25）: 本物のサーバーを使う新しいテスト 2 件が Windows と Linux で合格、取り込み・書き出しの既存テストも合格。ngclient は関係するテスト 165 件が合格。本物のサーバーで、ngax と ngclient の編集画面を通した保存、使用中のときの断り、ServerUtil の 2 つのオプションを確かめた。**未検証**: macOS。
- #8579（設定ファイルを `System.Text.Json` で読む）と合わせると、ファイルのデータベースのパスが読めなかった。両方の属性を付けて直した。**検証済み**（12-27）: #8579 ありとなしの両方でテスト 2 件が合格。#8579 がマージされたら `Newtonsoft.Json` の方の属性を消す。

### `fix/listings-in-job-log`

- Issue #8542 の報告者の指摘から（12-25、利用者の指示「実装する」）。版・フォルダー・ファイルの版・検索・古い画面の一覧の結果を、警告かエラーがあるときだけバックアップのログに書く。#8542 の本題とは別なので `Fixes` は付けない。
- **検証済み**（12-25、Windows）: 新しいテスト 7 件のうち一覧の 5 件が直す前に落ち、直した後は 7 件とも合格。ログと一覧の既存テスト 34 件も合格。

### `feature/recovery-tool-times-and-folders`

- 自分で見つけたもの（Issue なし、利用者の指示「実装します」12-25）。RecoveryTool の `restore` でファイルの更新日時（一覧ファイルの秒単位の値）と空のフォルダーを戻す。共通の親の計算にフォルダーも入れたので、復元先の配置が普通の復元と同じになる（以前より 1 段深くなることがある）。
- 入れていないもの: フォルダーの日時・権限・属性・リンク。理由: 値がメタデータのブロックの中にあり、壊れたバックアップでは読めないことがある。help に書いた。
- **検証済み**（12-25）: 新しいテスト 2 件は直す前に失敗、直した後は Windows で合格。Linux の関係するテスト 35 件も合格。

### `chore/actions-major-versions`

- setup-dotnet v5→v6（31 か所）、setup-node v6→v7（2 か所）、stale v10→v11（1 か所）。版の番号だけの変更。自分で見つけたもの（Issue なし）。
- **確認済み**（12-26）: 新しい版の `action.yml` に、使っている入力が全部ある。実行は今と同じ Node 24。`chore/ngax-less-to-css` と #8564 も `.github` を変えるが、衝突しない。
- **未検証**: CI での動作。fork の起動が 422「Actions has been disabled for this repository」で断られる（12-26。設定の API は有効と返す。最後に動いたのは 12-10）。PR の CI で setup-dotnet と setup-node は確かめられる。stale は定期実行だけなので、マージ後の最初の実行で見る。

### `chore/toasts-without-toolkit`

- Windows の通知を、閉鎖済みの `Microsoft.Toolkit.Uwp.Notifications` を使わず、Windows の COM インターフェイスを直接呼んで出す。自分で見つけたもの（Issue なし）。
- WindowsModules の出力が 42.9 MB → 16.7 MB（圧縮後で約 6.7 MB）。大半は通知のためだけに入っていた `Microsoft.Windows.SDK.NET.dll`。
- アプリの識別子（AppUserModelID）と COM の ID は、toolkit と同じ計算（パスと、その SHA-1）にした。理由: 変えると、利用者が Windows 側で決めた通知の設定が消える。
- **検証済み**（12-26、Windows 11）: 古い DLL を退避した状態で通知が出て、通知の履歴に残り、別プロセスからのクリックが届いた。NativeNotifierTests 3 件合格。**未検証**: リリース版の TrayIcon での見た目とアイコン、ARM64。

### `chore/mega-totp-without-package`

- MEGA の二要素認証のコードを、`Otp.NET` を使わず .NET の HMAC-SHA1 で計算する。自分で見つけたもの（Issue なし）。
- **検証済み**（12-26）: RFC 6238 の値と、`Otp.NET` で計算した値に一致。Mega のテスト合格。**未検証**: 本物の MEGA アカウント。

### `chore/remote-control-without-websocket-client`

- 遠隔操作（コンソール）の接続を、`Websocket.Client` を使わず .NET の `ClientWebSocket` で行う。`System.Reactive` と `Microsoft.IO.RecyclableMemoryStream` も消え、全 OS で 1.4 MB 減る。自分で見つけたもの（Issue なし）。
- 挙動の変化 2 つ: サーバーに「切断したままで」と頼まれた後は、サーバー側から切られても再接続しない。終わった接続のメッセージのエラーが、次の接続に影響しない。
- **検証済み**（12-26、Windows）: 既存の再接続テスト（実サーバーを立てて待つもの）4 件、遠隔操作の 150 件、新しい 6 件が合格。**未検証**: 本物のコンソール、Linux、macOS。
- 注意: 再接続の間隔は、12-16 にメンテナーが入れたばかりのコード。

### `chore/b2-system-text-json`

- Backblaze B2 の JSON を `System.Text.Json` にする。共通部品に、保存先ごとに切り替えられる引数を足した。自分で見つけたもの（Issue なし）。
- **検証済み**（12-26）: 送る JSON と返事の読み方のテストを先に書き、変更前と変更後の両方で合格。B2 と共通部品の 29 件が合格。**未検証**: 本物の B2 アカウント。

### `chore/oauth-backends-system-text-json`

- Box、OneDrive と SharePoint、Jottacloud、Google の JSON を `System.Text.Json` にする。Dropbox と OpenStack は共通部品を通る所だけ残っていたので一緒に切り替え、共通部品から `Newtonsoft.Json` と切り替えの引数を消した。利用者の指示 12-26（Issue なし）。
- **検証済み**（12-26、Windows）: 送る JSON と返事の読み方のテスト 22 件を先に書き、変更前と変更後の両方で合格（一覧の期待値 1 つは変更前の動作に合わせて直した）。対象の保存先と共通部品の既存のテストも失敗 0。全体のビルドはエラー 0、警告 0。**未検証**: 本物のアカウント、Linux。

### `chore/server-system-text-json`

- 設定ファイル（エクスポートとインポート）、更新の情報、リモート管理の設定、WebSocket の JSON を `System.Text.Json` にする。利用者の指示 12-26（Issue なし）。
- 置き換えで直る不具合（自分で見つけた。Issue なし）: 追加の保存先のオプション（同期の回数 `count` など）が、エクスポートで `{"ValueKind":"…"}` になって値が消える。インポートでは、一覧のオプションが空の一覧の並びになる。2026-02 の canary 2.2.0.105 からで、安定版 2.4.1.2 のソースにも同じコードがある。
- **検証済み**（12-26、Windows）: サーバーの型 151 種類の出力を変更前後で比べ、148 種類が一致（`1.0` が `1` になる違いを除く）。違う 3 種類は、サーバーが送らない入力の型 2 つと、REST が既に出していない `VersionTime`。関係するテストは、サーバー API の 173 件とそれ以外の 288 件が合格（7 件はほかの OS 用でスキップ）。`chore/report-…`・`chore/tools-…` と合わせた全体のビルドはエラー 0、増えた警告 0。**未検証**: Linux、本物のコンソールとの接続。
- **検証済み**（12-26、変更前の master d840c3ea）: 新しいテストのうち、エクスポートとインポートのオプションを見る 2 件が落ちる。
- 読めなくなるもの: 単一引用符の JSON と、JSON の後ろに余計な文字があるファイル。直さない（理由: Duplicati はどちらも書かない）。

### `chore/report-system-text-json`

- JSON のレポート、短いレポート、ジョブログの結果を `System.Text.Json` にする。利用者の指示 12-26（Issue なし）。
- **検証済み**（12-26、Windows）: 結果の型 33 種類と、本物のバックアップ・一覧・検査・復元の出力を変更前後で比べ、中身が一致。違いは、一部の項目の順、絵文字などが `\u` の形になること、`--max-upload-per-run` のコールバックが出ないこと。関係するテスト 213 件が合格（比較用を含む）。**未検証**: Linux。

### `chore/tools-system-text-json`

- 使用状況の報告と、ServerUtil の `--json` を `System.Text.Json` にする。利用者の指示 12-26（Issue なし）。
- **検証済み**（12-26、Windows）: 出力を固定するテスト 3 件が変更前後で合格し、変更後は ServerUtil のテストと合わせて 13 件が合格。**未検証**: 本物の報告先への送信（送らない）。

### `chore/backends-system-text-json`

- TahoeLAFS、Rclone、CommandLine の JSON を `System.Text.Json` にする。利用者の指示 12-26（Issue なし）。
- **検証済み**（12-26、Windows）: 一覧の読み方のテストを先に書いて変更前で合格を確かめ、変更後は 3 つの保存先の 124 件が合格。**未検証**: 本物の Tahoe-LAFS と rclone。
- 挙動の変化（検証済み、変更前後を実行して比較）: CommandLine は、小数の大きさ（`12.0`）と引用符つきの `IsDir` をエラーにするようになった。直さない（理由: `rclone lsjson` の形にそのような値は無い）。

### `chore/windows-api-without-vanara`

- Vanara の 4 パッケージ（Windows の配布物で 3.6 MB）を外し、使う関数だけを直接宣言する。利用者の方針 12-26（Issue なし）。
- **検証済み**（12-26、Windows）: 自作の ISO をマウントして `\\.\CDROM0` を読み、大きさ・セクター・揃っていない位置の読み取りが変更前後で一致。特権とスナップショットの既存テスト 36 件も合格。**未検証**: 物理ディスクの読み書き（管理者権限が要る）、ARM64。

### `chore/vault-without-vaultsharp`

- VaultSharp（0.7 MB）を外し、使う 4 種類の要求だけを `HttpClient` で送る。利用者の方針 12-26（Issue なし）。URL に書けば効くのに一覧に出ていなかった 3 つの設定（`namespace` など）を、一覧に出した。
- **検証済み**（12-26、Windows）: 20 通りほどの場面で送る内容を変更前後で比べ、本文の Content-Type 以外は一致。本物の Vault 1.17（Docker）でトークンと AppRole の読み書き。**未検証**: Vault Enterprise の名前空間（ヘッダーを送ることだけ確認）。

### `chore/credential-manager-without-package`

- Meziantou の資格情報マネージャー用パッケージ（0.3 MB）を外し、Windows の関数を直接宣言した。利用者の方針 12-26（Issue なし）。
- **検証済み**（12-26、Windows）: 新しいテスト 7 件が、変更前も変更後も合格（実際の資格情報マネージャーに専用の名前で書き、消し残りなし）。空の値・長すぎる値・`cmdkey` で作った項目なども前後で同じで、違いはエラー文だけ。**未検証**: ARM64。

### `chore/ngax-less-to-css`

- ngax の Less をやめて CSS にする。変換には `triage/tools/ngax-less-to-css.js` を使う（less は 4.9.1）。master の CSS が変わったら作り直す。
- **検証済み**（12-25、Chromium、両テーマ）: ホーム・追加の入口・設定の画面で、計算済みスタイルが master と一致。バックアップの追加の画面は `a.check` 3 個の背景の位置が `0px` でなく `0%`（見た目の差は未確認）。**未検証**: ほかの画面、Chromium 以外。

### `chore/nullable-unittest`

- #5166 の最後。UnitTest の csproj で nullable を有効にし、警告を直して、ファイルごとの `#nullable enable` を消す。`chore/nullable-main` の上（理由: その枝が UnitTest のファイルも変えている）。
- **決めたこと**: オプションの辞書は `Dictionary<string, string?>`。値が `string` の辞書を受ける API（メタデータ、`SetDbOptionsAsync`、AES、シークレットなど）に渡すものは `string` のまま。`!` には必ずコメントを付ける。
- **検証済み**（12-27、Windows、rebase 後）: 新しく変えたテストのクラス 107 件が合格、CS86xx の警告 0。**未検証**: UnitTest 全体の実行。PR を出したときの本家の CI に任せる（利用者の判断 12-13。理由: 全件は手元で回さず、fork の `Tests` は無効）。

### `chore/nullable-main`

- #5166 の `Main`。2 コミット: 本体と、ファイルごとの `#nullable enable` の削除。
- 挙動の変化（どれも起きないはずの入力だけ）: JSON の null、DB の NULL、`StartVolume` 前の `AddBlock`、ボリューム名でない名前の改名、`Process.Start` の null で例外の種類が変わる。`ListAffectedAsync(null)` は空の結果になる。`Controller` に sink を渡さないと空の `MultiMessageSink` になる。
- 中身が `null` のマニフェストは、`--dont-read-manifests` のとき master と同じく無視する（テストあり）。未使用の `BackupDatabase.UpdateIndexVolumeAsync` を消した。
- Main の外も変わる: RestAPI の `Runner`、`UsnJournalService`、`AnalyzeSizes`、`Tools/AutoTune`、UnitTest（理由: `Controller` に渡すオプションが `Dictionary<string, string?>` になる）。
- **検証済み**（12-27、Windows、rebase 後）: `Main` の警告 0、テストは `chore/nullable-unittest` と一緒に合格。

### `chore/nunit-5`

- nunit 4.6.1→5.0.0。`Assert.ThrowsAsync`・`CatchAsync`・`DoesNotThrowAsync` を全部 `await` にし、それを含むメソッドを `async Task` に。`StringAssert`・`CollectionAssert` の別名を `NUnit.Framework` に。`Has.*.Matches` の述語に null の確認。
- **検証済み**（12-27、Windows、rebase 後）: 後続 3 本と合わせてビルドのエラー 0、master に新しく入ったテストのクラス 96 件合格。**未検証**: 触ったクラス全部の実行（12-19 に 2.5 時間を超えて止めた。それまでの失敗は Docker の時間切れ 1 件だけ）。

### `chore/testcontainers-4`

- Testcontainers 3.10.0→4.17.0（UnitTest と LiveTests）。`chore/nunit-5` の上。SFTP の一覧のテストは、自前の Docker クライアントをやめて `container.PauseAsync` に。
- **検証済み**（12-19、Windows、Docker Desktop）: ビルドのエラー 0。Prometheus と HashiCorp Vault のテスト、LiveTests の FTP 2・SSH 3・WebDAV 2・S3 1 件が合格。SMB は、Windows が 445 番を使っていて手元では動かない（master でも同じ）。CI で確かめる。**未検証**: ディスクイメージの qemu のテスト（コンテナー内で apk の取得が要る）。

### `chore/mstest-4`

- LiveTests の MSTest 2.2.10→4.5.3、Microsoft.NET.Test.Sdk 17.14.2→18.13.0。`chore/testcontainers-4` の上。コードの変更なし。
- **検証済み**（12-19）: ビルドのエラーと警告 0。CI と同じ形で SSH 3・WebDAV 2・S3 1・FTP 2 件が合格。AzureTests（資格情報なし）と PreliminaryTests（Testcontainers Desktop/Cloud でない）の失敗は master と同じ。

### `chore/remove-unused-packages`

- 17 の csproj から、使っていないパッケージの参照を 23 本消す（Newtonsoft.Json、SMBLibrary.Win32、AWSSDK.SecretsManager.Caching、TestContainers.Container.Abstractions など）。非推奨の 2 つもこれで無くなる: `Avalonia.Diagnostics`（12-26 に追加。Debug だけの参照で、呼び出すコードが無い）と、TestContainers.Container.Abstractions が引き込む `Microsoft.Extensions.Logging.Console` 2.2.0。`chore/mstest-4` の上。
- **選び方**: 全 165 本の参照について、パッケージの公開名前空間を各プロジェクトのソースと突き合わせた。版の固定のための参照と、Storj の SQLite の残りは残した。Storj の `SQLitePCLRaw.lib.e_sqlite3` は 12-26 に消した（理由: 今の sqlite-net-pcl 1.11.285 はこれを引き込まない。消しても他の版は変わらず、入る SQLite は `SQLite` 3.55.0 のまま）。Common の `System.IO.FileSystem.AccessControl` 5.0.0 も 12-26 に消した（理由: .NET 本体に同じものがある）。
- **検証済み**（12-19）: ビルドのエラー 0、警告は master と同じ。全 deps.json の前後の比較で、消えたのは上の後ろ 3 つとその依存だけ。SMB・SecretProvider・ReportModuleTests の 97 件が合格。12-26 の追加分は TrayIcon のビルドがエラー 0 で、非推奨の表示も無し。
