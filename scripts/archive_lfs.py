"""Git LFS pointer, local media and metadata-only Batch API checks."""
import base64
import collections
import hashlib
import http.client
import json
import os
from pathlib import Path
import re
import stat
import subprocess
from urllib.parse import urlsplit


def pointer(content):
    first = content[:1024].split(b'\n', 1)[0]
    if not (b'git-lfs.github.com/spec' in first or first.startswith(b'oid sha256:')
            or first.startswith(b'version ') and b'\noid sha256:' in content[:1024]):
        return None
    invalid = {'state': 'INVALID_POINTER'}
    if len(content) >= 1024 or not content.endswith(b'\n'):
        return invalid
    try:
        lines = content[:-1].decode('utf8').split('\n')
    except UnicodeError:
        return invalid
    if lines[0] not in ('version https://git-lfs.github.com/spec/v1', 'version https://hawser.github.com/spec/v1'):
        return invalid
    fields = {}
    for line in lines[1:]:
        match = re.fullmatch(r'([a-z0-9.-]+) ([^\r\n]+)', line)
        if not match or match[1] == 'version' or match[1] in fields:
            return invalid
        fields[match[1]] = match[2]
    if (list(fields) != sorted(fields) or not re.fullmatch(r'sha256:[0-9a-f]{64}', fields.get('oid', ''))
            or not re.fullmatch(r'0|[1-9][0-9]*', fields.get('size', ''))):
        return invalid
    return dict(oid=fields['oid'][7:], size=int(fields['size']))


def local_state(media, oid, size, known):
    if media is None:
        return 'UNVERIFIED'
    path = media / oid[:2] / oid[2:4] / oid
    try:
        info = path.stat()
        if not stat.S_ISREG(info.st_mode):
            return 'UNVERIFIED'
        if info.st_size != size:
            return 'CORRUPTED'
        digest = hashlib.sha256()
        with path.open('rb') as handle:
            for chunk in iter(lambda: handle.read(1024 * 1024), b''):
                digest.update(chunk)
        return 'AVAILABLE' if digest.hexdigest() == oid else 'CORRUPTED'
    except FileNotFoundError:
        return 'KNOWN_MISSING' if oid in known else 'UNEXPECTED_MISSING'
    except OSError:
        return 'UNVERIFIED'


def credential(root, endpoint):
    env = dict(os.environ, GIT_TERMINAL_PROMPT='0', GCM_INTERACTIVE='Never')
    result = subprocess.run(['git', '-c', 'credential.interactive=false', 'credential', 'fill'],
                            cwd=root, env=env, input=('url=' + endpoint + '\n\n').encode(),
                            capture_output=True, timeout=10)
    fields = dict(line.split(b'=', 1) for line in result.stdout.splitlines() if b'=' in line)
    if result.returncode == 0 and b'username' in fields and b'password' in fields:
        return 'Basic ' + base64.b64encode(fields[b'username'] + b':' + fields[b'password']).decode()
    return None


def request_batch(endpoint, objects, auth):
    target = urlsplit(endpoint)
    connection = http.client.HTTPSConnection(target.hostname, target.port, timeout=12)
    headers = dict(Accept='application/vnd.git-lfs+json')
    headers['Content-Type'] = headers['Accept']
    if auth:
        headers['Authorization'] = auth
    try:
        body = json.dumps(dict(operation='download', transfers=['basic'], objects=objects))
        connection.request('POST', target.path.rstrip('/') + '/objects/batch', body, headers)
        response = connection.getresponse()
        if response.status != 200:
            return response.status, {}
        raw = response.read(1024 * 1024 + 1)
        return 200, json.loads(raw) if len(raw) <= 1024 * 1024 else {}
    finally:
        connection.close()


def error_state(code):
    return {401: 'AUTHENTICATION_FAILED', 403: 'ACCESS_DENIED', 501: 'UNSUPPORTED'}.get(code, 'UNVERIFIED')


def probe(root, endpoint, objects):
    states = dict.fromkeys((item['oid'] for item in objects), 'UNVERIFIED')
    try:
        target = urlsplit(endpoint)
    except ValueError:
        return dict.fromkeys(states, 'UNSUPPORTED')
    if (target.scheme != 'https' or not target.hostname or target.username is not None or
            target.query or target.fragment or any(ord(c) < 33 for c in endpoint)):
        return dict.fromkeys(states, 'UNSUPPORTED')
    auth = None
    for start in range(0, len(objects), 50):
        batch = objects[start:start + 50]
        try:
            status, data = request_batch(endpoint, batch, auth)
            if status == 401 and auth is None:
                auth = credential(root, endpoint)
                if auth:
                    status, data = request_batch(endpoint, batch, auth)
            if status != 200:
                states.update({item['oid']: error_state(status) for item in batch})
                continue
            requested = {item['oid']: item['size'] for item in batch}
            seen = set()
            for row in data.get('objects', []):
                oid = row.get('oid')
                if oid not in requested:
                    continue
                if oid in seen or row.get('size') != requested[oid]:
                    states[oid] = 'UNVERIFIED'
                elif 'error' in row:
                    code = row['error'].get('code')
                    states[oid] = 'REMOTE_MISSING' if code in (404, 410) else error_state(code)
                else:
                    location = urlsplit(row.get('actions', {}).get('download', {}).get('href', ''))
                    if location.hostname and location.scheme in ('https', 'http'):
                        states[oid] = 'REMOTE_AVAILABLE'
                seen.add(oid)
        except (OSError, http.client.HTTPException, subprocess.TimeoutExpired):
            states.update({item['oid']: 'NETWORK_ERROR' for item in batch})
        except (ValueError, TypeError, AttributeError):
            states.update({item['oid']: 'UNVERIFIED' for item in batch})
    return states


def inspect(root, pointers, remote=False):
    env = subprocess.run(['git', 'lfs', 'env'], cwd=root, capture_output=True)
    config = env.stdout.decode('utf8', 'replace') if not env.returncode else ''
    location = re.search(r'^LocalMediaDir=([^\r\n]+)', config, re.M)
    media = Path(location[1]) if location else None
    baseline = root / 'docs/archive-lfs-known-missing.json'
    known = set(json.loads(baseline.read_text(encoding='utf8'))['oids']) if baseline.exists() else set()
    grouped = collections.defaultdict(list)
    records = []
    for item in pointers:
        if 'oid' in item:
            grouped[item['oid']].append(item)
        else:
            records.append(dict(state='INVALID_POINTER', pointers=[item]))
    batch = []
    for oid, items in grouped.items():
        sizes = sorted({item['size'] for item in items})
        state = 'METADATA_CONFLICT'
        if len(sizes) == 1:
            state = local_state(media, oid, sizes[0], known)
            batch.append(dict(oid=oid, size=sizes[0]))
        records.append(dict(oid=oid, sizes=sizes, pointers=items, state=state))
    if remote:
        endpoint = (re.search(r'^Endpoint \(origin\)=(\S+)', config, re.M) or
                    re.search(r'^Endpoint=(\S+)', config, re.M))
        statuses = probe(root, endpoint[1] if endpoint else '', batch)
        for record in records:
            record['remoteState'] = statuses.get(record.get('oid'), 'UNVERIFIED')
    return records
