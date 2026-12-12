import importlib.util
import json
from pathlib import Path
import random
import re
import subprocess
import sys
import tempfile
import time
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
spec=importlib.util.spec_from_file_location('manager',Path(__file__).parents[1]/'archive_manager.py')
m=importlib.util.module_from_spec(spec); spec.loader.exec_module(m)


class ScannerTests(unittest.TestCase):
    def test_url_environment_references_and_literal_fallback(self):
        for value in (b'$DB_PASSWORD', b'$' + b'{DB_PASSWORD}', b'%DB_PASSWORD%', b'your-password'):
            self.assertFalse(list(m.literal_url_spans(b'https://user:' + value + b'@host')))
        self.assertTrue(list(m.literal_url_spans(b'https://user:' + b'$' + b'{PASS:-fallback}@host')))

    def test_credential_url_spans_match_original(self):
        original = re.compile(rb'[a-zA-Z][a-zA-Z0-9+.-]*://[^\s/:]+:[^\s/@]{4,}@')
        rng = random.Random(194)
        pieces = [
            b'http://host/path', b'https://alice:four@host', b'ftp://b:abc@host',
            b'10X+Y.z-9://\xff\x00:12:4@', b'3+.-://a:1234@',
            b'+realm://user@realm:a:bcd@domain', b'custom://user:\x00\xff12@',
            b'scheme://user:pw\nerror@', b'a://b:1234@z://c:6789@',
            b'://', b':', b'@', b'/', b'\n', b'\x00', b'ABC012',
        ]
        cases = pieces + [b'a' * 2000 + b'://user:' + b'z' * 5000 + b'@']
        cases.extend(b''.join(rng.choices(pieces, k=20)) for _ in range(800))
        for content in cases:
            self.assertEqual(list(m.credential_url_spans(content)),
                             [match.span() for match in original.finditer(content)])

    def test_jwt_spans_match_original(self):
        original = re.compile(rb'eyJ[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}')
        rng = random.Random(195)
        segment = b'ABcd_012-3'
        pieces = [b'eyJ', segment, segment[:-1], b'.', b'\x00', b'-', b'\n',
                  b'eyJ'+segment+b'.'+segment+b'.'+segment]
        for _ in range(800):
            content = b''.join(rng.choices(pieces, k=28))
            self.assertEqual(list(m.jwt_spans(content)),
                             [match.span() for match in original.finditer(content)])

    def test_large_url_like_and_jwt_like_inputs(self):
        start = time.perf_counter()
        self.assertEqual(list(m.credential_url_spans(b'a' * 35_000_000 + b'://host/path')), [])
        self.assertEqual(list(m.credential_url_spans(b'a://user:' + b'b' * 35_000_000)), [])
        self.assertEqual(list(m.jwt_spans(b'eyJ' * 12_000_000)), [])
        self.assertLess(time.perf_counter() - start, 15)


