$ErrorActionPreference = 'Stop'
$passageEditor='C:\Program Files\Unity\Hub\Editor\6000.5.8f1\Editor\Unity.exe'
$passageArgs=@('-batchmode','-quit','-projectPath',('"'+$PSScriptRoot+'"'),'-executeMethod','CampusPassageUpgrade.ApplyAndBuild','-logFile',('"'+(Join-Path $PSScriptRoot 'Logs/passage-upgrade.log')+'"'))
$passageProcess=Start-Process -FilePath $passageEditor -ArgumentList $passageArgs -WindowStyle Hidden -PassThru -Wait
if($passageProcess.ExitCode -ne 0){throw 'Passage update failed. See Logs/passage-upgrade.log.'}
Write-Output 'Doors, corridor materials, darkness and Windows build updated.'
