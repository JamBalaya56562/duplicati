# ブランチ（duplicati）

duplicati 側の、マージされていないブランチの正本。状態（commit・PR・土台）は下の表で、`tools/branches.py` が jj と GitHub から作り直す。手で直さない。各ブランチの説明は表の下にある。マージされたブランチは、説明ごと消す。

## 出す順と注意

- **PR の枠**: 新しい PR は、開いている PR が 1 本マージされるたびに 1 本出す（利用者の指示 11-14）。利用者が本数や「すぐ出して」を指示したらそれに従う。開いている PR は 3 本までを目安にする（11-14）。
- **`Closes` の Issue が先に閉じられた枝**: kenkendk が PR なしで閉じたものは、利用者の判断「Closes を外して残す」（12-05）で、コミットと PR の下書きを `Related to` に替えた（各枝の節）。
- **rebase の範囲**: master が動いたときの一括 rebase は、**PR を出していないブランチだけ**にする（利用者の指示 12-05）。PR のあるブランチは、衝突したときやメンテナーに頼まれたときだけ。
- **出す前**: 最新の master に rebase し、そのブランチのテストを流し直し、警告を確かめる。PR の本文は `pr-drafts/` にあるものを使う。
- **出す順**: 積んだ枝の土台 → `Fixes #N` のある修正 → Issue の無い修正 → テストだけの枝（`Closes` の付くものが先）。最後は、Issue が先に閉じたので `Closes` を付けないテストの枝（`test/refresh-token-drift`・`test/ngax-first-visit-login`・`test/recreate-missing-passphrase`・`test/list-and-indexes-verification`・`test/smb-write-status`・`test/s3-known-providers`・`test/dangling-lock-symlink`・`test/ftp-list-timeout`・`test/large-request-headers`・`test/quota-request-retry`・`test/serverutil-import`・`test/system-volume-information-excluded`・`test/connection-upgrade-header`・`test/database-inconsistency-message`・`test/ngax-advanced-options-order`・`test/repair-outdated-database`・`test/restore-listing-database-locked`・`test/send-mail-password-type`・`test/vanished-source-file`・`test/log-before-first-run`・`test/temporary-files-filter-group`）。サーバーと ngclient の対はサーバーを先に出す。本数に合わせるための修正はしない（利用者の指示 11-20）。
- **`test/system-volume-information-excluded`**: 修正（#7258）が stable に入るのを待つ（canary 2.4.1.104 には入っているが、stable 2.4.1.2 には無い）。
- **`Closes` の Issue が先に閉じられたら**: その枝の `Closes` を外すか、出さない。
- **`codex/` のブランチ**（ngclient 側のセッションが作るもの）: 今はなし。rebase と push は同じに扱い、マージ済みのものを消すときに誤って消さない（利用者の指示 11-18）。

## ngclient で出したもの

ngclient の作業の正本は JamBalaya56562/ngclient の `triage` ブランチ（`triage/tasks.md`、別のセッションが管理）。このセッションで出したものだけを書く。

## 状態

<!-- status:start -->

37 本（PR が開いているもの 12 本、PR の無いもの 25 本）。`tools/branches.py` が作った表。手で直さない。

