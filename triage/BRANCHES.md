# ブランチ（duplicati）

duplicati 側の、マージされていないブランチの正本。状態（commit・PR・土台）は下の表で、`tools/branches.py` が jj と GitHub から作り直す。手で直さない。各ブランチの説明は表の下にある。マージされたブランチは、説明ごと消す。

## 出す順と注意

- **PR の数**: 10 本は目安で、上限ではない（利用者の指示 12-15「PRの枠の件は気にしないで下さい。絶対じゃなくこれは目安」）。10 本開いていることを理由に、実装を止めたり出すのを待ったりしない。積んだ PR・同じ行を変える PR を同時に開かない決まり、出す順（下）、「まだ PR は出さない」と言われた枝はそのまま。
- **`Closes` の Issue が先に閉じられた枝**: kenkendk が PR なしで閉じたものは、利用者の判断「Closes を外して残す」（12-05）で、コミットと PR の下書きを `Related to` に替えた（各枝の節）。
- **rebase の範囲**: PR の開いているブランチは、master が進んだだけでは rebase も push もしない。push するのは、master と衝突したときと、レビューで直すときだけ（直しは 1 回の push にまとめる）。「全ブランチを rebase」は PR のないブランチ（`probe/` を含む）を指す。理由: kenkendk が #8343 で頼んだ（12-16、[コメント](https://github.com/duplicati/duplicati/pull/8343#issuecomment-7767890548)）。push のたびに 1 時間を超える CI が走って共有のランナーが詰まり、レビューが遅れる。最新の master に載っている必要はない。利用者も了承し、そうすると[返信した](https://github.com/duplicati/duplicati/pull/8343#issuecomment-7768262599)。push する前に、PR のコミットが全部自分のものか確かめる。
- **出す前**: 最新の master に rebase し、そのブランチのテストを流し直し、警告を確かめる。PR の本文は `pr-drafts/` にあるものを使う。
- **出す順**: 積んだ枝の土台 → `Fixes #N` のある修正 → Issue の無い修正 → テストだけの枝（`Closes` の付くものが先。12-07 の時点で、PR の無いテストの枝はどれも Issue が先に閉じたので `Related to`）。サーバーと ngclient の対はサーバーを先に出す。本数に合わせるための修正はしない（利用者の指示 11-20）。
- **`test/system-volume-information-excluded`**: 修正（#7258）が stable に入るのを待つ（canary 2.4.1.104 と beta 2.4.2.0 には入っている。stable 2.4.1.2 には無い。12-06 に確認）。
- **`Closes` の Issue が先に閉じられたら**: その枝の `Closes` を外すか、出さない。
- **`codex/` のブランチ**（ngclient 側のセッションが作るもの）: 今はなし。rebase と push は同じに扱い、マージ済みのものを消すときに誤って消さない（利用者の指示 11-18）。

- **ngclient**: ngclient の作業の正本は JamBalaya56562/ngclient の `triage` ブランチ（`triage/tasks.md`、別のセッションが管理）。

## 状態

<!-- status:start -->

47 本（PR が開いているもの 10 本、PR の無いもの 37 本）。`tools/branches.py` が作った表。手で直さない。

