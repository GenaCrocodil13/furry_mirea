param([switch]$Before)
$ErrorActionPreference = 'Stop'
$overlapGame = Join-Path $PSScriptRoot 'Builds/Windows-Optimized/Furr.exe'
$overlapFolder = if ($Before) { 'Before' } else { 'After' }
$overlapReport = Join-Path $PSScriptRoot ('QA/Overlaps/'+$overlapFolder+'/checks.txt')
$overlapStarted = Get-Date
New-Item -ItemType Directory -Force -Path (Join-Path $PSScriptRoot 'QA/Overlaps') | Out-Null
$overlapArgs = @('-campusQA','-campusQAOverlaps','-campusQANoScreen','-screen-fullscreen','0','-screen-width','1280','-screen-height','720','-logFile',('"'+(Join-Path $PSScriptRoot 'QA/Overlaps/player.log')+'"'))
if ($Before) { $overlapArgs += '-campusQAOverlapsBefore' }
$overlapRun = Start-Process -FilePath $overlapGame -ArgumentList $overlapArgs -WindowStyle Hidden -PassThru
if (-not $overlapRun.WaitForExit(60000)) { Stop-Process -Id $overlapRun.Id; throw 'Overlap verification timed out' }
if (-not (Test-Path -LiteralPath $overlapReport) -or (Get-Item -LiteralPath $overlapReport).LastWriteTime -lt $overlapStarted) { throw 'No fresh overlap report' }
Get-Content -LiteralPath $overlapReport
if ($overlapRun.ExitCode -ne 0) { throw 'Overlap verification failed' }
