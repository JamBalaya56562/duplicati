# triage（duplicati）

duplicati の作業の「今どうなっているか」だけを書く場所。経過は書かない（GitHub と jj が正本）。済んだもの（マージされた・閉じた・投稿した）は、その場で消す。

## どこに何があるか

| ファイル | 中身 | 1 か所だけに書くもの |
|---|---|---|
| `BRANCHES.md` | マージされていないブランチ全部の状態と説明、出す順と注意、ngclient で出した PR | ブランチと PR |
| `WAITING.md` | 返事・リリース・close を待っているもの、気をつけること、片付けを待っているもの | 待ち |
| `DECISIONS.md` | やらない・保留・出さないと決めたものと理由 | 判断と理由 |
| `ISSUES.md` | 調べて「今はすることがない」とした open の Issue と結論 | 調べた結果 |
| `pr-drafts/` | PR の無いブランチの PR 本文の案（ブランチ名と同じファイル名）。PR を出したら消す | |
| `issue-drafts/` | 投稿しない Issue 本文の案 | |
| `ngclient-handoffs/` | ngclient のセッションに利用者が渡す依頼文（Issue 番号と内容のファイル名）。渡したら消す | |
| `reference/` | 今も使う調べ物（Minio の固定の理由） | |
| `probes/` | 待っている件の再現・確認の仕掛けと、MSI を使い捨ての Windows に入れる workflow | |
| `tools/branches.py` | `BRANCHES.md` の状態の表を作り直すスクリプト | |

同じことを 2 か所に書かない。ほかのファイルの話は、そのファイルを指すだけにする。

## 更新の手順

1. `jj new triage`
2. 書き換える。ブランチや PR が動いたら `mise exec uv -- uv run --no-project python -I triage/tools/branches.py`（gh を使うので sandbox の外で）。スクリプトが「説明の無いブランチ」「消えたブランチの説明」を出したら、`BRANCHES.md` の説明を足すか消す。
3. `jj squash -m "Add triage notes"` → `jj bookmark set triage -r '@-'` → `jj git push --remote origin -b triage` → `jj new master@upstream`

triage は 1 コミットのまま保つ。

## 書き方の決まり

- 判断には必ず理由を書く（`DECISIONS.md`）。
- 正しさの主張には根拠の種類（検証済み・ドキュメント根拠・推測）を付ける。
- 日付は月-日（2026 年）で書く。古くなる情報（「今 open」など）には確かめた日を付ける。
- 済んだものは消す。「〇〇に直した」「マージされた」は残さない。

## CI が赤のとき

- 差分と関係ない Windows の unit test の赤は、たいてい `DisruptionTests` の揺れ。失敗したテスト名を見てから再実行する。
- ubuntu だけ全部が赤なら、まず ubuntu-latest の版（26.04）の違いを疑う。
- Playwright の「Missing Local Database」は遅いランナーでの競合。