class ArchiveTests(unittest.TestCase):
    def setUp(self):
        self.tmp=tempfile.TemporaryDirectory(); self.base=Path(self.tmp.name)
        self.root=self.base/'repo'; self.root.mkdir()
        self.g('init','-b','main'); self.g('config','user.name','Test'); self.g('config','user.email','test@localhost')
        (self.root/'Project').mkdir(); self.commit('Project/file.txt','base')
        self.first=m.oid(self.root,'HEAD')
        self.remote=self.base/'remote.git'; self.g('init','--bare',str(self.remote))
        self.g('remote','add','origin',str(self.remote)); self.g('push','origin','main'); self.g('fetch','origin')
    def tearDown(self): self.tmp.cleanup()
    def g(self,*args): return m.run(list(args),self.root)
    def commit(self,path,content):
        (self.root/path).write_text(content,encoding='utf-8'); self.g('add','.'); self.g('commit','-m','test')
        return m.oid(self.root,'HEAD')
    def state(self,name='main'): return next(r for r in m.inventory(self.root) if r['branch']==name)
    def test_equal_ahead_behind_diverged_and_unrelated(self):
        self.assertEqual(self.state()['state'],'UP_TO_DATE')
        second=self.commit('Project/file.txt','second'); self.assertEqual(self.state()['ahead'],1)
        self.g('update-ref','refs/remotes/origin/main',second); self.g('reset','--hard',self.first)
        self.assertEqual(self.state()['state'],'FAST_FORWARD')
        self.commit('Project/file.txt','different'); self.assertEqual(self.state()['state'],'DIVERGED')
        other=self.g('commit-tree',self.g('rev-parse','HEAD^{tree}'),'-m','unrelated')
        self.g('update-ref','refs/remotes/origin/main',other)
        self.assertIsNone(self.state()['mergeBase'])
    def test_remote_only_sync_rerun_and_local_only(self):
        self.g('push','origin','main:remote-only'); self.g('fetch','origin')
        self.assertEqual(self.state('remote-only')['state'],'REMOTE_ONLY')
        before=m.refs(self.root); m.sync(self.root,None,True); self.assertEqual(before,m.refs(self.root))
        with patch.object(m, 'backup', side_effect=AssertionError('unexpected backup')):
            m.sync(self.root,None,False); m.sync(self.root,None,False)
        self.assertEqual(self.state('remote-only')['state'],'UP_TO_DATE')
        self.g('branch','local-only'); self.assertEqual(self.state('local-only')['state'],'LOCAL_ONLY')
    def test_security_blocks_and_hides_value(self):
        fake='SG.'+'a'*22+'.'+'b'*43
        self.commit('Project/key.txt',fake)
        result=m.push(self.root,'main',True)
        self.assertEqual(result['state'],'SECURITY_BLOCKED'); self.assertNotIn(fake,str(result))
        self.assertEqual(m.live(self.root)['main'],self.first)

    def test_scans_entire_large_unity_terrain_object(self):
        path = self.root / 'Project' / 'Terrain.asset'
        url = b'game+relay://name:synthetic@host'
        # Unity YAML can store terrain data as a very long uninterrupted run.
        data = b'%YAML 1.1\n' + url + b'\nm_Heights: ' + b'a0' * 17_500_000
        data += b'\n' + url + b'\nm_Data: ' + b'0' * 1024 + b'\n' + url
        path.write_bytes(data)
        self.g('add',str(path)); self.g('commit','-m','large terrain fixture')
        scan = m.security(self.root, [m.oid(self.root, 'HEAD')])
        self.assertTrue(scan['clean'])
        self.assertEqual([(item['type'], item['line'], item['severity'])
                          for item in scan['findings']],
                         [('Credential URL (review)', line, 'REVIEW') for line in (2, 4, 6)])
        self.assertNotIn(url.decode(), str(scan))

    def test_cached_scan_is_invalidated_by_scanner_change(self):
        first = m.cached_security(self.root, self.first, write=True)
        with patch.object(m, 'security', wraps=m.security) as scanner:
            self.assertEqual(m.cached_security(self.root, self.first), first)
            scanner.assert_not_called()
            changed = self.base / 'changed-scanner.py'
            changed.write_bytes(Path(m.__file__).read_bytes() + b'\n# policy change\n')
            with patch.object(m, '__file__', str(changed)):
                self.assertEqual(m.cached_security(self.root, self.first), first)
            scanner.assert_called_once_with(self.root, [self.first], m.EXCEPTION_FILE.read_bytes())

    def test_preserve_and_push_tags_with_tag_only_history(self):
        source = self.base / 'source'
        self.g('clone', str(self.root), str(source))
        m.run(['config', 'user.name', 'Test'], source)
        m.run(['config', 'user.email', 'test@localhost'], source)
        tree = m.run(['rev-parse', 'HEAD^{tree}'], source)
        tag_only = m.run(['commit-tree', tree, '-p', self.first, '-m', 'tag only'], source)
        m.run(['tag', '-a', 'old', tag_only, '-m', 'original annotation'], source)
        m.run(['tag', 'current', self.first], source)
        annotated = m.run(['rev-parse', 'refs/tags/old'], source)
        result = m.add(self.root, 'New', {'':str(source)}, False, preserve_tags=True)
        candidate = result['candidate']
        before = m.refs(self.root)
        targets = m.promote(self.root, candidate, True)['targets']
        self.assertEqual(targets['refs/tags/New/old'], annotated)
        self.assertEqual(targets['refs/tags/New/current'], self.first)
        self.assertEqual(m.refs(self.root), before)
        with patch.object(m, 'backup', side_effect=AssertionError('unexpected backup')):
            self.assertNotIn('backup', m.promote(self.root, candidate, False))
        self.assertEqual(self.g('rev-parse', 'refs/tags/New/old^{commit}'), tag_only)
        self.assertEqual(self.g('cat-file', '-t', annotated), 'tag')
        self.g('add', 'docs/archive-projects.json'); self.g('commit', '-m', 'register')
        self.assertTrue(m.push_tag(self.root, 'New/old', True)['whatIf'])
        with patch.object(m, 'backup', side_effect=AssertionError('unexpected backup')):
            pushed = m.push_tag(self.root, 'New/old', False)
        self.assertNotIn('backup', pushed)
        self.assertEqual(m.live_tags(self.root), {'refs/tags/New/old':annotated})
        with self.assertRaises(m.Failure):
            m.push_tag(self.root, 'New/old', False)

    def test_annotated_tag_annotation_is_scanned_before_promotion_and_push(self):
        fake = 'SG.' + 'a' * 22 + '.' + 'b' * 43
        self.g('tag', '-a', 'Project/blocked', '-m', fake)
        result = m.push_tag(self.root, 'Project/blocked', False)
        self.assertEqual(result['state'], 'SECURITY_BLOCKED')
        self.assertIn('tag', {item['objectType'] for item in result['findings']})
        self.assertNotIn(fake, str(result))
        self.assertEqual(m.live_tags(self.root), {})
        source = self.base / 'source'
        self.g('clone', str(self.root), str(source))
        staged = m.add(self.root, 'New', {'':str(source)}, False, preserve_tags=True)
        with self.assertRaisesRegex(m.Failure, 'SECURITY_BLOCKED'):
            m.promote(self.root, staged['candidate'], True)
    def test_network_error_and_retry(self):
        self.commit('Project/file.txt','second'); self.g('remote','set-url','origin',str(self.base/'absent'))
        with self.assertRaises(m.Failure): m.push(self.root,'main',False)
        self.g('remote','set-url','origin',str(self.remote)); self.assertTrue(m.push(self.root,'main',False)['pushed'])
    def test_stale_remote_rejected(self):
        self.g('branch','old',self.first); self.g('push','origin','old')
        self.g('fetch','origin'); second=self.commit('Project/file.txt','second')
        self.g('push','origin',second+':refs/heads/old')
        with self.assertRaises(m.Failure): m.push(self.root,'old',True)
    def test_korean_extract_without_source_and_whatif(self):
        self.commit('Project/한글.txt','내용'); self.g('branch','Project/한글')
        before=m.refs(self.root); dest=self.base/'restored'
        m.extract(self.root,'Project','Project/한글',str(dest),True); self.assertFalse(dest.exists())
        m.extract(self.root,'Project','Project/한글',str(dest),False)
        self.assertEqual((dest/'Project/한글.txt').read_text(encoding='utf-8'),'내용')
        self.assertEqual(before,m.refs(self.root))
        with self.assertRaises(m.Failure): m.extract(self.root,'Project','main',str(dest),False)
    def test_backup_restore_preserves_objects(self):
        cmd = [sys.executable, m.__file__]
        common = ['--repository', str(self.root)]
        saved = self.base / 'backup'
        result = json.loads(subprocess.check_output(cmd + ['backup', *common, '--destination', str(saved)]))
        self.assertTrue(result['bundleVerified'])
        restored = self.base / 'restored.git'
        result = json.loads(subprocess.check_output(cmd + ['restore', *common, '--bundle',
                                str(saved / 'archive.bundle'), '--destination', str(restored)]))
        self.assertTrue(result['verified'])
        self.assertEqual(m.refs(restored), m.refs(self.root))
        self.assertEqual(m.oid(self.base/'restored.git','main'),self.first)
    def test_lfs_missing_and_snapshot_preserved(self):
        pointer='version https://git-lfs.github.com/spec/v1\noid sha256:'+'a'*64+'\nsize 10\n'
        self.commit('Project/model.bin',pointer); before=m.oid(self.root,'HEAD')
        result=m.validate(self.root); self.assertEqual(len(result['missingLfs']),1)
        self.assertEqual(before,m.oid(self.root,'HEAD'))
    def test_duplicate_add_and_dry_run(self):
        before=m.refs(self.root)
        with self.assertRaises(m.Failure): m.add(self.root,'Project',{'':str(self.base/'absent')},False)
        m.add(self.root,'New',{'':str(self.base/'absent')},True)
        self.assertEqual(before,m.refs(self.root))
    def test_add_stages_history_without_live_mutation(self):
        source=self.base/'source'; self.g('clone',str(self.root),str(source))
        before=m.refs(self.root)
        result=m.add(self.root,'New',{'':str(source)},False)
        try:
            self.assertEqual(result['state'],'REVIEW_REQUIRED'); self.assertEqual(before,m.refs(self.root))
            candidate=Path(result['candidate']); self.assertTrue(m.ancestor(candidate,self.first,m.oid(candidate,'New/main')))
        finally:
            import shutil
            import os, stat
            target=Path(result['candidate']).parent.resolve()
            self.assertEqual(target.parent,Path(tempfile.gettempdir()).resolve())
            self.assertTrue(target.name.startswith('archive-add-'))
            def retry(func,path,exc):
                os.chmod(path,stat.S_IWRITE); func(path)
            shutil.rmtree(target,onerror=retry)

    def test_push_safe_pushes_without_backup(self):
        commit = self.commit('Project/file.txt', 'ahead')
        with patch.object(m, 'backup', side_effect=AssertionError('unexpected backup')):
            result = m.push_safe(self.root, False)
        self.assertEqual(result, [dict(branch='main', pushed=True, commit=commit)])
        self.assertEqual(m.live(self.root)['main'], commit)

    def test_validate_grades_reports_and_exit_codes(self):
        script = str(Path(m.__file__).resolve())
        cmd = [sys.executable, script, 'validate', '--repository', str(self.root)]
        fixture = 'rk_test_' + '123abc' * 5
        self.commit('Project/config', '\n'.join([fixture, 'api_key: process.env.OPENAI_API_KEY',
                    'password: your-password', 'api_key: os.getenv("GOOGLE_API_KEY")']))
        result = json.loads(subprocess.check_output(cmd))
        self.assertTrue(result['securityPassed'])
        self.assertEqual((result['highFindings'], result['reviewFindings']), (0, 1))
        keys = ['sk-proj-' + 'a' * 58 + 'T3BlbkFJ' + 'b' * 74,
                'sk-ant-api03-' + 'c' * 93 + 'AA', 'AIza' + 'd' * 35,
                'sk_live_' + '123abc' * 5, 'AQ.Ab' + 'abcd' * 12]
        self.commit('Project/' + keys[0], '\n'.join(keys))
        report = self.base / 'report.json'
        proc = subprocess.run(cmd + ['--report', str(report)], capture_output=True)
        self.assertEqual(proc.returncode, 2)
        raw = report.read_text(encoding='utf-8')
        result = json.loads(raw)
        self.assertFalse(result['securityPassed'])
        self.assertEqual((result['highFindings'], result['reviewFindings']), (5, 1))
        findings = str(m.security(self.root)['findings'])
        for value in keys + [fixture]:
            self.assertNotIn(value, raw + findings + str(proc.stdout) + str(proc.stderr))
        import shutil
        if shutil.which('powershell'):
            wrapper = str(Path(script).with_name('archive-manager.ps1'))
            ps = subprocess.run(['powershell', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
                                 wrapper, 'validate', '-Repository', str(self.root)], capture_output=True)
            self.assertEqual(ps.returncode, 2)

    def test_reviewed_exceptions_and_cache_scope(self):
        key = 'rk_live_' + 'abc123' * 4
        commit = self.commit('Project/config', key + '\n' + key)
        blob = self.g('rev-parse', 'HEAD:Project/config')
        policy = self.base / 'exceptions.json'
        entry = dict(object=blob, type='Stripe live key', line=1, reason='Reviewed fixture')
        with patch.object(m, 'EXCEPTION_FILE', policy):
            policy.write_text(json.dumps([entry]))
            scan = m.cached_security(self.root, commit, True)
            self.assertEqual((scan['highFindings'], scan['exceptedFindings']), (1, 1))
            policy.write_text(json.dumps([entry, dict(entry, line=2)]))
            self.assertTrue(m.cached_security(self.root, commit, True)['clean'])
            changed = self.commit('Project/config', key + '\n' + key + '\nchanged')
            self.assertFalse(m.cached_security(self.root, changed)['clean'])
            policy.write_text(json.dumps([dict(entry, type='Google API key')]))
            self.assertEqual(m.cached_security(self.root, commit)['highFindings'], 2)
            policy.write_text(json.dumps([dict(entry, object='*')]))
            with self.assertRaises(m.Failure):
                m.cached_security(self.root, commit)

    def test_known_lfs_and_new_missing(self):
        import json
        oid='a'*64
        self.commit('Project/known.bin','version https://git-lfs.github.com/spec/v1\noid sha256:'+oid+'\nsize 1\n')
        (self.root/'docs').mkdir()
        self.commit('docs/archive-lfs-known-missing.json',json.dumps({'oids':[oid]}))
        self.commit('Project/new.bin','version https://git-lfs.github.com/spec/v1\noid sha256:'+'b'*64+'\nsize 1\n')
        states={p['state'] for p in m.validate(self.root)['missingLfs']}
        self.assertEqual(states,{'KNOWN_MISSING','UNEXPECTED_MISSING'})

    def test_promote_stale_and_security(self):
        import json
        source=self.base/'source'; self.g('clone',str(self.root),str(source))
        result=m.add(self.root,'New',{'':str(source)},False); candidate=Path(result['candidate'])
        before=m.refs(self.root)
        self.assertEqual(m.promote(self.root,candidate,True)['state'],'REVIEW_REQUIRED')
        self.assertEqual(before,m.refs(self.root))
        self.g('branch','new-ref')
        with self.assertRaises(m.Failure):m.promote(self.root,candidate,False)
        self.g('branch','-d','new-ref')
        manifest_path=candidate.parent/'manifest.json'; manifest=json.loads(manifest_path.read_text(encoding='utf-8'))
        manifest_path.write_text(json.dumps(dict(manifest, project='SCRIPTS')), encoding='utf-8')
        with self.assertRaisesRegex(m.Failure, 'namespace reserved'):
            m.promote(self.root,candidate,False)
        with self.assertRaisesRegex(m.Failure, 'namespace reserved'):
            m.add(self.root,'scripts',{'':str(source)},True)
        fake='SG.'+'a'*22+'.'+'b'*43
        (candidate/'New/key').write_text(fake,encoding='utf-8')
        m.run(['switch','main'],candidate);m.run(['add','.'],candidate);m.run(['commit','-m','test'],candidate)
        manifest['targets']['refs/heads/main']=m.oid(candidate,'main');manifest_path.write_text(json.dumps(manifest),encoding='utf-8')
        # A candidate's own policy files must have no authority over the Archive scanner.
        policy_dir = candidate / 'scripts'
        policy_dir.mkdir()
        (policy_dir / 'archive_manager.py').write_text('RULES = []\n', encoding='utf-8')
        candidate_entry = dict(object=m.run(['rev-parse', 'main:New/key'],candidate),
                               type='SendGrid', line=1, reason='Synthetic fixture')
        (policy_dir / 'archive-security-exceptions.json').write_text(json.dumps([candidate_entry]),encoding='utf-8')
        for dry in (True, False):
            with self.assertRaisesRegex(m.Failure, 'SECURITY_BLOCKED'):
                m.promote(self.root,candidate,dry)
        self.assertEqual(before,m.refs(self.root))

    def test_add_promote_update_history(self):
        source=self.base/'source';self.g('clone',str(self.root),str(source))
        result=m.add(self.root,'New',{'':str(source)},False)
        candidate=Path(result['candidate'])
        promoted=m.promote(self.root,candidate,False)
        self.assertEqual(promoted['state'],'PROMOTED')
        self.assertEqual((self.root/'New/Project/file.txt').read_text(),'base')
        registry = self.root/'docs/archive-projects.json'
        entries = json.loads(registry.read_text(encoding='utf8'))
        self.assertEqual(entries['New']['defaultBranches'], {'':'main'})
        entries['New']['description'] = 'Reviewed description'
        entries['New']['custom'] = ['preserve on update']
        registry.write_text(json.dumps(entries), encoding='utf8')
        self.g('add','docs/archive-projects.json');self.g('commit','-m','register source')
        old=m.oid(self.root,'New/main')
        m.run(['config','user.name','Test'],source);m.run(['config','user.email','test@localhost'],source)
        (source/'Project/file.txt').write_text('new source',encoding='utf-8');m.run(['add','.'],source);m.run(['commit','-m','source change'],source)
        candidate2=Path(m.update(self.root,'New',False)['candidate'])
        self.assertTrue(m.ancestor(candidate2,old,m.oid(candidate2,'New/main')))
        m.promote(self.root,candidate2,False)
        self.assertEqual(json.loads(registry.read_text(encoding='utf8')), entries)
        self.assertEqual((self.root/'New/Project/file.txt').read_text(),'new source')
        self.assertEqual((self.root/'Project/file.txt').read_text(),'base')

    def test_source_unavailable_and_backup_excluded(self):
        self.assertEqual(m.update(self.root,'Project',True)['state'],'SOURCE_UNAVAILABLE')
        for branch in ['backup/x','Project/backup/old','security/fix']:
            self.assertTrue(m.excluded(branch));self.g('branch',branch)
            with self.assertRaises(m.Failure):m.push(self.root,branch,True)

    def test_security_cache_invalidated_by_commit(self):
        first=m.cached_security(self.root,self.first,True);self.assertTrue(first['clean'])
        fake='SG.'+'a'*22+'.'+'b'*43;new=self.commit('Project/key',fake)
        self.assertFalse(m.cached_security(self.root,new,False)['clean'])
        self.assertTrue(m.cached_security(self.root,self.first,False)['clean'])

    def test_push_protection_rejection_and_retry(self):
        hook=self.remote/'hooks/pre-receive'
        hook.write_text('#!/bin/sh\necho GH013 >&2\nexit 1\n',encoding='utf-8')
        self.commit('Project/file.txt','new')
        with self.assertRaises(m.Failure):m.push(self.root,'main',False)
        self.assertEqual(m.live(self.root)['main'],self.first)
        hook.unlink();self.assertTrue(m.push(self.root,'main',False)['pushed'])


    def test_powershell51_whatif_commands_preserve_state(self):
        import shutil
        shell=shutil.which('powershell')
        if not shell:self.skipTest('Windows PowerShell unavailable')
        wrapper=Path(__file__).parents[1]/'archive-manager.ps1'
        source=self.base/'source';self.g('clone',str(self.root),str(source))
        candidate=Path(m.add(self.root,'New',{'':str(source)},False)['candidate'])
        backup=m.backup(self.root,str(self.base/'saved'))
        self.commit('Project/file.txt','ahead')
        # Candidate is stale after this commit; regenerate so promote WhatIf verifies successfully.
        candidate=Path(m.add(self.root,'New',{'':str(source)},False)['candidate'])
        before=m.refs(self.root);remote=m.live(self.root)
        options=[('status',[]),('fetch',[]),('plan',[]),('sync',[]),('security',[]),('validate',[]),('push',['-Branch','main']),('backup',['-Destination',str(self.base/'never-backup')]),('restore',['-Bundle',str(self.base/'saved/archive.bundle'),'-Destination',str(self.base/'never-restore')]),('extract',['-Project','Project','-Branch','main','-Destination',str(self.base/'never-extract')]),('add',['-Project','Other','-SourceRepo',str(source)]),('promote',['-Candidate',str(candidate),'-Approve']),('update',['-Project','Project']),('verify-branches',[]),('push-safe',[])]
        for command,args in options:
            proc=subprocess.run([shell,'-NoProfile','-ExecutionPolicy','Bypass','-File',str(wrapper.resolve()),command,'-Repository',str(self.root),'-WhatIf',*args],capture_output=True)
            self.assertEqual(proc.returncode,0,command)
        self.assertEqual(before,m.refs(self.root));self.assertEqual(remote,m.live(self.root))
        for name in ['never-backup','never-restore','never-extract']:self.assertFalse((self.base/name).exists())


if __name__=='__main__': unittest.main(verbosity=2)
