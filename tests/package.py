"""Verify portable archive installation and isolated .NET tool installation."""
from argparse import ArgumentParser
from hashlib import sha256
from pathlib import Path
import os,subprocess,tempfile,zipfile
p=ArgumentParser();p.add_argument('--dotnet',default='dotnet');p.add_argument('--dist',type=Path,default=Path(__file__).resolve().parents[1]/'dist');a=p.parse_args();root=Path(__file__).resolve().parents[1];dist=a.dist.resolve()
for row in (dist/'SHA256SUMS.txt').read_text().splitlines():
    digest,name=row.split('  ',1);assert sha256((dist/name).read_bytes()).hexdigest()==digest
with tempfile.TemporaryDirectory() as directory:
    folder=Path(directory);installed=folder/'portable';installed.mkdir()
    with zipfile.ZipFile(dist/'importgraph-0.1.0-preview-portable.zip') as archive:
        for member in archive.infolist():
            path=Path(member.filename);assert not path.is_absolute() and '..' not in path.parts
        archive.extractall(installed)
    subprocess.run([os.sys.executable,root/'tests/integration.py',installed/'lib/importgraph.dll','--dotnet',a.dotnet],check=True)
    env={**os.environ,'DOTNET_CLI_HOME':str(folder/'cli-home'),'NUGET_PACKAGES':str(folder/'nuget-cache'),'DOTNET_NOLOGO':'1','DOTNET_CLI_TELEMETRY_OPTOUT':'1'}
    tool=folder/'tool'
    subprocess.run([a.dotnet,'tool','install','Rudy.ImportGraph.Tool','--version','0.1.0-preview','--tool-path',tool,'--add-source',dist,'--configfile',root/'NuGet.Config'],env=env,check=True)
    exe=tool/('rudy-importgraph.exe' if os.name=='nt' else 'rudy-importgraph')
    result=subprocess.check_output([exe,'--version'],env=env,text=True);assert result.strip()=='importgraph 0.1.0-preview'
    print('Portable archive and isolated .NET tool installation passed')
