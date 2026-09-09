# やらない・保留にしたものと理由

決めたことだけを書く。決めたら必ず理由を書く（利用者の指示 11-28）。状態が変わったら行を消すか直す。
Issue はどれも 12-17 に open を確認した。

## 実装しない・今はしない

| 対象 | 判断 | 理由 |
|---|---|---|
| #8283（kenkendk の「Mask server settings as well」、open）の CodeQL の指摘「Clear text storage of sensitive information」（`Duplicati/Library/Utility/TempFileStream.cs:95`、high） | 何もしない・コメントしない（12-12、誤検知で #8283 が原因ではない） | **検証済み**（12-12、CodeQL 2.27.6 をローカルで、build-mode none、csharp-code-scanning スイート）: master 8cde6b0a と #8283 の head d1141b10 の両方で同じアラートが出た（同じ fingerprint `d49b1aa78c66848c:1`、行番号を除けば同じ 4 つの経路、CI の 10 個の出どころは master と同じ）。経路は `ConnectionStrings.cs` の `Unmask` → `Connection.cs` で `BaseUrl` を `EncryptedFieldHelper` で暗号化 → `AESStringEncryption` の `MemoryStream` → `Utility.CopyStream` の `target.Write`。実際の書き先は AES の暗号化ストリーム（中身は暗号文、出力は MemoryStream）なのに、CodeQL は `Stream.Write` の上書きとして `TempFileStream.Write`（#8114 で足した同期の上書き）を選んでいる。同じ流れの `Utility.cs:116` のアラートも master にある。GitHub が「新しい」とした理由は**推測**（経路の `Connection.cs` を #8283 が変えたため、など。アラートの API は 403 で見られない）。消すには Security タブで dismiss（maintainer の権限）。fork の Actions では実行が作られなかった（12-12、原因不明）。プローブの枝とローカルの CodeQL は利用者の指示で消した |
| #8224（kenkendk の「Harden signin tokens」、マージ済み）の CodeQL の指摘「User-controlled bypass of security check」（`signin/signin.js:89`、high） | 直さない（12-09、誤検知と判断。利用者の指示「正しいのであれば修正して PR」） | `if (token)` はアドレスの `#token=`／`?token=` があるかを見て、トークンでのサインインを試すかを決めるだけ。CodeQL が「守られている処理」とした `localStorage.setItem` は、サーバーがサインインを認めて返した `RefreshNonce` を保存するもの。認めるかはサーバーが決める（`JWTProvider.ReadSigninToken` が署名と期限を検証、`LoginProvider` が 1 回だけに制限）。**検証済み**（12-09、master 42125d61、Windows、コミットしない一時テスト）: サーバーが出していない文字列と、署名を 1 文字変えたトークンはどちらも 401、本物は 200。既存の `SigninTokenOnlyWorksOnce_Async` も緑。同じ `if (token)` は #8224 の前からあり（前は `getQueryParam` だけ）、行が変わったので「新しい指摘」として出た。指摘を消すには Security タブで dismiss する（maintainer の権限）。コードを変えて黙らせる PR は出さない |
| 1 件ずつ SQL を流すループを `TemporaryDbValueList` に置き換える（利用者の依頼「temp の書き換え」の 2 つ目） | 今はしない（12-01） | grep で見つけた 6 か所を読んだ（速さは未測定）。`LocalDatabase.cs:1404`・`LocalDeleteDatabase.cs:195` は消す版ごとの DELETE で版の数は普通は数件、`LocalListChangesDatabase.cs:455`・`LocalPurgeDatabase.cs:311` は利用者が指定したパスを準備済みの INSERT で一時表に入れるもので件数は少ない、`LocalRestoreTestDatabase.cs:606` は一時表を 2 つ DROP するだけ。`LocalListDatabase.cs:670`（フォルダーの中身を 1 件ずつ INSERT、C# で重複を除きながら）だけは件数が多くなりうるので、置き換えるなら大きなフォルダーで測ってから。#8101 は復元するファイルの数だけ DELETE していたので性質が違う |
| #5086（Proton Drive のバックエンド） | 今はしない（利用者の判断 12-01） | 12-01 に新しい要望のコメント（Unraid の Docker で rclone を挟むのが面倒）が来て調べた。**公式の C# SDK**（ProtonDriveApps/sdk、MIT）は README で第三者の本番利用はまだ不可（個人の非商用だけ）、2026 年末〜2027 年初めの暗号の方式の変更で古い実装は使えなくなる、ログインとセッションは含まない（account は incubating で公開しない）。SDK も暗号の `Proton.Cryptography` も nuget.org に無く、取得元が公開の設定に無いのでビルドもできない（12-01 に確認）。**公式の CLI**（`proton-drive` v0.9.0、`--json` と一覧・送受信・削除・フォルダー作成がある）を Rclone のバックエンドのように呼ぶ案は作れるが、サインインはブラウザーだけで、セッションは OS の秘密保管庫か pass に置くので、画面の無い Docker が難しい（推測、未確認）。偽の CLI でのテストは手元で書けるが、本物の確認には利用者のアカウントとサインインが要る。**動き出す条件**: SDK が第三者向けに一般公開されたら見直す。それまでの回避策は Rclone のバックエンド + rclone の protondrive（非公式の解析） |
| 復元の出力先の確認（`FileRestoreDestinationProvider.VerifyPath` → `Util.IsPathInsideTarget`）を軽くする | 今はしない（11-29） | 出力先の操作ごとに出力先とパスの両方を `GetFinalPath`（存在の確認とリンクの解決）していて、CPU の記録で全スレッド合計 80 秒と目立つ。ただ確認を外す `--allow-restore-outside-target-directory=true` でも 29.3・49.2 秒 → 24.2・32.6 秒と揺れが大きく、効果がはっきりしない。パスの外への書き込みを防ぐ守りの処理で 11-13 に kenkendk が触ったばかり。やるなら出力先の解決を 1 回にする案（出力先が復元中に変わると厳しくなる側）を、静かな状態で各 5 回測ってから |
| バックアップのファイルごとの問い合わせ（`FileExists`・`FileLength`・更新時刻を別々に OS に聞く）をまとめる | 今はしない（11-29） | CPU の記録で目立つのはこの 3 つだが、Snapshots の作り（`ISourceProviderEntry` の各プロパティ）を変える大きな話で、変更なしのバックアップ 11.6 秒のうちどれだけ減るかは未測定。11-28 の調べでも残りは Defender による `CreateFile` が最多（推測） |
| `RelaxedUri` の生の `+`・`RelaxedUri` の削除 | しない（メンテナーの判断が要る） | 共有のパーサーと URL の決まりそのものを変える話。フォルダー名を authority に持つ約 24 か所と、任意の URL を往復させる約 30 か所があり、呼び出し側の変換だけでは消せない（#7145 の分類） |
| `VacuumHandler` の dry run | 対象外（11-21） | VACUUM は中身を変えない |
| 復元のメモリ：ZIP の目録を閉じて開き直す | しない | 開き直すと遅くなる（#7893 の本文） |
| 一時テーブルを既定でディスクに置く | 選択肢のまま | 時間が延びる（10 万件で 479→581 秒、#7885） |
| `TempSmalllist` を `WITHOUT ROWID` に | しない | 42.4→41.0MB で効かなかった |
| DrimeCloud・Filejump がサービスに送る端末名の "Duplicati v…" | アプリ名の置き換えに入れない | 翻訳文ではなく、サービス側の表示なので別の判断が要る |
| `--restore-test-sample-percent=NaN`（Issue なし、#8082 のレビューで気づいた） | 直さない（12-01） | 範囲の確認を NaN がすり抜け、`RandomSize` の対象が 0 バイトになるはず（推測、未実行）。オプションの検証（`decimal.TryParse`）で警告は出るうえ、NaN を書く人はまずいない |
| フォーラム 22568 の私たちの投稿（#2）の GitHub のリンク（末尾の `:` が URL に入って開けない） | 直さない（利用者の判断 12-04） | 投稿は編集の期限が切れている。新しく投稿してまでリンクだけを直すと、修正の中身はもう報告者に伝わっているのに通知を飛ばすことになる |
| .NET 11 の実行時のパッケージ（`Microsoft.Extensions.*`・`System.*`・`Microsoft.Data.Sqlite` など 14 個、10.0.16→11.0.1） | 上げない（12-19） | `net10.0` に合わせた版で、上げるのは .NET 11 に移るのと同じ判断。.NET 11 は短期サポートで、次の長期サポートは .NET 12（2027-11 予定） |
| master の単体テストを毎晩流す PR（`tests.yml` に `schedule` を足す）、merge queue の提案 | 作らない・出さない（利用者の判断 12-17、理由の指定なし） | 背景: 単体テストは PR でだけ走り、master へのマージ後には走らない。merge queue は管理者の設定・必須チェック・`merge_group` が要り、PR ごとに CI がもう 1 回増える。代わりに、master が大きく進んだら、開いている PR を全部 master に合わせて手元でビルドと関連テストをする。12-17 の結果: 11 本を `5a3fb477` に合わせて衝突なし、ビルドのエラー 0、567 件合格・失敗 0・スキップ 16（Windows だけ。Linux・macOS・1 本ずつは未検証） |

