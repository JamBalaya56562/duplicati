import json,sys
for lab in ["before","after"]:
    r=json.load(open(sys.argv[1]+f"/work/report-{lab}.json"))
    print("==",lab,"ext=",r["rootPagingExtension"])
    for k,b in r["backups"].items():
        print(" ",k,"concat=",b["concatenated"],"omittedEqualsFull=",b["omittedEqualsFull"])
        for q,v in b.items():
            if isinstance(v,dict) and "status" in v:
                pi=v["pageInfo"] or {}
                print(f"    {q:18} st={v['status']} n={v['count']:5} bytes={v['bytes']:7} ms={v['ms_median']:7} page={pi.get('Page')} size={pi.get('PageSize')} pages={pi.get('Pages')} total={pi.get('Total')} raw={(v['raw'] or '')[:80]!r} first={[p[-30:] for p in v['first']]}")
