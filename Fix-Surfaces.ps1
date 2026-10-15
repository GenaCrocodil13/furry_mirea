$ErrorActionPreference = 'Stop'
$surfaceEditor = 'C:\Program Files\Unity\Hub\Editor\6000.5.8f1\Editor\Unity.exe'
New-Item -ItemType Directory -Force -Path (Join-Path $PSScriptRoot 'Logs') | Out-Null
$surfaceArgs = @('-batchmode','-nographics','-quit','-projectPath',('"'+$PSScriptRoot+'"'),'-executeMethod','CampusOverlapRepair.ApplyAndBuild','-logFile',('"'+(Join-Path $PSScriptRoot 'Logs/overlap-repair.log')+'"'))
$surfaceRun = Start-Process -FilePath $surfaceEditor -ArgumentList $surfaceArgs -WindowStyle Hidden -PassThru -Wait
if ($surfaceRun.ExitCode -ne 0) { throw 'Surface repair failed. See Logs/overlap-repair.log.' }
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'QA/Overlaps/repair.txt')
