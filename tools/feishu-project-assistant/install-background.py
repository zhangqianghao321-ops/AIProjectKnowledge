"""Install the current user's BlockEase Feishu LaunchAgent. Does not read secrets."""
import os
import plistlib
import shutil
import subprocess
import tempfile
from pathlib import Path

os.umask(0o077)
source = Path(__file__).resolve().parent
library = Path.home() / 'Library'
runtime = library / 'Application Support' / 'BlockEaseFeishuAssistant'
runtime.mkdir(mode=0o700, exist_ok=True)
node = shutil.which('node')
if not node:
    raise SystemExit('未找到 Node.js')
sdk = Path('/private/tmp/blockease-feishu-sdk/node_modules')
if not (runtime / 'node_modules').exists():
    with tempfile.TemporaryDirectory(dir=runtime) as staging:
        deps = Path(staging) / 'node_modules'
        shutil.copytree(sdk, deps, symlinks=True)
        deps.rename(runtime / 'node_modules')
shutil.copyfile(source / 'bridge.cjs', runtime / 'bridge.new')
(runtime / 'bridge.new').replace(runtime / 'bridge.cjs')
label = 'local.blockease.feishu-assistant'
agents = library / 'LaunchAgents'
agents.mkdir(exist_ok=True)
plist = agents / (label + '.plist')
config = dict(Label=label, ProgramArguments=[node, str(runtime / 'bridge.cjs'), 'background'],
              WorkingDirectory=str(runtime), RunAtLoad=True, KeepAlive=True, ThrottleInterval=30,
              EnvironmentVariables={'TMPDIR':tempfile.gettempdir(),'BLOCKEASE_BRIDGE_ENTRY':str(source / 'bridge.cjs')},
              StandardOutPath=str(runtime / 'service.log'), StandardErrorPath=str(runtime / 'errors.log'))
tmp = plist.with_suffix('.new')
tmp.write_bytes(plistlib.dumps(config))
tmp.replace(plist)
subprocess.run(['plutil','-lint',str(plist)],check=True)
domain = 'gui/' + str(os.getuid())
job = domain + '/' + label
if subprocess.run(['launchctl','print',job],capture_output=True).returncode == 0:
    subprocess.run(['launchctl','bootout',job],check=True)
subprocess.run(['launchctl','bootstrap',domain,str(plist)],check=True)
print(job)
