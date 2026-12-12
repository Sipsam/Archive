"""Conservative Archive administration. Python 3.9+; no external packages.
Git content and stderr never go to the console. Reports contain metadata only.
"""
import argparse
import collections
import datetime
import functools
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile
from urllib.parse import urlsplit

import archive_lfs


class Failure(Exception):
    pass


def run(args, cwd, data=None, ok=(0,)):
    env = dict(os.environ, GIT_TERMINAL_PROMPT='0', GIT_LFS_SKIP_SMUDGE='1')
    p = subprocess.run(['git', '-c', 'core.quotepath=false', *args], cwd=cwd,
                       input=data, stdout=subprocess.PIPE, stderr=subprocess.PIPE, env=env)
    if p.returncode not in ok:
        raise Failure('Git operation failed: ' + args[0] + ' (exit ' + str(p.returncode) + '; raw output withheld)')
    return p.stdout.decode('utf-8', 'strict').strip()


def refs(root):
    out = run(['for-each-ref', '--format=%(refname) %(objectname)'], root)
    return dict(line.split(' ', 1) for line in out.splitlines())


def oid(root, ref):
    return run(['rev-parse', '--verify', ref + '^{commit}'], root)


def ancestor(root, a, b):
    p = subprocess.run(['git', 'merge-base', '--is-ancestor', a, b], cwd=root, capture_output=True)
    if p.returncode not in (0, 1):
        raise Failure('merge-base failed')
    return p.returncode == 0


def excluded(name):
    return name.startswith('security/') or 'backup' in name.split('/')


def inventory(root):
    rr = refs(root)
    local = {k[11:]: v for k, v in rr.items() if k.startswith('refs/heads/')}
    remote = {k[20:]: v for k, v in rr.items() if k.startswith('refs/remotes/origin/') and k != 'refs/remotes/origin/HEAD'}
    rows = []
    for name in sorted(local.keys() | remote.keys()):
        a, b = local.get(name), remote.get(name)
        ahead = behind = 0
        base = None
        if a and b:
            ahead, behind = map(int, run(['rev-list', '--left-right', '--count', a+'...'+b], root).split())
            base = run(['merge-base', a, b], root, ok=(0, 1)) or None
            state = 'UP_TO_DATE' if a == b else 'DIVERGED' if ahead and behind else 'LOCAL_AHEAD' if ahead else 'FAST_FORWARD'
        else:
            state = 'LOCAL_ONLY' if a else 'REMOTE_ONLY'
        rows.append(dict(project=name.split('/')[0] if '/' in name else '(root)', branch=name,
                         local=a, remote=b, ahead=ahead, behind=behind, mergeBase=base,
                         state=state, diverged=state=='DIVERGED', security='REQUIRED',
                         latest=run(['show','-s','--format=%H %cs', a or b], root),
                         risk='MANUAL_REVIEW' if state=='DIVERGED' or excluded(name) else state,
                         recommendation='review snapshots and security; never automatic merge' if state=='DIVERGED' else 'scan before push' if state in ('LOCAL_AHEAD','LOCAL_ONLY') else state))
    return rows


URL_SCHEME = b'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+.-'
URL_LETTERS = URL_SCHEME[:52]
URL_CREDENTIALS = re.compile(rb'[^\s/:]+:[^\s/@]{4,}@')
JWT_SEGMENT = re.compile(rb'[A-Za-z0-9_-]*')


def credential_url_spans(content):
    # The scheme cannot contain a colon. Search for the literal separator
    # before walking a scheme, so each candidate inspects a disjoint prefix.
    position = 0
    while (separator := content.find(b'://', position)) != -1:
        position = separator + 3
        credentials = URL_CREDENTIALS.match(content, position)
        if credentials is None:
            continue
        start = separator
        first_letter = separator
        while start and content[start - 1] in URL_SCHEME:
            start -= 1
            if content[start] in URL_LETTERS:
                first_letter = start
        if first_letter != separator:
            yield first_letter, credentials.end()
            position = credentials.end()


def jwt_spans(content):
    position = 0
    while (start := content.find(b'eyJ', position)) != -1:
        first_end = JWT_SEGMENT.match(content, start + 3).end()
        # A later eyJ in this same run has the same tail and fewer characters
        # in its first segment. Skip the whole run after a failed attempt.
        position = first_end
        if first_end - start < 13 or content[first_end:first_end + 1] != b'.':
            continue
        second_end = JWT_SEGMENT.match(content, first_end + 1).end()
        if second_end - first_end < 11 or content[second_end:second_end + 1] != b'.':
            continue
        third_end = JWT_SEGMENT.match(content, second_end + 1).end()
        if third_end - second_end >= 11:
            yield start, third_end
            position = third_end


def match_spans(rule, content):
    if callable(rule):
        return rule(content)
    return (match.span() for match in re.finditer(rule, content))


# Deliberately no matching text, value hashes or source lines in findings.
ASSIGNMENT = re.compile(rb"""(?i)(?:password|passwd|secret|api[_-]?key|access[_-]?token|jwt[_-]?secret|aws_secret_access_key)["']?[ \t]*[=:][ \t]*["']?([^\s"'$\x60{}<>;,#]{8,})""")
REFERENCE = re.compile(rb"""(?i)(?:process\.env[.\[]|os\.(?:getenv\(|environ[.\[])|System\.getenv\(|%[A-Z_][A-Z_0-9]*%$)""")
PLACEHOLDER = re.compile(rb"""(?i)(?:(?:your|example|dummy|fake|test|sample)[_-](?:api[_-]?)?(?:key|password|secret|token)(?:[_-]here)?|change[_-]?me|replace[_-]?me|placeholder|x{8,})""")


def assignment_spans(content):
    for match in ASSIGNMENT.finditer(content):
        value = match[1]
        if not REFERENCE.match(value) and not PLACEHOLDER.fullmatch(value):
            yield match.span()


ENV_PASSWORD = re.compile(rb'\$(?:[A-Za-z_]\w*|\{[A-Za-z_]\w*\})|%[A-Za-z_]\w*%|<[A-Za-z_][\w-]*>')


def literal_url_spans(content):
    for start, end in credential_url_spans(content):
        username = content.index(b'://', start, end) + 3
        password = content[content.index(b':', username, end) + 1:end - 1]
        if not ENV_PASSWORD.fullmatch(password) and not PLACEHOLDER.fullmatch(password):
            yield start, end


