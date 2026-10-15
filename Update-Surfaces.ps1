$ErrorActionPreference = 'Stop'
$surfaceEditor = 'C:\Program Files\Unity\Hub\Editor\6000.5.8f1\Editor\Unity.exe'
$surfaceLogFolder = Join-Path $PSScriptRoot 'Logs'
New-Item -ItemType Directory -Force -Path $surfaceLogFolder | Out-Null
$surfaceEditorArgs = @('-batchmode', '-quit', '-projectPath', ('"' + $PSScriptRoot + '"'), '-executeMethod', 'CampusSurfaceUpgrade.ApplyAndBuild', '-logFile', ('"' + (Join-Path $surfaceLogFolder 'surface-upgrade.log') + '"'))
$surfaceEditorProcess = Start-Process -FilePath $surfaceEditor -ArgumentList $surfaceEditorArgs -WindowStyle Hidden -PassThru -Wait
if ($surfaceEditorProcess.ExitCode -ne 0) { throw "Surface upgrade failed ($($surfaceEditorProcess.ExitCode)). See Logs/surface-upgrade.log." }
Write-Output 'Entrance materials, baked lighting and Windows build updated.'
