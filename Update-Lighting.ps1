$ErrorActionPreference = 'Stop'
$lightingEditor='C:\Program Files\Unity\Hub\Editor\6000.5.8f1\Editor\Unity.exe'
$lightingArgs=@('-batchmode','-quit','-projectPath',('"'+$PSScriptRoot+'"'),'-executeMethod','CampusPassageUpgrade.UpdateLightingAndBuild','-logFile',('"'+(Join-Path $PSScriptRoot 'Logs/lighting-upgrade.log')+'"'))
$lightingProcess=Start-Process -FilePath $lightingEditor -ArgumentList $lightingArgs -WindowStyle Hidden -PassThru -Wait
if($lightingProcess.ExitCode -ne 0){throw 'Lighting update failed. See Logs/lighting-upgrade.log.'}
Write-Output 'Dim flickering lamps, ambient lighting and Windows build updated.'