RULES = [
    ('OpenAI key', rb'sk-(?:(?:proj|svcacct|admin)-(?:[A-Za-z0-9_-]{58}|[A-Za-z0-9_-]{74})T3BlbkFJ(?:[A-Za-z0-9_-]{58}|[A-Za-z0-9_-]{74})|[A-Za-z0-9]{20}T3BlbkFJ[A-Za-z0-9]{20})(?![A-Za-z0-9_-])'),
    ('Anthropic key', rb'sk-ant-(?:api03|admin01)-[A-Za-z0-9_-]{93}AA(?![A-Za-z0-9_-])'),
    ('Google API key', rb'AIza[A-Za-z0-9_-]{35}(?![A-Za-z0-9_-])'),
    ('Google auth key', rb'AQ\.Ab[A-Za-z0-9_-]{48}(?![A-Za-z0-9_-])'),
    ('Stripe live key', rb'(?:sk|rk)_live_[A-Za-z0-9]{16,}'),
    ('Stripe test key (review)', rb'(?:sk|rk)_test_[A-Za-z0-9]{16,}'),
    ('SendGrid', rb'SG\.[A-Za-z0-9_-]{22}\.[A-Za-z0-9_-]{43}'),
    ('GitHub token', rb'(?:gh[pousr]_[A-Za-z0-9]{30,255}|github_pat_[A-Za-z0-9_]{30,255})'),
    ('AWS access ID', rb'(?:AKIA|ASIA)[A-Z0-9]{16}'),
    ('Private key', rb'-----BEGIN (?:RSA |EC |OPENSSH |DSA )?PRIVATE KEY-----'),
    ('JWT', jwt_spans),
    ('Credential assignment (review)', assignment_spans),
    ('Credential URL (review)', literal_url_spans),
]


_OBJECT_SCAN_CACHE = {}
EXCEPTION_FILE = Path(__file__).with_name('archive-security-exceptions.json')


@functools.lru_cache(maxsize=4096)
def report_string(value):
    # Paths and ref names are supplied by the scanned repository too.
    data = value.encode('utf-8')
    if any(next(iter(match_spans(rule, data)), None) for _, rule in RULES):
        return '[redacted]'
    return value


def report_metadata(value):
    if isinstance(value, str):
        return report_string(value)
    if isinstance(value, list):
        return [report_metadata(item) for item in value]
    if isinstance(value, dict):
        # Keep distinct ref entries distinguishable even if both names are masked.
        return {(key if report_string(key) == key else '[redacted ref %d]' % index): report_metadata(item)
                for index, (key, item) in enumerate(value.items(), 1)}
    return value


def reviewed_exceptions(data):
    entries = json.loads(data)
    if not isinstance(entries, list):
        raise Failure('Expected a list of reviewed security exceptions')
    result = set()
    kinds = {kind for kind, _ in RULES}
    for entry in entries:
        if (not isinstance(entry, dict) or set(entry) != {'object', 'type', 'line', 'reason'}
                or not isinstance(entry['object'], str)
                or not re.fullmatch(r'(?:[a-f0-9]{40}|[a-f0-9]{64})', entry['object'])
                or not isinstance(entry['type'], str) or entry['type'] not in kinds
                or type(entry['line']) is not int or entry['line'] < 1
                or not isinstance(entry['reason'], str) or not entry['reason'].strip()):
            raise Failure('Invalid reviewed security exception')
        result.add((entry['object'], entry['type'], entry['line']))
    return result


def security(root, revisions=None, exception_data=None):
    exceptions = reviewed_exceptions(EXCEPTION_FILE.read_bytes() if exception_data is None else exception_data)
    args = revisions or ['--all', '--reflog']
    listing = run(['rev-list', '--objects', *args], root)
    objects = dict((line.split(' ', 1)+[''])[:2] for line in listing.splitlines())
    proc = subprocess.Popen(['git', 'cat-file', '--batch'], cwd=root, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL)
    hits, pointers = [], []
    try:
        for obj, path in objects.items():
            if obj in _OBJECT_SCAN_CACHE:
                cached_hits,cached_pointers=_OBJECT_SCAN_CACHE[obj]
                hits.extend(dict(h,path=path) for h in cached_hits)
                pointers.extend(dict(p,path=path) for p in cached_pointers)
                continue
            hit_start,pointer_start=len(hits),len(pointers)
            proc.stdin.write((obj+'\n').encode()); proc.stdin.flush()
            header = proc.stdout.readline().split()
            if len(header) != 3:
                raise Failure('Missing Git object during security scan')
            size = int(header[2])
            content = proc.stdout.read(size)
            if len(content) != size or proc.stdout.read(1) != b'\n':
                raise Failure('Incomplete object read')
            # Scan commits, tags and blobs, including binary blobs; tree entries have no credential values.
            if header[1] not in (b'blob', b'commit', b'tag'):
                continue
            if header[1] == b'blob':
                pointer = archive_lfs.pointer(content)
                if pointer is not None:
                    pointers.append(dict(pointer, blob=obj, path=path))
            for kind, rule in RULES:
                line, previous = 1, 0
                for start, _ in match_spans(rule, content):
                    line += content.count(b'\n', previous, start)
                    previous = start
                    hits.append(dict(type=kind, object=obj, objectType=header[1].decode(), path=path,
                                     line=line,
                                     severity='HIGH' if '(review)' not in kind else 'REVIEW',
                                     classification='candidate; validity and revocation unverified'))
            _OBJECT_SCAN_CACHE[obj]=([dict(h) for h in hits[hit_start:]],[dict(p) for p in pointers[pointer_start:]])
    finally:
        proc.stdin.close(); proc.stdout.close(); proc.wait()
    if proc.returncode:
        raise Failure('cat-file scan failed')
    total = len(hits)
    hits = [h for h in hits if (h['object'], h['type'], h['line']) not in exceptions]
    counts = collections.Counter(h['severity'] for h in hits)
    if revisions is None:
        hit_objects={h['object'] for h in hits}
        affected=collections.defaultdict(list)
        for ref,commit in refs(root).items():
            reachable={line.split(' ',1)[0] for line in run(['rev-list','--objects',commit],root).splitlines()}
            for obj in hit_objects & reachable: affected[obj].append(ref)
        changes=collections.defaultdict(set)
        pointer_paths = {p['blob']: {p['path']} for p in pointers}
        current=None
        for line in run(['log','--all','--reflog','--raw','--no-abbrev','--format=COMMIT:%H','-m'],root).splitlines():
            if line.startswith('COMMIT:'): current=line[7:]
            elif line.startswith(':') and not line.startswith('::'):
                fields=line.split('\t',1)[0].split()
                for obj in fields[2:4]:
                    if obj in hit_objects: changes[obj].add(current)
                    if obj in pointer_paths:
                        pointer_paths[obj].update(line.split('\t')[1:])
        for pointer in pointers:
            pointer['paths'] = sorted(pointer_paths[pointer['blob']])
        for hit in hits:
            hit['affectedRefs']=affected[hit['object']]
            hit['changeCommits']=sorted(changes[hit['object']])
    return dict(scanner='archive-regex-v3',
                scope=args, objects=len(objects), findings=report_metadata(hits), lfsPointers=report_metadata(pointers),
                highFindings=counts['HIGH'], reviewFindings=counts['REVIEW'], exceptedFindings=total-len(hits),
                complete=True, clean=counts['HIGH']==0)


