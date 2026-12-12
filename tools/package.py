"""Create portable .NET archives and an installable local-source .NET tool package."""
from argparse import ArgumentParser
from hashlib import sha256
from io import BytesIO
from pathlib import Path
import gzip,os,subprocess,tarfile,zipfile
ROOT=Path(__file__).resolve().parents[1];VERSION="0.1.0-preview"
def run(*args):subprocess.run(args,cwd=ROOT,check=True)
def main():
    parser=ArgumentParser(description=__doc__);parser.add_argument('--dotnet',default='dotnet');parser.add_argument('--dist',type=Path,default=ROOT/'dist');args=parser.parse_args()
    dist=args.dist.resolve();dist.mkdir(parents=True,exist_ok=True);publish=dist/'publish'
    run(args.dotnet,'publish','src/ImportGraph.Cli','-c','Release','--no-self-contained','-p:UseAppHost=false','-o',str(publish),'--nologo')
    run(args.dotnet,'pack','src/ImportGraph.Cli','-c','Release','-o',str(dist),'--nologo')
    files={('lib/'+p.name):p.read_bytes() for p in publish.iterdir() if p.suffix in ('.dll','.json')}
    for name in ('README.md','LICENSE','NuGet.Config','docs/FORMAT.md','assets/banner.svg'):
        if (ROOT/name).is_file():files[name]=(ROOT/name).read_bytes().replace(b'\r\n',b'\n')
    for path in (ROOT/'examples').glob('*/**/*'):
        if path.is_file() and path.suffix.lower() in ('.dll','.exe') and 'bin' not in path.parts and 'obj' not in path.parts:files[path.relative_to(ROOT).as_posix()]=path.read_bytes()
    windows=b'@echo off\r\ndotnet "%~dp0..\\lib\\importgraph.dll" %*\r\n'
    shell=b'#!/bin/sh\nset -eu\nHERE=$(CDPATH= cd -P "$(dirname "$0")" && pwd)\nexec dotnet "$HERE/../lib/importgraph.dll" "$@"\n'
    names=[]
    for suffix,wrapper in (('.zip',('bin/importgraph.cmd',windows)),('.tar.gz',('bin/importgraph',shell))):
        name='importgraph-'+VERSION+'-portable'+suffix;target=dist/name;entries={**files,wrapper[0]:wrapper[1]};names.append(name)
        if suffix=='.zip':
            with zipfile.ZipFile(target,'w') as archive:
                for name,data in sorted(entries.items()):
                    info=zipfile.ZipInfo(name,(2020,1,1,0,0,0));info.create_system=3;info.external_attr=(0o100644<<16);archive.writestr(info,data,compress_type=zipfile.ZIP_DEFLATED,compresslevel=9)
        else:
            with target.open('wb') as stream,gzip.GzipFile(filename='',mode='wb',fileobj=stream,mtime=0) as compressed,tarfile.open(fileobj=compressed,mode='w',format=tarfile.USTAR_FORMAT) as archive:
                for name,data in sorted(entries.items()):
                    info=tarfile.TarInfo(name);info.size=len(data);info.mode=0o755 if name==wrapper[0] else 0o644;archive.addfile(info,BytesIO(data))
    names.append('Rudy.ImportGraph.Tool.'+VERSION+'.nupkg')
    (dist/'SHA256SUMS.txt').write_text(''.join(sha256((dist/name).read_bytes()).hexdigest()+'  '+name+'\n' for name in sorted(names)),encoding='ascii',newline='\n')
    print('Packaged',len(names),'artifacts')
if __name__=='__main__':main()
