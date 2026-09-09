"""Rewrites the status table of triage/BRANCHES.md from the jj bookmarks and the open pull requests.

Run from the duplicati checkout, with triage/ on disk (after `jj new triage`):
    mise exec uv -- uv run --no-project python -I triage/tools/branches.py
The table between the status markers is replaced; the rest of the file is kept.
It needs the network for gh (outside the sandbox).
"""
import glob, json, os, subprocess, sys

HOME = os.path.expanduser('~')
JJ = sorted(glob.glob(os.path.join(HOME, 'AppData/Local/mise/installs/jj/*/jj.exe')))[-1]
GH = sorted(glob.glob(os.path.join(HOME, 'AppData/Local/mise/installs/github-cli/*/bin/gh.exe')))[-1]
FILE = os.path.join('triage', 'BRANCHES.md')
START, END = '<!-- status:start -->', '<!-- status:end -->'
SKIP = {'master', 'triage'}
ORDER = ['fix/', 'feat/', 'perf/', 'chore/', 'ci/', 'test/', 'probe/']


def run(*args):
    return subprocess.run(args, capture_output=True, text=True, encoding='utf-8', check=True).stdout


bookmarks = {}
for line in run(JJ, 'bookmark', 'list', '-T', 'if(remote, "", name ++ "\\t" ++ normal_target.commit_id().short(8) ++ "\\n")').splitlines():
    if '\t' in line:
        name, commit = line.split('\t')
        if name not in SKIP:
            bookmarks[name] = commit

prs = {p['headRefName']: p for p in json.loads(run(GH, 'pr', 'list', '--repo', 'duplicati/duplicati', '--author', 'JamBalaya56562',
                                                   '--state', 'open', '--limit', '200', '--json', 'number,headRefName'))}

rows = []
for name, commit in bookmarks.items():
    merged = run(JJ, 'log', '--no-graph', '-r', f'present("{name}") & ::master@upstream', '-T', 'commit_id').strip() != ''
    parent = run(JJ, 'log', '--no-graph', '-r', f'"{name}"-', '-T', 'bookmarks').strip()
    base = '' if 'master' in parent or not parent else parent.replace('*', '').split()[0]
    if merged:
        state = 'マージ済み（消してよい）'
    elif name in prs:
        state = f"[#{prs[name]['number']}](https://github.com/duplicati/duplicati/pull/{prs[name]['number']})"
    else:
        state = 'PR なし'
    key = (0 if name in prs else 1, next((i for i, p in enumerate(ORDER) if name.startswith(p)), len(ORDER)), name)
    rows.append((key, f'| `{name}` | {commit} | {state} | {f"`{base}` の上" if base else ""} |'))

rows.sort()
open_count = sum(1 for n in bookmarks if n in prs)
table = [START, '',
         f'{len(bookmarks)} 本（PR が開いているもの {open_count} 本、PR の無いもの {len(bookmarks) - open_count} 本）。`tools/branches.py` が作った表。手で直さない。', '',
         '| ブランチ | commit | PR | 土台 |', '|---|---|---|---|'] + [r for _, r in rows] + ['', END]

text = open(FILE, encoding='utf-8').read()
before, rest = text.split(START, 1)
after = rest.split(END, 1)[1]
open(FILE, 'w', encoding='utf-8', newline='\n').write(before + '\n'.join(table) + after)
missing = [n for n in bookmarks if f'### `{n}`' not in text]
extra = [line[5:-1] for line in text.splitlines() if line.startswith('### `') and line[5:-1] not in bookmarks]
print(f'{len(bookmarks)} branches, {open_count} open PRs')
if missing:
    print('no details section:', ', '.join(missing))
if extra:
    print('details for a branch that is gone:', ', '.join(extra))