def clean(root):
    if run(['status', '--porcelain'], root):
        raise Failure('Clean working tree including untracked files required')


def backup(root, destination):
    dest = Path(destination).resolve()
    if dest == root or root in dest.parents:
        raise Failure('Backup must be outside the repository')
    dest.mkdir(parents=True, exist_ok=False)
    gitdir = Path(run(['rev-parse','--path-format=absolute','--git-common-dir'], root))
    shutil.copytree(gitdir, dest/'git-metadata')
    bundle = dest/'archive.bundle'
    run(['bundle','create',str(bundle),'--all'], root)
    run(['bundle','verify',str(bundle)], root)
    digest = hashlib.sha256(bundle.read_bytes()).hexdigest()
    (dest/'manifest.json').write_text(json.dumps(dict(refs=refs(root), sha256=digest),indent=2),encoding='utf-8')
    return dict(destination=str(dest), bundleVerified=True, sha256=digest,
                warning='Contains historical credentials. Protect backup access. Worktree changes not included.')


def live(root):
    text = run(['ls-remote','--heads','origin'], root)
    return {line.split('\t')[1][11:]: line.split('\t')[0] for line in text.splitlines()}


def live_tags(root):
    listing = run(['ls-remote', '--tags', '--refs', 'origin'], root)
    return {ref: obj for obj, ref in (line.split('\t') for line in listing.splitlines())}


def selected(rows, branch):
    if branch:
        rows = [r for r in rows if r['branch']==branch]
        if not rows:
            raise Failure('Branch not found')
    return rows


def sync(root, branch, dry):
    rows = selected(inventory(root), branch)
    if dry:
        return rows
    clean(root)
    actual = live(root)
    checked = set(re.findall(r'^branch refs/heads/(.+)$', run(['worktree','list','--porcelain'], root), re.M))
    result = []
    for row in rows:
        name = row['branch']
        if excluded(name) or name in checked or row['state'] not in ('FAST_FORWARD','REMOTE_ONLY') or actual.get(name)!=row['remote']:
            result.append(dict(branch=name, action='HELD', reason='checked out, unsafe relation, or stale remote'))
            continue
        if not security(root,[row['remote']])['clean']:
            result.append(dict(branch=name,action='SECURITY_BLOCKED'));continue
        if live(root).get(name)!=row['remote']:raise Failure('Remote changed during sync')
        # Atomic compare-and-swap; never checkout, merge, delete or reset.
        run(['update-ref','refs/heads/'+name,row['remote'],row['local'] or '0'*40], root)
        result.append(dict(branch=name,action='FAST_FORWARD_OR_CREATE'))
    return result


def cached_security(root, commit, write=False):
    exception_data = EXCEPTION_FILE.read_bytes()
    policy=hashlib.sha256(Path(__file__).read_bytes() + Path(archive_lfs.__file__).read_bytes() + b'\0' + exception_data).hexdigest()
    common=Path(run(['rev-parse','--path-format=absolute','--git-common-dir'],root))
    folder=common/'archive-security-cache'; path=folder/(policy+'-'+commit+'.json')
    if path.exists():
        try:
            value=json.loads(path.read_text(encoding='utf-8'))
            if value.get('policy')==policy and value.get('commit')==commit:return value['scan']
        except (ValueError,OSError):pass
    scan=security(root,[commit],exception_data)
    if write:
        folder.mkdir(exist_ok=True)
        path.write_text(json.dumps(dict(policy=policy,commit=commit,scan=scan)),encoding='utf-8')
    return scan


def push(root, branch, dry):
    if not branch:
        raise Failure('Push requires explicit -Branch; bulk push disabled')
    row = selected(inventory(root), branch)[0]
    if excluded(branch) or row['state'] not in ('LOCAL_AHEAD','LOCAL_ONLY'):
        raise Failure('Branch is not eligible for ordinary push')
    remote = live(root).get(branch)
    if remote != row['remote']:
        raise Failure('Remote changed; fetch and replan')
    scan = cached_security(root, row['local'], not dry)
    if not scan['clean']:
        return dict(branch=branch, state='SECURITY_BLOCKED', findings=scan['findings'], pushed=False)
    if dry:
        return dict(branch=branch, state='ELIGIBLE', pushed=False, whatIf=True)
    clean(root)
    if live(root).get(branch)!=remote or oid(root,'refs/heads/'+branch)!=row['local']:
        raise Failure('State changed during security scan')
    # Use the scanned immutable object, not a potentially moving local branch.
    run(['push','--no-follow-tags','origin',row['local']+':refs/heads/'+branch], root)
    if live(root).get(branch)!=row['local']:
        raise Failure('Post-push verification failed')
    return dict(branch=branch,pushed=True,commit=row['local'])


def push_tag(root, tag, dry):
    if not tag or not re.fullmatch(r'[A-Za-z0-9_-]+/.+', tag) or excluded(tag):
        raise Failure('Push requires an explicit project-namespaced tag')
    ref = 'refs/tags/' + tag
    run(['check-ref-format', ref], root)
    obj = run(['rev-parse', '--verify', ref], root)
    if ref in live_tags(root):
        raise Failure('Remote tag already exists')
    scan = cached_security(root, obj, not dry)
    if not scan['clean']:
        return dict(tag=tag, state='SECURITY_BLOCKED', findings=scan['findings'], pushed=False)
    if dry:
        return dict(tag=tag, state='ELIGIBLE', object=obj, pushed=False, whatIf=True)
    clean(root)
    if ref in live_tags(root) or run(['rev-parse', '--verify', ref], root) != obj:
        raise Failure('Tag changed during security scan')
    run(['push', '--no-follow-tags', 'origin', obj+':'+ref], root)
    if live_tags(root).get(ref) != obj:
        raise Failure('Post-push tag verification failed')
    return dict(tag=tag, pushed=True, object=obj)


