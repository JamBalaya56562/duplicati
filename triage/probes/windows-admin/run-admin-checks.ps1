# Checks of Duplicati that need administrator rights.
# 1. Windows service: install, start, home folders of the users, two backups with VSS at the same time, uninstall.
# 2. Unit tests that are skipped without administrator rights. They only use virtual disks that they make.
# -Rehearse runs the same steps without administrator rights: a plain server, no VSS and only a few tests.
param([switch]$Rehearse, [switch]$SkipTests, [string]$OutName = 'out', [string]$Policy = '')

$ErrorActionPreference = 'Stop'
# A click in the window selects text and stops the script, so turn that off for this window
try {
    Add-Type -Namespace Native -Name Con -MemberDefinition '[DllImport("kernel32.dll")] public static extern IntPtr GetStdHandle(int n); [DllImport("kernel32.dll")] public static extern bool GetConsoleMode(IntPtr h, out uint m); [DllImport("kernel32.dll")] public static extern bool SetConsoleMode(IntPtr h, uint m);'
    $con = [Native.Con]::GetStdHandle(-10); $mode = [uint32]0
    if ([Native.Con]::GetConsoleMode($con, [ref]$mode)) { [void][Native.Con]::SetConsoleMode($con, ($mode -band (-bnot 0x40)) -bor 0x80) }
} catch { Write-Host "Do not click in this window: $($_.Exception.Message)" }
$root = $PSScriptRoot
$work = Join-Path $root 'work'
$out = Join-Path $root $OutName
$data = Join-Path $root 'data'
$port = 8299
$repo = 'C:\Users\Jam\Documents\dup-buildws'
$dotnet = 'C:\Users\Jam\AppData\Local\mise\dotnet-root\dotnet.exe'
$userHome = 'C:\Users\Jam'
$results = New-Object System.Collections.ArrayList

New-Item -ItemType Directory -Force $out | Out-Null
$log = Join-Path $out 'report.txt'
Set-Content $log "Started $(Get-Date -Format s)  rehearse=$Rehearse" -Encoding UTF8

function Say([string]$text) { Write-Host $text; Add-Content $log $text -Encoding UTF8 }
function Result([string]$name, [bool]$ok, [string]$detail) {
    $line = '{0}  {1}  {2}' -f $(if ($ok) { 'PASS' } else { 'FAIL' }), $name, $detail
    [void]$results.Add($line)
    Say $line
}
function Get-OurServers { Get-CimInstance Win32_Process -Filter "Name='Duplicati.Server.exe'" | Where-Object { $_.ExecutablePath -like "$root\svc\*" } }

$identity = [Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()
$elevated = $identity.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $Rehearse -and -not $elevated) { Say 'STOP: this window does not have administrator rights.'; exit 1 }
if (Get-Service Duplicati -ErrorAction SilentlyContinue) { Say 'STOP: a Duplicati service is already installed. Nothing was changed.'; exit 1 }
if (Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue) { Say "STOP: port $port is in use. Nothing was changed."; exit 1 }
if (Test-Path $data) { Say "STOP: $data is left from an earlier run. Remove it first."; exit 1 }

# Do not send usage statistics, and do not look for updates
Set-Content "$root\svc\preload.json" '{"env":{"*":{"USAGEREPORTER_Duplicati_LEVEL":"none","AUTOUPDATER_Duplicati_SKIP_UPDATE":"1"}}}' -Encoding ASCII
$env:USAGEREPORTER_Duplicati_LEVEL = 'none'
$env:AUTOUPDATER_Duplicati_SKIP_UPDATE = '1'

# Files to back up
if (Test-Path $work) { Remove-Item -Recurse -Force $work }
foreach ($b in 'a', 'b') {
    New-Item -ItemType Directory -Force "$work\src-$b" | Out-Null
    $random = New-Object Random ([int][char]$b)
    foreach ($i in 1..300) {
        $bytes = New-Object byte[] 40000
        $random.NextBytes($bytes)
        [IO.File]::WriteAllBytes("$work\src-$b\f$i.bin", $bytes)
    }
}
New-Item -ItemType Directory -Force "$work\home" | Out-Null
Set-Content "$work\home\one.txt" 'one'
Set-Content "$work\home\two.txt" 'two'

$password = [Guid]::NewGuid().ToString('N')
$serverArgs = @("--server-datafolder=$data", "--webservice-port=$port", '--webservice-interface=loopback', "--webservice-password=$password", '--disable-db-encryption=true')
$script:token = $null
$server = $null

