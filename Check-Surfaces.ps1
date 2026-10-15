param([switch]$Before)
$ErrorActionPreference = 'Stop'
$surfaceGame = Join-Path $PSScriptRoot 'Builds\Windows-Optimized\Furr.exe'
$surfaceStage = if ($Before) { 'Before' } else { 'After' }
$surfaceFolder = Join-Path $PSScriptRoot ('QA\Surfaces\' + $surfaceStage)
New-Item -ItemType Directory -Force -Path $surfaceFolder | Out-Null
$surfaceLog = Join-Path $surfaceFolder 'player.log'
$surfaceArgs = @('-campusQA', '-campusQASurfaces', '-screen-fullscreen', '0', '-screen-width', '1920', '-screen-height', '1080', '-logFile', ('"' + $surfaceLog + '"'))
if ($Before) { $surfaceArgs += '-campusQASurfacesBefore' }
$surfaceStarted = Get-Date
$surfaceProcess = Start-Process -FilePath $surfaceGame -ArgumentList $surfaceArgs -WindowStyle Hidden -PassThru
if (-not $surfaceProcess.WaitForExit(60000)) {
    Stop-Process -Id $surfaceProcess.Id
    throw 'Surface check timed out. See QA/Surfaces/player.log.'
}
$surfaceReport = Join-Path $surfaceFolder 'checks.txt'
if (-not (Test-Path -LiteralPath $surfaceReport) -or (Get-Item -LiteralPath $surfaceReport).LastWriteTime -lt $surfaceStarted) {
    throw 'No new surface check report. See the player log.'
}
Get-Content -LiteralPath $surfaceReport -Encoding UTF8
if ($surfaceProcess.ExitCode -ne 0) { throw "Surface check failed ($($surfaceProcess.ExitCode))." }
