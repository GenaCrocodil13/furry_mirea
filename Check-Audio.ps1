$ErrorActionPreference='Stop'
$audioGame=Join-Path $PSScriptRoot 'Builds/Windows-Optimized/Furr.exe'
$audioLog=Join-Path $PSScriptRoot 'QA/audio-player.log'
$audioReport=Join-Path $PSScriptRoot 'QA/audio-checks.txt'
$audioStart=Get-Date
$audioArgs=@('-campusQA','-campusQAAudio','-campusQANoScreen','-screen-fullscreen','0','-screen-width','1280','-screen-height','720','-logFile',('"'+$audioLog+'"'))
$audioRun=Start-Process -FilePath $audioGame -ArgumentList $audioArgs -WindowStyle Hidden -PassThru
if(-not $audioRun.WaitForExit(60000)){Stop-Process -Id $audioRun.Id;throw 'Audio verification timed out'}
if(-not(Test-Path -LiteralPath $audioReport) -or (Get-Item -LiteralPath $audioReport).LastWriteTime -lt $audioStart){throw 'No fresh audio report'}
Get-Content -LiteralPath $audioReport
if($audioRun.ExitCode -ne 0){throw 'Audio verification failed'}