function Api([string]$method, [string]$path, $body) {
    $p = @{ Method = $method; Uri = "http://127.0.0.1:$port/api/v1$path"; ContentType = 'application/json'; UseBasicParsing = $true }
    if ($script:token) { $p.Headers = @{ Authorization = "Bearer $($script:token)" } }
    if ($null -ne $body) { $p.Body = [Text.Encoding]::UTF8.GetBytes((ConvertTo-Json $body -Depth 8 -Compress)) }
    Invoke-RestMethod @p
}
function New-Backup([string]$name, [string]$source, [hashtable]$extra) {
    $settings = @{ '--no-encryption' = 'true'; 'encryption-module' = ''; 'compression-module' = 'zip'; 'dblock-size' = '10mb' } + $extra
    $list = @($settings.GetEnumerator() | ForEach-Object { @{ Name = $_.Key; Value = $_.Value } })
    Api POST '/backups' @{ Backup = @{ Name = $name; TargetURL = "file://$work\dst-$name"; Sources = @($source); Settings = $list; Filters = @() } } | Out-Null
    foreach ($x in (Api GET '/backups')) { if ($x.Backup.Name -eq $name) { return $x.Backup.ID } }
}
function Get-Metadata([string]$id) { foreach ($x in (Api GET '/backups')) { if ($x.Backup.ID -eq $id) { return $x.Backup.Metadata } } }
function Wait-Tasks([object[]]$tasks) {
    $together = $false
    $limit = (Get-Date).AddMinutes(15)
    while ($true) {
        $states = @($tasks | ForEach-Object { Api GET "/task/$_" })
        if (@($states | Where-Object { $_.Status -eq 'Running' }).Count -gt 1) { $together = $true }
        if (@($states | Where-Object { $_.Status -notin 'Completed', 'Failed' }).Count -eq 0) { break }
        if ((Get-Date) -gt $limit) { throw 'The tasks did not end in 15 minutes' }
        Start-Sleep -Milliseconds 100
    }
    [pscustomobject]@{ States = $states; Together = $together }
}

