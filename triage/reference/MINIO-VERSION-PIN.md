# Minio を 6.0.0 に固定している理由と、上げてよい条件

- **調査日**: 2026-08-15
- **対象**: [Duplicati.Library.Backend.S3.csproj](../Duplicati/Library/Backend/S3/Duplicati.Library.Backend.S3.csproj) の `<PackageReference Include="Minio" Version="6.0.0" />`
- **結論**: **上げない。** ただし理由は「壊れたままだから」ではなく、変質している。
- **再確認**: 2026-12-03。7.0.0 より後のリリース・タグは無し（NuGet も 7.0.0 が最新）。master の最後のコミットは 2026-03-06。#1381（新リリースの催促）と #1379 は OPEN のままコメント無し。結論は変わらない。廃止の検討（ISSUES の「Minio クライアントの廃止の検討」）では、SDK の更新が 13 か月止まっていることも根拠になる。

---

## 何があったか

Minio > 6.0.0 は**エラーコードを無視し、失敗したアップロードを成功として扱った**。バックアップソフトにとって最悪の壊れ方。

- 報告: [duplicati#6489](https://github.com/duplicati/duplicati/issues/6489)「S3 Minio client upload failure status code is treated as success」
- 対処: [duplicati#6495](https://github.com/duplicati/duplicati/pull/6495)「Revert MinIO to version 6.0.0」（2025-09-10 マージ）

kenkendk の説明：

> The issue with Minio > 6.0.0 is that it is using a new async system that ignores all error codes,
> making it appear as if all operations succeed, even when they fail.

**Duplicati の使い方の問題ではない。** 修正 PR が触ったのは `MinioClient.cs` / `ObjectOperations.cs` / `RequestExtensions.cs` / `DefaultErrorHandler.cs` ですべてライブラリ内部。

---

## 上流では既に直っている

| 出来事 | 日付 |
|---|---|
| Duplicati が 6.0.0 へ差し戻し | 2025-09-10 |
| **minio-dotnet が修正（[PR #1320](https://github.com/minio/minio-dotnet/pull/1320)）** | **2025-10-11** |
| 7.0.0 リリース | 2025-11-05 |

根拠にされた [#1204](https://github.com/minio/minio-dotnet/issues/1204) / [#1318](https://github.com/minio/minio-dotnet/issues/1318) は**両方 CLOSED**（2025-10-23）。

---

## それでも上げない理由（2つ）

### ① 6.0.5 は罠

修正コミット `5b55b0a28272` との前後関係を機械的に確認した。

```bash
gh api repos/minio/minio-dotnet/compare/5b55b0a28272...7.0.0   # status=ahead   → 修正を含む
gh api repos/minio/minio-dotnet/compare/5b55b0a28272...6.0.5   # status=behind  → 修正を含まない
```

**6.0.5 は 2025-06-24 で修正（10月）より前。**「6.x の最新に上げる」という一見安全な操作が、**元のデータ欠損級のバグをそのまま連れ戻す。**

### ② 7.0.0 は自分の回帰を抱えたままリリースが止まっている

7.0.0 は別の回帰 [#1342](https://github.com/minio/minio-dotnet/issues/1342) を持ち込み、その修正は master にあるだけ。

> [#1381](https://github.com/minio/minio-dotnet/issues/1381) (OPEN, 2026-07-22):
> Currently there's **no release** which includes the fix for #1342

**7.0.0 以降リリースが一度も出ていない。**

---

## 7.0.0 の既知問題が Duplicati に当たるか（確認済み・再調査不要）

| 問題 | 判定 | 根拠 |
|---|---|---|
| #1342 部分ダウンロード破壊 | **当たらない** | [S3MinioClient.cs](../Duplicati/Library/Backend/S3/S3MinioClient.cs) は `WithOffsetAndLength` を使わない。7.0.0 の `PartialContentException` は HTTP 206 でのみ発火 |
| #1369 `HttpClient` 破棄エラー | **当たらない** | `S3MinioClient.Dispose()` は空で、破棄しない |
| #1379 `PutObjectAsync` の `ObjectDisposedException` | **未確定** | 報告は .NET Framework 4.8。Duplicati は net10.0 なのでおそらく当たらないが、確証なし |

つまり **7.0.0 を選ぶこと自体は技術的には可能**。しかし13 か月リリースが止まっているライブラリに、バックアップの生命線であるアップロード経路を預ける判断にはならない。

---

## MinIO プロジェクト自体の状態（2026-08-15 時点）

```
minio/minio        (サーバ本体)  archived=true   最終リリース 2025-10-15 (CVE対応)
minio/minio-dotnet (SDK)        archived=false  最終リリース 2025-11-05
```

**サーバ本体はアーカイブ済み＝開発終了。** SDK はまだアーカイブされていないが、親プロジェクトが終了しリリースも13 か月止まっている。

---

## Minio クライアントは Duplicati に必要か

`--s3-client=minio` は **AWS が既定**で、Minio は opt-in（[S3Backend.cs:370-392](../Duplicati/Library/Backend/S3/S3Backend.cs:370)）。
`IS3Client` は 14 のメンバー。Minio クライアントは point-in-time と AssumeRole を断る（S3Backend.cs:382・386）ので、Minio 側だけの機能はない。

公式ドキュメント（`s3-compatible-destination.md`）の位置づけ：

> Generally, **both libraries will work with most providers**, but the AWS library has some defaults
> that may not be compatible with other providers. While you can configure the settings,
> **it may be simpler to use Minio with the default settings**.

> you often need to set either `--s3-disable-chunk-encoding` **or** use the Minio client
> with `--s3-client=minio` **(but not both)**

**「Minio でなければならない」ケースは文書上ない。** 利便性の逃げ道であり、AWS クライアント側は `--s3-disable-chunk-encoding` / `--s3-disable-payload-signing` で同じ範囲を覆う。

### 削除の PR

#8153（Minio クライアントの削除）を 12-04 に kenkendk が承認した。マージされたら、このファイルと `DECISIONS.md` の Minio の 2 行を消す。

**注**: RustFS 等は S3 互換**サーバ**であって、クライアント SDK の代替ではない。Duplicati から見れば接続先の一つで、`--s3-client` の選択とは独立。

---

## 上げてよくなる条件

**minio-dotnet が 7.0.0 より後の新リリースを出したとき。** そのとき見るべきは 6.0.5 ではなく **7.x 以降**。ここを間違えると①の罠を踏む。

副次的な効果として、`System.IO.Hashing` の版の分裂（7.0.0 / 10.0.3）も解消する。Minio 6.0.0 が `System.IO.Hashing 7.0.0` を要求していることが唯一の原因で、`Duplicati.Library.Backend.S3` 系の3プロジェクトだけが 7.0.0 に留まっている。**これは意図して払っているコストであり、直すべき欠陥ではない。**
