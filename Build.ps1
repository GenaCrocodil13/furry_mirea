param(
    [switch]$Regenerate,
    [string]$UnityPath = 'C:\Program Files\Unity\Hub\Editor\6000.5.8f1\Editor\Unity.exe'
)
$ErrorActionPreference = 'Stop'
$editorPath = $UnityPath
if (-not (Test-Path -LiteralPath $editorPath)) { throw "Unity editor not found: $editorPath" }
$logDirectory = Join-Path $PSScriptRoot 'Logs'
New-Item -ItemType Directory -Force -Path $logDirectory | Out-Null
$buildMethod = if ($Regenerate) { 'CampusBuilder.GenerateAndBuild' } else { 'CampusBuilder.Build' }
$arguments = @('-batchmode', '-quit', '-projectPath', ('"' + $PSScriptRoot + '"'), '-executeMethod', $buildMethod, '-logFile', ('"' + (Join-Path $logDirectory 'build.log') + '"'))
$buildProcess = Start-Process -FilePath $editorPath -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
if ($buildProcess.ExitCode -ne 0) { throw "Unity build failed ($($buildProcess.ExitCode)). See Logs/build.log." }
$gamePath = Join-Path $PSScriptRoot 'Builds\Windows-Optimized\Furr.exe'
if (-not (Test-Path -LiteralPath $gamePath)) { throw 'Unity did not produce the executable. See Logs/build.log.' }
Write-Output "Build ready: $gamePath"