| ブランチ | commit | PR | 土台 |
|---|---|---|---|
| `fix/msi-keep-preload-on-upgrade` | fd806bb5 | [#8127](https://github.com/duplicati/duplicati/pull/8127) |  |
| `feat/more-option-value-ranges` | 43a51235 | [#8179](https://github.com/duplicati/duplicati/pull/8179) |  |
| `feat/ngax-remove-minio-client` | 64f04ba9 | [#8188](https://github.com/duplicati/duplicati/pull/8188) |  |
| `feat/option-needs-another-warning` | d2dee15a | [#8180](https://github.com/duplicati/duplicati/pull/8180) |  |
| `test/dangling-lock-symlink` | cd7dcf46 | [#8186](https://github.com/duplicati/duplicati/pull/8186) |  |
| `test/ftp-list-timeout` | dd1b5998 | [#8187](https://github.com/duplicati/duplicati/pull/8187) |  |
| `test/list-and-indexes-verification` | e7fadbd6 | [#8184](https://github.com/duplicati/duplicati/pull/8184) |  |
| `test/ngax-first-visit-login` | 7489847b | [#8182](https://github.com/duplicati/duplicati/pull/8182) |  |
| `test/recreate-missing-passphrase` | ac3df8e8 | [#8183](https://github.com/duplicati/duplicati/pull/8183) |  |
| `test/refresh-token-drift` | a87a981b | [#8181](https://github.com/duplicati/duplicati/pull/8181) |  |
| `test/smb-write-status` | 36aea534 | [#8185](https://github.com/duplicati/duplicati/pull/8185) |  |
| `test/sync-emoji-folders` | 2419f7be | [#8189](https://github.com/duplicati/duplicati/pull/8189) |  |
| `feat/list-folder-root-paging` | fb1bfab4 | PR なし |  |
| `feat/option-module-warnings` | a4a1a5bd | PR なし | `feat/option-overridden-warning` の上 |
| `feat/option-overridden-warning` | d9d8895f | PR なし | `feat/option-needs-another-warning` の上 |
| `ci/s3-rustfs-tests` | 4995021d | PR なし |  |
| `test/bats-docker-entrypoint` | 6b45b251 | PR なし |  |
| `test/connection-upgrade-header` | 231ccb8d | PR なし |  |
| `test/database-inconsistency-message` | 46665066 | PR なし |  |
| `test/graph-list-timeout-per-page` | a3e3febd | PR なし |  |
| `test/large-request-headers` | 2f09ad11 | PR なし |  |
| `test/log-before-first-run` | 46d3988d | PR なし |  |
| `test/ngax-advanced-options-order` | dc25cd23 | PR なし |  |
| `test/quota-request-retry` | 801cd71c | PR なし |  |
| `test/repair-outdated-database` | 3596654a | PR なし |  |
| `test/restore-listing-database-locked` | 1702179c | PR なし |  |
| `test/s3-known-providers` | 59bd7c64 | PR なし |  |
| `test/send-mail-password-type` | 5738b678 | PR なし |  |
| `test/serverutil-import` | 67ddff82 | PR なし |  |
| `test/system-volume-information-excluded` | 442cb173 | PR なし |  |
| `test/temporary-files-filter-group` | 0e56c0b4 | PR なし |  |
| `test/vanished-source-file` | 150a03f9 | PR なし |  |
| `probe/macos-integration-crash` | 40fcda4b | PR なし |  |
| `probe/preload-late-rep` | 86e28c6c | PR なし |  |
| `probe/preload-opt2` | e578d1e9 | PR なし |  |
| `probe/preload-upgrade` | 1cea55ba | PR なし |  |
| `probe/preload-upgrade-fix` | a2280282 | PR なし |  |

<!-- status:end -->

## 開いている PR

### `fix/msi-keep-preload-on-upgrade`

- **内容**: Issue なし（フォーラム [23066](https://forum.duplicati.com/t/23066)、GitHub を検索して無し）。MSI の更新でインストール先の preload.json が消える。古い版の卸し（早い RemoveExistingProducts）が、INSTALL_PRELOAD の写しを消すための RemoveFile 行で、利用者が置いたファイルも消していた。行はリリース済みのどの版にもあるので、新しい版の側で守る: `SavePreloadJson`（即時、RemoveExistingProducts の直前、昇格なしで読む）が中身を base64 で `PRELOAD_BACKUP` に持ち、`RestorePreloadJson`（遅延・昇格、Sequence 4005）が書き戻す。既にファイルがあれば（INSTALL_PRELOAD の写し）書かない。探す場所はコマンドライン・UI の INSTALLLOCATION、古い版が記録した InstallState\InstallLocation（WMI で 64 ビット側）、既定のフォルダー。中身は MsiHiddenProperties でログに出さない。コマンドラインで渡した `PRELOAD_BACKUP` は保存の処理が最初に消す。GUI と Agent の両方、スクリプトは同じ `PreservePreload.js`。WiX は CostFinalize・InstallFiles の直後の番号が埋まっているので Sequence 1010・4005 を明示（WIX0179 が出た）
- **確かめたこと**: **検証済み**（12-02、使い捨ての windows-2025 ランナー、fork だけの `probe/preload-upgrade`・`probe/preload-upgrade-fix`）: 変更前はリリース済みの 2.4.0.1→2.4.1.2・2.4.1.2→2.4.1.104 で消えた。変更後は 2.4.1.2（GUI を WiX・wixl、Agent を WiX）から・このブランチの 199→200 で、BOM 付き UTF-8・非 ASCII のファイルが同じバイトで残った。INSTALL_PRELOAD=true の写しが勝つ、新規インストールと削除は成功し削除ではファイルが消える、目印の文字列はどのログにも出ない。**未検証**: UAC のある UI での更新（ランナーは昇格した /qn）、x86・arm64 のパッケージ。PR [#8127](https://github.com/duplicati/duplicati/pull/8127)（12-02、利用者の指示で枠の外で出した）。12-03 に kenkendk の「完全なアンインストール以外では触らないでほしい」に応え、利用者の判断「案 2 で実装して返信」で、`RemoveFile` の行（wxs と wixl の SQL）を `DeletePreloadJson`（遅延、`REMOVE~="ALL" AND NOT UPGRADINGPRODUCTCODE`、Sequence 1011・3501）に置き換えた。この版からのアップグレードではファイルに触らず、書き戻しはリリース版からのときだけ。fork の `probe/preload-opt2` で 17 ジョブ緑（この版どうしで中身・ACL・日時・属性がそのまま、削除でファイルとフォルダーが消える、リリース版からは書き戻し、秘密の文字列はログ 31 個に無い）。`RemoveExistingProducts` を後ろに移す案は `probe/preload-late-rep` で、GUID の違う WiX ビルドへの更新でファイルのほとんどが消えたので採らない。force push・本文更新・返信（https://github.com/duplicati/duplicati/pull/8127#issuecomment-7362522679）。フォーラム 23066 に利用者の指示で PR を添えて返事した（https://forum.duplicati.com/t/23066/2）
- **rebase**: 12-05 に利用者の指示で master 9c6333cf へ rebase し force push した（16ff41e9 → fd806bb5、衝突なし。PR のコミットは自分の 1 本だけと確かめた。MSI の変更は master 側で ReleaseBuilder の build_version.txt しか動いていないのでランナーでの確認はしていない）。上の probe 2 本は rebase せず元のまま（fork の CI を動かさないため）

### `feat/more-option-value-ranges`

- **内容**: Part of duplicati/ngclient#126（12-05、#8165 の kenkendk のコメント「`--cpu-intensity` など他のオプションにも」を受けた利用者の指示「これに積む形で候補を実装」）。土台の #8165 は 12-05 にマージされ、同日 master 9c6333cf に rebase した（もう積んでいない。出す前にテストを流し直す）。`--cpu-intensity`（1〜10、外は丸める）・`--restore-cache-evict`（0〜100、外は拒む）・`--restore-test-sample-percent`（0〜100、外は拒む）に `ValueRange` を付け、上下限を定義と読み出しで共有する定数にした。`CommandLineArgumentRange` の説明に「外の値は拒むか近い端に丸める」を足した。2 つ目のコミット（12-05、利用者の指示「下限だけのオプションにも範囲を」）で、読み出しで下限に丸める 8 つ（`--keep-versions`・`--retention-policy-minimum-versions`・`--number-of-retries`・`--backup-test-samples`・`--concurrency-block-hashers`・`--concurrency-compressors`・`--concurrency-fileprocessors`・`--sync-keep-snapshots`）に Minimum だけの範囲を付けた。読み出しで何も確かめないオプション（restore の並列数など）は付けない（範囲は既にある確認を表すだけ、という #8165 の作りのため）。Options.cs の外（バックエンド・モジュール）に同じ形の丸めは grep で見つからなかった
- **確かめたこと**: **検証済み**（12-05、Windows）: 新テスト 4 件（`OptionsTests` の 3 件と `TheSystemInfoGivesTheRangesOfTheOptionsWithFixedBounds_Async`）が #8165 の `Options.cs` で赤（ValueRange なし）、変更で緑。`OptionsTests` と systeminfo のテスト 66 件緑。2 つ目のコミットの新テスト 9 件（8 オプション分と systeminfo）は 1 つ目の `Options.cs` で赤、変更で緑、合わせて 74 件緑、警告 0。触ったファイルの警告 0。初回は UnitTest の bin の古い Interface の dll で `TypeLoadException`（slnx を一度ビルドして解消）。PR の本文は `pr-drafts/more-option-value-ranges.md`
- **PR**: [#8179](https://github.com/duplicati/duplicati/pull/8179)（12-05、利用者の指示「両方出して」。master 9c6333cf の上でテストを流し直し、`--no-incremental` のビルドで触ったファイルの警告 0）

### `feat/list-folder-root-paging`

- **内容**: Issue なし（12-05、ngclient のセッションからの依頼「復元・削除のファイル一覧で、ルート一覧のページングを追加する」。利用者が依頼文を渡した）。`POST /api/v2/backup/list-folder` の `Paths: null`（ルート一覧）は `PageSize`・`Page` を無視して全ルートを返していた。新しい省略可能な `PageRoots: true` と正の `PageSize` のときだけ、集約後のルートをフルパスの順でページに切る。`PageRoots` が無いか `PageSize: 0` なら全件（既定で切らない理由: サーバーは `PageSize` が null なら 1000 として扱うので、ルートが 1000 を超えると今のクライアントが一部しか受け取れなくなる）。拡張フラグ `v2:backup:list-folder-root-paging`。Main の `IController.ListFolderAsync` に省略可能な `pageRoots` を足した（IPC の proxy と server も）。サーバーは毎回全ルートを集めてから切る（ルートは下のエントリーを読み終えるまで確定しないため）。同期のジョブのルートは前から `PageSize` で切られていて、この変更は通らない
- **確かめたこと**: **検証済み**（12-05、Windows）: 結合テスト `TheRootsComeInPagesWhenTheClientAsksForIt_Async`・`SystemInfoReportsTheRootPagingExtension_Async` が、振る舞いの 2 か所を戻すと赤、戻すと緑。`ListFolderRootPageTests` 3 件。関連テスト 48 件緑。`--no-incremental` のビルドで触ったファイルの警告 0。隔離した実サーバーで 2,000 ルート（独立フォルダー・別フォルダーのファイル・同じフォルダーのファイル）を master 48403d3a のビルドと比べ、先頭ページは 565,907→2,947 バイト、200 ページの連結が全件と一致、PageRoots なしと `PageSize: 0` は修正前と同じサイズ。`PageSize`・`Page` を省いた要求は修正前も後も 400（DTO の required）。仕掛けと結果は `probes/list-folder-root-paging/`。**未検証**: ngclient の画面の効果、Linux・macOS、全件の応答の全文比較
- **PR**: まだ出さない（依頼の指示「PR はまだ出さない」）。12-05 に master 9c6333cf へ rebase した（計測とテストは 48403d3a の上の a1b92285 で行った）。本文は `pr-drafts/list-folder-root-paging.md`。ngclient への引き継ぎは `ngclient-handoffs/list-folder-root-paging.md`（利用者が渡したら消す）




## 出せる機能

### `feat/option-needs-another-warning`

- **内容**: Related to #1521（12-05、利用者の判断「妥当」「実装する」。Issue の本題「意味のない組み合わせに警告」のうち、ヘルプに依存が書いてあり、コードで確かめた 4 つから始めた。`Fixes` にしないのは、全部の組み合わせを覆うわけではないため）。`Options.OptionsThatNeedAnother` に「このオプションは別のオプションが無いと効かない」の対を置き、`Controller` のオプション確認で、効く値（空でも既定値でもない、真偽なら真）が付いているのに相手が無いと警告 `OptionNeedsAnother` を出す。エラーにはしない（保存済みのジョブを止めないため）。対は `--retention-policy-minimum-versions`→`--retention-policy`（`DeleteHandler` の保持ポリシーの中でしか読まない）、`--deleted-files`→`--changed-files`（`BackupHandler` の changed-files の分岐の中だけ）、`--sync-snapshot-disable-hardlinks`・`--sync-keep-snapshots`→`--sync-snapshot-folders`（`SyncHandler` の snapshotMode の中だけ）。入れなかったもの: `--restore-all-files`（`--restore-path` が無いと既にエラーで止まる）、`--disable-throttle-backends`・`--restore-sparse-files`（「別のオプションが無いこと」が条件で、この形に合わない。形が受け入れられたら続ける）。同じ内容の開いた Issue は検索で無し
- **確かめたこと**: **検証済み**（12-05、Windows）: `OptionNeedsAnotherTests` 10 件緑。`Controller` の追加部分を外すと「単独で警告」の 4 件が赤、他は緑。`CommandLineUnsupportedOptionTests`・`OptionsTests` と合わせて 77 件緑。`--no-incremental` のビルドで触った 4 ファイルの警告 0。最初は CLI の出力で確かめようとしたが、CLI は警告の本文を出さない（終了コード 2 とログの行だけ）ので、Controller の結果の Warnings で確かめる形に替えた。12-05 に master 9c6333cf へ rebase（元は d54ebdd5 の上の [1e854a7c](https://github.com/JamBalaya56562/duplicati/commit/1e854a7c5e59a01ecf97c81e2e18c2db681cf1a9)）
- **PR**: [#8180](https://github.com/duplicati/duplicati/pull/8180)（12-05、利用者の指示「両方出して」。master 9c6333cf の上でテストを流し直し、`--no-incremental` のビルドで触ったファイルの警告 0）

### `feat/option-overridden-warning`

- **内容**: Related to #1521（12-05、利用者の指示「ブランチを積む形で後続も実装」。ISSUES の「#1521 のロードマップ」の 2 本目）。**`feat/option-needs-another-warning` の上に積んだ**ので、その PR のマージ後に rebase してから出す（no-stacked-prs）。`Options.OptionsOverriddenByAnother` と警告 `OptionOverriddenByAnother`（両方が効く値のとき）。対は `--throttle-disabled-backends`／`--throttle-disabled`（`BackendManager` の `DisableThrottle ||` で読む）、`--truncate-before-delete`／`--soft-delete-prefix`（soft delete の枝は切り詰めの削除を通らない）、`--restore-sparse-files`／`--restore-preallocate-size`（`FileProcessor` の `RestoreSparseFiles && !RestorePreAllocate`）。ロードマップから外したもの: 「速度制限が無いと `--throttle-disabled-backends` は効かない」（サーバーの全体の速度制限はオプションでなく `SetThrottleSpeedsAsync` で渡り、それも止めるので誤報になる）、FTP の passive・regular（どちらも既に非推奨の警告が出る）、`--run-skipped-on-ac-power`→`--disable-on-battery`（スケジューラーがエンジンの前に取り除く。全体設定で前者を入れて一部のジョブで後者を使うのは正当な設定）
- **確かめたこと**: **検証済み**（12-05、Windows）: `OptionOverriddenByAnotherTests` 8 件緑。Controller の追加部分を外すと「両方で警告」の 3 件が赤。1 本目のテスト・`OptionsTests`・`CommandLineUnsupportedOptionTests` と合わせて 85 件緑。`--no-incremental` のビルドで触ったファイルの警告 0。最初は名前を `disable-throttle(-backends)` と書き間違えた（正しくは `throttle-disabled(-backends)`、名前のテストで気付ける形にしてある）。[c885b8b5](https://github.com/JamBalaya56562/duplicati/commit/c885b8b57e9d1267f740277dfefc2da84b8b0223)
- **PR**: まだ出さない（土台の [#8180](https://github.com/duplicati/duplicati/pull/8180) のマージ待ち。no-stacked-prs）。本文は `pr-drafts/option-overridden-warning.md`（#8180 を入れてから使う）

### `feat/option-module-warnings`

- **内容**: Fixes #1521（12-05、ロードマップの 3 本目＝最後。利用者の判断「全体設定の値は除く」）。**`feat/option-overridden-warning` の上に積んだ**ので、2 本目のマージ後に rebase してから出す。新しい任意のインターフェース `IOptionActivatedModule.ActivatingOptions`（空なら調べない。`ReportHelper` は virtual で既定は空＝テストの偽物や他の派生を壊さない）。メール・XMPP・Telegram・HTTP・HTTP の状態報告・Prometheus が宣言し、どれも効いていないとそのモジュールの他のオプション（`KnownDuplicates` を除く）に警告。全体設定は全ジョブに混ざるので、サーバーがジョブを動かすときに「全体設定だけから来たオプション名」を内部オプション `options-from-server-settings` で渡し、3 本すべての警告でその値は警告しない（必要な側としては数える）。`ApplyOptions` でなく実行の所で入れるので、書き出したコマンドラインには入らない。パリティのオプションは `--parity-module` が無いと既に「サポートされていない」警告が出る（テストで確認）ので宣言しない。スクリプトの環境変数にこの内部オプションも渡る（`backup-sources` と同じ扱い、害はない）
- **確かめたこと**: **検証済み**（12-05、Windows）: `OptionActivatedModuleTests` 11 件緑。2 本目の `Controller.cs` に戻すとモジュールの 6 件と全体設定の 1 件が赤。通知モジュール・オプションの警告・Runner のオプションの既存テストと合わせて 260 件緑。slnx の `--no-incremental` のビルドで触ったファイルの警告 0。インターフェースを足した直後は UnitTest の bin の古い dll で「NUnit failed to load」（slnx のビルドで解消）。**未検証**: Runner で内部オプションを入れる 1 行はテストが通っていない（関数 `GetOptionsFromServerSettings` だけ単体で確認）。本物のサーバーでの表示も試していない。[750d06f8](https://github.com/JamBalaya56562/duplicati/commit/750d06f8d79bb5a9a4dbcaa8fdac7234dbea8398)
- **PR**: まだ出さない（2 本目のマージ待ち）。本文は `pr-drafts/option-module-warnings.md`（前の 2 本の PR 番号を入れてから使う）

### `feat/ngax-remove-minio-client`

- **内容**: Related to #8153（12-05、利用者の指示「minio 関連はもう不要」、ngax は ngclient に追従）。旧 UI の S3 の「Client library to use」の欄を消し、`--s3-client` を書かない。保存済みの `--s3-client` は読み込みで取り除き書き戻さない。保存済みが `minio` で一覧の API の版が無ければ `--s3-list-api-version=v2` を足す（サーバーは minio のとき v2 にし、AWS のクライアントの既定は v1 なので、黙って消すと一覧の API が変わる）。CSS は変えていない。翻訳のカタログ（compiled）の文字列は翻訳の手順で消えるので触らない
- **確かめたこと**: **検証済み**（12-05、Windows、隔離したサーバーに `--webservice-webroot` で webroot を指定、手元の headless shell 1255）: `ngaxS3Client.spec.ts` 3 件が変更で緑、master の webroot で 3 件とも赤（欄がある・`s3-client=minio` を書き戻す）、v2 を足す行だけを外すと 1 件目が赤。[64f04ba9](https://github.com/JamBalaya56562/duplicati/commit/64f04ba9e3000a34303bacf845e0a09e639bca3b)
- **PR**: [#8188](https://github.com/duplicati/duplicati/pull/8188)（12-06、利用者の指示「ngax の minio 削除の PR はもう出して」。master 9c6333cf の上、fetch で master が動いていないことを確かめた。開いた Issue は検索で関係なし＝#4199 は MinIO サーバーの OpenID 認証）。本文は `pr-drafts/ngax-remove-minio-client.md`。ngclient 側は `ngclient-handoffs/remove-minio-client.md`（利用者が渡したら消す）

## CI

### `ci/s3-rustfs-tests`

- **内容**: Issue なし（利用者の案 11-23）。backendtests.yml に `S3 Tests (RustFS)` を足し、`rustfs/rustfs:1.0.6` を Testcontainers で立てて AWS・Minio の両クライアントで BackendTester を流す（`S3RustfsTests`）。fork でも秘密情報なしで S3 を確かめられる
- **確かめたこと**: **検証済み**（11-23）: 手元 2 件緑（50 秒）、違う秘密鍵では 2 件とも `Access denied` で赤。fork の run 45078420100 で ubuntu の `S3 Tests (RustFS)` 緑（windows・macOS は TC Cloud のトークンが無く、他のジョブと同じく赤）
- **minio を外した**（12-05、利用者の指示「テストの minio は外して。minio 関連はもう不要」。#8153 で Minio クライアントが消えたため）: `TestRustfsWithMinioClient` を消し、AWS のクライアントだけの `TestRustfs` 1 件にした（`s3-client` は付けない＝既定）。コミットの説明も直した（[4995021d](https://github.com/JamBalaya56562/duplicati/commit/4995021d211c)）。**検証済み**: fork の [run 47530039919](https://github.com/JamBalaya56562/duplicati/actions/runs/47530039919) で ubuntu の `S3 Tests (RustFS)` が緑（`Passed TestRustfs`、1 件）。windows はダミーの TC トークンで前と同じく赤

## テストだけの枝

### `test/bats-docker-entrypoint`

- **内容**: Issue なし（利用者の依頼 11-28、bats の試作）。Docker の入口 `run-as-user.sh` を bats-core で試す `shell-tests/run-as-user.bats`（7 件）と、それを流す `shell-tests.yml`（ubuntu、apt の bats）。groupadd・useradd・chown・su・実行するコマンドを PATH の偽物に差し替え、ユーザーとグループを要るときだけ作ること、引数（空白・引用符・`$`）がそのまま届くこと、chown の失敗は続け useradd の失敗は止まることを見る
- **確かめたこと**: **検証済み**（11-28、fork の [run 46136962386](https://github.com/JamBalaya56562/duplicati/actions/runs/46136962386)、Bats 1.13.0）: 元のスクリプトで 7 件緑。わざと壊した 4 通り（`printf %q` を外す・`|| true` を外す・UID の確認を外す・グループを毎回作る）はそれぞれ狙ったテストが赤。手元には bats を入れていない（ダウンロードしない）。**気づいたこと（推測、コードを読んだだけ）**: `GID` だけ渡して `UID` を渡さないと、bash の `UID` は 0 のままで useradd されず、`su duplicati` が失敗するはず

### `test/connection-upgrade-header`

- **内容**: Related to #2949（12-05 に kenkendk が PR なしで閉じたので `Closes` を外した）。テストだけ（Integration）。nginx が送るのと同じ `Connection: upgrade` と空（または websocket）の `Upgrade` をソケットで送ると 200
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: 2 件緑。赤は無い（Web サーバーごと置き換わったので戻す修正が無い）

### `test/dangling-lock-symlink`

- **内容**: Related to #3753（12-05 に kenkendk が PR なしで閉じたので、利用者の判断「Closes を外して残す」でコミットと PR の下書きの `Closes` を `Related to` に替えた）。テストだけ。Firefox の `lock -> 127.0.1.1:+12345` と行き先の無い symlink のあるフォルダーを 3 回（変更あり、`lock` の作り直し）バックアップし、どれもエラーなしで、`lock` が 3 版すべてにある。直したコミットは特定できていない（今の master の動きを固定）
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: 緑（Windows でも symlink を作れて実行された。作れない環境では Ignore）。赤は無い（戻す修正が不明）
- **PR**: [#8186](https://github.com/duplicati/duplicati/pull/8186)（12-05、利用者の指示「PR を 7 本」。7 本を合わせた一時の change で master 9c6333cf の上の新テスト 7 件が緑、`--no-incremental` のビルドで警告 0。Playwright は手元の headless shell 1255 を指定して緑）

### `test/database-inconsistency-message`

- **内容**: Related to #3286（12-05 に kenkendk が PR なしで閉じたので `Closes` を外した）。テストだけ。Blockset の長さを 0 にした DB でバックアップすると、`DatabaseInconsistencyException` そのもの（包まれていない）で止まり、ファイル名と repair の案内が出る
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: 例外を `AggregateException` で包むと「One or more errors occurred」になって赤、戻すと緑

### `test/ftp-list-timeout`

- **内容**: Related to #3509（12-05 に kenkendk が PR なしで閉じたので、利用者の判断「Closes を外して残す」でコミットと PR の下書きの `Closes` を `Related to` に替えた）。テストだけ。台本の FTP サーバーに「データ接続を開いて何も送らない」を足し、`list-timeout=2s` で 10 秒以内に `TimeoutException`
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: 一覧の時間切れを無限にすると 30 秒で赤（FluentFTP 自身の時間切れ）、戻すと 3 秒で緑。FTP のテスト 4 件緑。未検証: 忙しい CI での余裕（2 秒×最大 2 回に対し 10 秒）
- **PR**: [#8187](https://github.com/duplicati/duplicati/pull/8187)（12-05、利用者の指示「PR を 7 本」。7 本を合わせた一時の change で master 9c6333cf の上の新テスト 7 件が緑、`--no-incremental` のビルドで警告 0。Playwright は手元の headless shell 1255 を指定して緑）

### `test/graph-list-timeout-per-page`

- **内容**: Closes #2263。テストだけ。Microsoft Graph の一覧が `--list-timeout` をページごとにかけるので、ページの合計が時間切れを超えてもよい（偽の Graph で 3 ページ×1.5 秒、時間切れ 3 秒、SharePointV2 の internal ctor）。直す PR より後に出す
- **確かめたこと**: **検証済み**（11-23）: 一覧全体に 1 回だけ時間切れをかけると 3 秒で赤（`TaskCanceledException`）、master で緑（約 4 秒）。警告 0。未検証: 忙しい CI でのぶれ（各ページの余裕は 1.5 秒）

### `test/large-request-headers`

- **内容**: Related to #4627（12-05 に kenkendk が PR なしで閉じたので、利用者の判断「Closes を外して残す」でコミットと PR の下書きの `Closes` を `Related to` に替えた）。テストだけ（Integration）。4,600・16,000・30,000 バイトの Cookie ヘッダーで API が 200
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: Kestrel のヘッダー上限を 4 KB にすると 3 件とも `RequestHeaderFieldsTooLarge` で赤、戻すと緑

### `test/list-and-indexes-verification`

- **内容**: #1809 は 11-25 に閉じたので `Closes` を付けない。出すのは最後。テストだけ（#5037 で入った）。`--full-remote-verification=ListAndIndexes` が dlist と dindex を全部確かめ、dblock は取りに行かない。直す PR より後に出す
- **確かめたこと**: **検証済み**（11-22）: 条件から `ListAndIndexes` を外すと赤（dblock 4 個を取得）、master で緑
- **PR**: [#8184](https://github.com/duplicati/duplicati/pull/8184)（12-05、利用者の指示「PR を 7 本」。7 本を合わせた一時の change で master 9c6333cf の上の新テスト 7 件が緑、`--no-incremental` のビルドで警告 0。Playwright は手元の headless shell 1255 を指定して緑）

### `test/log-before-first-run`

- **内容**: Related to #1814（12-05 に kenkendk が PR なしで閉じたので、利用者の判断で PR の下書きの `Closes` を外した。コミットには Issue の行が無い）。テストだけ（stable 2.4.1.0 に入っている）。まだ実行していないバックアップの `/backup/{id}/log` が 200 と `[]`。DB が無いときと、`LogData` テーブルの無い DB のとき。直す PR より後に出す
- **確かめたこと**: **検証済み**（11-22）: `TableExists` の確認を外すと赤（`Expected: OK But was: InternalServerError`）、master で緑

### `test/ngax-advanced-options-order`

- **内容**: Related to #2604（12-05 に kenkendk が PR なしで閉じたので `Closes` を外した）。テストだけ（直したのは #2975、2018 年）。ngax の詳細オプションの一覧で、並べ替えたあともラベルと値が合い、編集が正しいオプションに入る（Playwright）。直す PR より後に出す
- **確かめたこと**: **検証済み**（11-22）: テンプレートを `$index` に戻すと赤（ラベルと値がずれる）、master で緑

### `test/ngax-first-visit-login`

- **内容**: #5591 は 11-24 に閉じたので `Closes` を付けない。出すのは最後。テストだけの PR（直したのは #6833）。トークンの無い初回訪問を、偽の応答ではなく実際のサーバーで動かし、ログインページへ移ることを確かめる。既存の `ngaxAuthRefresh` は refresh の応答を偽物にしている。直す PR より後に出す
- **確かめたこと**: **検証済み**（11-22）: #6833 の差分だけを戻すと赤（`page.waitForURL: Timeout 15000ms exceeded`）、master で緑（関連の 3 件成功）
- **PR**: [#8182](https://github.com/duplicati/duplicati/pull/8182)（12-05、利用者の指示「PR を 7 本」。7 本を合わせた一時の change で master 9c6333cf の上の新テスト 7 件が緑、`--no-incremental` のビルドで警告 0。Playwright は手元の headless shell 1255 を指定して緑）

### `test/quota-request-retry`

- **内容**: Related to #4015（12-05 に kenkendk が PR なしで閉じたので、利用者の判断「Closes を外して残す」でコミットと PR の下書きの `Closes` を `Related to` に替えた）。テストだけ。最初の容量の取得だけ 404 を投げる偽の宛先で、バックアップがエラーなく終わり、取得が 2 回以上あること
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: 容量の取得を再試行しないようにすると `HttpRequestException: Not Found` で赤（Issue と同じ）、戻すと緑。QuotaReportingTests と合わせて 8 件緑

### `test/recreate-missing-passphrase`

- **内容**: #5007 は 11-24 に閉じたので `Closes` を付けない。出すのは最後。テストだけ（直したのは 73a2f32b、stable 2.2.0.0 以降）。暗号化したバックアップをパスフレーズなしで再作成すると、すぐ `MissingPassphrase` で止まる。直す PR より後に出す
- **確かめたこと**: **検証済み**（11-22）: 確認を外すと赤（`ArgumentException: Stream must be readable`）、master で緑
- **PR**: [#8183](https://github.com/duplicati/duplicati/pull/8183)（12-05、利用者の指示「PR を 7 本」。7 本を合わせた一時の change で master 9c6333cf の上の新テスト 7 件が緑、`--no-incremental` のビルドで警告 0。Playwright は手元の headless shell 1255 を指定して緑）

### `test/refresh-token-drift`

- **内容**: #5508 は 11-24 に閉じたので PR は `Closes` を付けない。出すのは最後。1 つ遅れた refresh token は通り、2 つ遅れは 401。許容を 0 にすると赤
- **確かめたこと**: 赤→緑は手元の Windows で確認（11-22）
- **PR**: [#8181](https://github.com/duplicati/duplicati/pull/8181)（12-05、利用者の指示「PR を 7 本」。7 本を合わせた一時の change で master 9c6333cf の上の新テスト 7 件が緑、`--no-incremental` のビルドで警告 0。Playwright は手元の headless shell 1255 を指定して緑）

### `test/repair-outdated-database`

- **内容**: Related to #3223（12-05 に kenkendk が PR なしで閉じたので `Closes` を外した）。テストだけ。1 回目のバックアップ後の DB に戻して repair すると `RemoteFilesNewerThanLocalDatabase` で止まり、宛先のファイルは変わらない
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: 判定を `if (false)` にすると例外が出ず赤、戻すと緑（4 秒）

### `test/restore-listing-database-locked`

- **内容**: Related to #2654（12-05 に kenkendk が PR なしで閉じたので `Closes` を外した）。テストだけ（直したのは f690297d1、2.3.0.107 canary・stable 2.4.0.0 以降）。バックアップがロックを持つ間、復元画面の一覧（`RunImmediatelyAsync`）がすぐ `DatabaseLockedException` で終わり、バックアップのロックは残る。直す PR より後に出す
- **確かめたこと**: **検証済み**（11-23）: `dbLock == null` の確認を外すと赤（`Expected: DatabaseLockedException But was: NullReferenceException`）、master で緑。警告 0。メッセージは日本語環境で訳されるので比べない

### `test/s3-known-providers`

- **内容**: Related to #5637（12-04 に kenkendk が PR なしで閉じたので、利用者の判断「Closes を外して残す」でコミットの `Closes` を `Related to` に替えた）。テストだけ。`--s3-client=minio` も通すので、#8153（Minio クライアントの削除）がマージされたら、テストの minio の場合を外すか確かめてから出す。Lyve の 5 リージョンがプロバイダーの一覧にあること、接尾辞（`.r2.…`・`.neon.tech`）以外の全プロバイダーが aws・minio の両クライアントでサーバー名として通ること
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: Lyve US-East-1 の行を外すと 2 件赤、戻すと 16 件緑。最初は接尾辞も入れて master で赤になった（R2 の値は UI がアカウント名を前に付ける仕様）
- **minio を外した**（12-05、同じ指示）: `EveryKnownProviderIsAcceptedAsTheServerName` は `aws` だけで確かめる。コミットの説明の「both S3 clients」も外した（[59bd7c64](https://github.com/JamBalaya56562/duplicati/commit/59bd7c64c9d4)）。**検証済み**: master 9c6333cf の上で `S3BackendEndpointParsingTests` 16 件緑、`--no-incremental` のビルドで触ったファイルの警告 0。master の既存のテスト（`SupportedClients = ["aws", "minio"]`）はこのブランチでは変えていない

### `test/send-mail-password-type`

- **内容**: Related to #3027（12-05 に kenkendk が PR なしで閉じたので `Closes` を外した）。テストだけ（直したのは ca829acb、stable 2.4.1.0 に入っている）。`send-mail-password` が Password 型（エディタが隠す）。直す PR より後に出す
- **確かめたこと**: **検証済み**（11-22）: String に戻すと赤（`Expected: Password But was: String`）、master で緑

### `test/serverutil-import`

- **内容**: Related to #4540（12-05 に kenkendk が PR なしで閉じたので、利用者の判断「Closes を外して残す」でコミットと PR の下書きの `Closes` を `Related to` に替えた）。テストだけ（Integration）。テスト用サーバーで設定を export し、ServerUtil の `Connection.ImportBackupAsync` で import すると新しいバックアップが一覧に出る
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: `direct = false` にすると応答の形が変わって赤、戻すと緑（既存の import のテストと 2 件）。サーバーは同じ名前に「(1)」を付けるので名前は前方一致

### `test/smb-write-status`

- **内容**: #6767 の一部。断られた書き込みは状態（STATUS_IO_TIMEOUT）で報告し、短い書き込みは差として報告する。確認の順を 77224c22 の前に戻すと赤。#6767 は 11-24 に閉じたので、PR は `Closes` を付けない
- **確かめたこと**: 赤→緑は手元の Windows で確認（11-22）
- **PR**: [#8185](https://github.com/duplicati/duplicati/pull/8185)（12-05、利用者の指示「PR を 7 本」。7 本を合わせた一時の change で master 9c6333cf の上の新テスト 7 件が緑、`--no-incremental` のビルドで警告 0。Playwright は手元の headless shell 1255 を指定して緑）

### `test/sync-emoji-folders`

- **内容**: Issue なし（12-06、#8167 と #8168 の両方のマージ後に書くと決めていたテスト。利用者の指示「絵文字のフォルダーの同期テスト」）。テストだけ。`SyncHandlerTests.TestSyncUseLocalStateKeepsFoldersWithCharactersOutsideTheBmpAsync`: `📁`・`📁📁` のフォルダーを UseLocalState と `sync-then-delete` で 2 回同期し、宛先の名前がそのまま、2 回目は新しい 2 ファイルだけを上げ、3 ファイルは変えず、何も消さない
- **確かめたこと**: **検証済み**（12-06、Windows、master 9c6333cf の上）: 緑。#8167 の `UrlEncoding.cs` だけを戻すと、宛先のフォルダー名が U+FFFD（`"��", "����"`）で赤（12-06、出した版 2419f7be で再確認）。#8168 の `LocalSyncDatabase.cs` だけを戻すと `FilesDeleted` が 1 で赤（最初は削除なしの版で書き、#8168 を戻しても緑だったので、インベントリの答えが効く削除を足した）。`SyncHandlerTests`・`LocalSyncDatabaseTests` 59 件緑（1 件は元からスキップ）、`--no-incremental` のビルドで警告 0。[2419f7be](https://github.com/JamBalaya56562/duplicati/commit/2419f7be1d1318a7dc015b645be320464daeb7d9)
- **PR**: [#8189](https://github.com/duplicati/duplicati/pull/8189)（12-06、利用者の指示「出して」。master 9c6333cf の上、fetch で master が動いていないことを確かめた。開いた Issue は「emoji」「sync unicode folder」の検索で関係なし）。本文は `pr-drafts/sync-emoji-folders.md`

### `test/system-volume-information-excluded`

- **内容**: Related to #4045（12-05 に kenkendk が PR なしで閉じたので、利用者の判断「Closes を外して残す」で PR の下書きの `Closes` を `Related to` に替えた。コミットには Issue の行が無い）。テストだけ（直したのは #7258）。ドライブ直下の System Volume Information（隠し・システム）を列挙前に外し、同じ名前のふつうのフォルダーと下の階層のものは残す。Windows のみ。**#7258 は stable 2.4.1.2 にも入っていない**（canary 2.4.1.104 には入っている）ので、stable に入るまで出さない
- **確かめたこと**: **検証済み**（11-22）: 除外を無効にすると赤（`Expected: False But was: True`）、master で緑（2 件）

### `test/temporary-files-filter-group`

- **内容**: Related to #1838（12-05 に kenkendk が PR なしで閉じたので、利用者の判断でコミットと PR の下書きの `Closes` を外した）。テストだけ。`{TemporaryFiles}` が Chrome の `JumpListIcons\88BA.tmp` を名前で除き、同じフォルダーの `keep.txt` は残す（属性で除く「Temporary files」とは別）
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: `*.tmp` の行を外すと赤（`Expected: True`）、戻すと緑。FilterTest 60 件緑

### `test/vanished-source-file`

- **内容**: Related to #2642（12-05 に kenkendk が PR なしで閉じたので `Closes` を外した）。テストだけ。列挙のあとで開くと `FileNotFoundException` になるファイルを持つ偽のソースで、バックアップがエラーなしで終わり、`PathNotFound` の警告が出て、残りのファイルはバックアップされる
- **確かめたこと**: **検証済み**（11-23、手元の Windows）: `FileNotFoundException` を投げ直すとバックアップごと赤（Issue と同じ）、戻すと緑。AbortedSourceOpenTests と合わせて 2 件緑

