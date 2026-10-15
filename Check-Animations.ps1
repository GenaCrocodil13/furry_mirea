$ErrorActionPreference = 'Stop'
$animationGame = Join-Path $PSScriptRoot 'Builds\Windows-Optimized\Furr.exe'
$animationLog = Join-Path $PSScriptRoot 'Logs\animation-runtime.log'
$animationReport = Join-Path $PSScriptRoot 'QA\Characters\Animation\runtime-checks.txt'
$animationStarted = Get-Date
if (-not (Test-Path -LiteralPath $animationGame)) { throw 'Build the game first with .\Build.ps1.' }
$animationArgs = @('-campusQA', '-campusQAAnimation', '-screen-width', '1280', '-screen-height', '720', '-logFile', ('"' + $animationLog + '"'))
$animationProcess = Start-Process -FilePath $animationGame -ArgumentList $animationArgs -WindowStyle Hidden -PassThru
if (-not $animationProcess.WaitForExit(45000)) {
    Stop-Process -Id $animationProcess.Id
    throw 'Animation check timed out. See Logs/animation-runtime.log.'
}
if (-not (Test-Path -LiteralPath $animationReport) -or (Get-Item -LiteralPath $animationReport).LastWriteTime -lt $animationStarted) {
    throw 'This run produced no animation report. See Logs/animation-runtime.log.'
}
Get-Content -LiteralPath $animationReport -Encoding UTF8
if ($animationProcess.ExitCode -ne 0) { throw "Animation checks failed ($($animationProcess.ExitCode))." }
