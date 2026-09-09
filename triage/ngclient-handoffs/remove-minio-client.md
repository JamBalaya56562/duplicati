# 引き継ぎ: S3 の宛先から Minio クライアントの選択肢を外す（ngclient 側）

ngclient のセッションへ（12-05、Duplicati 本体のセッションから）。利用者の指示「minio 関連はもう不要」。

## サーバーで変わったこと（検証済み、master のコードで確認）

- duplicati#8153（12-05 にマージ、[a1aaa923240b9a69f58b88a257297e2a1d8c6e34](https://github.com/duplicati/duplicati/commit/a1aaa923240b9a69f58b88a257297e2a1d8c6e34)）で S3 の Minio クライアントを削除した。サーバーはいつも AWS のクライアントを使う。
  - canary 2.4.1.104（12-05）には入っていない。次の canary から。
- `--s3-client` のオプションは残っている（`aws` と `minio` を受け付ける。保存済みのジョブを壊さないため）。
  - `--s3-client=minio` は AWS のクライアントを使い、警告 `S3MinioClientRemoved`「The Minio client was removed, so --s3-client=minio uses the AWS client. Remove the option to stop this warning.」を出す（`S3Backend.cs`）。
  - そのとき `--s3-list-api-version`（と古い名前の `--list-api-version`）が無ければ、一覧の API を **v2** にする。Minio クライアントは v2 で一覧していたため。AWS のクライアントの既定は **v1**（`S3AwsClient.cs`）。
- API の拡張フラグは足していない。ngclient はサーバーと一緒に出るので、この変更の後の ngclient は #8153 の入ったサーバーで動く。

## ngclient で直すところ（読んだだけ、編集していない）

`projects/ngclient/src/app/backup/destination/destination.config.ts` の `advancedFields` にある `s3-client`（AWS Library / MinIO Library の選択）が 3 か所:

- 295 行目付近: `S3_BASE`
- 551 行目付近: `DESTINATION_CONFIG` の `key: 's3'`（S3 Compatible）
- 652 行目付近: `customKey: 's3-aws'`（Amazon S3）

テスト `destination.config-lookup.spec.ts` の 170〜178 行目付近が `s3-client=minio` を含む URL を使っている。

外さないもの: プロバイダーの一覧の `'.min.io': 'MinIO S3'`（2973 行目付近）と、検索の語の `minio`（503 行目付近）。これは MinIO の **サーバー**（宛先）で、クライアントのライブラリとは別。

## 旧 UI（ngax）でしたこと（参考）

ブランチ `feat/ngax-remove-minio-client`（[64f04ba9e3000a34303bacf845e0a09e639bca3b](https://github.com/JamBalaya56562/duplicati/commit/64f04ba9e3000a34303bacf845e0a09e639bca3b)、PR はまだ）:

1. 「Client library to use」の欄を消した。
2. 保存するときに `--s3-client` を書かない。保存済みの `--s3-client` は読み込みで詳細オプションから取り除き、書き戻さない（minio を保存し直すと警告も消える）。
3. 保存済みが `minio` で、`--s3-list-api-version`・`--list-api-version` のどちらも無ければ、`--s3-list-api-version=v2` を足す（一覧の API を変えないため）。明示した版はそのまま。

ngclient でも同じ扱いを勧める。特に 3 は、黙って消すと一覧の API が v2 から v1 に変わる。

## ngax で確かめたこと（検証済み、12-05、Windows、隔離したサーバー）

Playwright `playwright-tests/ngaxS3Client.spec.ts` 3 件:
- 保存済みの minio・aws を開いて保存すると `s3-client` が無く、minio のときだけ `s3-list-api-version=v2`、aws のときは無い
- minio と `s3-list-api-version=v1` は v1 のまま
- 新しい S3 の宛先に `s3-client` が付かない

変更後は 3 件緑。master の webroot では選択の欄があるので赤。v2 を足す行だけを外すと 1 件目が `Expected: "v2" Received: null` で赤。

## 未検証

- ngclient の画面（このセッションでは ngclient を編集・実行していない）
- 実際の S3 互換のサーバーで、minio から v2 の AWS クライアントに替わったジョブが通ること（サーバー側 #8153 の確認の範囲）
