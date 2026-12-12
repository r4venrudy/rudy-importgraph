"""Native CLI checks against compiled managed PE images and saved snapshots."""
from argparse import ArgumentParser
from hashlib import sha256
from pathlib import Path
import json,subprocess,tempfile,os,os
p=ArgumentParser();p.add_argument('binary',type=Path);p.add_argument('--dotnet',default='dotnet');p.add_argument('--root',type=Path);a=p.parse_args();binary=a.binary.resolve();root=(a.root or binary.parent).resolve();checks=0
def run(*args,code=0):
    global checks
    result=subprocess.run([a.dotnet,str(binary),*map(str,args)],capture_output=True,text=True,timeout=30)
    assert result.returncode==code,(args,result.returncode,result.stdout,result.stderr)
    if code==2:assert result.stdout=='',result.stdout
    checks+=1;return result.stdout
assert run('--version').strip()=='importgraph 0.1.0-preview'
assert 'offline PE' in run('--help')
report=json.loads(run('audit','--root',root,'--external','mscoree.dll','--format','json'))
assert report['schema']=='rudy.importgraph.audit/v1' and len(report['modules'])>=2
for module in report['modules']:assert module['sha256']==sha256((root/module['name']).read_bytes()).hexdigest()
sarif=json.loads(run('audit','--root',root,'--external','mscoree.dll','--format','sarif'))
assert sarif['version']=='2.1.0'
for result in sarif['runs'][0]['results']:
    assert 'ruleId' in result and 'physicalLocation' in result['locations'][0]
assert run('audit','--root',root,'--external','mscoree.dll','--format','dot').startswith('digraph ImportGraph')
with tempfile.TemporaryDirectory() as directory:
    folder=Path(directory);before=folder/'before.json';after=folder/'after.json';before.write_text(json.dumps(report));after.write_text(json.dumps(report))
    assert not json.loads(run('compare','--before',before,'--after',after,'--format','json'))['changed']
    report['modules'][0]['sha256']='0'*64;after.write_text(json.dumps(report))
    assert json.loads(run('compare','--before',before,'--after',after,'--format','json',code=1))['changed']
    after.write_text('{"schema":1,"schema":2}')
    run('compare','--before',before,'--after',after,code=2)
    (folder/'bad.dll').write_bytes(b'not a PE')
    run('audit','--root',folder,'--format','json',code=2)
run('audit','--root',root,'--entry','absent.dll',code=2)
run('audit','--root',root,'--format','invalid',code=2)
run('audit','--root',root,'--root',root,code=2)
read_end,write_end=os.pipe();os.close(read_end)
with os.fdopen(write_end,'wb',buffering=0) as sink:
    closed=subprocess.run([a.dotnet,str(binary),'--version'],stdout=sink,stderr=subprocess.PIPE,timeout=20)
assert closed.returncode==2,(closed.returncode,closed.stderr)
checks+=1
print(f'{checks} CLI integration checks; {len(report["modules"])} compiled PE hashes verified')
