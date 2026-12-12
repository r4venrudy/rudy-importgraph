"""Compile inertly inspected native PE DLLs and compare import/export tables with LLVM."""
from argparse import ArgumentParser
from pathlib import Path
import json,re,subprocess,tempfile
p=ArgumentParser();p.add_argument('--cc',required=True);p.add_argument('--readobj',required=True);p.add_argument('--dotnet',default='dotnet');a=p.parse_args();root=Path(__file__).resolve().parents[1]
binary=root/'src/ImportGraph.Cli/bin/Release/net10.0/importgraph.dll'
with tempfile.TemporaryDirectory(prefix='importgraph-native-') as directory:
    folder=Path(directory);base=folder/'base.dll';app=folder/'app.dll';library=folder/'libbase.a'
    flags=['-shared','-nostdlib','-Wl,--entry,DllMain','-Wl,--no-insert-timestamp']
    subprocess.run([a.cc,*flags,str(root/'tests/native/base.c'),'-Wl,--out-implib,'+str(library),'-o',str(base)],check=True)
    subprocess.run([a.cc,*flags,str(root/'tests/native/app.c'),str(library),'-o',str(app)],check=True)
    report=json.loads(subprocess.check_output([a.dotnet,binary,'audit','--root',folder,'--format','json'],text=True))
    modules={m['name']:m for m in report['modules']};assert not report['findings']
    for path in (base,app):
        exports=subprocess.check_output([a.readobj,'--coff-exports',path],text=True)
        assert 'COFF-x86-64' in exports,exports
        names=re.findall(r'^\s*Name: (\S+)\s*$',exports,re.M)
        expected=[n for symbol in modules[path.name]['exports'] for n in symbol['names']]
        assert sorted(names)==sorted(expected),(names,expected,exports)
        ordinals=list(map(int,re.findall(r'^\s*Ordinal: (\d+)\s*$',exports,re.M)))
        assert sorted(ordinals)==sorted(s['ordinal'] for s in modules[path.name]['exports'])
    imports=subprocess.check_output([a.readobj,'--coff-imports',app],text=True)
    dlls=re.findall(r'^\s*Name: (\S+)\s*$',imports,re.M);symbols=re.findall(r'^\s*Symbol: (\S+)',imports,re.M)
    assert sorted(n.lower() for n in dlls)==sorted(m['name'].lower() for m in modules['app.dll']['imports'])
    assert sorted(symbols)==sorted(s['name'] for m in modules['app.dll']['imports'] for s in m['symbols'])
    print('Native compiler + LLVM oracle: two DLL export/ordinal tables and one import table matched; inspected DLLs were not loaded')
