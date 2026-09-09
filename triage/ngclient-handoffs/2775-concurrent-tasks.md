# ngclient への依頼: 同時に走る複数のタスクを画面に出す（duplicati#2775 の段階 5）

## 背景

duplicati 本体で、待ち行列のタスクを同時に複数走らせられるようにした（duplicati#2775、Issue「ジョブの並列実行」）。サーバー側は JamBalaya56562/duplicati の fork にあり、まだ PR はマージされていない。全部入りのブランチは `feature/queue-schedule-groups`（d54e63462da902d631df72f17ce1d5dc570b16ed）。ここから作ったサーバーで、画面を実際に試せる。

並列数の設定が 1（既定）のあいだは、サーバーの応答はすべて今と同じ。画面の変更も、タスクが 1 つなら今と同じ見た目にすること。

## サーバーが増やしたもの

- サーバー設定 `max-concurrent-tasks`: 同時に走らせるタスクの数。文字列の整数で、未設定や正の数でない値は 1 とみなす。保存は他のサーバー設定と同じ `PATCH /api/v1/serversettings`。保存するとサーバーは待っているタスクをすぐ始める。
  - 同じバックアップ・同じローカル DB のタスクは同時に走らない（後ろの別のバックアップが先に始まる）。
  - バックアップを持たないタスクはひとりで走る。
  - サーバー全体の帯域の上限は、走っているタスクで等分される。
- serverstate（`/api/v1/serverstate` と websocket の legacystatus）: `ActiveTasks` = `[{Item1: taskId, Item2: backupId}, …]`（始まった順）。`ActiveTask` はその先頭のまま残る。
- systemstatus: `TaskProgress` = 走っている各タスクの進捗（`IProgressEventData` の配列、待ち行列の順）。`Progress` はその先頭のまま。
- `GET /api/v1/progressstate?taskid=N`: そのタスクの進捗。無いときは 404。`taskid` なしは今と同じ（最後に始まったタスク）。
- タスクごとの止め方は前からある: `POST /api/v1/task/{taskid}/stop`・`/abort`。

## 作ってほしいもの

1. **設定画面**: 「同時に走らせるタスクの数」の数値の欄（1 以上）。説明に、同じバックアップは同時に走らないことと、帯域の上限は等分されることを書く。
2. **状態バー（`core/components/status-bar`）**: 走っているタスクを全部出す。それぞれの名前・進捗・止めるボタン（`/task/{taskid}/stop`）。進捗は `TaskProgress` か、`progressstate?taskid=`。タスクが 1 つなら今の見た目のまま。
3. **ホーム（`home.component`）**: 走っているバックアップを全部「実行中」にする（今は `ActiveTask` の 1 つだけ）。
4. **状態のページ（`status/`）**: 走っているタスクの一覧を出しているなら、全部を出す。
5. **古いサーバーとの互換**: `ActiveTasks`・`TaskProgress` が無いサーバーでは、今までどおり `ActiveTask`・`Progress` を使う。

## 確かめ方

- 単体テスト（spec）: `ActiveTasks` が 2 つのとき両方が出ること、無いときは `ActiveTask` に戻ること、設定の欄の保存。
- E2E: サーバーの websocket の応答に `ActiveTasks` を足す形で、2 つのタスクが出ることを確かめられる（duplicati 側の `playwright-tests/ngaxQueuedRun.spec.ts` が `routeWebSocket` で同じことをしている）。
- 実サーバー: 上のブランチから作ったサーバーで `max-concurrent-tasks` を 2 にし、別々のバックアップを 2 つ走らせる（未検証でよい。できたら報告）。

## PR

- 本文に `Part of duplicati/duplicati#2775`。
- サーバーの PR（段階 2a〜4c）がマージされるまで出さない。ブランチを fork に push して、報告で止める。
