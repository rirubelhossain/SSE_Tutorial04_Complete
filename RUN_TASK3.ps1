$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$children = @()
try {
  foreach ($name in @('Client1','Client2','Broker','Server')) {
    dotnet build "Task3\$name\$name.csproj" --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { throw "Build failed: $name" }
  }
  foreach ($item in @(@('Client1',15001),@('Client2',15002),@('Broker',14000))) {
    $name=$item[0]; $port=[int]$item[1]
    $dll=Join-Path $PSScriptRoot "Task3\$name\bin\Debug\net8.0\$name.dll"
    $children += Start-Process dotnet -ArgumentList ('"' + $dll + '"') -PassThru -NoNewWindow
    $ready=$false
    for($i=0;$i -lt 100;$i++) {
      $probe=New-Object System.Net.Sockets.TcpClient
      try { $probe.Connect('127.0.0.1',$port); $ready=$true; break }
      catch { Start-Sleep -Milliseconds 100 }
      finally { $probe.Dispose() }
    }
    if(-not $ready) { throw "$name did not start. Check whether port $port is already occupied." }
  }
  dotnet "Task3\Server\bin\Debug\net8.0\Server.dll"
  if($LASTEXITCODE -ne 0) { throw 'Stock update test failed' }
  Write-Host 'Task 3 finished. Client 1 received three updates; Client 2 skipped two encrypted updates.'
} finally {
  foreach($child in $children) { if(-not $child.HasExited) { Stop-Process -Id $child.Id -ErrorAction SilentlyContinue } }
}
