# ngclient への依頼: 従量制の一時停止と RAID 0 の宛先の欄（duplicati#5482・#479）

12-18 に作った依頼文。利用者が Remote Control で操作していたため、ngclient のフォルダーで子セッションを始められなかった（理由: Remote Control からは別のフォルダーのセッションを始められない）。12-18 に利用者が子セッションに頼んだ（済み）。

PR は出さず、ブランチを fork（`origin` = JamBalaya56562/ngclient）に push して止める。サーバーの PR がマージされてから出す。ブランチは 2 本に分ける。

## 1. 従量制の回線での一時停止（後の PR 本文は `Part of duplicati/duplicati#5482`）

- サーバー設定 `pause-on-metered-connection`（文字列の `True`/`False`、既定はオフ）。保存は `PATCH /api/v1/serversettings`。
- オンにすると、回線が従量制になったときサーバーを転送ごと一時停止し、外れたら再開する。利用者の一時停止・再開は上書きしない。
- API 拡張 `v1:server:pause-on-metered-connection` があるサーバーでだけ欄を出す（`pause-schedule` の欄に倣う）。
- 設定画面のチェックボックス「Pause on metered connections」と短い説明（Windows の従量制接続、Linux の NetworkManager、macOS の高コスト回線か省データモード）。
- サーバー: duplicati#8391、ブランチ `feature/pause-on-metered-connection`。ngax は `feature/ngax-pause-on-metered-connection`。

## 2. RAID 0 の宛先（後の PR 本文は `Part of duplicati/duplicati#479`）

- バックエンド `raid0`（表示名「RAID 0 (striping)」）。URL は `raid0://` だけで、宛先はオプション `raid0-destination-1`〜`raid0-destination-10` にそれぞれの完全な URL を入れる。2 つ以上、番号に抜けなし、入れ子の RAID は不可。これらはパスワード扱いのオプション。
- 宛先 URL の一覧（追加・削除、最低 2 つ、最大 10）。保存時に 1 から詰めて組み立て、読み込み時に戻し、高度なオプションの一覧には重ねて出さない。宛先が 2 つ未満、URL でないもの、`raid0://` のものは保存しない。
- サーバー: duplicati#8388、ブランチ `feature/raid0-backend`。ngax は `feature/ngax-raid0-destination`（同じ動きの手本）。

## 確かめ方

- spec: 拡張の有無で欄が出る・出ないこと、設定の保存。RAID 0 の URL の組み立てと読み戻し（宛先 3 つ、抜けのない番号）、宛先 1 つでは保存できないこと。
- 実サーバー: 上の duplicati のブランチを合わせたサーバーで、設定の保存と、ローカルフォルダー 2 つの RAID 0 の接続テスト。
- `test:ci` と `build:prod`。
