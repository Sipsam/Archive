import hashlib
import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
import archive_lfs as lfs
import archive_manager as manager


class IntegrityTests(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root = Path(tmp.name)
        manager.run(['init','-b','main'],self.root)
        self.payload = b'x' * (1048576 + 91)
        self.oid = hashlib.sha256(self.payload).hexdigest()
        self.row = dict(blob='1'*40, path='p', size=len(self.payload), oid=self.oid)
        manager.run(['config','lfs.storage','custom-media'],self.root)
        self.path = self.root/'.git/custom-media/objects'/self.oid[:2]/self.oid[2:4]/self.oid
        self.path.parent.mkdir(parents=True)
        self.path.write_bytes(self.payload)

    def test_custom_storage_dedup_and_conflict(self):
        with patch.object(lfs,'local_state',wraps=lfs.local_state) as verify:
            result = lfs.inspect(self.root,[self.row,dict(self.row,path='q')])
            self.assertEqual(result[0]['state'],'AVAILABLE')
            self.assertEqual(len(result[0]['pointers']),2)
            self.assertEqual(verify.call_count,1)
        rows = lfs.inspect(self.root,[self.row,dict(self.row,size=9)])
        self.assertEqual(rows[0]['state'],'METADATA_CONFLICT')

    def test_baseline_does_not_mask_corruption_or_denied_access(self):
        (self.root/'docs').mkdir()
        (self.root/'docs/archive-lfs-known-missing.json').write_text(json.dumps({'oids':[self.oid]}))
        for content in [b'x', b'y'*len(self.payload)]:
            self.path.write_bytes(content)
            self.assertEqual(lfs.inspect(self.root,[self.row])[0]['state'],'CORRUPTED')
        self.path.write_bytes(self.payload)
        with patch.object(Path,'open',side_effect=PermissionError):
            self.assertEqual(lfs.local_state(self.path.parents[2],self.oid,len(self.payload),{self.oid}),'UNVERIFIED')

    def test_pointer_fields(self):
        data = ('version https://git-lfs.github.com/spec/v1\noid sha256:'+self.oid+'\nsize 1\n').encode()
        self.assertEqual(lfs.pointer(data),dict(oid=self.oid,size=1))
        self.assertEqual(lfs.pointer(data.replace(b'git-lfs.github',b'hawser.github')),lfs.pointer(data))
        for invalid in [data.replace(b'v1',b'v2'), data.replace(b'sha256:',b'xxx:'),
                        data.replace(b'size 1',b'size -1'), data.rstrip(), data+b'size 1\n']:
            self.assertEqual(lfs.pointer(invalid),dict(state='INVALID_POINTER'))

    def test_batch_errors_and_private_metadata(self):
        batch = [dict(oid=self.oid,size=1)]
        endpoint = 'https://example.invalid/lfs'
        row = dict(batch[0], actions={'download':{'href':'https://example.invalid/signed?private=value'}})
        for response,state in [((200,dict(objects=[row])),'REMOTE_AVAILABLE'),
                               ((200,dict(objects=[dict(batch[0],error={'code':404})])),'REMOTE_MISSING'),
                               ((404,{}),'UNVERIFIED'),((403,{}),'ACCESS_DENIED'),
                               ((401,{}),'AUTHENTICATION_FAILED'),((200,{}),'UNVERIFIED')]:
            with patch.object(lfs,'request_batch',return_value=response) as req, patch.object(lfs,'credential',return_value=None):
                self.assertEqual(lfs.probe(self.root,endpoint,batch),{self.oid:state})
                req.assert_called_once_with(endpoint,batch,None)
        with patch.object(lfs,'request_batch',side_effect=TimeoutError):
            self.assertEqual(lfs.probe(self.root,endpoint,batch)[self.oid],'NETWORK_ERROR')

    def test_transfer_only_posts_metadata(self):
        with patch.object(lfs.http.client,'HTTPSConnection') as transport:
            conn = transport.return_value
            resp = conn.getresponse.return_value
            resp.status = 200
            resp.read.return_value = b'{"objects":[]}'
            lfs.request_batch('https://example.invalid/lfs',[self.row],None)
            method,path,body,_ = conn.request.call_args.args
            self.assertEqual((method,path,json.loads(body)['operation']),('POST','/lfs/objects/batch','download'))
            self.assertEqual(conn.request.call_count,1)

    def test_legacy_registry_shared_objects_and_missing_namespace(self):
        for name in ('One','Two','docs'):
            (self.root/name).mkdir()
        for name in ('One','Two'):
            (self.root/name/'shared').write_bytes(b'rk_test_' + b'abc123' * 5)
            (self.root/name/'pointer').write_text('version https://git-lfs.github.com/spec/v1\noid sha256:'+
                self.oid+'\nsize '+str(len(self.payload))+'\n',encoding='utf8')
        entries = {name:{'sources':{}} for name in ('One','Two')}
        path = self.root/'docs/archive-projects.json'
        path.write_text(json.dumps(entries))
        for args in (['add','.'],['-c','user.name=A','-c','user.email=a@localhost','commit','-m','fixture'],
                     ['branch','One/front'],['branch','Two/back']):
            manager.run(args,self.root)
        # A source-only object is held by a registered remote-tracking ref,
        # outside every namespaced Archive branch and path.
        raw = ('version https://git-lfs.github.com/spec/v1\noid sha256:'+'e'*64+'\nsize 4\n').encode()
        blob = manager.run(['hash-object','-w','--stdin'],self.root,data=raw)
        tree = manager.run(['mktree'],self.root,data=('100644 blob '+blob+'\tmodel\n').encode())
        commit = manager.run(['-c','user.name=A','-c','user.email=a@localhost','commit-tree',tree,'-m','original'],self.root)
        url = 'https://example.invalid/original.git'
        manager.run(['remote','add','original',url],self.root)
        manager.run(['update-ref','refs/remotes/original/back',commit],self.root)
        entries['One']['sources'] = {'':url}
        path.write_text(json.dumps(entries))
        (self.root/'docs/archive-lfs-known-missing.json').write_text(json.dumps({'oids':['e'*64]}))
        report = manager.projects(self.root,None,False,False)
        self.assertEqual(report['projects'][0]['lfs'][0]['state'],'KNOWN_MISSING')
        self.assertFalse(report['issues'])
        self.assertEqual(len(report['projects']),2)
        self.assertEqual(len(report['sharedLfs']),1)
        self.assertEqual(report['sharedSecurity'].get('REVIEW'),1)
        self.assertTrue(any(r['attribution']=='shared' and r['projects']==['One','Two'] for r in report['securityObjects'].values()))
        report = manager.projects(self.root,'Two',False,True)
        self.assertEqual([r['project'] for r in report['projects']],['Two'])
        self.assertTrue(report['issues'])
        self.assertEqual(manager.update(self.root,'Two',True)['state'],'SOURCE_UNAVAILABLE')
        entries['Absent'] = manager.defaults_for('Other',{})
        path.write_text(json.dumps(entries))
        self.assertTrue(manager.registry_errors(self.root))
        with patch.object(subprocess,'run',side_effect=subprocess.TimeoutExpired('git',1)):
            self.assertEqual(manager.probe_source(self.root,'https://example.invalid/repo'),'UNVERIFIED')


    def test_powershell_remote_switches_and_exit(self):
        import shutil
        shell = shutil.which('powershell')
        if not shell:
            self.skipTest('Windows PowerShell unavailable')
        manager.run(['-c','user.name=A','-c','user.email=a@localhost','commit','--allow-empty','-m','fixture'],self.root)
        wrapper = str(Path(manager.__file__).with_name('archive-manager.ps1'))
        report = self.root/'local.json'
        proc = subprocess.run([shell,'-NoProfile','-ExecutionPolicy','Bypass','-File',wrapper,'validate','-RemoteLfs',
                               '-Repository',str(self.root),'-Report',str(report)],capture_output=True)
        self.assertEqual(proc.returncode,0)
        self.assertTrue(json.loads(report.read_text(encoding='utf8'))['remoteLfsPassed'])
        proc = subprocess.run([shell,'-NoProfile','-ExecutionPolicy','Bypass','-File',wrapper,'validate','-CheckSources',
                               '-Repository',str(self.root)],capture_output=True)
        self.assertEqual(proc.returncode,1)