| ブランチ | commit | PR | 土台 |
|---|---|---|---|
| `fix/ngax-stylelint-duplicate-selectors` | fe77e611 | [#8403](https://github.com/duplicati/duplicati/pull/8403) |  |
| `fix/webdav-collection-href` | 8d18e145 | [#8405](https://github.com/duplicati/duplicati/pull/8405) |  |
| `chore/nullable-compression-dynamicloader` | 78816577 | [#8417](https://github.com/duplicati/duplicati/pull/8417) |  |
| `chore/nullable-logging-common` | 6c6693f5 | [#8418](https://github.com/duplicati/duplicati/pull/8418) |  |
| `test/storj-slow-transfer-runner-speed` | 1f92e84d | [#8416](https://github.com/duplicati/duplicati/pull/8416) |  |
| `test/system-volume-information-excluded` | 8e0443df | [#8404](https://github.com/duplicati/duplicati/pull/8404) |  |
| `feature/ngax-pause-on-metered-connection` | 01898c66 | [#8401](https://github.com/duplicati/duplicati/pull/8401) |  |
| `feature/ngax-raid0-destination` | ec656a22 | [#8402](https://github.com/duplicati/duplicati/pull/8402) |  |
| `feature/queue-share-speed-limits` | a2f08162 | [#8400](https://github.com/duplicati/duplicati/pull/8400) |  |
| `feature/raw-byte-file-names` | 5db7656d | [#8387](https://github.com/duplicati/duplicati/pull/8387) |  |
| `fix/ngax-stylelint-specificity-order` | 952cfd27 | PR なし |  |
| `fix/ssl-validator-keeps-certificate` | 94bb953e | PR なし |  |
| `chore/artalk-xmpp-2` | f559a139 | PR なし | `fix/ssl-validator-keeps-certificate` の上 |
| `chore/bannedapianalyzers-5` | 48594a68 | PR なし |  |
| `chore/credentialmanager-3` | 066abd53 | PR なし |  |
| `chore/fluentftp-55` | db1de86b | PR なし | `fix/ssl-validator-keeps-certificate` の上 |
| `chore/google-secretmanager-3` | 688142bf | PR なし |  |
| `chore/mailkit-5` | befae224 | PR なし |  |
| `chore/mstest-4` | ec3cabaa | PR なし | `chore/testcontainers-4` の上 |
| `chore/ngax-less-custom-properties` | 0f8d4349 | PR なし | `chore/ngax-less-precomputed-colors` の上 |
| `chore/ngax-less-precomputed-colors` | dcb74a21 | PR なし | `chore/ngax-less-remove-mixins` の上 |
| `chore/ngax-less-remove-mixins` | 8f3e98b5 | PR なし |  |
| `chore/ngax-less-to-css` | c3170c4e | PR なし | `chore/ngax-less-custom-properties` の上 |
| `chore/nullable-commandline-backendtool` | 82670897 | PR なし |  |
| `chore/nullable-main` | d10dd4b7 | PR なし |  |
| `chore/nullable-modules-snapshots` | a785ff1c | PR なし |  |
| `chore/nullable-recoverytool-backendtester` | 637d0ebd | PR なし | `chore/nullable-commandline-backendtool` の上 |
| `chore/nullable-restapi-interface` | 600ecbe4 | PR なし |  |
| `chore/nullable-serialization-tools` | 9d018d3f | PR なし |  |
| `chore/nullable-server-trayicon` | f360d66f | PR なし |  |
| `chore/nullable-service-windowsservice` | ba67cb95 | PR なし |  |
| `chore/nullable-unittest` | 1186ebca | PR なし |  |
| `chore/nullable-utility` | 1fc0bc45 | PR なし |  |
| `chore/nunit-5` | 5a154028 | PR なし | `chore/test-runner-packages` の上 |
| `chore/remove-filearchivedirectory` | 8ed827bd | PR なし | `chore/nullable-compression-dynamicloader` の上 |
| `chore/remove-unused-packages` | 5141484d | PR なし | `chore/mstest-4` の上 |
| `chore/remove-unused-utility-members` | 4714aadd | PR なし | `chore/nullable-utility` の上 |
| `chore/sshnet-agent-2026` | 8957a632 | PR なし |  |
| `chore/swashbuckle-11` | e7b987d4 | PR なし |  |
| `chore/test-runner-packages` | 711498bd | PR なし |  |
| `chore/testcontainers-4` | ffc9523e | PR なし | `chore/nunit-5` の上 |
| `feature/cmdline-backend` | 694d384a | PR なし |  |
| `feature/imap-source` | 95d2d4cd | PR なし |  |
| `feature/ngax-concurrent-tasks` | 6a675d94 | PR なし | `feature/queue-schedule-groups` の上 |
| `feature/ngax-yandex-disk` | e21ce037 | PR なし |  |
| `feature/queue-schedule-groups` | 86525254 | PR なし | `feature/queue-share-speed-limits` の上 |
| `feature/webdav-folder-source` | daf5ad07 | PR なし |  |

<!-- status:end -->

## 開いている PR

一覧は上の「状態」の表（`tools/branches.py` が作る）。12-18 の夕方の時点で、こちらの PR は 7 本（#8387・#8400〜#8405）。12-18 に #8385（ユーザーのホーム）・#8386（同期のアップロードのサイズ）・#8388（RAID 0）・#8391（従量制の一時停止）もマージされ、枝は手元と fork から消した（PR の先頭と一致を確かめてから）。fork の master は 18575170 に更新した。同じ日に、PR の無い枝 28 本を 18575170 に rebase して push した（衝突は ngax の CSS と nullable の枝。直し方は各節）。利用者の指示（12-18）「全ブランチを最新の master から rebase」「出せる PR を出して」で、#8400〜#8404 を出した。12-18 に #8382（キューの並列数）・#8383（復元の存在確認の使い回し）・#8384（ネットワークごとの速度制限）・#8390（Storj・SharePoint のタイムアウトのテスト）がマージされ、枝は手元と fork から消した（PR の先頭と一致を確かめてから）。kenkendk の #8380（#8371 の直し、下の節）と、こちらがレビューした #8242（OEM の鍵）は 12-17 にマージされた。

- `feature/raw-byte-file-names` は土台の #8343 がマージされたが、作り直しが要るのでまだ出せない（同名の節）。
- #8384 のマージで、documentation に `--throttle-upload-networks`・`--throttle-download-networks` の説明を足す作業が残る（版の書き方はタグに入ってから）。
- #8385 の残り（ngclient の選んだソースの一覧で `%USER_HOME_名前%` を「Home (名前)」と見せる）: [duplicati/ngclient#1015](https://github.com/duplicati/ngclient/pull/1015)（12-19、別のセッション、ブランチ `codex/user-home-source-display`、`Part of duplicati/duplicati#1739`）。マージ待ち。依頼文は `ngclient-handoffs/8385-user-home-display.md`。
- #8388・#8391 の残り: documentation（RAID 0 の宛先、従量制の一時停止の設定）。版はタグに入ってから。

### #8371 ツリーで外したファイルが復元・削除される（12-17）

原因（検証済み）: 画面は、チェックしたフォルダの下で外したものを先頭に `-` を付けて送る（`-/a/b/*`）。サーバーはそれを普通のパスとして読み、何にも一致しないので、外したものも処理していた。

- 復元: kenkendk が別案 [#8380](https://github.com/duplicati/duplicati/pull/8380)（`paths` とは別に `filters` を受け、バックアップと同じく「パスの中でフィルター」）を出したので、12-17 に賛成を返信して [#8379](https://github.com/duplicati/duplicati/pull/8379) を閉じた（利用者の承認、[返信](https://github.com/duplicati/duplicati/pull/8379#issuecomment-7802661895)）。#8380 を Windows で確かめた（検証済み）: 新しいテスト 11 件が合格。`--enable-ads-backup` の実際の復元で、外したファイルはストリームごと出ず、残したファイルのストリームは残る（master は両方復元）。`--exclude` があっても出力先の構成が変わらない（master は `\site\…` が付き、除外も効かない）。画面は ngclient が `filters` を送るまで直らない（#8380 にも書かれている）。閉じた PR のブランチ `fix/restore-unchecked-paths` は 12-18 に消した（利用者の指示）。
- 削除: #8380 は削除（`purge-files`）の側も直した（[e3c74e5f](https://github.com/duplicati/duplicati/commit/e3c74e5f366b2276f6352c96b02a67d33c2bea47): `Paths` があると `Filters` を `-`・`+` 付きのパスの中のフィルターとして使う。API の拡張 `v1:backup:selection-filters` が復元と削除の両方を表す）。12-17 にマージ。返信で約束した「`purge-files` に `filters` を足す」は #8380 に入ったので、`fix/purge-unchecked-paths` は要らなくなり、12-18 に消した（利用者の指示）。`pr-drafts/fix-purge-unchecked-paths.md` も不要になったので消した（12-18）。
- ngclient: [duplicati/ngclient#1011](https://github.com/duplicati/ngclient/pull/1011)（12-18 に子セッションが出した、`Fixes duplicati/duplicati#8371`）。拡張 `v1:backup:selection-filters` のあるサーバーには `paths` と `filters`（削除は `Paths`・`Filters`）で送り、無いサーバーには今まで通り送る。削除の件数表示も、外した項目を数えないように直した。子セッションの報告（検証済み）: 直す前に新しいテストが落ち、後は通る。4624d3c43 のサーバーで、外したフォルダは復元で出ず、削除では残り、削除の件数も正しい。古いサーバーでの実機確認は未検証。
- ngax は直さなくてよい（12-18、検証済み）: ngax はフォルダの下で外すと、そのフォルダを残りの兄弟（ファイルは `@パス`、フォルダは `[正規表現.*]`）に置き換えて `paths` だけで送り、`-` 付きの項目を作らない。Playwright で、チェックしたフォルダの下の 1 ファイルを外して別の場所へ復元すると、外したファイルだけが出ず、兄弟のファイルと入れ子のフォルダは出た。ngax には削除（purge）の画面がない。
- Issue #8371 に 12-18 に訂正を投稿した（#8379 は閉じて #8380 に譲ったこと、画面の変更も要ること、回避策はそのまま。[コメント](https://github.com/duplicati/duplicati/issues/8371#issuecomment-7814515482)）。

### stylelint のエラーを 0 に（12-14、利用者の指示）

利用者の指示（12-14）: 「stylelintのエラーを修正する実装とPR」「関心事に分けて出す」、そのあと「stylelintが問題ないかチェックするCIを追加」。CI の PR は、直しの PR が全部マージされ、CI で通るようになってから出す。

- **数えるとき**: 手元の `node_modules` は stylelint 16.26.1 と古く、`property-no-deprecated` が出ない。ロックファイルの版（18.2.0）で数える（12-16 に確認）。
- **土台**: stylelint 18（#8315）で 190 件。PR は master の上に作る（stylelint の版に依らない直し）。
- **利用者の判断**（12-14）: 並び順（no-descending-specificity）は、form.less と dark.less は並べ替えで直し、base.less だけ設定で外す（最初は「全部並べ替え」だったが、base.less は約 70 の規則を画面のブロックの外へ動かす必要があり、stylelint の公式ページも Less には有効にすべきでないと書いているので、利用者が「簡単に直せるものはルールに従って直す」に変えた）。クラス名・ID は名前を変える。CSS が変わる直し（`min-device-pixel-ratio` の削除、`overflow-wrap`）は変わってよい。
- **CSS が変わる PR は 1 本ずつ**: ビルドした `styles/*.css` は 10 行ほどに圧縮されているので、CSS が変わる 2 本は必ず CSS のファイルで衝突する（12-14 に media と wrap の試しのマージで確認）。前の PR がマージされたら、次の枝を master に rebase し、CSS をビルドし直して出す。
- 残りの枝（どれも CSS が変わる。1 本ずつ出す）。`word-wrap` → `overflow-wrap`（#8349）・media（#8360）・クラス名（#8376）・ID 名（#8381）はマージ済み（ID 名の枝は 12-18 に削除）。
  1. `fix/ngax-stylelint-duplicate-selectors`: 重複セレクター 12 件をまとめる（`div.add, div.restore` の TODO も解消）。次に出す番。master に rebase し、CSS をビルドし直して出す。12-18 の時点では出していない（理由: 利用者の方針「一旦 PR を出すのはここまで、実装だけして直ぐ出せるように」、12-18）。
  2. `fix/ngax-stylelint-specificity-order`: form.less 5 件・dark.less 2 件の並べ替え。1 のマージ後。
  - ID 名とそれより前の枝は、CSS の差分が意図したものだけであることを、master の CSS に同じ置き換えをして比べて確かめた（12-14、検証済み）。
  - 5・6 は、計算済みスタイルの全画面比較で違い 0（検証済み、12-14）。比較は 18 画面（一時停止のダイアログを含む）× 2 テーマ × 7 種類の幅と倍率で、全要素と `::before`・`::after` の計算済みスタイルを比べる（hover・focus は対象外）。5 は 4 本を合わせた土台の上で、6 は master の上で比べた。道具は scratchpad の `snap/`（消えうる）。
- これで lint の指摘は、上の PR と枝が全部マージされると 0 になる（12-14、全部を合わせた土台で確認、検証済み）。
- 最後: CI（`npm run lint:style` を ngax-styles.yml などで走らせる）の枝。直しが全部マージされてから出す。
### Less をやめる（12-14 に開始、利用者「計画に沿って実装を進めて」）

lint の PR が全部マージされるまでは PR にしない枝を、先に作っている。各段階を、出力 CSS のバイト比較か全画面比較で確かめた。

- `chore/ngax-less-remove-mixins`（master の上）: mixin の `.flexbox` と `.button` の呼び出しを宣言に書き下し、定義を消す（`.flex()` は未使用）。出力 CSS の差は、無効な `display:flexbox` が消える 1 か所だけ（Chromium の `CSS.supports` で無効を確認）。lint の枝が済んでから出す。
- `chore/ngax-less-precomputed-colors`（上の枝の上）: `lighten()`・`darken()`・`fade()` の 24 か所を、テーマごとに Less が計算した値の変数に置き換える。出力 CSS はバイト単位で同じ。
- `chore/ngax-less-custom-properties`（上の枝の上。12-16 にローカルのマージを外して一直線にした）: Less の変数を `:root` の custom properties と `var()` に置き換える。全画面比較で、足した custom properties を除いて違い 0（252 画面、検証済み）。
- ngax のライブラリの npm 管理（#8348）と moment・zxcvbn の更新（#8359）は 12-16 にマージされた。
- `chore/ngax-less-to-css`（custom-properties の上、試作。12-16 にローカルのマージを外した）: Less をやめて素の CSS に。残っていた Less 固有の機能はネスト（base 最大 10 段、form 4 段）と `@import` だけだった。base・form は lessc の出力を平坦化（4 スペースに直して stylelint --fix）、ネストの無い dark・default・fonts・variables は改名して `@import url("x.css")` に。`styles/` に 6 ファイル、テーマごとの完全な CSS は `@import` で組む（index.html は変えない）。lessc・clean-css・postcss・autoprefixer を外し、CI は npm からコピーしたファイルの一致だけに（workflow 名 `ngax vendor files`）。stylelint は stylelint-config-standard ^41.1.0（master の stylelint 18 に合わせた、12-15）。README も更新。
  - 全画面比較（custom properties の生の値は除く）: 違いは `background: none` の要素の `background-position` が `0px 0px` → `0% 0%` だけ（clean-css が `0 0` と書いていた。該当要素は画像なし・透明、検証済み）。ほかは毎回揺れる restore/59・edit/59 の 1300x1 のみ。
  - autoprefixer をやめたので、form の `appearance` の `-webkit-`/`-moz-` 付きが無くなる（Safari 15.4 未満など古いブラウザーのみ影響、推測）。
  - 変換スクリプト: `triage/tools/ngax-less-to-css.js`（less 4.2.0 を入れたフォルダーを渡す）。**出すときは**、lint の 6 枝・Less の枝・js-libs が全部マージされた master の上で Less ファイルから作り直し、全画面比較をやり直す。12-15 の rebase では、rebase 後の Less からこのスクリプトで作り直した（less 4.2.0、stylelint 18 の --fix）。`base.css` の差は #8316 の `min-device-pixel-ratio` の削除だけ、ほかの 5 ファイルは rebase 前と同じ（検証済み）。全画面比較はしていない（未検証）。stylelint の残りは 67 件で、それらの枝で消える種類（class/id 名 54・重複セレクター 5・dark/form の specificity 8）。作り直し後に 0 を確認する。重複セレクター 5 件は平坦化で生じた可能性があり、その時点で確認。

- **その後の計画**（利用者 12-14）:
  - stylelint を終えてから、Less をやめて素の CSS へ少しずつ移す。順番の案: mixin 2 か所、色の関数 24 か所（テーマごとの計算済みの値に）、Less の変数 89 か所（custom properties に、テーマ用の 2 回ビルドをやめる）、最後に拡張子を `.css` にして lessc と一致確認の CI を外す。各段階を全画面比較で確かめる。`.css` に移ると no-descending-specificity は CSS 用として有効に戻るので、base.less の扱いをそこで決め直す。
  - ngax のライブラリの npm 管理は済んだ（Font Awesome は #8338、AngularJS などは #8348）。

### `chore/ngax-less-remove-mixins`

- **中身**: 上の「Less をやめる」を参照。
- **PR**: lint の PR が全部済んでから。

### `chore/ngax-less-precomputed-colors`

- **中身**: 上の「Less をやめる」を参照。
- **PR**: `chore/ngax-less-remove-mixins` のマージ後。

### `chore/ngax-less-custom-properties`

- **中身**: 上の「Less をやめる」を参照。
- **PR**: `chore/ngax-less-precomputed-colors` のマージ後。

### `chore/ngax-less-to-css`

- **中身**: 上の「Less をやめる」を参照。試作。
- **PR**: lint と Less の枝が全部マージされた後、変換スクリプトで作り直してから。
- **12-18 の rebase**: master の ID・クラス名の変更（#8376・#8381）と不要な規則 2 つ（`.nodeLabel`・`.mobileOpen`）の削除を、平らにした CSS に手で当てた。package-lock.json は枝の版に master の moment 2.31.0・zxcvbn 4.4.2 を足した。確かめ方: 枝の CSS を `@import` を展開して clean-css で縮め、土台（custom-properties）の Less を lessc した結果と比べると、違いは rebase 前と同じ `:root` の 1 規則だけ（色の書き方は揃えて比べた、**検証済み**）。

### `test/storj-slow-transfer-runner-speed`

[#8416](https://github.com/duplicati/duplicati/pull/8416)（12-19、利用者「テストを直す」）。#8410 の ubuntu で落ちた `ASlowTransferThatKeepsMovingIsNotCutOff`（#8390 の残り）を、待つ側が見るたびに進む形にした。テストだけの変更。Windows で 7 件合格、待ちを「開始から 1 秒で打ち切る」に壊すと落ちる（検証済み）。

### `fix/ngax-stylelint-duplicate-selectors`

- **中身**: 上の「stylelint のエラーを 0 に」を参照。
- **PR**: [#8403](https://github.com/duplicati/duplicati/pull/8403)（12-18）。rebase で CSS が衝突したので Less から作り直した。手元の lessc で master の CSS がバイト単位で再現できることを先に確かめた。作り直した CSS の変わった規則は rebase 前と規則単位で同じ（**検証済み**）。stylelint の `no-duplicate-selectors` は master 12 件→0 件（手元の stylelint 16、**検証済み**）。

### `fix/ngax-stylelint-specificity-order`

- **中身**: 上の「stylelint のエラーを 0 に」を参照。
- **PR**: #8403 のマージ後。12-18 の rebase で CSS を作り直した（変わった規則は rebase 前と同じ、**検証済み**）。

### `feature/queue-share-speed-limits`

- **内容**: #2775 の段階 4b（`feature/queue-concurrency` の上）。サーバーの帯域の上限を、走っているタスクで等分する（タスク自身の `--throttle-*` が低ければそちら）。`IQueuedTask.ThrottleShares`（既定の実装は 1 で何もしない）を足し、`RunnerData.UpdateThrottleSpeedsAsync` がサーバーの上限を割る。待ち行列はタスクの始まりと終わりに全タスクの分け前を設定し直す。タスクが 1 つなら前と同じ。
- **確かめたこと**: **検証済み**（12-12、Windows）: `ThrottleShareTests` の 2・3 分割と、`QueueConcurrencyTests.TheRunningTasksShareTheServerSpeedLimitsAsync` は、変更前のコードでは赤、変更後は緑。関係するテスト 165 件が緑。新しい警告なし。
- **PR**: [#8400](https://github.com/duplicati/duplicati/pull/8400)（12-18、`Part of #2775`）。rebase 後に ThrottleShareTests・QueueConcurrencyTests・QueueRunner の 18 件が合格（**検証済み**）。上の `feature/queue-schedule-groups`・`feature/ngax-concurrent-tasks` は #8400 のマージ後。

### `feature/ngax-concurrent-tasks`

- **内容**: #2775 の段階 5 の ngax（`feature/queue-schedule-groups` の上）。設定画面に「Tasks that run at the same time」（`max-concurrent-tasks`、1 未満や数でない値は 1 で保存）、`ServerStatus` に `activeTasks`（`ActiveTasks` が無いサーバーでは `ActiveTask` から作る）、ホームは走っている全バックアップを「Running」にする。状態バーの進捗は先頭のタスクのまま（複数の進捗の表示は ngclient の依頼文 `ngclient-handoffs/2775-concurrent-tasks.md` と合わせて後で）。`ngaxQueuedRun.spec.ts` は `ActiveTask` だけを偽っていたので `ActiveTasks` も偽るように直した（このサーバーは両方を送り、ページは一覧を使う）。
- **確かめたこと**: **検証済み**（12-12、手元のサーバーと Playwright）: 新しい `ngaxConcurrentTasks.spec.ts` 2 件は、変更前の ngax では赤（設定の欄が無く時間切れ、2 つ目のバックアップが Running にならない）、変更後は緑。関係する ngax の spec（QueuedRun・SettingsSaveWaitsForLoad・AutoInstallUpdates・StopAll）を合わせて 8 件が緑。
- **PR**: 4c のマージ後。本文は `Part of #2775`。

### `feature/queue-schedule-groups`

- **内容**: #2775 の段階 4c（`feature/queue-share-speed-limits` の上）。タグで複数のバックアップを入れる予定は、最後に入れたジョブが終わると予定を進めていた。並べて走ると先に終わりうるので、`Scheduler` に `ScheduleGroup` を足し、全ジョブが終わる（待ち行列から外される、予定から外れて飛ばされる、を含む）まで進めない。1 つのバックアップの予定は前と同じ。
- **確かめたこと**: **検証済み**（12-12、Windows、`fix/schedule-tag-lookup` を一時的に当てて）: `TheScheduleWaitsForEveryRunWhenTheLastQueuedRunFinishesFirst` は変更前の Scheduler では赤（予定が 1 日進む）、変更後は緑。`TheScheduleMovesOnWhenTheLastRunOfTheGroupFinishesLast` は前後とも緑（1 つずつの順序のまま動く）。Scheduler と待ち行列のテスト 251 件が緑。新しい警告なし。
- **PR**: 4b のマージ後に出す。テストが要るタグの検索の修正は #8300 でマージ済み（12-13）。本文の案は `pr-drafts/feature-queue-schedule-groups.md`。

### `chore/nullable-compression-dynamicloader`

- **内容**: #5166 の次（master の上、12-12、利用者の指示「#5166 の次のライブラリも実装して下さい」。前回と同じく PR は出さない）。`Compression` と `DynamicLoader` の csproj で nullable を有効にし、ファイルごとの `#nullable enable` を消した。ローダーの戻り値を null 可にし、オプションを `Dictionary<string, string?>` にした。null のバックエンドを包んで後で落ちていた 3 か所（宛先のテストと一覧の API、`BackendManager.Handler` のプール）は `Backend not supported` を投げる。`chore/nullable-oauthhelper-encryption` と同じファイルには触れていない（`jj diff --name-only` で確認）ので、2 つは別々に出せる。
- **マージで出た警告の修正**（12-13）: `ListFiles`・`ListFilesWithSize` の `prefix` を全実装と `IZipArchive` で `string?`（呼び出し側は null で全件を求める）。`StreamWrapper` の破棄で `null!`。`CompressionLoader.GetReader` の `archiveName` を `string?`。上に積んだ `chore/remove-filearchivedirectory` は競合したので、ファイルを消す側で解消した。単独で master に載せてソリューション全体をビルドし、エラー 0・警告 0（master も 0）。全 nullable ブランチのマージ上でも 0（12-13、検証済み）。
- **確かめたこと**: **検証済み**（12-12、Windows）: 2 つのプロジェクトの警告は 0、ソリューション全体（`--no-incremental`）で新しい警告は 0。届くテスト 19 クラス 176 件と、BackendManager・暗号化の 50 件が緑。新しいテスト `DestinationTestReportsAnUnsupportedSchemeV2_Async` は、変更前の `SharedRemoteOperation.cs` では赤（`error`、NullReferenceException）、変更後は緑。
- **PR**: [#8417](https://github.com/duplicati/duplicati/pull/8417)（12-19、利用者「nullable 2 本から」）。master 26f8484f に rebase し、master に後から入った `Raid0BackendTests` の 3 か所を `string?` の辞書と `!` に直した（ブランチのコミットに入れた）。ソリューション全体で新しい警告 0（残る 3 件は master にもある CS8632・CS8620・CA1416）。届くテスト 200 件合格（検証済み）。本文の案は `pr-drafts/chore-nullable-compression-dynamicloader.md`。

### `chore/remove-filearchivedirectory`

- **内容**: `chore/nullable-compression-dynamicloader` の上。使われていない `FileArchiveDirectory`（デバッグ用）を消す。リポジトリ全体を grep して、作るところが無いことを確認。
- **確かめたこと**: **検証済み**（12-12）: 消した状態でソリューションのビルドの新しい警告とエラーは 0。
- **PR**: 土台の nullable の PR がマージされてから（積んだ PR は出さない）。本文の案は `pr-drafts/chore-remove-filearchivedirectory.md`。

### `chore/nullable-logging-common`

- **内容**: #5166 の次（master の上、12-12、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`Logging` と `Common` の csproj で nullable を有効にし、ファイルごとの `#nullable enable` を消した。ログのメッセージ ID・例外・引数を null 可にし、`ISystemIO` の `GetSymlinkTarget`・`PathGetDirectoryName`・`GetPathRoot` を `string?` にした。注釈で見つかった不具合を 2 つ直した。
  - `WriteInformationMessage(tag, id, null, "…", …)` の 3 か所（`SourceEntrySkipped`、Hyper-V と MS SQL の snapshot policy）で、本文が null になり「Error while formating」と記録されていた。
  - Windows の `PathGetDirectoryName` がドライブ直下で NullReferenceException になっていた。
- **他のブランチとの関係**: 他の 2 つの nullable ブランチと同じファイルには触れていない（`jj diff --name-only` で確認）。
- **マージで出た警告の修正**（12-13）: `LogEntry.WithArguments` は `object?[]?`（`Arguments` と同じ型）。単独で master に載せてソリューション全体をビルドし、エラー 0・警告 0（master も 0）。全 nullable ブランチのマージ上でも 0（12-13、検証済み）。
- **確かめたこと**: **検証済み**（12-12、Windows）。
  - 2 つのプロジェクトの警告は 0。ソリューション全体（`--no-incremental`）でも新しい警告は 0。
  - 届くテスト 19 クラス 196 件が緑（スキップ 2 はテスト自身のプラットフォーム条件）。
  - `TestPathGetDirectoryNameOfARootIsNull`（新規）と `SkippedEntryIsInformationNotAWarning`（文言の全体を確かめる形に変更）は、変更前の 2 ファイルでは赤、変更後は緑。
- **未検証**: `GetPathRoot` に付けた同じガードが効く入力。
- **PR**: [#8418](https://github.com/duplicati/duplicati/pull/8418)（12-19、利用者「nullable 2 本から」）。master 26f8484f に rebase、直しなし。新しい警告 0、届くテスト 154 件合格（足した 2 本を含む、検証済み）。本文の案は `pr-drafts/chore-nullable-logging-common.md`。

### `chore/nullable-modules-snapshots`

- **内容**: #5166 の次（master の上、12-12、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`Modules.Builtin` と `Snapshots` の csproj で nullable を有効にし、ファイルごとの `#nullable enable` を消した。オプションを `IDictionary<string, string?>` で受ける。値の無いオプションで落ちていたものを 2 つ直した。
  - `--send-http-accept-specified-ssl-hash` を値なしで渡すと `Configure` で NullReferenceException。
  - `--vss-exclude-writers` を値なしで渡すと snapshot の作成で NullReferenceException。
- **他のブランチとの関係**: master の上。`chore/nullable-logging-common` がマージされると `ISystemIO.GetSymlinkTarget` が `string?` になるので、rebase のとき Snapshots の override も `string?` に合わせる。
- **マージで出た警告の修正**（12-13）: `OnStart` の `localpath` を 4 つのモジュールで `string[]?`。RunScript は `remoteurl` を非 null のまま受け、スクリプトが出した値だけで置き換える。`OnFinishBackup` の例外は `Exception?`。`GetSymlinkTarget` は `SnapshotBase`・5 つの実装・`ISnapshotService` で `string?`（Interface ブランチと同じ行）。`GetPathRoot` の null は `?? throw`。Prometheus のテストの 1 行。単独で master に載せてソリューション全体をビルドし、エラー 0・警告 0（master も 0）。全 nullable ブランチのマージ上でも 0（12-13、検証済み）。
- **確かめたこと**: **検証済み**（12-12、Windows）。
  - 2 つのプロジェクトの警告は 0。ソリューション全体（`--no-incremental`）でも新しい警告は 0。
  - 届くテスト 26 クラスが緑（270 件 + 新しい 2 件。スキップ 1 はテスト自身のプラットフォーム条件）。
  - `CertificateHashOptionWithoutAValueIsAccepted` と `ExcludeWritersOptionWithoutAValueIsAccepted`（どちらも新規）は、変更前のファイルでは NullReferenceException で赤、変更後は緑。
- **未検証**: `Process.Start` が null を返すときの `InvalidOperationException`（テストなし）。Linux と macOS の snapshot のコードはビルドだけで、動かしていない。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。本文の案は `pr-drafts/chore-nullable-modules-snapshots.md`。

### `chore/nullable-unittest`

- 12-19: #8417 の Raid0 の直しと `Raid0BackendTests.cs` で衝突し、UnitTest の側（ファイル全体を `string?` にした版）を採った。この解消のあとのビルドは未確認。

- **内容**: #5166 の最後（12-13、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。UnitTest の csproj で nullable を有効にし、警告 2,170 件を直した（171 ファイル）。2 つ目のコミットで 515 ファイルの `#nullable enable` を消した（前の行が空行なら直後の空行も消した）。[4d651672](https://github.com/JamBalaya56562/duplicati/commit/4d651672d67aa633447781d0d5fc98a27aa46022)・[2cbed5f9](https://github.com/JamBalaya56562/duplicati/commit/2cbed5f961f20688abe8e65355582758d19e3547)（`chore/nullable-unittest` はその上の 2 つ目のコミットを指す）。
  - 土台: 全 nullable ブランチのマージ（空のマージコミット）の上。理由: UnitTest の変更は、他のブランチが UnitTest に入れた変更（Main ブランチの 109 ファイルなど）や追加したテストの上に成り立ち、master には載らない（パッチが 2 ファイルで当たらなかった）。全部がマージされたら master の上に載せ直す。
  - オプションの辞書は `Dictionary<string, string?>`。値が `string` の辞書を受ける API（メタデータ、`SetDbOptionsAsync`、AES、シークレットなど）に渡すものは `string` のまま。
  - SetUp で入るフィールドは `null!` とコメント。`!` はどれも同じ行か上の行（または同じ塊の上）のコメント付き。テストがわざと null を渡すところは `null!` とコメント。
  - 直しは 5 つの subagent に重ならないファイルで分けて任せ、ビルドと残り 11 件はこちらでやった。改行コードだけが変わったファイルは 0。
- **ブランチ同士の警告**: 全 nullable ブランチを合わせると、ライブラリ側に 92 件の警告が出ていた（それぞれ単独では 0）。持ち主のブランチで直した（各節の「マージで出た警告の修正」）。
- **確かめたこと**: **検証済み**（12-13、Windows）。マージの上でソリューション全体をビルドし、エラー 0・警告 0。振る舞いに関わる書き換え（`?? throw` など）がある 23 クラス: 229 件のうち 223 件が緑、4 件はテスト自身の条件でスキップ、2 件（`CommandLineOperationsTests`）は SetUp でテストデータの展開先がぶつかって赤。そのクラスだけで回すと 2 件とも緑（18 分）。GPG のテスト 3 クラス 28 件が緑。
- **未検証**: UnitTest 全体の実行。UnitTest の PR を出したときの本家の CI に任せる（12-13、利用者の判断）。理由: 全件はローカルで回さない。fork の `Tests` は手動起動が「Actions has been disabled」（HTTP 422）で断られ、fork の設定は変えない。
- **直した**（12-18、利用者の指示「nullable の警告」）: rebase のあと master の新しいテストで出た警告 77 件を、UnitTest を nullable にするコミットに入れて直した（主にオプションの辞書を `Dictionary<string, string?>` に、`IFileEntry` の写しの型、戻り値の `!`）。同じとき、ライブラリの枝にも master の新しいコードで警告が出ていたので、各枝の nullable を有効にするコミットで直した: `chore/nullable-main` 9 件（ネットワークごとの速度制限の欄を null 可に、`RecreateDatabaseHandler`・`FilesetVolumeReader`）、`chore/nullable-restapi-interface` 1 件（`LiveControls` の従量制の引数を null 可に）、`chore/nullable-utility` 1 件（`TempFile` から `PathString` への変換。Common と合わせたときだけ出る）。UnitTest を含めた全体のビルドで CS86xx は 0、残りは master にもある CA1416 2 件（**検証済み**）。触ったコードに届くテスト 119 件が合格（**検証済み**）。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。土台の nullable の PR が全部マージされてから。本文の案は `pr-drafts/chore-nullable-unittest.md`。

### `chore/nullable-server-trayicon`

- **内容**: #5166 の次（master の上、12-13、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`Server` と `GUI.TrayIcon` の csproj で nullable を有効にし、12 ファイルの `#nullable enable` を 2 つ目のコミットで消した（前の行が空行なら直後の空行も消し、空行が 2 つ続かないようにした）。[fa61e0da](https://github.com/JamBalaya56562/duplicati/commit/fa61e0dad5a1456748312cca5a606a323d8fa5a6)・[87fae67d](https://github.com/JamBalaya56562/duplicati/commit/87fae67d33d6abc77f317c57533ca4e163e04033)。
  - 対の選び方: 残りのうち、TrayIcon がサーバーを内部で動かし `Server.Program` を直接使う 2 つ（警告はマージ上で `Server` 85・`GUI.TrayIcon` 31、12-13）。
  - オプションの辞書は `Dictionary<string, string?>`。合わせて `SQLiteRC4Decrypter.GetEncryptionPassword`・`Connection.SetPreloadSettingsIfChanged`（どちらも呼び出しはサーバーだけ）と `HttpServerConnection` の引数も同じ型にした。
  - `Server.Program.DuplicatiWebserver` は `DuplicatiWebserver?`。理由: `Main` の最初に null に戻し、Agent と TrayIcon の `HttpServerConnection` はすでに `?.` で読んでいる。`LiveControl` は起動前なら分かるメッセージの例外、停止は null なら何もしない。TrayIcon の内部サーバー起動後と初回起動時の 2 か所はコメント付きの `!`。
  - パラメーターファイル・`tempdir`・ログファイル・タイムゾーンのオプションは `TryGetValue` で読む。`OnlyAllow*` は `?? ""`（中で null を空と同じに扱う）。パラメーターファイルのフィルターと値の無い `--source` は CLI と同じ扱い。
  - TrayIcon のメニュー項目は `BuildMenu` で入るので `null!` とコメント、`Connection`・`PasswordStorage` も `StartTray` で入るので同じ。データベースから読むときの接続はコメント付きの `!`。
  - UnitTest: 型を合わせた 17 ファイル。`ServerApiIntegrationTests`（partial）に「起動していなければ例外」の `Webserver` プロパティを足し、`DuplicatiWebserver` を読む 22 か所をそこに寄せた。
- **他のブランチとの関係**: master の上にパッチで載せ、他の nullable 6 本＋CLI・RecoveryTool・Service のマージ上との interdiff が 0（12-13）。マージ上でも触ったプロジェクトの警告 0。
- **振る舞いの小さな変化**（テストなし、**未検証**）:
  - 値の無い `--webservice-password` は空のパスワードとして扱う（元は null で、設定のところで同じ「無効にはできない」例外）。
  - SQLite のバージョンが分からないとき、null 引数ではなく分かるメッセージの例外。
  - 値の無い `--log-file` はログファイルを設定しない（元は null のパスを渡していた）。
- **マージで出た警告の修正**（12-13）: ConfigureTool と ServerUtil（master で nullable）の辞書を `string?` にした。このブランチ単独でも出る警告 3 件だった。前回は触ったプロジェクトの警告しか数えておらず、見落とした。単独で master に載せてソリューション全体をビルドし、エラー 0・警告 0（master も 0）。全 nullable ブランチのマージ上でも 0（12-13、検証済み）。
- **確かめたこと**: **検証済み**（12-13、Windows）。master の上で UnitTest と Agent（TrayIcon・Server を含む）をビルドし、エラー 0、触ったプロジェクトの警告 0。届くテスト 25 クラス 174 件のうち 171 件が緑、3 件はテスト自身の条件でスキップ（`Tray*`・`SuspendResumeStateTests`・`PurgeTempFilesTests`・`EncryptedFieldsWarningTests`・`AgentRunServerTests` など）。`ServerApiIntegrationTests` 152 件が緑（15 分）。
- **トレイのメニュー**: Open・Pause・Resume・Quit は動く（12-16、利用者が Windows 11 で操作して確認。ログに異常なし、プロセスもポートも残らない）。Quit の後、サーバーが止まり終えるまで 14 秒かかった。止める処理はこの枝で変えていない（差分で確認）。原因は開いたままのブラウザの WebSocket で、#8374 で直った（12-17 にマージ）。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。本文の案は `pr-drafts/chore-nullable-server-trayicon.md`。

### `chore/nullable-service-windowsservice`

- **内容**: #5166 の次（master の上、12-13、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`Service` と `WindowsService` の csproj で nullable を有効にし、`ServiceRegistryKey.cs`・`SignatureCatalog.cs` の `#nullable enable` を 2 つ目のコミットで消した。[714cbffb](https://github.com/JamBalaya56562/duplicati/commit/714cbffb1f5e331235abf9ee97aaab13f66b04b7)・[9da974f2](https://github.com/JamBalaya56562/duplicati/commit/9da974f210d7dda2f12ec19b10b5971c8407c82a)。
  - 対の選び方: 残り（マージ上で測った警告: `Server` 85・`GUI.TrayIcon` 31・`WindowsService` 21・`Service` 10、12-13）のうち、どちらもサービスの殻で `WindowsService` が `Service` の `Runner` を使う 2 つ。
  - `Runner` の省略できる引数（コールバック・秘密の引数）は `?`。`m_process` は起動後にだけ入るので `Process?` にし、待つループと ping はローカルで読む。`m_reportMessage` は `logMessage ?? 既定` に。
  - `WindowsService/Program.cs` の `args != null &&`（17 か所）を消した。理由: `Main` の `args` は実行時に null にならず、この比較のせいで後の使用がすべて null かもしれない扱いになっていた。
  - 実行中のアセンブリのフォルダーは `?? ""`（`PreloadSettingsLoader` など他のプロジェクトの前例）。P/Invoke の `OpenSCManager`・`CreateService`・`StartServiceW` は Windows が null を受ける引数を `?`。
- **他のブランチとの関係**: 他の nullable ブランチはこの 2 つのプロジェクトのファイルを触らない（12-13 に diff で確認）。マージ上でも警告 0。
- **振る舞いの小さな変化**（テストなし、**未検証**）: サーバーのプロセスを起動できないとき、または起動前に待ちに入ったとき、null 参照ではなく分かるメッセージの例外になる（どちらも前と同じく catch されて再試行）。
- **確かめたこと**: **検証済み**（12-13、Windows）。2 プロジェクトの警告は master の上でもマージ上でも 0。ソリューション全体のビルドでエラー 0。
- **サービスとしての確認**（12-16、**検証済み**）: ほかの枝とのマージを Windows のサービスとして入れ、サーバーが起動して応答し、`uninstall` で消えた。届く単体テストは無い。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。本文の案は `pr-drafts/chore-nullable-service-windowsservice.md`。

### `chore/nullable-recoverytool-backendtester`

- **内容**: #5166 の次（12-13、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`CommandLine.RecoveryTool` と `CommandLine.BackendTester` の csproj で nullable を有効にした（ファイルごとの `#nullable enable` は元から無いので 1 コミット）。[41c9bf50](https://github.com/JamBalaya56562/duplicati/commit/41c9bf506603289b1083801d83c0a70b43ac1b6a)。
  - オプションの辞書は `Dictionary<string, string?>`。RecoveryTool のフィルターは null にならないので `IFilter` のまま。
  - 圧縮・暗号化モジュールが読み込まれていないときは、新しい `ModuleHelper.cs`（RecoveryTool 内、10 か所で使う）でモジュール名入りの `UserInformationException`。Duplicati のファイルでない一覧、ボリュームに無いブロックも同じくメッセージ付きの例外。
  - 必ず値があるもの（ファイル項目のハッシュ、同じアーカイブで一覧に出たファイル、一覧から読んだボリュームのファイル）はコメント付きの `!`。破棄で消すフィールドは `null!` とコメント（Utility の前例）。`ListFiles(null)` は `ListFiles("")` に（全実装で同じ扱い、Recompress はすでに `""`）。
- **土台**: `chore/nullable-commandline-backendtool` の上（12-13）。理由: そちらで `OAuthServerAllowList.RestrictFromOptions` を `string?` の辞書にしたので、master の上だとこの 2 つの呼び出しが CS8620 になる。PR にするのは土台がマージされてから（下書きの `#NNNN` を土台の PR 番号に置き換える）。
- **振る舞いの小さな変化**（テストなし、**未検証**）:
  - 値の無い数値オプション（`--reruns`・`--offset`・`--max-open-archives` など）は、null 引数ではなく書式のエラーになる。
  - フォルダー部分の無い復元先には、null のフォルダーを作ろうとしない。
- **マージで出た警告の修正**（12-13）: `WrappedZipReader` の `prefix` を `string?`。単独で master に載せてソリューション全体をビルドし、エラー 0・警告 0（master も 0）。全 nullable ブランチのマージ上でも 0（12-13、検証済み）。
- **確かめたこと**: **検証済み**（12-13、Windows）。2 プロジェクトの警告は土台の上でも他の nullable ブランチのマージ上でも 0。ソリューション全体のビルドでエラー 0。届くテスト 14 クラス 64 件のうち 63 件が緑、1 件（`RestoreFinishesWhenTheSystemAllowsFewerOpenFilesAsync`）は Linux/macOS 専用でスキップ（`Assert.Ignore`、設計どおり）。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。本文の案は `pr-drafts/chore-nullable-recoverytool-backendtester.md`。

### `chore/nullable-commandline-backendtool`

- **内容**: #5166 の次（master の上、12-13、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`CommandLine`（CLI）と `CommandLine.BackendTool` の csproj で nullable を有効にし、`CancelKeyHandler.cs` の `#nullable enable` を 2 つ目のコミットで消した。[1e4d4bf8](https://github.com/JamBalaya56562/duplicati/commit/1e4d4bf8160ea98fcd90f754c47a3e7a393eebcb)・[8770dc47](https://github.com/JamBalaya56562/duplicati/commit/8770dc47c2942e73d60abce986c58c6bc3c4aee4)。
  - 対の選び方: CommandLine の 4 つのうち警告の多い CLI（103 件）と少ない BackendTool（9 件）。残りの `RecoveryTool`（78 件）・`BackendTester`（23 件）が次の対（数はマージ上で測った、12-13）。
  - オプションの辞書は `Dictionary<string, string?>`（パーサーと Main がすでにそう）。`OAuthServerAllowList.RestrictFromOptions` も同じ型にし、テスト 2 行を合わせた（Utility の 1 行。`chore/nullable-utility` はこの行を変えていない）。フィルターは `IFilter?`（コマンド側がすでに null を確かめている）。
  - `DynamicLoader` の `OnlyAllow*` は `?? ""` で渡した（中で null を空と同じに扱う。注釈は `chore/nullable-compression-dynamicloader` の範囲なので触らない）。
  - UnitTest で `ConsoleOutput`・`Help.PrintUsage` に渡す辞書 4 行（`AppNameInStringsTests`・`CommandLinePeriodicOutputTests`・`ToolTests`）も `string?` に（12-13 に Server のブランチで UnitTest を測って見つけ、1 つ目のコミットに入れた。3 クラス 60 件が緑、UnitTest の警告 0）。
- **測り方**: 他の nullable 6 本のマージの上で警告を直し（CLI は Main の注釈で警告が変わるため）、master の上に移した。master でもマージ上でも 2 プロジェクトの警告 0（**検証済み**、12-13）。マージ上ではライブラリどうしの組み合わせの警告が別に出る（Snapshots・Compression など、このブランチとは無関係）。
- **振る舞いの小さな変化**（テストなし、**未検証**）:
  - `affected` の「Found {0} related log messages」がファイル数ではなくログの件数を出す（元は取り違え）。
  - パラメーターファイルの値の無い `--source` を null のソースとして足さずに飛ばす。
  - 埋め込みのヘルプが無いとき、分かるメッセージの例外になる。
- **マージで出た警告の修正**（12-13）: `DeletedSets`・`ChangeDetails` が null のときは空として扱う（元は null 参照）。単独で master に載せてソリューション全体をビルドし、エラー 0・警告 0（master も 0）。全 nullable ブランチのマージ上でも 0（12-13、検証済み）。
- **確かめたこと**: **検証済み**（12-13、Windows）。ソリューション全体のビルドでエラー 0、触ったファイルに警告なし。届くテスト 12 クラス 79 件が緑（`BackendToolTests`・`CommandLineCancelKeyTests`・`CommandLineDebugOutputFilterTests`・`CommandLineHelpExampleTests`・`CommandLinePeriodicOutputTests`・`CommandLineUnsupportedOptionTests`・`Issue4812`・`RestorePathWithoutValueTests`・`TestFiltersFileExtensionTests`・`OAuthServerAllowListTests`・`RestoreExitCodeTests`・`AppNameInStringsTests`）。`CommandLineOperationsTests` は外部のチェックアウトを使うので回していない（**未検証**）。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。本文の案は `pr-drafts/chore-nullable-commandline-backendtool.md`。

### `chore/nullable-serialization-tools`

- **内容**: #5166 の次（12-13、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`Server.Serialization` と `Tools` の csproj で nullable を有効にし、`Server.Serialization` のファイルごとの `#nullable enable`（4 ファイル）を 2 つ目のコミットで消した。[13a5997c](https://github.com/JamBalaya56562/duplicati/commit/13a5997ccdb547abebcade807b9ee1ae6485fa97)・[e5ebd03f](https://github.com/JamBalaya56562/duplicati/commit/e5ebd03f4851fde2f67ed9ce8a72d67f01f82b9c)。
  - `Tools` はダミーのクラスだけで、変更なし。
  - `IBackup`・`ISchedule`・`IFilter`・`IDynamicModule.Lookups` は、`chore/nullable-restapi-interface` の実装（`Backup.ID` などが `string?`）に合わせて注釈した。`ID` と `DBPath` は保存前の新しいバックアップで本当に null（`ipx.ID = null` など）。`INotification` は DB で NULL の 4 列、`ISetting.Filter`/`Value` はコードがすでに null を確かめているので `string?`。
  - 保存済みのバックアップの ID・DB パスはコメント付きの `!`（Main の前例と同じ）。出力 DTO は値を写すだけなので `?` にしたが、`BackupDto.ID` は一覧のバックアップに必ずあるので非 null のまま（`UsageExample` の `Program.cs` が使う）。
- **土台**: `chore/nullable-restapi-interface` の上（12-13）。master の上では `Connection.cs`・`BackupListService.cs` で衝突した（同じ行を同じ内容に変えていた）ので積み直した。PR にするのは土台がマージされてから。
- **他のブランチとの関係**: 他の nullable 6 本との試しのマージはすべて衝突なし（12-13）。
- **振る舞いの小さな変化**（テストなし、**未検証**）:
  - ソースの無いバックアップの保存は、null 参照ではなく「The backup has no sources」の例外になる。
  - Runner のメタデータ更新は、`Metadata` が null なら空の辞書から始める（実行の開始と同じ）。
  - バックアップの削除で、バックアップに ID が無く実行中のタスクも無いとき、無いタスクを止めようとしない。
- **確かめたこと**: **検証済み**（12-13、Windows）。ソリューション全体（`--no-incremental`）で新しい警告 0（CA1416 だけ）。届くテスト 13 クラス 104 件が緑（`BackupEnabledTests`・`BackupRunAfterTests`・`SchedulerSkipNextRunTests`・`SchedulerTests`・`FolderStatusServiceTests`・`GlobalPasswordOptionMaskingTests`・`ImportExportTests`・`NotificationQueryTests` など）。`ServerApiIntegrationTests` は 10 分を超えたので今回は回していない（**未検証**）。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。本文の案は `pr-drafts/chore-nullable-serialization-tools.md`。

### `chore/nullable-restapi-interface`

- **内容**: #5166 の次（master の上、12-13、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`RestAPI` と `Interface` の csproj で nullable を有効にし、ファイルごとの `#nullable enable` を消した。`Interface` は全ライブラリが使うので、実装がすでに返している値に合わせて注釈した（結果の下位結果・ラベル・サイズ・メタデータ、コマンドライン引数の既定値など、Web モジュールのオプションと戻り値は `string?`、コールバックの結果と例外）。他ライブラリ・サーバー・proprietary・テストの実装と呼び出し側も合わせた。注釈で見つかった不具合を 1 つ直した。
  - メタデータの無い一時バックアップ（メタデータの無い設定のインポート）を登録すると、`Backup.Clone()` で ArgumentNullException になっていた。
- **他のブランチとの関係**: `chore/nullable-modules-snapshots` と 3 ファイル（`PrometheusReport.cs`・`HttpReportStatus.cs`・`PrometheusReportTests.cs`）、`chore/nullable-logging-common` と 2 ファイルが重なる。`PrometheusReport` の `Configure` の行とテストは同じ変更にそろえた。**検証済み**（12-13）: 3 ブランチの試しのマージ（`jj new` 3 親、捨てた）は衝突なし。マージ後のビルドは未検証。
- **マージで出た警告の修正**（12-13）: 結果の Interface で、実装が null を返すものを `?` にした: `Hash`・`MetadataHash`（文書に「null のこともある」）・`RestorePath`・`TargetPath`・`DeletedSets`・`ChangeDetails`。ほかに `IGenericCallbackModule.OnStart` の `localpath`・`ICompression` の `prefix`・`ReportBackendEvent.Path`・`ISnapshotService.GetSymlinkTarget`・`UserInformationException` の内側の例外。master でファイルごとに nullable な zip 実装 5 ファイルと 2 つのモジュールも同じ行で合わせた（Compression・Modules ブランチと同じ内容）。単独で master に載せてソリューション全体をビルドし、エラー 0・警告 0（master も 0）。全 nullable ブランチのマージ上でも 0（12-13、検証済み）。
- **確かめたこと**: **検証済み**（12-13、Windows）。
  - 2 つのプロジェクトの警告は 0。ソリューション全体（`--no-incremental`、proprietary を含む）でも新しい警告は 0。
  - 届くテスト 36 クラス 425 件が緑。1 件（`McpTokenIsLimitedToItsScope_Async`）は同じ実行の `TheCombinedLogHoldsTheBackupLogAndTheServerLogOfTheBackup_Async` が `duplicati_testdata/other-target` をファイルとして残したため赤。ファイルを scratchpad に移して単独で緑。master のテストどうしの順序依存で、この変更とは関係ない（CombinedLog は終了時にファイルを消さず、Mcp はフォルダーしか消さない）。
  - `TemporaryBackupWithoutMetadataIsListed`（新規）は、変更前の `Backup.cs` では ArgumentNullException で赤、変更後は緑。
- **未検証**: 更新通知の表示名が無いときの空文字、`SetServerFile` のフォルダー無しのパス（どちらもテストなし）。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。本文の案は `pr-drafts/chore-nullable-restapi-interface.md`。

### `chore/nullable-utility`

- **内容**: #5166 の次（master の上、12-13、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。`Utility` の csproj で nullable を有効にし、ファイルごとの `#nullable enable` を消した。対の予定だった `Main` は単独で 800 件を超える警告があるので、別の branch（`chore/nullable-main`、この上）に分けた（理由: 1 つの PR では見られない大きさ。Main の警告は Utility の注釈で変わるので、その上に積む）。
  - 値の無いことがあるものに `?`（フラグの値、`PlatformString`、レジストリ、特殊フォルダーなど）。`TempFile`/`TempFolder` の暗黙変換とパスの伏せ字は `NotNullIfNotNull`。破棄で消すフィールドは `null!` とコメント。
  - 挙動の変化: 破棄した `FileBackedList` への `Add` が NullReferenceException から ObjectDisposedException に（列挙と同じ）。
  - 呼び出し側（`BackendManager.PutOperation`、WebserverCore の `OSVersion`、proprietary の 2 つ）も合わせた。
  - 12-13 に、Main の作業で要った 2 つを足した: `FilterExpression.Matches(filter, path)` と `RepeatedHashWithSalt(string, string)` が null を受ける（どちらも中で null を扱っている）。Utility 単体のビルドは警告 0（検証済み、12-13）。この上の `chore/remove-unused-utility-members` も一緒に動いた（テストは前の土台で流したまま）。
- **マージで出た警告の修正**（12-13）: `SensitiveDataFilter.RedactPathArguments` は `object?[]?`。単独で master に載せてソリューション全体をビルドし、エラー 0・警告 0（master も 0）。全 nullable ブランチのマージ上でも 0（12-13、検証済み）。
- **確かめたこと**: **検証済み**（12-13、Windows）。
  - ソリューション全体（`--no-incremental`、proprietary を含む）で新しい警告 0。
  - 届くテスト 19 クラス 353 件が緑（7 件スキップ）。
  - `AddingToADisposedListReportsThatItIsDisposed`（新規）は変更前の `FileBackedList.cs` で赤（NullReferenceException）、変更後は緑。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。本文の案は `pr-drafts/chore-nullable-utility.md`。

### `chore/nullable-main`

- **内容**: #5166 の `Main`（`chore/nullable-utility` の上、12-13、利用者の指示「#5166 の次のライブラリも実装して下さい」。PR は出さない）。2 コミット: 本体（[3e2abda8](https://github.com/JamBalaya56562/duplicati/commit/3e2abda8917be539c1b9af458dfce11fe184bf1c)）と、ファイルごとの `#nullable enable` 110 行の削除（[58cbb61d](https://github.com/JamBalaya56562/duplicati/commit/58cbb61d59dea6437cc92354abdd244e4768d644)、過去の PR と同じく分けた）。
  - Main の警告は 797 件から 0 に。`ParseFilename` が `IParsedVolume?` を返すなど、値の無いことがあるものに `?`。分かっている所は `!` とコメント。
  - 挙動の変化（どれも起きないはずの入力だけ）: JSON の null、DB の NULL、`StartVolume` 前の `AddBlock`、ボリューム名でない名前の改名、`Process.Start` の null で例外の種類が変わる。`ListAffectedAsync(null)` は空の結果に（前は `Cast` の ArgumentNullException、ドキュメント根拠）。`Controller` に sink を渡さないと空の `MultiMessageSink` になる（`TestFilterAsync` は前は sink を逆参照した）。
  - 未使用で null の扱いが逆だった `BackupDatabase.UpdateIndexVolumeAsync` を消した（呼び出し元なし、grep）。
  - Main の外: RestAPI の `Runner`、`UsnJournalService`（Snapshots）、WebserverCore の `AnalyzeSizes`、`Tools/AutoTune`、UnitTest 109 ファイル（`Controller` に渡すオプションを `Dictionary<string, string?>` に。`Options` が元から取る型。`Controller` の型を `string` にすると、本番の呼び出し元 `Runner` と IPC が `string?` なので、そちらが警告になる）。
  - 他の PR なしブランチとの重なり: `chore/nullable-modules-snapshots`・`chore/nullable-restapi-interface`・`chore/nullable-compression-dynamicloader`・`chore/nullable-logging-common` と同じファイルを触るが、試しのマージは 4 本とも衝突なし（検証済み、12-13）。先にマージされた方の上で rebase したら、警告を確かめ直す（同じ型を別々に注釈している可能性）。
  - `FileEntry.Path` は種類の分からないエントリーでは設定されない（`null!` とコメントで残した）。12-16 に調べて不具合と分かり、#8355 で直った（12-17 にマージ）。次の rebase で、この枝のコメントも合わせる。
- **マージで出た警告の修正**（12-13）: IPC の結果ラッパーを Interface の型に合わせた（文字列は `?? ""`、配列は `?? []`、ページは空のページ）。DTO の Metadata は `string?` の辞書。ボリュームの読み出しは `OpenRequiredFile`（無いファイルは `FileNotFoundException`。元は少し後で null 参照）。圧縮モジュールが無いときは分かるメッセージの例外。`Controller` の非推奨オプションの確認。単独で master に載せてソリューション全体をビルドし、エラー 0・警告 0（master も 0）。全 nullable ブランチのマージ上でも 0（12-13、検証済み）。
- **確かめたこと**: **検証済み**（12-13、Windows）。
  - ソリューション全体（`--no-incremental`、分割後にもう一度）で、警告は既存の CA1416（`RcloneArgumentInjectionTests`）だけ。エラー 0。
  - 届くテスト 17 クラス（`RepairHandlerTests`・`ChangeTrackingSourceProviderTests`・`UtilityExtraTests`・`IPCTests`・`SourceProviderOptionValidationTests`・`DirectListHandlerTests`・`LockingDeleteAndCompactTests` など）で 202 件が緑、3 件スキップ（Windows 以外用の rclone）。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。土台の `chore/nullable-utility` がマージされてから（積んだ PR は出さない）。本文の案は `pr-drafts/chore-nullable-main.md`。

### `chore/remove-unused-utility-members`

- **内容**: `chore/nullable-utility` の上（12-13）。nullable の作業で見つけた未使用のもの: `UrlUtility.SystemBrowser`（常に null）と `UrlUtility.ErrorHandler`（どこからも設定されない。リポジトリ全体を grep）と、それだけに渡していた `manualUrl`、`CallContextSettings` の読まれない `_instances`。空白のブラウザー指定を既定のブラウザーとする扱いは残した（消すと Windows で空白をプログラム名として起動するため）。
- **確かめたこと**: **検証済み**（12-13）: ソリューションの新しい警告とエラーは 0。`OpenUrlWithSecretTests`・`TempFile` のテスト・`UtilityTests` の 149 件が緑。
- **PR**: 土台の nullable の PR がマージされてから（積んだ PR は出さない）。本文の案は `pr-drafts/chore-remove-unused-utility-members.md`。

### `feature/webdav-folder-source`

- **内容**: Part of #8308（master 7b141ba2 の上、12-14）。WebDAV の保存先に `IFolderEnabledBackend` を足し、WebDAV の共有・CalDAV のカレンダー・CardDAV のアドレス帳をバックアップ元に選べるようにした。サブフォルダーは PROPFIND Depth 1、1 件の問い合わせは Depth 0。バックエンドのフォルダーより下のパスは名前ごとにエスケープする（`a/b c.ics` は `a%2Fb%20c.ics` ではなく `a/b%20c.ics`）。
- **ふるまいが変わるところ**: 同期（sync）も WebDAV をフォルダー対応として扱い、サブフォルダーのパスをそのまま送るようになる。`--prefix` に `/` を含むバックアップは、`%2F` ではなく `/` で送られる（`%2F` を拒むサーバーでは今まで動いていなかったはず、**推測**）。PR の本文に書く。
- **確かめたこと**（12-14、Windows、**検証済み**）:
  - `WebDavFolderSourceTests` 7 件を足した。エスケープを元に戻すと 6 件が赤、戻すと緑（残る 1 件はルートの一覧で、エスケープに関係しない）。WebDav・BackendSourceProvider・SyncKeepModificationTime・StalledUpload の 127 件が緑。WEBDAV.cs と新しいテストに警告なし。
  - WsgiDAV 4.4.1（uv のキャッシュ、port 5240）で CLI: 空白・`#`・`+`・日本語の名前と 3 階層のフォルダーを `@C:\wdmount\|webdav://…` でバックアップし、復元したら `diff -r` が一致。
  - 同じサーバーへ sync を 3 回: 1 回目でサブフォルダーごと一致、2 回目は送るもの 0、`--sync-then-delete` で削除と変更が一致。
  - Radicale 3.9.3（利用者の指示でダウンロード、12-14）: カレンダー（`cal home`、予定 2 件）とアドレス帳（`book`、連絡先 1 件）を `@C:\radmount\|webdav://…/u/` でバックアップし、復元したらサーバーの GET の応答と `diff -r` が一致。master の CLI では「No sources were available for the backup」（exit 100）。Radicale の保存先は短いパス（`%TEMP%\r8308`）に置く。スクラッチパッドの下では 260 文字を超えて Radicale が 500 を返した。
- **未検証**: fork の CI（fork の Actions が無効で `backendtests.yml` を起動できない、HTTP 422。設定は変えない）。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。本文は `pr-drafts/feature-webdav-folder-source.md`（12-14）。

### `feature/cmdline-backend`

- **内容**: Fixes #1740（master 26f8484f の上、12-19、利用者「この案で実装」）。`cmdline://` の保存先。操作ごとのコマンドをオプション（`--cmdline-list-command` / `-get-` / `-put-` / `-delete-` / `-create-folder-command`）で渡す。コマンドは rclone と同じ規則で引数に分け、シェルを通さずに起動する。`{path}` `{remotename}` `{remotepath}` `{localfile}` は分けたあとで埋める。一覧は `rclone lsjson` 形式の JSON。成功と「無い」の終了コードを指定できる。タイムアウトや取り消しのときは、子プロセスごと止める。
- **決めたこと（理由）**: Issue の設定ファイル案ではなくオプションにした（画面の詳細オプションと設定の書き出しに乗るので）。改名は作らない（範囲を絞るため）。`QuerystringMasking.DestinationOptions` には足さない（このバックエンドにはパスワードのオプションが無く、守るものが無いため）。引数の分け方は `Rclone.ParseOptionTokens` の写し（バックエンド同士の参照を避けるため。Utility へ移すのは別 PR）。波かっこを含む文言は引数で渡す（引数のない `LC.L` は、Mock では Format を通し、Mo では通さず、表示が食い違うため。この食い違い自体は既存で範囲外）。
- **確かめたこと**（12-19、Windows、**検証済み**）: `CommandLineBackendTests` 42 件が緑（偽のツールは Windows では .cmd、それ以外では sh）。子プロセスを止める処理を外すとタイムアウトのテストが赤、「無い」の読み替えを外すと 2 件が赤。CLI の `help cmdline` と、CLI でのバックアップ（無いフォルダーを作る）・復元（バイト一致）。関係する 86 件が緑。新しいプロジェクトとテストのファイルに警告なし。sh の偽ツールは Git Bash の sh で単体で動かした。
- **未検証**: Linux と macOS でのテストの実行（CI 任せ）。
- **documentation**: `docs/cmdline-destination`（fork に push 済み、新しいページ command-line-tool-destination.md と SUMMARY・一覧への追加）。版の「canary VERSION (DATE)」は、出たあとに埋める。
- **PR**: 開いている PR がマージされてから（利用者 12-19「一旦、またPRがマージされてから出そうと思います」）。本文は `pr-drafts/feature-cmdline-backend.md`。出したら、documentation の PR 番号を本文に入れる。

### `feature/imap-source`

- **内容**: Part of #8308（master 7b141ba2 の上、12-14、利用者の指示「IMAP のソースも実装を進めて」）。`imap://` のソース（`SourceProvider/Builtin/IMAP`）。フォルダーはフォルダー、メールは `<uid>.eml`（BODY.PEEK[] の原文）。フォルダーは読み取り専用で開くので既読にならない。URL のパスでフォルダーを絞る（`/` はサーバーの区切りに読み替える）。`use-ssl` で 993 番の TLS、無ければ 143 番で STARTTLS があれば使う。フォルダー名は `%XX` でエスケープ（`%/\:*?"<>|`、制御文字、先頭の空白、末尾の空白とドット）。一覧のときの UIDVALIDITY を読むときに照合し、変わっていたら読まない。MailKit 4.18.2 を SourceProvider.Builtin に足した（送信モジュールと同じ版）。
- **決めたこと（理由）**: `imaps://` は作らない（ローダーが `s` 付きのスキームでプロバイダーを作らないので、ほかのバックエンドと同じ `use-ssl` にした）。`use-ssl` が無いときは STARTTLS を「あれば使う」（MailKit の既定と同じ。必須にするかは PR で聞く）。一覧はバックアップの始めに全部読む（PostgreSQL と同じ形、メール 1 通あたり数十バイト）。
- **確かめたこと**（12-14、Windows、**検証済み**）:
  - `ImapSourceProviderTests` 12 件と `ImapUidValidityTests` 3 件（前者は偽のセッションでツリー・読み込み・絞り込み・オプション・ローダーからの生成）。関係する 69 件が緑。IMAP のファイルに警告なし。
  - Dovecot 2.4.5（`dovecot/dovecot`、利用者の許可でダウンロード、Docker）に CLI で: 6 フォルダー（日本語、`Odd: name.`、子だけの `Work`）と 6 通（400 KB の添付付きを含む）をバックアップし、復元した 6 通は IMAP で取った原文とバイト単位で一致。バックアップのあとも `\Seen` は付かない。`use-ssl`＋`/Work` で `Projects/1.eml` だけ。証明書のオプションなしは TLS エラーで止まる。1 通追加・1 通削除のあとの 2 回目は「追加 1・削除 1・変更 0」。
  - UIDVALIDITY（12-14、`ImapUidValidityTests` 3 件、台本どおりに答える IMAP サーバーを MailKit につないだもの）: 2 回目の EXAMINE で値が変わると、そのメールは `UID FETCH` せずに `ImapUidValidityChangedException`。バックアップ全体では「Warning」で、変わったフォルダーのメールは入らず（FileProcessingFailed の警告に理由）、変わらないフォルダーの 1 通は入る。本文は `BODY.PEEK[]`、開くのは EXAMINE だけ。照合を外すと 2 件が赤、戻すと緑。
  - 実サーバーでの UIDVALIDITY（12-14、Dovecot 2.4.5 を利用者の指示で再ダウンロード、`MailKitImapSession` を直接動かすプローブ `dotnet run probe.cs`）: 一覧のあと別フォルダーを開いてから `Box` を作り直す（新しいメールが同じ UID 1）と `ImapUidValidityChangedException`。`Box` を開いたまま作り直すと、Dovecot が「Mailbox was deleted under us」で接続を切り `ImapProtocolException`、同じセッションで読み直すと接続し直して `ImapUidValidityChangedException`。どちらも新しいメールは読まれない。直すところはなし。ほかのサーバーが開いたままのフォルダーの作り直しにどう答えるかは見ていない（**推測**では、RFC 3501 で UIDVALIDITY が変わったら UID は使えないので、同じように切るか値を知らせる）。
- **未検証**: fork の CI（Actions が無効）。画面（ngclient・ngax）でこのソースを選ぶ欄は無い（URL で指定するソースの欄があるかは見ていない）。
- **PR**: 出すのを控えている（理由: 開いている PR が多かったため。利用者 12-19「出せるタイミングがあれば出したい」）。本文は `pr-drafts/feature-imap-source.md`（12-14）。

### `feature/ngax-pause-on-metered-connection`

- **内容**: ngax の設定画面に「Pause on metered connections」のチェックボックス（#8391 のサーバー設定）。
- **PR**: [#8401](https://github.com/duplicati/duplicati/pull/8401)（12-18、`Part of #5482`）。rebase 後に Playwright `ngaxPauseOnMeteredConnection.spec.ts` が合格（master のサーバー、**検証済み**）。master の ngax では落ちる（12-18 の rebase 前に確認）。

### `feature/ngax-yandex-disk`

- **内容**: Part of #1918（master 26f8484f の上、12-19、利用者「ngax にも足す」）。ngax の宛先の一覧に「Yandex Disk」（WebDAV の写し、Nextcloud と同じ作り）。欄はユーザー名・アプリのパスワード・フォルダー。URL は `webdav://webdav.yandex.ru/<フォルダー>?…&use-ssl=true` で、SSL は詳細オプションで外しても常に付ける。保存済みの `webdav.yandex.ru` / `webdav.yandex.com`（大文字小文字は問わない、webdavs も）の URL はこの欄で開く。ngclient 側は ngclient#1016。
- **確かめたこと**（12-19、Windows、**検証済み**）: Playwright `ngaxYandexDisk.spec.ts` 3 件と `ngaxNextcloud.spec.ts` 3 件が合格（作業中の webroot を出すサーバー）。Yandex の判定を外すと「opens a Yandex Disk WebDAV url」が赤。画面に欄が出ることを目で確認。
- **未検証**: 実際の Yandex アカウントでの接続（アカウントが無いため）。
- **PR**: #8402（ngax の RAID 0）がマージされてから（同じ 2 か所、テンプレートの一覧と `EditUriBuiltins.js` の末尾を変えるので、同時に開かない決まり）。その後 rebase して出す。本文は `pr-drafts/feature-ngax-yandex-disk.md`。

### `feature/ngax-raid0-destination`

- **内容**: ngax の宛先の画面に RAID 0 専用の欄（宛先 URL の一覧、追加・削除、2〜10 個、番号を詰めて組み立て、入れ子や URL でないものは保存しない）。今は汎用のサーバー・パス・ログインの欄で出てしまう。
- **PR**: [#8402](https://github.com/duplicati/duplicati/pull/8402)（12-18、`Part of #479`）。rebase 後に Playwright `ngaxRaid0Destination.spec.ts` 5 件が合格（master のサーバー、**検証済み**）。実際の画面からローカルフォルダー 2 つで接続テストが成功（rebase 前、**検証済み**）。
- **伏せ字の直し**（12-18、ngclient の子セッションが同じ不具合を見つけたので確かめた）: 保存済みの RAID 0 を開くと、サーバーは宛先を `***************` で送り、保存時にオプションの番号ごとに戻す（`QuerystringMasking.Unmask`）。前の作りは「Destination 1 is not a URL」で保存できなかった（**検証済み**、実際のサーバー）。直した後は、伏せ字はそのまま受け付け、番号は一覧の位置で固定（途中の空欄はエラー、伏せ字より前は削除できない）。実際のサーバーで開いて保存でき、3 つ目を足して保存したあと保存された URL は a・b・c の順、バックアップも成功（**検証済み**）。

### `feature/raw-byte-file-names`

- **内容**: Fixes #6621・#4753（master 7b141ba2 の上、12-15、利用者の指示「B案で実装だけしておいて」）。名前の符号化 `RawFileName`（UTF-8 として不正なバイトを U+EF00+バイト、本物の U+EF80〜U+EFFF は 3 バイトを同じく逃がす）。Linux では .NET の一覧に U+FFFD かこの範囲の文字があるときだけ Mono.Unix で一覧し直し、その形のパスは `RawPathIO`（libc）で開く・調べる・作る・動かす・消す（`SystemIOLinux`・`NoSnapshotLinux`・`LinuxSnapshot`・`PosixFile`）。dlist の manifest に `"FileNames": "raw"`（Linux で書いたときだけ。`Version`・`Encoding` は変えない）。Linux で印のない dlist を読むときは `FromLegacy` で新しい形にする。DB の版 24 は Linux で `PathPrefix.Prefix`・`FileLookup.Path` のこの範囲の文字を新しい形に書き直す（コードのフック。`IDbSchemaUpgrade` にトランザクションを渡すよう変えた。Microsoft.Data.Sqlite は保留中のトランザクションがあると各コマンドに要るため）。
- **決めたこと（理由）**: Windows・macOS は新しい形を書かず読み替えもしない（macOS の APFS は不正な UTF-8 の名前を作れず、Windows の名前は UTF-16 なので、変えると今の動きが壊れるだけ）。Linux のバックアップを Windows で復元すると私用領域の文字のまま出る（古い版と同じ）。`--snapshot-policy` の LVM（`LinuxSnapshot`）は同じ経路にしたが動かしていない。生の名前の作成時刻は stat に無いので ctime と mtime の古いほう（**推測**で .NET に近い値）。シンボリックリンク先の古い値（readlink が既に崩していたもの）は読み替えない。
- **確かめたこと**（12-15、**検証済み**）:
  - Windows: `RawFileName` 10 件（ランダムなバイト列 20 万件の往復、正しい名前はそのまま、衝突しない）、`RawFileNameVolumeTests` 4 件（manifest の印、印のない dlist、`dont-read-manifests` でも印を読む、DB の書き直し）、`DatabaseUpgraderTests`（最新を 24 に、23 の索引を消して戻す試験は 22 まで戻すよう変更）の計 27 件が緑。触ったファイルに警告なし。
  - WSL（Ubuntu-Preview、ext4、dotnet 10.0.401）: 同じ 27 件＋ `RawFileNameBackupTests`（Linux だけ）の 28 件が緑。後者は Latin-1 の 2 つの名前（.NET ではどちらも `M U+FFFD ller.txt`）、不正な名前のフォルダーの中のファイル、本物の U+EFFC の名前、生の名前のシンボリックリンクをバックアップ・復元し、`find -printf` で見た復元先のバイト列と中身が元と一致、警告 0。一覧だけを .NET に戻すと赤（追加 5 件のはずが 1 件）、戻すと緑。
- **未検証**: fork の CI（Actions が無効）。LVM スナップショット。macOS。大きな DB での版 24 の時間（GLOB で絞ってから書き直すので、該当の無い DB は 1 回の走査）。
- **kenkendk の返事**（12-15、[コメント](https://github.com/duplicati/duplicati/issues/6621#issuecomment-7728561545)）: 方針と範囲は良い。版の番号は上げず、印は manifest の `path-encoding: 1` のようなもの。`PathString` を先に別の PR で（`chore/path-string`、#8343）。Linux と macOS を同時に、Windows は後で。
- **作り直し**（12-18、利用者の指示「1 と 2 を実装する」、master f9fa8e5f の上、06e770e6）: `PosixFile`・`SystemIOLinux` は master の版に `PathString` の形で入れ直した。印は manifest の `"PathEncoding": 1`。`RawFileName.IsInUse`（Linux と macOS）で条件をそろえた。`RawPathIO` の `AT_FDCWD` は Linux の値（-100）を決め打ちしていたので、Mono.Unix の `Syscall.AT_FDCWD`（OS ごとの値をネイティブから読む）に替えた。#8322 の警告は、生の名前で一覧し直すと出なくなるので、`UndecodableNameTests` を「バックアップされる」「フィルターで外せる」に直した（警告の仕組みは残す）。Windows で 27 件、WSL で 43 件合格（**検証済み**）。**macOS は未検証**（利用者の Mac で確かめる依頼文を 12-18 に渡した）。
- **PR**: [#8387](https://github.com/duplicati/duplicati/pull/8387)（12-18、f5274425）。macOS では作成日時が戻らない不具合が見つかり、Mac 側で直した（`RawPathIO` で birth time を .NET 経由で読み書き）。それを 1 コミットにまとめて出した。macOS で単体テスト 41 件合格、CLI でのバックアップと復元で名前・中身・作成日時・更新日時がバイト単位で一致（**検証済み**、Mac 側の報告）。Windows で 27 件、WSL で 43 件合格（**検証済み**）。残り: `SystemIOLinux` の `DirectoryMove`・`EnumerateFiles`・`EnumerateDirectories`・`GetFiles(pattern)`・`FileCopy` には分岐がないが、使っているのはファイルバックエンド（Duplicati が付けたボリューム名）だけか、使われていない（grep で確認）。
- **レビュー対応**（12-18、[kenkendk のレビュー](https://github.com/duplicati/duplicati/pull/8387#issuecomment-7835655132)）: 版 24 をやめ、ローカル DB の `Configuration` の `path-encoding = 1` に。Linux と macOS ではキーの無い DB を開いたとき 1 回だけ書き直す（`RestoreTestHistory` も、長いパスから順に。一意索引の衝突を避ける）。dlist の `PathEncoding` は OS でなくキーから。Windows での recreate は印のある dlist でキーを付ける。サーバー DB のソースとフィルターも 1 回書き直す（正規表現と `@path|url` の URL は残す）。一覧は全項目を見て決める（UTF-8 でない名前のフォルダーへのリンクが消えていた。`ALinkToAFolderWithANameThatIsNotUtf8IsBackedUp`）。そのぶん `GetDirectories`・`GetFiles` ごとに一覧が 1 回増える。ダウングレードして再アップグレードする場合は対応しない（kenkendk も同意）。Mac 側で作った追加コミットを、利用者の指示（「jam名義」「元のコミットをmasterからrebaseしてpush」）で作者を変えて master 18575170 の上へ（3a2764e5・5db7656d）。Windows 33 件合格・3 件スキップ、WSL 51 件合格・1 件スキップ（**検証済み**）。Linux（Docker）326 件・macOS は rebase 前に Mac 側で実行。PR 本文を更新した。kenkendk への返信を投稿した（12-18、利用者の承認「投稿する」、[コメント](https://github.com/duplicati/duplicati/pull/8387#issuecomment-7842571364)）。



### `fix/webdav-collection-href`

- **内容**: #8395。WebDAV の一覧で、`href` が `/` で終わる項目もフォルダーとする（前は最初の `propstat` の `resourcetype`・`iscollection` だけで決めていた）。1&1 では既存のフォルダーが `Test-Unterordner/` という名前のファイルとして出て、同期が「安全でない名前」で飛ばし、作り直そうとして 405 になる。stable 2.4.1.2 にもフォルダーの末尾の `/` を外す処理はあるので、フォルダーと報告されていなかったことになる。
- **確かめたこと**: **検証済み**（12-18、Windows）: 新しい `WebDavListCollectionTests` 5 件のうち、属性で印の無い 3 件は master で落ち、直したあとは通る。WebDAV のテスト 82 件が合格。1&1 の実際の応答は見ていない（**未検証**）。
- **PR**: [#8405](https://github.com/duplicati/duplicati/pull/8405)（12-18、利用者の指示「実装して修正出来るものであればPRまで」、`Fixes #8395`）。

### `chore/test-runner-packages`

- **内容**: 依存関係のメジャー更新の 1 本目（master 26f8484f の上、12-19、利用者「実行の道具から作る」）。UnitTest の Microsoft.NET.Test.Sdk 17.14.2→18.13.0（CVE-2026-105544 の修正入り）、NUnit3TestAdapter 5.2.0→6.4.0、coverlet.collector 6.0.4→10.1.1。コードの変更なし。PR の下書きは `pr-drafts/chore-test-runner-packages.md`。
- **確かめたこと**（12-19、Windows、**検証済み**）: ビルドのエラー 0、警告は master と同じ。`tests.yml` の絞り込みで `FullyQualifiedName~DeleteTests` が新旧とも 40 件合格。プロジェクト経由の実行で `coverage.cobertura.xml` が出る。adapter 6 では `--list-tests` が `--filter` に従う（5.2 は全 6,241 件を出していた）。
- **続き**（同じ `Duplicati.UnitTest.csproj` の隣の行を変えるので、これがマージされてから作る）:
  - NUnit 5: ビルドのエラー 528 件・78 ファイル。`StringAssert`・`CollectionAssert` が `NUnit.Framework` へ（機械的に直る、77 ファイル）。`Assert.ThrowsAsync`・`CatchAsync`・`DoesNotThrowAsync` が Task を返すので全部 `await` に（結果を使わない呼び出しはビルドが通り、検査されずに緑になるおそれ。await 無しは 267 か所・108 ファイル）。
  - Testcontainers 3.10→4.17（UnitTest 3 ファイル、LiveTests 4 ファイル）: `DockerClientConfiguration` が無い、`WithResourceMapping`・`CopyAsync` の 3 番目が uid に、`UntilPortIsAvailable` の削除、`ExecAsync` の戻り値。確かめるには Docker のイメージが要る（利用者の承認）。
  - LiveTests: MSTest 2.2.10→4.5.3、Test.Sdk 17.14.2（未調査）。
- **気づいたこと**（変更とは別、未対応）: `tests.yml` の `ClassName!~SecretProviderSetSecretTests` は NUnit では効かない（`ClassName` は MSTest の項目。adapter 6 の `--list-tests` で、その絞り込みでも同クラスの 10 件が出た）。

### `chore/nunit-5`

- **内容**: `chore/test-runner-packages` の上に積んだ（12-19、利用者「今のうちにこのブランチから積んで実装して」）。PR は土台がマージされてから、rebase して出す（積んだ PR は出さない）。nunit 4.6.1→5.0.0。`Assert.ThrowsAsync`・`CatchAsync`・`DoesNotThrowAsync` を全部 `await`（407 か所、うち 1 か所は `(await …).Message`）、それを含むメソッド 210 個を `async Task` に、async になった補助メソッド 7 個（`AssertTimesOut` ×3、`Upload`、`ListDrive`、`ListCloudStorage`）の呼び出しにも `await`。`StringAssert`・`CollectionAssert` の別名を `NUnit.Framework` に。`Has.*.Matches` の述語に null の確認（7 か所）。205 ファイル。書き換えは scratchpad のスクリプト（`await-asserts.js`・`make-async.js`）で、コンパイラーのエラーから回した。
- **確かめたこと**（12-19、Windows、**検証済み**）: ビルドのエラー 0、警告は master と同じ。書き換えを含む 14 クラス 108 件が 34 秒で合格。触ったクラス全部（約 220、CI の除外付き）も流したが 2.5 時間を超えたので止めた（それまでの失敗は Docker を使う `Test_ImageFileRestore_FullDisk_VirtualDisk(vhd)` の HTTP の時間切れ 1 件だけ。master で同じか未確認）。
- **PR の前に**: Linux・macOS を含む全体は CI で見る。

### `chore/testcontainers-4`

- **内容**: `chore/nunit-5` の上に積んだ（12-19、利用者「次の更新実装を」）。Testcontainers 3.10.0→4.17.0（UnitTest と LiveTests）。イメージを `ContainerBuilder` のコンストラクターへ、Docker のクライアントは `GetDockerClientBuilder().Build()`（`DockerClientConfiguration` は Docker.DotNet 4 で無い）、resource mapping と `CopyAsync` は `fileMode:` と `DirectoryPath`/`FilePath`、`UntilPortIsAvailable`→`UntilInternalTcpPortIsAvailable`、exec の終了コードが nullable、SFTP の一覧のテストは `container.PauseAsync` に（自前の Docker クライアントをやめた）。11 ファイル。
- **確かめたこと**（12-19、Windows、Docker Desktop 29.10、**検証済み**）: 両方のビルドでエラー 0。UnitTest の警告は master と同じ、LiveTests は 0。手元にあったイメージで `PrometheusReadsTheMetricsOfABackupAsync`（17 秒）と `HcVaultProvider_SetSecret_Works_WithTestcontainers_Async`（5 秒）が合格（`TESTCONTAINERS_RYUK_DISABLED=true`、新しい Ryuk のイメージを取らないため。イメージの取得は 0）。
- **LiveTests**（12-19、利用者の承認でイメージを取得、**検証済み**）: FtpTests 2/2・SshTests 3/3（コンテナーの一時停止を使う一覧のタイムアウトのテストを含む）・WebDavTests 2/2・S3RustfsTests 1/1 が合格。SMBTests 0/2 は Windows 自身が 445 番を使っていてコンテナーの公開ができないため（`ports are not available ... 0.0.0.0:445`）。master（26f8484f）を別フォルダーにビルドしても同じ理由で 0/2 なので、この変更とは関係ない。SMB は CI（ubuntu）で確かめる。
- **未検証**: ディスクイメージの qemu のテスト（コンテナー内で apk の取得が要る）。
- **残り**: `TestContainers.Container.Abstractions` 1.5.4（別のパッケージ、コードでは使っていない）は触っていない。

### `chore/mstest-4`

- **内容**: `chore/testcontainers-4` の上に積んだ（12-19、利用者「次の更新実装を」、MSTest 4 のダウンロードは利用者の承認）。LiveTests の MSTest.TestFramework/TestAdapter 2.2.10→4.5.3、Microsoft.NET.Test.Sdk 17.14.2→18.13.0。コードの変更なし。
- **確かめたこと**（12-19、**検証済み**）: ビルドのエラーと警告 0。CI と同じ形（slnx に `--filter="ClassName~X"`）で SshTests 3/3・WebDavTests 2/2・S3RustfsTests 1/1・FtpTests 2/2 が合格（MSTest では ClassName が効く）。AzureTests は資格情報が無くて失敗、PreliminaryTests は Testcontainers Desktop/Cloud でないので失敗。どちらも master のビルドで同じ失敗。

### `chore/remove-unused-packages`

- **内容**: `chore/mstest-4` の上に積んだ（12-19、利用者の依頼「使っていないものをまとめて削除」）。15 の csproj から使っていないパッケージの参照を 20 本消した: Newtonsoft.Json（AutoUpdater・Snapshots・Server・AliyunOSS・Dropbox・Filen・Mega・OpenStack・Storj）、SMBLibrary.Win32（SMB）、Handlebars.Net（Builtin、使うのは ResultSerialization）、AWSSDK.SecretsManager.Caching（SecretProvider）、Server の Microsoft.Win32.SystemEvents・System.Drawing.Common・System.Security.Principal.Windows、WebserverCore の Microsoft.AspNetCore.HostFiltering、TestContainers.Container.Abstractions（UnitTest・LiveTests）、LiveTests の Microsoft.Extensions.Logging(.Console)。
- **選び方**: 全 165 本の参照について、パッケージの公開名前空間を手元のキャッシュから読み、各プロジェクトのソースと突き合わせた（候補 29）。csproj にコメントのある版の固定（Builtin・WindowsModules の System.Drawing.Common、SecretProvider の Pkcs、WebserverCore の MCP、Server の EventLog）、PackageRef プロジェクト（版を強制するためのもの）、Storj の SQLite 一式（ネイティブのライブラリーの版合わせ）、使っている MCP は残した。
- **確かめたこと**（12-19、**検証済み**）: Duplicati.slnx と LiveTests のビルドでエラー 0、警告は master と同じ。全 deps.json を消す前後で比べ、消えたのは SMBLibrary.Win32・AWSSDK.SecretsManager.Caching（41〜42 の出力）とテストの TestContainers.Container.Abstractions とその依存だけ。ほかは別のプロジェクト経由で同じ版のまま残る。消えた 2 つの名前はリポジトリーのどこにも文字列で出てこない（インストーラーの一覧なども無い）。SMB・SecretProvider・ReportModuleTests の単体テスト 97/97 合格。
- **メモ**: 依存の調査のグループ C の「AWSSDK.SecretsManager.Caching 2→3」は、これで不要になる。

### `chore/artalk-xmpp-2`

- **内容**: `fix/ssl-validator-keeps-certificate` の上に積んだ（12-19、利用者「次の更新実装を」、2.20.3 のダウンロードは利用者の承認）。Artalk.Xmpp 1.0.5→2.20.3（net10.0 向け、依存なし）。Builtin の csproj から、Artalk 1.0.5 の依存の版を強制するためだけの System.Drawing.Common とそのコメントも消した。fix がマージされてから PR にする。
- **確かめたこと**（12-19、**検証済み**）: コードの変更なしでビルドが通る（Duplicati.slnx の警告は master と同じ）。`SendJabberMessageCertificateTests` の `ACertificateWithAGivenHashIsAcceptedAsync` が 2.20.3 だけで失敗（1.0.5 では 3/3 合格）→ fix を当てると 3/3 合格（Artalk 2 も検証のコールバックの後で証明書を読み直す）。fix の上で XMPP・Jabber・モジュール・証明書の単体テスト 47 合格・1 スキップ。System.Drawing.Common を消すと 10 の出力（CommandLine・BackendTester・DatabaseTool・RestAPI・WebserverCore など）の deps.json から消えるが、ソースに System.Drawing を使う箇所は無い（grep 0 件）。パッケージの content（Examples.xml・favicon.ico）はビルドにも Server の publish にも出ない。
- **未検証**: 実際の XMPP サーバーへの送信（Docker のイメージのダウンロードが要る）。
- **注意**: Builtin の csproj は `chore/remove-unused-packages`（Handlebars の行）と `chore/mailkit-5`（MailKit の行）も変える。近い行なので、同時に PR を開かず、先にマージされたほうに合わせて rebase する。

### `chore/fluentftp-55`

- **内容**: `fix/ssl-validator-keeps-certificate` の上に積んだ（12-19、利用者「次の更新実装を」、FluentFTP 55.1.0 のダウンロードは利用者の承認）。FluentFTP 54.2.1→55.1.0 の 1 行。fix がマージされてから PR にする。確かめたことは下の fix の節。

### `fix/ssl-validator-keeps-certificate`

- **内容**: master から（12-19）。 `SslCertificateValidator` が受け取った `X509Certificate2` を `using` で破棄していたのを直す（自分で作った証明書だけ破棄）＋回帰テスト `PinnedHash_LeavesTheCallersCertificateUsable`。その上に `chore/fluentftp-55`（FluentFTP 54.2.1→55.1.0、1 行）。**fix を先に PR にし、マージ後に fluentftp を出す**（積んだ PR は出さない）。
- **理由**: FluentFTP 55.1 はデータ接続の証明書を制御接続のものと比べるため、検証イベントの後に証明書を読み直す。Artalk.Xmpp 2 も同じく読み直す（`chore/artalk-xmpp-2` の節）。コミットの説明に両方を書いた（12-19 に説明だけ変更）。破棄済みなので `--accept-specified-ssl-hash` の FTPS が `m_safeCertContext is an invalid handle` で失敗した。54.2.1 では読み直さないので表に出なかった（master の既存の不具合）。
- **確かめたこと**（12-19、**検証済み**）: 新しいテストは修正前に赤（invalid handle）、修正後に緑。証明書と FTP の単体テスト 95 合格・1 スキップ。sftpgo の FTPS（Explicit、System の TLS）で 54.2.1 と比べた: accept-any 合格／合格、ハッシュ指定 54 合格・55 失敗→修正後合格、違うハッシュは両方で拒否。Duplicati.slnx の警告は master と同じ。
- **別件（未着手）**: `--ftp-tls-implementation=BouncyCastle` はこの sftpgo では 54・55 とも失敗（`The FTPS control connection did not provide a resumable TLS session`）。更新とは関係ない。FluentFTP.BouncyCastle 1.0.0 は FluentFTP 48.0.3 向けに作られたまま（新しい版は無い）。55.0 で FluentFTP 本体に BouncyCastle のストリームが入ったと書かれているが、本体の依存には BouncyCastle が無く、未確認。

### `chore/mailkit-5`

- **内容**: master から（12-19、利用者「次の更新実装を」、MailKit/MimeKit 5.1.1 のダウンロードは利用者の承認）。MailKit・MimeKit 4.18.2→5.1.1（Builtin と Office365）。MailKit 5 で `Send(message)` が `MailKit` 名前空間の拡張メソッドになったので、SendMail.cs に `using MailKit;` を足しただけ。
- **確かめたこと**（12-19、**検証済み**）: Duplicati.slnx（Office365 を含む）のビルドでエラー 0、警告は master と同じ。SendMail・テストメール（ローカルの SMTP サーバーに実際に送る `TestEmail*` 5 本を含む）・レポート・証明書の単体テスト 101 合格・1 スキップ。
- **挙動の変化**（**ドキュメント根拠**、MimeKit 5.1 のリリースノート、手元では未検証）: ドメインの無い宛先（`user` だけ）は解析で拒まれる。SendMail では警告「宛先が無効」になり、宛先が 0 なら送らずにエラー（これまでも SMTP では届かない宛先）。差出人はドメインが無いと宛先のドメインを足してから解析するので影響なし。IDN のドメインは punycode のまま返るようになった（MX の検索にはむしろ正しい）。
- **未検証**: Office365 の復元（`MimeMessage.LoadAsync`）の実行。ビルドだけ。

### `chore/swashbuckle-11`

- **内容**: master から（12-19、利用者「次の更新実装を」、Swashbuckle 11.0.1 と Microsoft.OpenApi 3.11.0 のダウンロードは利用者の承認）。Swashbuckle.AspNetCore 10.3.1→11.0.1 の 1 行（Microsoft.OpenApi は 2.7.5→3.11.0 になる）。コードの変更なし。
- **確かめたこと**（12-19、**検証済み**）: Duplicati.slnx のビルドでエラー 0、警告は master と同じ。Swagger は Debug ビルドだけで有効でテストが無いので、一時的なプローブのテスト（`WithAuthenticatedServerAsync` で `/swagger/v1/swagger.json` と `/swagger/index.html` を保存、コミットには入れていない）で更新の前後を比べ、どちらも 200 でバイト単位で同じ（swagger.json 193,490 バイト、`openapi: 3.0.4`）。

### `chore/credentialmanager-3`

- **内容**: master から（12-19、利用者「次の更新実装を」、3.0.14 のダウンロードは利用者の承認）。Meziantou.Framework.Win32.CredentialManager 1.7.18→3.0.14 の 1 行。依存なし。使う `ReadCredential`/`WriteCredential` の形は同じ（両版の XML ドキュメントで比較、3.0 は `TryDeleteCredential` が増え、古い TFM が無くなっただけ）。
- **確かめたこと**（12-19、**検証済み**）: Duplicati.slnx のビルドでエラー 0、警告は master と同じ。一時的なプローブのテスト（コミットに入れていない）で、存在しないキーの読み取りが両版とも `KeyNotFound` になることを確かめた（実際に Win32 を呼ぶ）。
- **未検証**: 書き込み（`SetSecretAsync`）。利用者の資格情報マネージャーに項目が増えるので実行していない（12-19、利用者に説明済み）。

### `chore/sshnet-agent-2026`

- **内容**: master から（12-19、利用者「次の更新実装を」、2026.0.0 のダウンロードは利用者の承認）。SshNet.Agent 2024.2.0.1→2026.0.0 の 1 行。2024.2.0.1 は SSH.NET 2024.2 向けで、バックエンドはすでに SSH.NET 2026.0.1 を使っていた。2026.0.0 は SSH.NET [2026.0.0, 2027) 向け。
- **確かめたこと**（12-19、**検証済み**）: Duplicati.slnx のビルドでエラー 0、警告は master と同じ。一時的なプローブ（コミットに入れていない）で、動いている Windows の ssh-agent から鍵の一覧（数だけ）が両版とも取れた。Pageant は動いていないので両版とも「見つからない」（新しい版は `SshAgentException`、どちらも `GetPrivateKeySources` の catch で verbose ログ）。LiveTests の SshTests 3/3、SSH/SFTP の単体テスト 42/42 合格。
- **未検証**: エージェントの鍵で実際に認証すること（利用者の鍵を受け付けるサーバーが無い）。

### `chore/bannedapianalyzers-5`

- **内容**: master から（12-19、利用者「次の更新実装を」、5.6.0 のダウンロードは利用者の承認）。Microsoft.CodeAnalysis.BannedApiAnalyzers 4.14.0→5.6.0 の 1 行（Library.Main、`BannedSymbols.txt` で SlowQueryMonitor を通らない DB 呼び出しを禁止）。
- **確かめたこと**（12-19、**検証済み**）: アナライザーの参照を読むと 4.14.0 は Microsoft.CodeAnalysis 3.11、5.6.0 は 4.12（と Workspaces 4.12）。一時的に `DbCommand.ExecuteNonQueryAsync()` を書くと両版とも `error RS0030` で止まる（手元は SDK 11）。Duplicati.slnx のビルドでエラー 0、警告は master と同じ。
- **推測**: CI の .NET 10 SDK のコンパイラーは 4.12 より新しいので読み込める。手元に SDK 10 が無く未検証、PR の CI で分かる。

### `chore/google-secretmanager-3`

- **内容**: master から（12-19、利用者「次の更新実装を」、3.1.0 と Google.LongRunning 3.5.0 のダウンロードは利用者の承認）。Google.Cloud.SecretManager.V1 2.8.0→3.1.0 の 1 行。新しい依存は Google.LongRunning 3.5.0（Gax.Grpc は 4.13.1 のまま）。コードの変更なし。
- **確かめたこと**（12-19、**検証済み**）: Duplicati.slnx のビルドでエラー 0、警告は master と同じ。`SecretManagerServiceClientBuilder` から作るオプションの一覧を一時的なプローブ（コミットに入れていない）で比べ、両版とも同じ 14 個（名前・型・既定値・選択肢）。SecretProvider の単体テスト 39/39 合格。
- **未検証**: Google Cloud への実際の通信（`GcsProvider_SetSecret_Works_Async` は `DUPLICATI_TEST_GCS_URL` が無いと飛ばされ、手元に環境が無い）。

## 待つ枝

### `test/system-volume-information-excluded`

- **内容**: Related to #4045（12-05 に kenkendk が PR なしで閉じたので、利用者の判断「Closes を外して残す」で PR の下書きの `Closes` を `Related to` に替えた。コミットには Issue の行が無い）。テストだけ（直したのは #7258）。ドライブ直下の System Volume Information（隠し・システム）を列挙前に外し、同じ名前のふつうのフォルダーと下の階層のものは残す。Windows のみ。
- **PR**: [#8404](https://github.com/duplicati/duplicati/pull/8404)（12-18）。**注意**: この節には「#7258 が stable に入るまで出さない」とあったが、12-18 に見落として出した。#7258 は beta 2.4.2.0・2.4.2.1 には入っているが、stable 2.4.1.2 には入っていない（`git tag --contains`、12-18）。利用者の判断（12-18）「Keep it open」で開けたままにする。rebase 後に 2 件合格（**検証済み**）。
- **確かめたこと**: **検証済み**（11-22）: 除外を無効にすると赤（`Expected: False But was: True`）、master で緑（2 件）
