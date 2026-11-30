import subprocess,time,socket
from pathlib import Path
r=Path(__file__).resolve().parent/'Task3';procs=[];files=[]
try:
 for n,port in [('Client1',15001),('Client2',15002),('Broker',14000)]:
  f=open('/tmp/'+n+'.log','w');files.append(f)
  p=subprocess.Popen(['dotnet',str(r/n/'bin/Debug/net8.0'/f'{n}.dll')],stdout=f,stderr=f);procs.append(p)
  for _ in range(100):
   try:
    with socket.create_connection(('127.0.0.1',port),timeout=.1):pass
    break
   except OSError:time.sleep(.05)
  else:raise Exception(n+' did not start')
 out=subprocess.run(['dotnet',str(r/'Server/bin/Debug/net8.0/Server.dll')],capture_output=True,text=True,timeout=30);print(out.stdout,out.stderr);assert out.returncode==0
 time.sleep(.3)
 for n in ['Broker','Client1','Client2']:print(n,Path('/tmp/'+n+'.log').read_text())
 c1=Path('/tmp/Client1.log').read_text();c2=Path('/tmp/Client2.log').read_text()
 assert 'plain update: FB,35.5' in c1 and 'decrypted update: TW,30.0' in c1 and 'decrypted update: LI,15.0' in c1
 assert 'plain update: FB,35.5' in c2 and c2.count('ignored encrypted message')==2 and 'TW,30.0' not in c2
 assert 'BUSY' in Path('/tmp/Broker.log').read_text()
 print('PASS: Task3 end-to-end busy/retry/receipt/plain/encrypted/ignore')
finally:
 for p in procs:p.terminate()
 for p in procs:p.wait(timeout=5)
 for f in files:f.close()