try {
    Say '== 1. Windows service'
    if ($Rehearse) {
        $server = Start-Process "$root\svc\Duplicati.Server.exe" -ArgumentList $serverArgs -PassThru -WindowStyle Hidden
    } else {
        & "$root\svc\Duplicati.WindowsService.exe" install @serverArgs 2>&1 | ForEach-Object { Say "  $_" }
        Result 'service install' ($LASTEXITCODE -eq 0) "exit code $LASTEXITCODE"
    }

    foreach ($i in 1..60) {
        try { $script:token = (Api POST '/auth/login' @{ Password = $password; RememberMe = $false }).AccessToken; break }
        catch { Start-Sleep 1 }
    }
    if (-not $script:token) { throw 'The server did not answer in 60 seconds' }
    $runsAs = (Api GET '/systeminfo').UserName
    Result 'server answers' $true "runs as $runsAs"
    Api PATCH '/serversettings' @{ 'usage-reporter-level' = 'none'; 'max-concurrent-tasks' = '2' } | Out-Null

    Say '== 2. Home folders of the users (#1739)'
    $nodes = Api POST '/filesystem?onlyFolders=false&showHidden=false' @{ path = '/' }
    $homes = @($nodes | Where-Object { $_.id -like '%USER_HOME_*' })
    foreach ($h in $homes) { Say "  $($h.id) | $($h.text) | $($h.resolvedpath)" }
    Say "  folders in C:\Users: $((Get-ChildItem C:\Users -Directory).Name -join ', ')"
    $mine = $homes | Where-Object { $_.resolvedpath.TrimEnd('\') -eq $userHome } | Select-Object -First 1
    if ($Rehearse) { Result 'no home folders for a normal user' ($homes.Count -eq 0) "$($homes.Count) found" }
    else { Result 'home folders are listed' ($null -ne $mine) "$($homes.Count) found" }

    $source = "$work\home\"
    if ($mine) {
        $children = @(Api POST '/filesystem?onlyFolders=false&showHidden=false' @{ path = $mine.id })
        Result 'home folder opens' ($children.Count -gt 0) "$($children.Count) entries"
        $source = $mine.id.TrimEnd('\', '/') + "$work\home\".Substring($userHome.Length)
    }
    Say "  source: $source"
    $id = New-Backup 'home' $source @{}
    $done = Wait-Tasks @((Api POST "/backup/$id/run").ID)
    $meta = Get-Metadata $id
    Result 'backup of a folder in the home' ($done.States[0].Status -eq 'Completed' -and $meta.SourceFilesCount -eq 2) "$($done.States[0].Status), files: $($meta.SourceFilesCount), error: $($meta.LastErrorMessage)"

    Say '== 3. Two backups with VSS at the same time'
    $policy = if ($Policy) { $Policy } elseif ($Rehearse) { 'off' } else { 'required' }
    $ids = @{}
    foreach ($b in 'a', 'b') {
        $ids[$b] = New-Backup "vss-$b" "$work\src-$b\" @{ 'snapshot-policy' = $policy; 'log-file' = "$work\vss-$b.log"; 'log-file-log-level' = 'Verbose' }
    }
    # Only a snapshot can read a file that is open without sharing
    $locked = @()
    try {
        if (-not $Rehearse) {
            foreach ($b in 'a', 'b') { $locked += [IO.File]::Open("$work\src-$b\f1.bin", 'Open', 'ReadWrite', 'None') }
        }
        foreach ($round in 1..3) {
            if ($round -gt 1) { foreach ($b in 'a', 'b') { Set-Content "$work\src-$b\new$round.txt" "round $round" } }
            $tasks = @(foreach ($b in 'a', 'b') { (Api POST "/backup/$($ids[$b])/run").ID })
            $done = Wait-Tasks $tasks
            $counts = @(foreach ($b in 'a', 'b') { (Get-Metadata $ids[$b]).SourceFilesCount })
            $expected = 299 + $round
            $ok = @($done.States | Where-Object { $_.Status -ne 'Completed' }).Count -eq 0 -and @($counts | Where-Object { [int]$_ -ne $expected }).Count -eq 0
            Result "VSS round $round" $ok "$(@($done.States.Status) -join '/'), files $($counts -join '/') of $expected, seen running together: $($done.Together) $(@($done.States.ErrorMessage) -join ' ')"
        }
    } finally { foreach ($f in $locked) { $f.Dispose() } }
    foreach ($b in 'a', 'b') {
        $text = @(Get-Content "$work\vss-$b.log" -ErrorAction SilentlyContinue)
        Say "  vss-$b.log: lines $($text.Count), snapshots started $(@($text -match 'VssStartSnapshotSet').Count), waits for another snapshot $(@($text -match 'VssSnapshotSetInProgress').Count), warnings/errors $(@($text -match '\[(Warning|Error)').Count)"
        $text -match '\[(Warning|Error)|VssSnapshotSetInProgress|VssRetry' | Select-Object -First 10 | ForEach-Object { Say "    $_" }
        if ($text.Count) { Copy-Item "$work\vss-$b.log" $out }
    }
} catch {
    Result 'service checks' $false "stopped: $($_.Exception.Message) at line $($_.InvocationInfo.ScriptLineNumber)"
} finally {
    if ($Rehearse) {
        if ($server -and -not $server.HasExited) { Stop-Process -Id $server.Id -Force; $server.WaitForExit() }
    } elseif (Get-Service Duplicati -ErrorAction SilentlyContinue) {
        # The event log does not have the password: the service hides it
        Get-WinEvent -LogName 'Duplicati 2' -MaxEvents 40 -ErrorAction SilentlyContinue | Where-Object { $_.Level -in 1, 2, 3 -and $_.TimeCreated -gt (Get-Date).AddMinutes(-30) } |
            ForEach-Object { Say "  event $($_.LevelDisplayName): $($_.Message.Replace($password, '***'))" }
        & "$root\svc\Duplicati.WindowsService.exe" uninstall 2>&1 | ForEach-Object { Say "  $_" }
        Start-Sleep 3
        $gone = -not (Get-Service Duplicati -ErrorAction SilentlyContinue)
        $left = @(Get-OurServers)
        Result 'service uninstall' ($gone -and $left.Count -eq 0) "service gone: $gone, servers left: $($left.Count)"
        foreach ($p in $left) { Stop-Process -Id $p.ProcessId -Force }
    }
    Start-Sleep 1
    foreach ($d in $data, $work) { if (Test-Path $d) { try { Remove-Item -Recurse -Force $d } catch { Say "  could not remove ${d}: $($_.Exception.Message)" } } }
    Remove-Item "$root\svc\preload.json" -ErrorAction SilentlyContinue
}

if (-not $SkipTests) {
    Say '== 4. Unit tests'
    $disks = @(Get-Disk)
    $disks | ForEach-Object { Say "  disk $($_.Number): $($_.FriendlyName) $($_.BusType) boot=$($_.IsBoot)" }
    $env:DOTNET_ROOT = Split-Path $dotnet
    $env:UNITTEST_BASEFOLDER = "$root\testdata"
    $sets = [ordered]@{}
    $sets['system'] = 'FullyQualifiedName~WindowsSnapshotFailureTests|FullyQualifiedName~UsnSourceFileBackupTests|FullyQualifiedName~DataFolderSecurityTests|FullyQualifiedName~UserHomeFoldersTests'
    if ($Rehearse) { }
    elseif ($disks.Count -gt 1) { Result 'disk image tests' $false 'not run: another disk is connected. Remove USB disks and run again.' }
    else {
        $sets['disk-unit'] = 'FullyQualifiedName~UnitTest.DiskImage&Category!=DiskImage'
        $sets['disk-roundtrip'] = 'Category=DiskImage'
    }
    foreach ($name in $sets.Keys) {
        Say "  running $name ..."
        $file = "$out\tests-$name.txt"
        $start = Get-Date
        $ErrorActionPreference = 'Continue'
        & $dotnet test "$repo\Duplicati\UnitTest\Duplicati.UnitTest.csproj" --no-build --filter $sets[$name] --blame-hang-timeout 15m --results-directory "$out\trx" --logger "trx;LogFileName=$name.trx" *> $file
        $code = $LASTEXITCODE
        $ErrorActionPreference = 'Stop'
        $minutes = [math]::Round(((Get-Date) - $start).TotalMinutes, 1)
        $c = $null
        if (Test-Path "$out\trx\$name.trx") { $c = ([xml](Get-Content "$out\trx\$name.trx" -Raw -Encoding UTF8)).TestRun.ResultSummary.Counters }
        Result "tests $name" ($code -eq 0) "exit code $code, passed $($c.passed), failed $($c.failed), total $($c.total), $minutes min"
    }
    $attached = @(Get-Disk | Where-Object { $_.Number -notin $disks.Number })
    if ($attached.Count) { Say "  virtual disks still attached: $(($attached | ForEach-Object { $_.Number }) -join ', ')" }
    elseif (Test-Path "$root\testdata") { Remove-Item -Recurse -Force "$root\testdata" -ErrorAction SilentlyContinue }
}

if (-not $Rehearse -and (Test-Path "$root\mt\Duplicati.UnitTest.dll")) {
    Say '== 5. Raw block restore to an image file, on master'
    $disks = @(Get-Disk)
    if (@($disks | Where-Object { -not $_.IsBoot -and $_.FriendlyName -notlike '*Virtual Disk*' }).Count) { Result 'raw-master' $false 'not run: another disk is connected' }
    else {
        $env:DOTNET_ROOT = Split-Path $dotnet
        $env:UNITTEST_BASEFOLDER = "$root\testdata-master"
        $ErrorActionPreference = 'Continue'
        & $dotnet test "$root\mt\Duplicati.UnitTest.dll" --filter 'FullyQualifiedName~FAT32_RawBlocks' --blame-hang-timeout 10m --results-directory "$out\trx" --logger 'trx;LogFileName=raw-master.trx' *> "$out\tests-raw-master.txt"
        $code = $LASTEXITCODE
        $ErrorActionPreference = 'Stop'
        Result 'tests raw-master' ($code -eq 0) "exit code $code"
    }
}

if (-not $Rehearse) {
    # Remove the virtual disks of the tests that were left attached
    foreach ($folder in "$root\testdata", "$root\testdata-master") {
        if (-not (Test-Path $folder)) { continue }
        Get-ChildItem $folder -Recurse -Include *.vhdx, *.vhd -File | ForEach-Object {
            try { Dismount-DiskImage -ImagePath $_.FullName -ErrorAction Stop | Out-Null } catch { Say "  $($_.Exception.Message)" }
        }
        Remove-Item -Recurse -Force $folder -ErrorAction SilentlyContinue
        Say "  removed ${folder}: $(-not (Test-Path $folder))"
    }
}

Say '== Summary'
$results | ForEach-Object { Say $_ }
Say "Finished $(Get-Date -Format s)"
Write-Host "`nThe report is in $log"