def extract(root, project, branch, destination, dry):
    if not project or '/' in project or '\\' in project or project in ('.','..'):
        raise Failure('Project must be an exact top-level directory')
    ref = 'refs/heads/'+branch
    commit = oid(root, ref)
    if not run(['ls-tree',commit,'--',project], root).startswith('040000 tree '):
        raise Failure('Project directory absent from this branch; inspect tree before choosing a path')
    dest = Path(destination).resolve()
    if dest.exists() or dest==root or root in dest.parents or dest in root.parents:
        raise Failure('Destination must be new and outside repository')
    if dry:
        return dict(commit=commit,project=project,destination=str(dest),whatIf=True)
    # git archive does not follow stored symlinks or run filters/hooks. Preserve a ZIP
    # and extract only regular files after checking traversal and Windows aliases.
    import zipfile
    with tempfile.TemporaryDirectory() as temp:
        zpath = str(Path(temp)/'snapshot.zip')
        run(['archive','--format=zip','--output='+zpath,commit,'--',project],root)
        with zipfile.ZipFile(zpath) as z:
            for info in z.infolist():
                parts = info.filename.replace('\\','/').split('/')
                if any(p in ('.','..') or ':' in p or p.endswith((' ','.')) or re.match(r'(?i)^(CON|PRN|AUX|NUL|COM[0-9]|LPT[0-9])(?:\.|$)',p) for p in parts if p):
                    raise Failure('Unsafe archive path')
                if (info.external_attr >> 16) & 0o170000 == 0o120000:
                    raise Failure('Symlink extraction requires manual review')
            dest.mkdir(parents=True)
            z.extractall(dest)
    return dict(destination=str(dest),commit=commit,mode='file snapshot; no standalone history; LFS pointers remain pointers')


def check_project_namespace(project):
    if not isinstance(project, str) or not re.fullmatch(r'[A-Za-z0-9_-]+',project):
        raise Failure('Use an ASCII project namespace')
    if project.lower() in {'scripts', 'docs', 'main', 'security', 'backup', 'con', 'prn', 'aux', 'nul'} or re.fullmatch(r'(com|lpt)[1-9]', project.lower()):
        raise Failure('Project namespace reserved for Archive management')


