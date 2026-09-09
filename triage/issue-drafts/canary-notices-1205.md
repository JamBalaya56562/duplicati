# canary 2.4.1.104（12-05）の知らせの下書き

確かめたこと（検証済み）:
- タグ `v2.4.1.104_canary_2026-12-05` は 12-05 09:58 UTC に GitHub のプレリリースとして公開
- 下のサーバーの PR はどれもタグの log に入っている。12-05 10:29 UTC 以降にマージされた #8153・#8167〜#8176 は入っていない
- 同梱の ngclient は 0.0.256（タグの `webroot/ngclient/package.json`）。ngclient の #908・#940・#954・#969・#970 は、0.0.256 の版上げのコミット f70899cbfd に含まれる（GitHub の compare）
- 各 Issue・スレッドの最後の書き込みは 12-05 に読み、同じ知らせをまだ出していないことを確かめた

どれも未投稿。承認された番号だけを出す。

---

## GitHub Issue

### 1. #3710（open、Queue manager）— 閉じない

> From canary 2.4.1.104 (released 2026-12-05), a task that is waiting in the queue can be removed without stopping the running one. The new UI shows a Remove button on each waiting task (duplicati/ngclient#969), which uses `POST /api/v1/task/{id}/stop`; the server now takes a waiting task out of the queue when it is stopped (#8131). Changing the order of the queue is not done yet, so this issue stays open for that part.

和訳: canary 2.4.1.104（2026-12-05 公開）から、待っているタスクを、実行中のタスクを止めずに外せます。新しい UI は待っているタスクごとに「削除」ボタンを出し（ngclient#969）、`POST /api/v1/task/{id}/stop` を使います。サーバーは、止められた待機中のタスクをキューから外すようになりました（#8131）。キューの並べ替えはまだなので、その部分のためにこの Issue は開いたままにします。

### 2. #611（open、Backup time window）— 閉じてよいか聞く

> From canary 2.4.1.104 (released 2026-12-05), the server can pause itself at set times, as suggested above ("Duplicati is paused from 8am - 10pm"). The new server option `--pause-schedule`, or the pause schedule field in Settings of the new UI, takes windows such as `Mon-Fri 08:00-22:00;Sat,Sun 10:00-12:00` in the server time zone. When a window starts, the server pauses until the window ends, as a pause from the menu does (#8132, duplicati/ngclient#970).
>
> Is anything still missing from this request, or can it be closed?

和訳: canary 2.4.1.104（2026-12-05 公開）から、上の提案（「8 時から 22 時は一時停止」）のとおり、サーバーが決まった時間に自分で一時停止できます。新しいサーバーのオプション `--pause-schedule`、または新しい UI の設定の「一時停止の時間帯」の欄に、`Mon-Fri 08:00-22:00;Sat,Sun 10:00-12:00` のような時間帯をサーバーのタイムゾーンで書きます。時間帯が始まると、メニューからの一時停止と同じく、時間帯の終わりまで一時停止します（#8132、ngclient#970）。この要望でまだ足りないものはありますか。無ければ閉じてもよいでしょうか。

注: 旧 UI（ngax）には欄が無い（オプションでは設定できる）。kenkendk が Issue の作者。

### 3. #6607（closed、GPG）

> From canary 2.4.1.104 (released 2026-12-05), the new UI says "Last completed backup" and "Last completed sync" instead of "Last successful …", as suggested above, since the time can also belong to a run that ended with errors (duplicati/ngclient#908).

和訳: canary 2.4.1.104（2026-12-05 公開）から、上での提案のとおり、新しい UI は「Last successful …」ではなく「Last completed backup」「Last completed sync」と表示します。その時刻はエラーで終わった実行のものでもあり得るためです（ngclient#908）。

### 4. #8062（closed、UNC）

> The fix (#8065) is in canary 2.4.1.104 (released 2026-12-05): editing a backup whose destination is a UNC path no longer shows the "An error occurred" alerts.

和訳: 修正（#8065）は canary 2.4.1.104（2026-12-05 公開）に入りました。宛先が UNC パスのバックアップを編集しても、「An error occurred」の警告はもう出ません。

### 5. #8063（closed、reset-password）

> The fix (#8066) is in canary 2.4.1.104 (released 2026-12-05): `Duplicati.WindowsService.exe reset-password` now passes the new password to the server that the service runs.

和訳: 修正（#8066）は canary 2.4.1.104（2026-12-05 公開）に入りました。`Duplicati.WindowsService.exe reset-password` は、新しいパスワードをサービスが動かすサーバーに渡すようになりました。

### 6. #3041（closed、進み具合の表示）

> From canary 2.4.1.104 (released 2026-12-05), the progress text of the legacy UI groups the digits of the file counts, such as "168,338 files", in the format of the chosen language (#8072).

和訳: canary 2.4.1.104（2026-12-05 公開）から、旧 UI の進み具合の文は、ファイル数の桁を選んだ言語の形式で区切ります（例「168,338 files」）（#8072）。

### 7. #8106（closed、preload.json の args）

> The fix (#8125) is in canary 2.4.1.104 (released 2026-12-05): `--portable-mode`, `--server-datafolder` and `--allow-insecure-datafolder` in the `args` section of `preload.json` now take effect, as they already did in its `env` section.

和訳: 修正（#8125）は canary 2.4.1.104（2026-12-05 公開）に入りました。`preload.json` の `args` の節にある `--portable-mode`・`--server-datafolder`・`--allow-insecure-datafolder` が、`env` の節と同じく効くようになりました。

### 8. #2072（closed、OAuth の AuthID）

> From canary 2.4.1.104 (released 2026-12-05), the AuthID is sent to the OAuth server in the form data of a `POST` as well as in the `X-AuthID` header, so a firewall that strips the header no longer breaks the login (#8097).

和訳: canary 2.4.1.104（2026-12-05 公開）から、AuthID は `X-AuthID` ヘッダーに加えて `POST` のフォームのデータでも OAuth サーバーに送られます。ヘッダーを取り除くファイアウォールがあっても、認証が失敗しなくなります（#8097）。

### 9. #2669（closed、消えたファイルだけを表示）

> From canary 2.4.1.104 (released 2026-12-05), the restore page can show only the files of a version that are no longer at their path in the source: in the new UI (duplicati/ngclient#940) and with a check box under the search in the legacy UI. On the command line it is `--list-missing-from-source`, for example `duplicati-cli find <url> "*" --list-missing-from-source --all-versions` (#8100).

和訳: canary 2.4.1.104（2026-12-05 公開）から、復元の画面で、その版のファイルのうちソースの同じ場所にもう無いものだけを表示できます。新しい UI（ngclient#940）と、旧 UI の検索の下のチェックボックスです。コマンドラインでは `--list-missing-from-source` で、例は `duplicati-cli find <url> "*" --list-missing-from-source --all-versions` です（#8100）。

### 10. #3362（closed、Prometheus）

> From canary 2.4.1.104 (released 2026-12-05), a new report module gives the result of each run as Prometheus metrics (#8108): `--prometheus-textfile=<file>` writes them for the textfile collector of the node exporter, and `--prometheus-pushgateway-url=<url>` pushes them to a Pushgateway.

和訳: canary 2.4.1.104（2026-12-05 公開）から、新しい報告モジュールが各実行の結果を Prometheus のメトリクスとして出します（#8108）。`--prometheus-textfile=<file>` は node exporter の textfile collector 用にファイルへ書き、`--prometheus-pushgateway-url=<url>` は Pushgateway に送ります。

### 11. #6304（closed、ドライブの接続で実行）

> From canary 2.4.1.104 (released 2026-12-05), `--run-when-destination-connected` (on a backup, or as a default option of the server) starts the backup when the folder of its destination becomes available, such as when its drive is connected. It runs once per connection (#8098).

和訳: canary 2.4.1.104（2026-12-05 公開）から、`--run-when-destination-connected`（バックアップに、またはサーバーの既定のオプションとして）を付けると、宛先のフォルダーが使えるようになったとき（ドライブをつないだときなど）にバックアップが始まります。1 回つなぐごとに 1 回です（#8098）。

### 12. #2921（closed、時間帯の帯域制限）

> From canary 2.4.1.104 (released 2026-12-05), `--throttle-upload-schedule` and `--throttle-download-schedule` set speed limits for times of the day, such as `--throttle-upload-schedule="Mon-Fri 08:00-18:00=1MB; 22:00-06:00=10MB"`. A window only lowers the limit (#8099).

和訳: canary 2.4.1.104（2026-12-05 公開）から、`--throttle-upload-schedule` と `--throttle-download-schedule` で時間帯ごとの速度制限を設定できます。例は `--throttle-upload-schedule="Mon-Fri 08:00-18:00=1MB; 22:00-06:00=10MB"` です。時間帯は制限を下げるだけです（#8099）。

### 13. #3533（closed、非対称暗号の DB 再作成）— #8104 と #8117 をまとめた 1 回

> Both changes for this are in canary 2.4.1.104 (released 2026-12-05):
>
> - `--gpg-decryption-passphrase` gives the passphrase of the private key that GPG decrypts with (#8117). It is only used to decrypt, so the database of a backup encrypted with `--gpg-encryption-recipient` can be recreated without changing the passphrase of the job, and the job keeps working afterwards.
> - On Windows, the passphrase was given to GPG with a CR at its end, so a private key passphrase given with `--pinentry-mode loopback` failed with "Bad passphrase" (#8104). New volumes are now made without the CR, and volumes made the old way are still read, also on Linux and macOS.

和訳: この件の 2 つの変更は、どちらも canary 2.4.1.104（2026-12-05 公開）に入りました。
- `--gpg-decryption-passphrase` で、GPG が復号に使う秘密鍵のパスフレーズを渡せます（#8117）。復号にしか使わないので、`--gpg-encryption-recipient` で暗号化したバックアップの DB を、ジョブのパスフレーズを変えずに再作成でき、その後もジョブはそのまま使えます。
- Windows では、パスフレーズが末尾に CR の付いた形で GPG に渡されていたので、`--pinentry-mode loopback` で渡した秘密鍵のパスフレーズが「Bad passphrase」で失敗していました（#8104）。新しいボリュームは CR なしで作られ、前の形で作られたボリュームも、Linux・macOS を含めて読めます。

根拠: #8104 の本文（ドキュメント根拠）と、その PR のテストの記録「古いコードで作ったバックアップが新しいコードで復元できる」。

### 14. #7974（closed、rclone の暗号化した設定）

> The change (#8115) is in canary 2.4.1.104 (released 2026-12-05): without `--rclone-config-password`, rclone no longer waits for a password nobody types. The connection test now fails at once, with rclone's message that it cannot decrypt the configuration.

和訳: 変更（#8115）は canary 2.4.1.104（2026-12-05 公開）に入りました。`--rclone-config-password` が無くても、rclone は誰も打たないパスワードを待たなくなりました。接続テストは、設定を復号できないという rclone のメッセージで、すぐに失敗します。

---

## フォーラム

### 15. 23072（stenp、2 つ目の宛先を消しても保存されない）

> The fix is in canary 2.4.1.104 (released 2026-12-05), which includes the new UI with Save removal of the last secondary destination (duplicati/ngclient#954). After updating, remove the second destination and save the backup once in the new UI; it then stays removed.

和訳: 修正は canary 2.4.1.104（2026-12-05 公開）に入りました。最後の 2 つ目の宛先を消したことを保存する修正（ngclient#954）を含む新しい UI が同梱されています。更新したら、新しい UI で 2 つ目の宛先を消してバックアップを 1 回保存してください。それで消えたままになります。

### 16. 22649（Jottacloud、#41 SulfurRacoon への返事）

> Thanks, comparative tests with the official client would be very useful. The change that allocates the upload again after a rate-limit wait (#8160) is in canary 2.4.1.104 (released 2026-12-05).

和訳: ありがとうございます。公式クライアントとの比較のテストはとても助かります。レート制限の待ちの後で割り当てをやり直す変更（#8160）は、canary 2.4.1.104（2026-12-05 公開）に入りました。

### 17. 22792（redusr、ConfigureTool の SettingsKeyMismatch）

> The change is in canary 2.4.1.104 (released 2026-12-05): the `https` commands of `Duplicati.CommandLine.ConfigureTool.exe` now take `--secret-provider` (and `--secret-provider-pattern`), so the same key option as the server works, for example:
>
> `"C:\Program Files\Duplicati 2\Duplicati.CommandLine.ConfigureTool.exe" https show --settings-encryption-key=$duplicati-server --secret-provider=wincred://`

和訳: 変更は canary 2.4.1.104（2026-12-05 公開）に入りました。`Duplicati.CommandLine.ConfigureTool.exe` の `https` のコマンドが `--secret-provider`（と `--secret-provider-pattern`）を受け付けるようになったので、サーバーと同じ鍵のオプションが使えます。例は上のコマンドです。

注: `$duplicati-server` と `wincred://` は #4 で書いた名前と PR の例に合わせた。redusr の実際の secret provider は分からないので「例」とした。

### 18. 23070（davidrnewman、空の `--exclude-files-attributes` の警告）

> The fix is in canary 2.4.1.104 (released 2026-12-05): an empty `--exclude-files-attributes` no longer gives the warning.

和訳: 修正は canary 2.4.1.104（2026-12-05 公開）に入りました。空の `--exclude-files-attributes` で警告はもう出ません。

### 19. 22797（amloessb、更新の体験からの提案）

> Both are in canary 2.4.1.104 (released 2026-12-05): the warning about a `preload.json` left in a location that is no longer read (#8122, suggestion #2), and copying the text of the crash dialog with Ctrl+C (#8124, part of suggestion #1).

和訳: どちらも canary 2.4.1.104（2026-12-05 公開）に入りました。もう読まれない場所に残った `preload.json` の警告（#8122、提案 #2）と、クラッシュのダイアログの文字を Ctrl+C でコピーできること（#8124、提案 #1 の一部）です。

注: #8124 は 11-27・12-02 の投稿では触れていない（#3 は #8122 だけ）。提案 #1 の残り（ダイアログの文字を選べるようにする等）は未着手。

### 20. 22853（#9 Mugros、更新で古いトレイアイコンが残る）

> This is fixed in canary 2.4.1.104 (released 2026-12-05) (#8077): the installer asks the running tray icon to close through the Windows Restart Manager, and the tray icon did not react to it, so the old version kept serving the UI. Since the fix is in the tray icon that is running during the update, it takes effect from the update after the one that installs it.

和訳: canary 2.4.1.104（2026-12-05 公開）で直りました（#8077）。インストーラーは動いているトレイアイコンに Windows の Restart Manager で終了を頼みますが、トレイアイコンが応じていなかったので、古い版が UI を出し続けていました。直したのは更新のときに動いているトレイアイコンの側なので、効くのは、これを入れた次の更新からです。

注: 「次の更新から効く」は #8077 の仕組み（古い版のトレイアイコンが SessionEnded に応じる）からの推論で、実機で確かめていない。
