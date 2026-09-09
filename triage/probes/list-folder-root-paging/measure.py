"""Measure the root listing of /api/v2/backup/list-folder on an isolated Duplicati server.

usage: measure.py <server.exe> <workdir> <label> [setup]
The server keeps its data in <workdir>/server-data; the sources and the destinations are in <workdir>.
With "setup" the three backups of 2,000 roots are made first (only needed once per workdir).
"""
import json, os, secrets, socket, statistics, subprocess, sys, time, urllib.request, urllib.error
from pathlib import Path

exe, workdir, label = sys.argv[1], Path(sys.argv[2]), sys.argv[3]
do_setup = len(sys.argv) > 4 and sys.argv[4] == "setup"
workdir.mkdir(parents=True, exist_ok=True)
datafolder = workdir / "server-data"
datafolder.mkdir(exist_ok=True)
COUNT = 2000

def free_port():
    with socket.socket() as s:
        s.bind(("127.0.0.1", 0))
        return s.getsockname()[1]

port = free_port()
password = secrets.token_urlsafe(16)
base = f"http://127.0.0.1:{port}"
log = open(workdir / f"server-{label}.log", "w")
proc = subprocess.Popen([exe, f"--server-datafolder={datafolder}", f"--webservice-port={port}",
                         "--webservice-interface=loopback", f"--webservice-password={password}",
                         "--disable-update-check=true", "--disable-db-encryption=true"],
                        stdout=log, stderr=subprocess.STDOUT)
token = None

def call(method, path, body=None, raw=False):
    data = None if body is None else json.dumps(body).encode()
    req = urllib.request.Request(base + path, data=data, method=method)
    req.add_header("Content-Type", "application/json")
    if token:
        req.add_header("Authorization", "Bearer " + token)
    start = time.perf_counter()
    try:
        with urllib.request.urlopen(req, timeout=600) as r:
            payload = r.read()
            status = r.status
    except urllib.error.HTTPError as e:
        payload = e.read()
        status = e.code
    ms = (time.perf_counter() - start) * 1000
    if raw:
        return status, payload, ms
    if status >= 300:
        raise RuntimeError(f"{method} {path} -> {status}: {payload[:500]!r}")
    return json.loads(payload) if payload else None