## close 提案を出さないもの

| Issue | 理由 |
|---|---|
| #2411 | 根拠の Duplicati Console は有料の別サービスで、オープンソースの機能の要望を「有料のサービスがある」で閉じる提案はふさわしくない。コメント 139 件で多くの人が見ている（利用者が 11-28 に確認） |
| #6209 | 504 の報告に 12-19 に返事をしたところで、報告者の答えを待っている（WAITING.md）。シャーディングの要否は kenkendk が判断済みで、まとめ先として残している |
| #5554 | kenkendk の可変ブロックの案が生きている |
| #4709・#4795 | 前の記録の「ecd5d984 で直った」は推測だった。ecd5d984 が直した OneDrive の時間切れの抜けは 2025-03 に入ったもので、2022 年の報告の時点には無い。#4795 には Azure での同じ報告もあり、原因は不明 |
| #4783・#2641・#2419 | 根拠が弱い: #4783 はメンテナーの返事なし、#2641 は SDK の版を確かめていない、#2419 は手元では SHA512 の方が速く閉じる根拠にならない |
| #2769 | 一部だけ満たす（ひな形はメールのダイアログだけ）。出すかは利用者の判断 |

## テストを書かないもの（close の候補をテストの PR で閉じる方針の対象外）

| Issue | 理由 |
|---|---|
| #5677 | 性能や環境の話 |

## 投稿しない下書き

- `issue-drafts/non-backup-operation-notifications.md`: バックアップ以外の操作の通知の Issue 本文の案（利用者の判断 10-22: 本文の案だけで投稿しない）

## #2775 の段階 1: SQLite の一時フォルダーの環境変数は直さない（12-11）

`SQLiteLoader.SetEnvironmentVariablesForSQLiteTempDir` が、接続のたびに `SQLITE_TMPDIR`・`TMPDIR`・`TMP`・`TEMP` をプロセスに書く。SQLite の一時フォルダーは、プロセス全体の設定（環境変数か `sqlite3_temp_directory`）しかなく、接続ごとには指定できない（ドキュメント根拠: SQLite の temp_store_directory の説明、未検証）。ずれるのは、`--tempdir` の違うジョブが同時に走り、SQLite が一時ファイルを作るときだけで、そのファイルは片方のジョブの一時フォルダーにできるだけ。理由: 直す手段がプロセス全体のもの以外に無く、効果に比べて変更（一時ファイルをメモリに置くなど、動きが変わる）が大きい。並列数の設定（段階 4）の文書に「SQLite の一時ファイルは最後に始まったジョブの一時フォルダーを使う」と書くかを、その時に決める。