def add(root, project, sources, dry, updating=False, preserve_tags=False):
    check_project_namespace(project)
    sources = {k:v for k,v in sources.items() if v}
    if not sources or ('' in sources and len(sources)>1):
        raise Failure('Choose SourceRepo OR frontend/backend repositories')
    check_sources(sources)
    if not updating and project.casefold() in {n.casefold() for n in registry(root)}:
        raise Failure('Project already registered')
    occupied = run(['ls-tree','--name-only','main'],root).splitlines()
    ref_prefixes = ('refs/heads/', 'refs/remotes/origin/', 'refs/tags/')
    for ref in refs(root):
        for prefix in ref_prefixes:
            if ref.startswith(prefix):
                occupied.append(ref[len(prefix):].split('/')[0])
    if not updating and project.casefold() in {name.casefold() for name in occupied}:
        raise Failure('Project already archived; updates require separate review')
    if dry:
        return dict(project=project,action='stage all source branches in isolated clone; review before import',whatIf=True)
    clean(root)
    base_refs=refs(root); remote_refs=live(root)
    tag_prefix = 'refs/tags/' + project + '/'
    remote_tags = live_tags(root) if preserve_tags else {}
    if preserve_tags and any(ref.startswith(tag_prefix) for ref in base_refs.keys() | remote_tags.keys()):
        raise Failure('Project tag namespace already exists')
    # Deliver a recoverable candidate, without changing live Archive refs.
    stage = Path(tempfile.mkdtemp(prefix='archive-add-'))
    run(['clone','--no-hardlinks','--no-checkout',str(root),str(stage/'candidate')],root)
    candidate = stage/'candidate'
    run(['config','user.name','Archive Manager'],candidate)
    run(['config','user.email','archive-manager@localhost'],candidate)
    run(['switch','main'],candidate)
    defaults = {}
    for index,(segment,url) in enumerate(sources.items()):
        if url.startswith('-') or ('://' in url and not url.startswith('https://')) or re.search(r'https://[^/]*@',url):
            raise Failure('Only credential-free HTTPS or local repository paths accepted')
        remote = 'source'+str(index)
        run(['remote','add',remote,url],candidate)
        prefix = project+('/'+segment if segment else '')
        fetch = ['fetch', '--no-tags', remote]
        if preserve_tags:
            fetch += ['+refs/heads/*:refs/remotes/'+remote+'/*', 'refs/tags/*:refs/tags/'+prefix+'/*']
        run(fetch, candidate)
        head = run(['ls-remote','--symref',remote,'HEAD'],candidate)
        match = re.search(r'ref: refs/heads/(.+)\tHEAD',head)
        if not match:
            raise Failure('Cannot determine source default branch')
        default = match[1]
        defaults[segment] = default
        run(['subtree','pull' if updating else 'add','--prefix='+prefix,remote,default],candidate)
        # Each namespaced branch keeps the complete source history as parent,
        # and changes only its project prefix relative to integrated main.
    main = oid(candidate,'main')
    for index,(segment,url) in enumerate(sources.items()):
        remote = 'source'+str(index)
        prefix = project+('/'+segment if segment else '')
        for ref,commit in refs(candidate).items():
            if not ref.startswith('refs/remotes/'+remote+'/') or ref.endswith('/HEAD'):
                continue
            name = ref.split('/',3)[3]
            target = project+('/'+segment if segment else '')+'/'+name
            previous=base_refs.get('refs/heads/'+target) if updating else None
            run(['switch','--detach',previous or main],candidate)
            run(['merge','-s','ours','--allow-unrelated-histories','--no-edit',commit],candidate)
            run(['rm','-r','--ignore-unmatch','--',prefix],candidate)
            run(['read-tree','--prefix='+prefix+'/', '-u',commit],candidate)
            if run(['diff','--cached','--name-only'],candidate):
                run(['commit','-m','archive: project branch snapshot'],candidate)
            run(['branch',target,'HEAD'],candidate)
    targets={'refs/heads/main':oid(candidate,'main')}
    targets.update({k:v for k,v in refs(candidate).items() if k.startswith('refs/heads/'+project+'/')})
    if preserve_tags:
        targets.update({k:v for k,v in refs(candidate).items() if k.startswith(tag_prefix)})
    scans=[security(candidate,[v]) for v in targets.values()]
    scan={'findings':[h for sc in scans for h in sc['findings']]}
    manifest=dict(project=project,sources=sources,defaultBranches=defaults,baseRefs=base_refs,remoteRefs=remote_refs,targets=targets,updating=updating)
    if preserve_tags:
        manifest['remoteTags'] = remote_tags
    (stage/'manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
    run(['bundle','create',str(stage/'candidate.bundle'),'--all'],candidate)
    run(['bundle','verify',str(stage/'candidate.bundle')],candidate)
    return dict(candidate=str(candidate),bundle=str(stage/'candidate.bundle'),securityFindings=len(scan['findings']),
                state='REVIEW_REQUIRED',liveArchiveChanged=False)


def remote_ok(record):
    return record['remoteState'] == 'REMOTE_AVAILABLE' or (
        record['remoteState'] == 'REMOTE_MISSING' and record['state'] == 'KNOWN_MISSING')


def check_sources(sources):
    if not isinstance(sources, dict) or ('' in sources and len(sources) > 1):
        raise Failure('Invalid registered sources')
    for segment, url in sources.items():
        if segment not in ('', 'frontend', 'backend') or not isinstance(url, str) or not url:
            raise Failure('Invalid registered source')
        if any(ord(c) < 32 for c in url) or url.startswith('-'):
            raise Failure('Unsafe source location')
        if not Path(url).is_absolute():
            parsed = urlsplit(url)
            if (parsed.scheme != 'https' or not parsed.hostname or parsed.username is not None
                    or parsed.fragment or parsed.query or '\\' in url):
                raise Failure('Expected credential-free HTTPS or a local repository')


def defaults_for(project, sources):
    return dict(id=project, name=project, description='unknown', type='unknown', path=project,
                stack=[], sources=sources, sourceLayout='multiple' if len(sources)>1 else 'single' if sources else 'unknown',
                defaultBranches=dict.fromkeys(sources, 'unverified'), namespace=project,
                preservation='subtree and namespaced refs', restoreGuide='docs/archive-manager-guide.md',
                refRecord='unknown', releaseRecord='unknown', licenseStatus='unverified', limitations=[])


def registry(root):
    path = root / 'docs/archive-projects.json'
    data = json.loads(path.read_text(encoding='utf8')) if path.exists() else {}
    if not isinstance(data, dict):
        raise Failure('Invalid registry')
    return data


def registry_errors(root):
    if not (root / 'docs/archive-projects.json').exists():
        tracked = run(['ls-tree','main','--','docs/archive-projects.json'],root)
        return ['Registered metadata file unavailable'] if tracked else []
    data = registry(root)
    dirs = set(run(['ls-tree','-d','--name-only','main'],root).splitlines()) - {'docs','scripts'}
    errors = ['Project directory and registry disagree: '+name for name in sorted(dirs ^ data.keys())]
    all_refs = refs(root)
    branches = {ref.split('/')[2] for ref in all_refs if ref.startswith('refs/heads/') and ref.count('/') >= 3}
    for name, entry in data.items():
        try:
            check_project_namespace(name)
            if not isinstance(entry, dict):
                raise Failure('Invalid project entry')
            check_sources(entry.get('sources'))
            if set(entry) != {'sources'}:
                template = defaults_for(name, entry['sources'])
                if any(not isinstance(entry.get(k), type(v)) for k,v in template.items()):
                    raise Failure('Invalid or missing metadata field')
                if any(entry[k] != name for k in ('id','path','namespace')):
                    raise Failure('Identity/path/namespace mismatch')
                if not all(isinstance(v,str) and v.strip() for v in
                           entry['stack'] + entry['limitations'] + list(entry['defaultBranches'].values())):
                    raise Failure('Invalid metadata value')
                if entry['sourceLayout'] not in ('single','multiple','split-branches','unknown'):
                    raise Failure('Invalid source layout')
                if set(entry['defaultBranches']) != set(entry['sources']):
                    raise Failure('Source default branch mapping mismatch')
            if name not in branches and not any(ref.startswith('refs/remotes/origin/'+name+'/') for ref in all_refs):
                raise Failure('Namespace has no archived branch')
        except (ValueError, Failure) as exc:
            errors.append(name + ': ' + (str(exc) if isinstance(exc, Failure) else 'invalid metadata'))
    return errors


def object_owners(root, names, wanted):
    owners = collections.defaultdict(set)
    # Diff paths identify objects actually stored under a project prefix, even after removal.
    changes = run(['log','--all','--reflog','-m','--root','--no-renames','--raw','--no-abbrev','--format=','-z'],root)
    parts = iter(changes.split('\0'))
    for header in parts:
        if not header.startswith(':'):
            continue
        path = next(parts, '')
        project = path.partition('/')[0]
        if project in names:
            for obj in header.split()[2:4]:
                if obj in wanted:
                    owners[obj].add(project)
    # Standalone source history has unprefixed paths. Scope it using recorded
    # subtree split commits, never the integrated Archive branch ancestry.
    logs = run(['log','--all','--grep=^git-subtree-dir:','--format=%B%x00'],root)
    splits = collections.defaultdict(set)
    for message in logs.split('\0'):
        directory = re.search(r'^git-subtree-dir: ([^/\n]+)',message,re.M)
        split = re.search(r'^git-subtree-split: ([0-9a-f]{40,64})$',message,re.M)
        if directory and directory[1] in names and split:
            splits[directory[1]].add(split[1])
    for project, commits in splits.items():
        for line in run(['rev-list','--objects',*sorted(commits)],root).splitlines():
            obj = line.partition(' ')[0]
            if obj in wanted:
                owners[obj].add(project)
    # An original tracking ref can retain discarded payload pointers that never
    # entered an Archive snapshot. Match its configured URL to registered sources.
    source_projects = collections.defaultdict(set)
    for project, entry in names.items():
        for url in entry['sources'].values():
            source_projects[url.rstrip('/')].add(project)
    local_refs = refs(root)
    archive_lineage = set(run(['rev-list','--first-parent','main'],root).splitlines())
    for remote in run(['remote'],root).splitlines():
        if remote == 'origin':
            continue
        url = run(['remote','get-url',remote],root)
        matches = source_projects.get(url.rstrip('/'))
        if not matches:
            continue
        tips = sorted({v for k,v in local_refs.items() if k.startswith('refs/remotes/'+remote+'/')})
        if not tips:
            continue
        objects = {line.partition(' ')[0] for line in run(['rev-list','--objects',*tips],root).splitlines()}
        if objects.isdisjoint(archive_lineage):
            for obj in wanted & objects:
                owners[obj].update(matches)
    return owners, splits


def project_refs(root, name, all_refs):
    result = []
    for ref, obj in all_refs.items():
        if not any(ref.startswith(prefix+name+'/') for prefix in ('refs/heads/','refs/remotes/origin/','refs/tags/')):
            continue
        commit = oid(root,ref)
        result.append(dict(ref=ref, object=obj, commit=commit,
                           tree=run(['rev-parse', commit+'^{tree}'],root),
                           projectPathPresent=bool(run(['ls-tree',commit,'--',name],root))))
    return result


def restore_status(root, name, present, records, refs_info, splits):
    status = dict.fromkeys(('independentStructure','originalHistory','originalBranches','originalTags',
                            'lfsPayload','releases','externalModels','externalDatasets','externalServices',
                            'runtimeDependencies'), 'UNVERIFIED')
    status['sourceSnapshot'] = 'AVAILABLE' if present else 'UNAVAILABLE'
    if records:
        states = {r['state'] for r in records}
        status['lfsPayload'] = ('VERIFIED' if states == {'AVAILABLE'} else 'PARTIAL' if 'AVAILABLE' in states
                                else 'UNVERIFIED' if 'UNVERIFIED' in states else 'UNAVAILABLE')
    if splits:
        status.update(originalHistory='PARTIAL', independentStructure='AVAILABLE')
    folder = root / 'docs/archives' / name
    if (folder/'refs.json').is_file():
        record = json.loads((folder/'refs.json').read_text(encoding='utf8'))
        actual = {r['ref']:r for r in refs_info}
        branches = []
        for branch, saved in record['branches'].items():
            ref = actual.get('refs/heads/'+name+'/'+branch) or actual.get('refs/remotes/origin/'+name+'/'+branch)
            branches.append(bool(ref and ancestor(root,saved['head'],ref['commit'])
                                 and run(['rev-parse',saved['head']+'^{tree}'],root)==saved['tree']))
        tags = [actual.get('refs/tags/'+name+'/'+tag,{}).get('object')==saved['object']
                for tag,saved in record['tags'].items()]
        for key, checks in [('originalBranches',branches),('originalTags',tags)]:
            if checks:
                status[key] = 'VERIFIED' if all(checks) else 'PARTIAL' if any(checks) else 'UNAVAILABLE'
        if branches and all(branches):
            status.update(originalHistory='AVAILABLE', independentStructure='AVAILABLE')
    # Some imports keep implementation and build manifests on side branches.
    commits = {'main'} | {r['commit'] for r in refs_info if r['projectPathPresent']}
    manifests = set()
    for commit in sorted(commits):
        for path in run(['ls-tree','-r','--name-only',commit,'--',name],root).splitlines():
            file = Path(path)
            if file.match('requirements*.txt') or file.name in {'pyproject.toml','package.json','pom.xml',
                    'build.gradle','build.gradle.kts','packages-lock.json','environment.yml'}:
                manifests.add(path)
    if manifests:
        status['runtimeDependencies'] = 'PARTIAL'
    release_evidence = []
    if (folder/'releases.json').is_file():
        for row in json.loads((folder/'releases.json').read_text(encoding='utf8')):
            archive = row['archive']
            assets = row['source'].get('assets', [])
            release_evidence.append(dict(tag=archive['tag'], recordedAssets=len(assets),
                recordedChecksums=sum(bool(a.get('sha256')) for a in assets),
                access='restricted draft' if archive.get('draft') else 'published per archive record',
                payloadChecked=False))
        if any(r['access']=='restricted draft' for r in release_evidence):
            status['releases'] = 'PARTIAL'
    if name == '2026_ICT_Model' and any(r['access']=='restricted draft' for r in release_evidence):
        status['externalModels'] = 'PARTIAL'
    if name == 'Team_DES' and not records and (folder/'README.md').exists():
        status['lfsPayload'] = 'NOT_APPLICABLE'
    checksum_file = folder/'SHA256SUMS.txt'
    checksums = {}
    if checksum_file.is_file():
        for line in checksum_file.read_text(encoding='utf8').splitlines():
            match = re.fullmatch(r'([0-9a-f]{64})  (.+)',line)
            if match:
                checksums[match[2]] = match[1]
    evidence = dict(sourceSplitCommits=sorted(splits), recordedChecksums=checksums, releases=release_evidence, dependencyManifests=sorted(manifests),
                    recordedChecksumFile=checksum_file.relative_to(root).as_posix() if checksum_file.is_file() else None)
    return status, evidence


def probe_source(root, url):
    try:
        result = subprocess.run(['git','ls-remote','--symref',url,'HEAD'],cwd=root,capture_output=True,
                                timeout=12,env=dict(os.environ,GIT_TERMINAL_PROMPT='0',GCM_INTERACTIVE='Never'))
    except (OSError, subprocess.TimeoutExpired):
        return 'UNVERIFIED'
    return 'AVAILABLE' if result.returncode == 0 and result.stdout.strip() else 'ACCESS_UNVERIFIED'


def projects(root, selected_project, remote_lfs, check_remote):
    data = registry(root)
    errors = registry_errors(root)
    if selected_project and selected_project not in data:
        raise Failure('Unknown project')
    # Continue reporting valid entries when other projects have structural drift.
    for name, entry in data.items():
        check_project_namespace(name)
        if not isinstance(entry, dict):
            raise Failure('Invalid project entry')
        check_sources(entry.get('sources'))
    scan = security(root)
    records = archive_lfs.inspect(root,scan['lfsPointers'],remote_lfs)
    wanted = {h['object'] for h in scan['findings']} | {p['blob'] for p in scan['lfsPointers']}
    owners, splits = object_owners(root,data,wanted)
    security_counts = collections.defaultdict(collections.Counter)
    def attribution(names):
        return next(iter(names)) if len(names)==1 else () if names else None
    findings_by_object = {}
    for hit in scan['findings']:
        obj = hit['object']
        projects_for_object = owners[obj]
        security_counts[attribution(projects_for_object)][hit['severity']] += 1
        if selected_project and projects_for_object and selected_project not in projects_for_object:
            continue
        item = findings_by_object.setdefault(obj, dict(projects=sorted(projects_for_object),
            attribution='project' if len(projects_for_object)==1 else 'shared' if projects_for_object else 'unclassified',
            counts=collections.Counter()))
        item['counts'][hit['severity']] += 1
    lfs = collections.defaultdict(list)
    dependency_records = collections.defaultdict(list)
    for record in records:
        names = set().union(*(owners[p['blob']] for p in record['pointers']))
        record['projects'] = sorted(names)
        for project in names:
            dependency_records[project].append(record)
        lfs[attribution(names)].append(record)
    all_refs = refs(root)
    rows = inventory(root)
    output = []
    for name, entry in data.items():
        if selected_project and name != selected_project:
            continue
        info = project_refs(root,name,all_refs)
        present = bool(run(['ls-tree','-d','main','--',name],root))
        sources = {k:probe_source(root,v) if check_remote else 'UNVERIFIED' for k,v in entry['sources'].items()}
        restoration, evidence = restore_status(root,name,present,dependency_records[name],info,splits[name])
        output.append(dict(project=name, metadata=dict(defaults_for(name,entry['sources']),**entry),
                           pathPresent=present, refs=info, branches=[r for r in rows if r['project']==name],
                           sourceAccess=sources, security=security_counts[name], lfs=lfs[name],
                           restoration=restoration,evidence=evidence))
        if check_remote and (not sources or any(v!='AVAILABLE' for v in sources.values())):
            errors.append(name+' source access unverified')
    if any(r['state'] not in ('KNOWN_MISSING','AVAILABLE') or remote_lfs and not remote_ok(r) for r in records):
        errors.append('Archive LFS scan incomplete or failed')
    if not scan['clean']:
        errors.append('Archive security scan found HIGH findings')
    return dict(verifiedAt=datetime.datetime.now(datetime.timezone.utc).isoformat(),scope=scan['scope'],
                issues=errors,projects=output,securityObjects=findings_by_object,sharedSecurity=security_counts[()],
                unclassifiedSecurity=security_counts[None],sharedLfs=lfs[()],
                unclassifiedLfs=lfs[None])


def validate(root, remote_lfs=False):
    fsck = subprocess.run(['git','fsck','--full'],cwd=root,capture_output=True)
    scan = security(root)
    records = archive_lfs.inspect(root, scan['lfsPointers'], remote_lfs)
    missing = [dict(pointer, state=r['state']) for r in records if r['state'] in
               ('KNOWN_MISSING', 'UNEXPECTED_MISSING') for pointer in r['pointers']]
    errors = registry_errors(root)
    rows = inventory(root)
    trees = []
    for row in rows:
        commit = row['local'] or row['remote']
        trees.append(dict(branch=row['branch'],rootTree=run(['rev-parse',commit+'^{tree}'],root),
                          projectPathPresent=bool(run(['ls-tree',commit,'--',row['project']],root)) if row['project']!='(root)' else None))
    return dict(objectsValid=fsck.returncode==0,fsckExit=fsck.returncode,
                danglingLines=sum('dangling ' in s for s in fsck.stdout.decode(errors='replace').splitlines()),
                mainDirectories=run(['ls-tree','-d','--name-only','main'],root).splitlines(),
                branches=rows,trees=trees,securityPassed=scan['clean'],highFindings=scan['highFindings'],
                reviewFindings=scan['reviewFindings'],exceptedFindings=scan['exceptedFindings'],securityFindings=len(scan['findings']),missingLfs=missing,
                verifiedAt=datetime.datetime.now(datetime.timezone.utc).isoformat(),scope=scan['scope'],
                registryErrors=errors, lfsObjects=records,
                lfsPassed=all(r['state'] in ('AVAILABLE','KNOWN_MISSING') for r in records),
                remoteLfsPassed=(all(remote_ok(r) for r in records) if remote_lfs else None),
                limitations='Pointer preservation is not LFS payload recovery. Deletion intent requires a reviewed baseline.')


def verify_branches(root, branch=None):
    result=[]
    for row in selected(inventory(root),branch):
        scan=security(root,[row['local'] or row['remote']])
        result.append(dict(branch=row['branch'],commit=row['local'] or row['remote'],state=row['state'],security='PASS' if scan['clean'] else 'SECURITY_BLOCKED',reviewFindings=sum(h['severity']=='REVIEW' for h in scan['findings']),excluded=excluded(row['branch'])))
    return result


def push_safe(root,dry,continue_on_error=False):
    result=[]
    for row in inventory(root):
        if excluded(row['branch']) or row['state']!='LOCAL_AHEAD':continue
        try:result.append(push(root,row['branch'],dry))
        except Failure as exc:
            result.append(dict(branch=row['branch'],state='FAILED',reason=str(exc)))
            if not continue_on_error:break
    return result


def promote(root, candidate_path, dry=True):
    if not candidate_path:raise Failure('Candidate path required')
    candidate=Path(candidate_path).resolve()
    manifest_path=candidate.parent/'manifest.json'
    manifest=json.loads(manifest_path.read_text(encoding='utf-8'))
    project=manifest['project']; targets=manifest['targets']; base=manifest['baseRefs']
    if refs(root)!=base or live(root)!=manifest['remoteRefs']:raise Failure('STALE_CANDIDATE: local or remote refs changed')
    if 'remoteTags' in manifest and live_tags(root) != manifest['remoteTags']:
        raise Failure('STALE_CANDIDATE: remote tags changed')
    check_project_namespace(project)
    check_sources(manifest['sources'])
    data = registry(root)
    existing = data.get(project, {})
    if not isinstance(existing, dict):
        raise Failure('Invalid registered project')
    defaults = manifest.get('defaultBranches', {})
    if not isinstance(defaults,dict) or any(k not in manifest['sources'] or not isinstance(v,str) for k,v in defaults.items()):
        raise Failure('Invalid candidate default branches')
    if existing and (not manifest.get('updating') or existing.get('sources') != manifest['sources']):
        raise Failure('Candidate conflicts with registered project')
    for ref,commit in targets.items():
        if ref.startswith('refs/tags/'+project+'/'):
            if 'remoteTags' not in manifest or ref in base or ref in manifest['remoteTags']:
                raise Failure('Candidate tag must be new')
            run(['check-ref-format', ref], root)
            if run(['rev-parse', '--verify', ref], candidate) != commit:
                raise Failure('Candidate tag changed')
            if not security(candidate, [commit])['clean']:
                raise Failure('SECURITY_BLOCKED')
            continue
        if ref!='refs/heads/main' and not ref.startswith('refs/heads/'+project+'/'):raise Failure('Invalid target ref')
        run(['check-ref-format',ref],root)
        if oid(candidate,ref)!=commit:raise Failure('Candidate changed')
        if ref in base and not ancestor(candidate,base[ref],commit):raise Failure('Non fast-forward candidate')
        paths=run(['diff','--no-renames','--name-only',base.get(ref,base['refs/heads/main']),commit],candidate).splitlines()
        if any(not path.startswith(project+'/') for path in paths):raise Failure('Candidate changes outside project')
        if not security(candidate,[commit])['clean']:raise Failure('SECURITY_BLOCKED')
    if dry:return dict(state='REVIEW_REQUIRED',targets=targets,whatIf=True,requires='-Approve to apply; then push explicit refs')
    clean(root)
    checked=run(['branch','--show-current'],root)
    if checked!='main':raise Failure('Promote requires main checkout')
    active=run(['worktree','list','--porcelain'],root)
    for ref in targets:
        if ref!='refs/heads/main' and 'branch '+ref+'\n' in active+'\n':raise Failure('Target checked out in another worktree')
    for commit in targets.values():run(['fetch','--no-tags',str(candidate),commit],root)
    if refs(root)!=base or live(root)!=manifest['remoteRefs']:raise Failure('State changed before promotion')
    if 'remoteTags' in manifest and live_tags(root) != manifest['remoteTags']:
        raise Failure('Remote tags changed before promotion')
    # Update the checked out main through Git so its index and files stay consistent.
    run(['merge','--ff-only',targets['refs/heads/main']],root)
    commands=['start']
    for ref,commit in targets.items():
        if ref!='refs/heads/main':commands.append('update '+ref+' '+commit+' '+base.get(ref,'0'*40))
    commands+=['prepare','commit']
    run(['update-ref','--stdin'],root,data=('\n'.join(commands)+'\n').encode())
    promoted_refs = refs(root)
    if any(promoted_refs.get(k)!=v for k,v in targets.items()):raise Failure('Post-promotion verification failed; inspect refs against candidate manifest')
    metadata=root/'docs/archive-projects.json'
    entry = defaults_for(project, manifest['sources'])
    entry['defaultBranches'].update(manifest.get('defaultBranches', {}))
    data[project] = dict(entry, **existing)
    metadata.parent.mkdir(exist_ok=True)
    with tempfile.NamedTemporaryFile(mode='w', encoding='utf8', dir=metadata.parent, delete=False) as handle:
        temp_path = Path(handle.name)
        json.dump(data, handle, ensure_ascii=False, indent=2)
        handle.write('\n')
    try:
        os.replace(temp_path, metadata)
    finally:
        temp_path.unlink(missing_ok=True)
    return dict(state='PROMOTED',targets=targets,metadataRequiresCommit=True,push='Commit metadata then push each explicit branch and tag')


def update(root,project,dry):
    metadata=root/'docs/archive-projects.json'
    data=json.loads(metadata.read_text(encoding='utf-8')) if metadata.exists() else {}
    if project not in data:return dict(project=project,state='SOURCE_UNAVAILABLE',reason='No registered source; Archive-only management remains available')
    sources=data[project]['sources']
    check_sources(sources)
    if not sources:return dict(project=project,state='SOURCE_UNAVAILABLE')
    if data[project].get('sourceLayout') == 'split-branches':
        return dict(project=project,state='REVIEW_REQUIRED',reason='Original branches use separate import prefixes')
    for url in sources.values():
        try:run(['ls-remote','--heads',url],root)
        except Failure:return dict(project=project,state='SOURCE_UNAVAILABLE')
    # Existing source commits are recognized by subtree history. Pull preserves ancestry.
    return add(root,project,sources,dry,updating=True)


def main():
    p = argparse.ArgumentParser()
    p.add_argument('command', choices=['status','fetch','plan','sync','security','validate','push','push-tag','backup','restore','add','extract','promote','update','verify-branches','push-safe','projects'])
    for name in ['repository','branch','tag','project','destination','bundle','frontend-repo','backend-repo','source-repo','report','candidate']:
        p.add_argument('--'+name)
    p.add_argument('--remote-lfs',action='store_true')
    p.add_argument('--check-sources',action='store_true')
    p.add_argument('--approve',action='store_true')
    p.add_argument('--continue-on-error',action='store_true')
    p.add_argument('--preserve-tags',action='store_true')
    p.add_argument('--what-if',action='store_true')
    a=p.parse_args()
    root=Path(a.repository or '.').resolve()
    run(['rev-parse','--git-dir'],root)
    if a.branch:
        run(['check-ref-format','refs/heads/'+a.branch],root)
    c=a.command
    if a.check_sources and c != 'projects' or a.remote_lfs and c not in ('validate','projects'):
        raise Failure('Remote option is unsupported for this command')
    if c in ('status','plan'): result=inventory(root)
    elif c=='security': result=security(root)
    elif c=='validate': result=validate(root,a.remote_lfs)
    elif c=='projects': result=projects(root,a.project,a.remote_lfs,a.check_sources)
    elif c=='verify-branches': result=verify_branches(root,a.branch)
    elif c=='push-safe': result=push_safe(root,a.what_if,a.continue_on_error)
    elif c=='promote': result=promote(root,a.candidate,a.what_if or not a.approve)
    elif c=='update': result=update(root,a.project,a.what_if)
    elif c=='sync': result=sync(root,a.branch,a.what_if)
    elif c=='push': result=push(root,a.branch,a.what_if)
    elif c=='push-tag': result=push_tag(root,a.tag,a.what_if)
    elif c=='fetch':
        if not a.what_if: run(['fetch','--no-prune','--no-tags','origin'],root)
        result=dict(fetched=not a.what_if,prune=False)
    elif c=='backup':
        dest=a.destination or str(root.parent.parent/'Archive-backups'/datetime.datetime.now().strftime('%Y%m%d-%H%M%S-%f'))
        result=dict(destination=dest,whatIf=True) if a.what_if else backup(root,dest)
    elif c=='restore':
        if not a.bundle or not a.destination: raise Failure('Restore requires Bundle and new Destination')
        dest=Path(a.destination).resolve()
        if dest.exists() or dest==root or root in dest.parents: raise Failure('Restore destination must be new and external')
        run(['bundle','verify',str(Path(a.bundle).resolve())],root)
        if not a.what_if: run(['clone','--mirror',str(Path(a.bundle).resolve()),str(dest)],root)
        result=dict(destination=str(dest),verified=True,whatIf=a.what_if,mode='bare mirror; remote-tracking refs preserved')
    elif c=='extract':
        if not a.branch or not a.destination: raise Failure('Extract requires Branch and Destination')
        result=extract(root,a.project,a.branch,a.destination,a.what_if)
    elif c=='add': result=add(root,a.project,{'frontend':a.frontend_repo,'backend':a.backend_repo,'':a.source_repo},a.what_if,preserve_tags=a.preserve_tags)
    output = report_metadata(result)
    if a.report and not a.what_if:
        dest=Path(a.report).resolve()
        if dest.exists(): raise Failure('Report destination already exists')
        dest.parent.mkdir(parents=True,exist_ok=True)
        dest.write_text(json.dumps(output, ensure_ascii=False, indent=2)+'\n',encoding='utf-8')
        print(json.dumps(dict(report=report_metadata(str(dest)),command=c),ensure_ascii=False))
    else: print(json.dumps(output,ensure_ascii=True,indent=2))
    if isinstance(result,dict) and (result.get('state')=='SECURITY_BLOCKED' or (c=='security' and not result['clean']) or (c=='validate' and (not result['securityPassed'] or not result['objectsValid'] or not result['lfsPassed'] or result['remoteLfsPassed'] is False or result['registryErrors']))):
        return 2
    if c=='projects' and result['issues']:return 2
    if isinstance(result,list) and any(r.get('state') in ('FAILED','SECURITY_BLOCKED') or r.get('security')=='SECURITY_BLOCKED' or r.get('action')=='SECURITY_BLOCKED' for r in result):return 2
    return 0


if __name__=='__main__':
    try: sys.exit(main())
    except (Failure,OSError,ValueError) as exc:
        # Never emit raw subprocess errors, source content or credential-bearing arguments.
        print('Archive manager stopped: '+str(exc) if isinstance(exc,Failure) else 'Archive manager stopped: local I/O or argument error',file=sys.stderr)
        sys.exit(1)
