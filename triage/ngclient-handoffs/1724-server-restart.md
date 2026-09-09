# ngclient への依頼: 画面から Duplicati を再起動する（duplicati#1724）

## 背景

duplicati 本体に、サーバーを再起動する API を足した（duplicati#1724「画面から再起動したい」、duplicati#5912「API で再起動したい」）。サーバー側は [#8312](https://github.com/duplicati/duplicati/pull/8312) で 12-15 に master へマージされた。最新の master から作ったサーバーで画面を試せる。ngax の同じ画面は [#8347](https://github.com/duplicati/duplicati/pull/8347)（About ページのリンク）。

## サーバーが増やしたもの

- `POST /api/v1/serverstate/restart`（認証あり、本文なし）: 再起動を始めて 200 を返す。サーバーはそのあと終了し、自動更新の helper が同じ起動のしかたで起こし直す。
  - 走っているタスクか、待っているタスクがあると 409（`"A task is running or waiting; wait for the queue to be empty before restarting"`）。
  - 更新のインストールか再起動がすでに進んでいると 409。
  - 再起動できない環境では 409（理由は下の `RestartUnsupportedReason` と同じ）。
- systeminfo: `RestartSupported`（bool）と `RestartUnsupportedReason`（string か null）。Docker・Synology・QNAP、helper の無い環境では false。
- API 拡張 `v1:serverstate:restart`（systeminfo の `APIExtensions`）。古いサーバーにはこれが無いので、ボタンを出さない。
- 通知: 終了の前に `server:restarting`（「Restarting」）、新しいインスタンスが `server:restarted`（「Restarted」）か `server:restart-failed`（「Restart failed」）。「Restarting」は新しいインスタンスが消す。

## 作ってほしいもの

1. **サービス**: `core/services/update-install.service.ts` と同じ形で `ServerRestartService`。`supported`（`RestartSupported === true`）、`unsupportedReason`、`requestPending`、`restarting`（200 を受けてから、つながり直すまで）、`restart()`（確認のダイアログ → POST）。409 などの失敗はエラーとして出す。
2. **About の全般（`about/general`）**: 更新の欄の近くに「Duplicati を再起動」のボタン。再起動できないときは理由を出す（ボタンは出さないか無効）。押したあとは「再起動しています。戻るとこのページはつながり直します」を出し、つながり直したら元に戻す。
3. **OpenAPI**: `swagger.json` と `core/openapi` を作り直して、新しい endpoint と systeminfo の 2 つの項目を入れる。

## 気をつけること

- ngax で試したとき、画面を開いたまま再起動すると、古いプロセスが終わるまで約 30 秒かかった（ngax は 5 分の long-poll を張るので、Kestrel が既定の 30 秒の猶予まで待つ、**推測**）。ngclient は websocket なので短いかもしれない。待ち時間があっても「再起動しています」を出し続けること。
- 再起動の準備中、サーバーは一時停止になる（新しいタスクを始めないため）。この一時停止は保存されないので、新しいインスタンスは一時停止ではない。画面に一瞬「一時停止」が出るのは正しい。

## 確かめ方

- 単体テスト（spec）: `RestartSupported` が false のとき理由が出てボタンが出ないこと、確認のあと POST すること、409 でエラーを出すこと。
- 実サーバー: 最新の master から作ったサーバーで押して、つながり直すこと（未検証でよい。できたら報告）。helper（`Duplicati.UpdateHelper.exe`）が単一ファイルでサーバーの exe と同じフォルダーに要る。

## PR

- 本文に `Part of duplicati/duplicati#1724`。
- サーバーの PR はマージ済みなので、ngclient の PR を出せる。