try:
    for _ in range(120):
        try:
            urllib.request.urlopen(base + "/api/v1/auth/login", timeout=2)
        except urllib.error.HTTPError:
            break
        except Exception:
            time.sleep(1)
    token = call("POST", "/api/v1/auth/login", {"Password": password, "RememberMe": False})["AccessToken"]

    ids_file = workdir / "backups.json"
    if do_setup:
        ids = {}
        for kind in ["folder", "distributed-file", "same-folder-file"]:
            source = workdir / "sources" / kind
            remote = workdir / "remote" / kind
            remote.mkdir(parents=True, exist_ok=True)
            sources = []
            for i in range(COUNT):
                entry = f"entry-{i:05d}"
                if kind == "folder":
                    p = source / entry
                    p.mkdir(parents=True, exist_ok=True)
                    (p / "payload.txt").write_text("fixture")
                    sources.append(str(p) + os.sep)
                elif kind == "distributed-file":
                    p = source / entry
                    p.mkdir(parents=True, exist_ok=True)
                    (p / "payload.txt").write_text("fixture")
                    sources.append(str(p / "payload.txt"))
                else:
                    source.mkdir(parents=True, exist_ok=True)
                    (source / (entry + ".txt")).write_text("fixture")
                    sources.append(str(source / (entry + ".txt")))
            created = call("POST", "/api/v1/backups", {"Backup": {
                "Name": kind, "TargetURL": remote.as_uri() + "/", "Sources": sources,
                "Settings": [{"Name": "--no-encryption", "Value": "true"}, {"Name": "--snapshot-policy", "Value": "off"}],
                "Filters": [], "Tags": [], "Metadata": {}}, "Schedule": None})
            task = call("POST", f"/api/v1/backup/{created['ID']}/start")["ID"]
            while True:
                state = call("GET", f"/api/v1/task/{task}")
                if state["Status"] == "Completed":
                    break
                if state["Status"] == "Failed":
                    raise RuntimeError(f"backup {kind} failed: {state}")
                time.sleep(1)
            ids[kind] = created["ID"]
        ids_file.write_text(json.dumps(ids))
    ids = json.loads(ids_file.read_text())

    extensions = call("GET", "/api/v1/systeminfo")["APIExtensions"]
    report = {"label": label, "rootPagingExtension": "v2:backup:list-folder-root-paging" in extensions, "backups": {}}

    def listing(backup_id, time_value, extra, repeat=1):
        body = {"BackupId": backup_id, "Time": time_value, "Paths": None, **extra}
        runs = []
        for _ in range(repeat):
            status, payload, ms = call("POST", "/api/v2/backup/list-folder", body, raw=True)
            runs.append(ms)
        try:
            result = json.loads(payload)
        except ValueError:
            result = {"raw": payload[:300].decode(errors="replace")}
        return {"raw": result.get("raw"),"status": status, "bytes": len(payload), "ms_median": round(statistics.median(runs), 1),
                "ms_all": [round(x, 1) for x in runs], "count": len(result.get("Data") or []),
                "pageInfo": result.get("PageInfo"), "paths": [x["Path"] for x in (result.get("Data") or [])]}

    for kind, backup_id in ids.items():
        filesets = call("POST", "/api/v2/backup/list-filesets", {"BackupId": backup_id})
        t = filesets["Data"][0]["Time"]
        r = {}
        # Warm up once, then measure
        listing(backup_id, t, {"PageSize": 0, "Page": 0})
        r["omitted"] = listing(backup_id, t, {}, 5)
        r["pageSize0"] = listing(backup_id, t, {"PageSize": 0, "Page": 0}, 5)
        r["pageSize10_page0"] = listing(backup_id, t, {"PageSize": 10, "Page": 0}, 5)
        r["pageSize10_page1"] = listing(backup_id, t, {"PageSize": 10, "Page": 1}, 1)
        r["pageRoots_page0"] = listing(backup_id, t, {"PageSize": 10, "Page": 0, "PageRoots": True}, 5)
        r["pageRoots_page1"] = listing(backup_id, t, {"PageSize": 10, "Page": 1, "PageRoots": True}, 1)
        total = r["pageSize0"]["count"]
        last = max((total + 9) // 10 - 1, 0)
        r["pageRoots_last"] = listing(backup_id, t, {"PageSize": 10, "Page": last, "PageRoots": True}, 1)
        r["pageRoots_past"] = listing(backup_id, t, {"PageSize": 10, "Page": last + 1, "PageRoots": True}, 1)
        r["pageRoots_size0"] = listing(backup_id, t, {"PageSize": 0, "Page": 0, "PageRoots": True}, 1)
        concatenated = []
        pages = 0
        while True:
            page = listing(backup_id, t, {"PageSize": 10, "Page": pages, "PageRoots": True}, 1)
            if not page["paths"]:
                break
            concatenated += page["paths"]
            pages += 1
            if pages > 1000:
                break
        full = r["pageSize0"]["paths"]
        r["concatenated"] = {"pages": pages, "count": len(concatenated), "equalsFull": concatenated == full,
                             "unique": len(set(concatenated)) == len(concatenated)}
        r["omittedEqualsFull"] = r["omitted"]["paths"] == full
        for v in r.values():
            if isinstance(v, dict) and "paths" in v:
                v["first"] = v["paths"][:2]
                v["last"] = v["paths"][-1:]
                del v["paths"]
        report["backups"][kind] = r
    out = workdir / f"report-{label}.json"
    out.write_text(json.dumps(report, indent=1))
    print(json.dumps(report, indent=1))
finally:
    proc.terminate()
    try:
        proc.wait(30)
    except subprocess.TimeoutExpired:
        proc.kill()
