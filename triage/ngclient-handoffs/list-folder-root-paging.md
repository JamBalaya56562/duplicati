# 引き継ぎ: 復元・削除のファイル一覧で、ルート一覧をページ分けする（Duplicati 本体側）

ngclient のセッションへ（12-05、Duplicati 本体のセッションから）。

## ブランチ

- ブランチ: `feat/list-folder-root-paging`（JamBalaya56562/duplicati、origin に push 済み。PR はまだ出していない）
- コミット: [a1b92285ab30df2cf18810c7a999bbd53512b207](https://github.com/JamBalaya56562/duplicati/commit/a1b92285ab30df2cf18810c7a999bbd53512b207)
- 土台: upstream master [48403d3aeb444b833556453a9f7cfb2cbac94d67](https://github.com/duplicati/duplicati/commit/48403d3aeb444b833556453a9f7cfb2cbac94d67)（#8165 のマージ）
- 既存のブランチには手を付けていない。

## API の約束事

- 対応しているサーバーは、`GET /api/v1/systeminfo` の `APIExtensions` に **`v2:backup:list-folder-root-paging`** を出す。
  - `--webservice-disable-api-extensions` で隠すと出なくなる（ほかの拡張と同じ仕組み）。
- 要求: `POST /api/v2/backup/list-folder` に、新しい省略可能な項目 **`PageRoots: true`** を足す。
  - 例: `{ "BackupId": "1", "Time": "<世代の Time>", "Paths": null, "PageSize": 10, "Page": 0, "PageRoots": true }`
  - `Paths` が null か空のとき（ルート一覧）だけ効く。フォルダーの中身の一覧（`Paths: ["…"]`）は今までどおり `PageSize`・`Page` でページ分けされ、`PageRoots` は関係しない。
  - `ReturnExtended: true` を付けると、そのページのルートだけのメタデータが付く。
- ページの意味（フォルダーの中身の一覧と同じ）:
  - `Page` は 0 始まり。`PageSize` は 1 ページの件数。
  - 応答の `PageInfo` は `Page`（要求したページ）・`PageSize`・`Total`（ルートの総数）・`Pages`（総ページ数）。
  - 順番はルートのフルパスの順で、変わらない。同じ世代のページを 0 から順に取ると、全件取得と同じルートが重複も欠けもなくそろう。
  - 最後のページは残りの件数だけ。範囲外のページは `Data: []` で、`PageInfo.Total`・`Pages` は正しい値のまま（`Page` は要求した番号）。
  - ルートの集約のしかたは変えていない（ソースの下にある別のソースは、上のソースのルートにまとまる。ファイルのソースは、そのフォルダーがルートになる）。
- 今までどおり全件が返る場合（互換性）:
  - `PageRoots` が無いか `false`。`PageSize: 10` などを送っていても全件。旧サーバーと同じで、`PageInfo` は `Page: 0`・`PageSize: <全件数>`・`Pages: 1`。
  - `PageRoots: true` でも `PageSize: 0`。
  - なぜ既定で切らないか: サーバーは `PageSize` が null のとき 1000 として扱うので、無条件に切ると、ルートが 1000 を超えるバックアップで、今のクライアントが一部しか受け取れなくなる。今の ngclient はルート一覧に `PageSize: 0` を送っている。
- 旧サーバーは `PageRoots` を無視して全件を返す。拡張フラグが無いサーバーでは、今の取り方（全件）のままにしてほしい。

## 実サーバーでの確認（検証済み、12-05、Windows）

隔離したサーバー（専用の `--server-datafolder`、空いているポート、loopback だけ）に、2,000 個の独立したフォルダー・別々のフォルダーにある 2,000 個のファイル・同じフォルダーにある 2,000 個のファイル、の 3 つのバックアップを作った。修正前（master 48403d3a のビルド）と修正後（このブランチのビルド）のサーバーで、同じデータフォルダーと同じ世代に対して、ブラウザーを通さず API を呼んだ。応答時間は 5 回の中央値。

| 要求（独立したフォルダー 2,000 件） | 修正前 | 修正後 |
|---|---|---|
| `PageSize: 0` | 2,000 件・565,907 バイト・135 ms | 2,000 件・565,907 バイト・157 ms |
| `PageSize: 10, Page: 0`（PageRoots なし） | 2,000 件・565,907 バイト・128 ms | 2,000 件・565,907 バイト・158 ms |
| `PageRoots: true, PageSize: 10, Page: 0` | 2,000 件・565,907 バイト・169 ms（無視される） | **10 件・2,947 バイト・98 ms**、`PageInfo` は Page 0・PageSize 10・Pages 200・Total 2000 |
| 同 `Page: 1` | 2,000 件 | 10 件（entry-00010 から）、Page 1 |
| 同 `Page: 199`（最後） | 2,000 件 | 10 件（entry-01990 から）、Page 199 |
| 同 `Page: 200`（範囲外） | 2,000 件 | 0 件・120 バイト、Page 200・Pages 200・Total 2000 |
| `PageRoots: true, PageSize: 0` | 2,000 件 | 2,000 件・565,907 バイト |
| 全 200 ページの連結 | — | 2,000 件、全件取得と順番まで一致、重複なし |

- 別々のフォルダーにあるファイル 2,000 件も同じ形だった（全件 585,813 バイト → 先頭ページ 3,044 バイト、全ページの連結が全件と一致）。
- 同じフォルダーにあるファイル 2,000 件はルートが 1 件で、`PageRoots` の有無で中身は変わらない（PageInfo の PageSize が 1 から 10 になるだけ）。
- `PageSize`・`Page` を省いた要求は、修正前も修正後も 400 だった。DTO の `required` のためで、この変更とは関係ない。
- 修正前と修正後の全件の応答は、サイズと先頭・末尾のパスが同じだった。全文のバイト比較はしていない（**未検証**）。

## 注意（サーバー内部の走査）

- 先頭ページが小さくなっても、サーバーは毎回、世代の全エントリーを走査して全ルートを集めてから 1 ページを切り出す。ルートは、その下のエントリーを読み終えるまで確定しないため。
- 先頭ページの応答時間は、全件取得の 110〜160 ms に対して 70〜100 ms だった。ばらつきが大きく（5 回の中央値）、内訳は測っていない。減ったのは主に応答のサイズと JSON の処理の分（**推測**）。
- ページを 1 枚取るたびに全走査が 1 回走るので、200 ページを順に全部取ると合計は全件取得 1 回より遅い。必要なページだけ取る使い方を想定している。

## テスト（検証済み）

- 新しいテスト:
  - `ServerApiIntegrationTests.TheRootsComeInPagesWhenTheClientAsksForIt_Async`: 実サーバーで 23 ルート（集約される入れ子のソースとファイルのソースを含む）を作り、PageRoots なしの全件、`PageSize: 0`、先頭・次・最後・範囲外のページ、連結が全件と一致、を確かめる。
  - `ServerApiIntegrationTests.SystemInfoReportsTheRootPagingExtension_Async`
  - `ListFolderRootPageTests`（3 件）: 空の結果、ページの連結、範囲外。
- 赤→緑: 振る舞いの 2 か所（ルートの切り出しと拡張フラグの報告）だけを戻すと、結合テスト 2 件が赤（先頭ページが 10 件でなく全 23 件、拡張フラグが無い）。戻すと緑。
- 関連テスト 48 件が緑（新しい 5 件、`DirectListHandlerTests` の一覧・検索・版の一覧、`FileVersionsExtension` の 2 件）。
- `--no-incremental` のビルドで、触ったファイルに新しい警告は無い。

## コマンド

- ビルド: `dotnet build Duplicati.slnx -c Debug`（master で Interface が変わった直後は、一度 slnx をビルドしないとテストが古い dll で落ちる）
- テスト: `dotnet test Duplicati/UnitTest/Duplicati.UnitTest.csproj --no-build --filter "FullyQualifiedName~ListFolderRootPageTests|FullyQualifiedName~RootPaging|FullyQualifiedName~TheRootsComeInPages|FullyQualifiedName~DirectListHandlerTests"`
- 実 API の計測: `uv run --no-project python -I measure.py <Duplicati.Server.exe> <作業フォルダー> <ラベル> [setup]`（`setup` は最初の 1 回だけ。2 回目からは同じ作業フォルダーのバックアップを使う）。結果の要約は `python summ.py <作業フォルダーの親>`。

## 証拠の場所

JamBalaya56562/duplicati の `triage` ブランチの `triage/probes/list-folder-root-paging/`:

- `measure.py`: 隔離サーバーの起動、バックアップ作成、要求と計測
- `report-before.json`・`report-after.json`: 修正前と修正後の結果（各要求の状態コード・件数・バイト数・時間・PageInfo・先頭と末尾のパス）
- `summary.txt`: 上の 2 つの要約

## 未検証

- ngclient での画面の初回表示の効果（ngclient がページングを使う変更を入れた後に測る）。
- Linux・macOS のサーバーでの動き（Windows でだけ確かめた。パスの順番はフルパスの文字列順なので同じはず、**推測**）。
- 同期（sync）のジョブのルート一覧: この変更は通らない。同期のルートは前から `PageSize` で切られている（コードの読み取りのみ）。
- 修正前と修正後の全件の応答の全文比較。

## ngclient 側で必要なこと

- `APIExtensions` に `v2:backup:list-folder-root-paging` があるときだけ、ルート一覧に `PageRoots: true` と正の `PageSize` を送る。
- `PageInfo.Pages`・`Total` で残りのページを判断する。
- 世代（`Time`）を変えたら、0 ページから取り直す。
