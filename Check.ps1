param([switch]$ShowWindow)
$ErrorActionPreference = 'Stop'
$gamePath = Join-Path $PSScriptRoot 'Builds\Windows-Optimized\Furr.exe'
if (-not (Test-Path -LiteralPath $gamePath)) { throw 'Build the game first with .\Build.ps1.' }
$qaDirectory = Join-Path $PSScriptRoot 'QA'
New-Item -ItemType Directory -Force -Path $qaDirectory | Out-Null
$arguments = @('-campusQA', '-screen-width', '1280', '-screen-height', '720', '-logFile', ('"' + (Join-Path $qaDirectory 'player.log') + '"'))
if (-not $ShowWindow) { $arguments += '-campusQANoScreen' }
$windowStyle = if ($ShowWindow) { 'Normal' } else { 'Hidden' }
$checkStarted = Get-Date
$checkProcess = Start-Process -FilePath $gamePath -ArgumentList $arguments -WindowStyle $windowStyle -PassThru
if (-not $checkProcess.WaitForExit(90000)) {
    Stop-Process -Id $checkProcess.Id
    throw 'Runtime check timed out after 90 seconds. See QA/player.log.'
}
$reportPath = Join-Path $qaDirectory 'runtime-checks.txt'
if (-not (Test-Path -LiteralPath $reportPath) -or (Get-Item -LiteralPath $reportPath).LastWriteTime -lt $checkStarted) {
    throw 'This run produced no runtime report. See QA/player.log.'
}
Get-Content -LiteralPath $reportPath
if ($checkProcess.ExitCode -ne 0) { throw "Runtime checks failed ($($checkProcess.ExitCode))." }

foreach ($test in @(
    @{ Flag = '-campusQADoor'; Report = 'door-checks.txt'; Log = 'door-player.log' },
    @{ Flag = '-campusQACatch'; Report = 'catch-checks.txt'; Log = 'catch-player.log' },
    @{ Flag = '-campusQAFoxRoute'; Report = 'fox-route-checks.txt'; Log = 'fox-route-player.log' },
    @{ Flag = '-campusQAFoxSouth'; Report = 'fox-south-checks.txt'; Log = 'fox-south-player.log' },
    @{ Flag = '-campusQAMap'; Report = 'map-checks.txt'; Log = 'map-player.log' },
    @{ Flag = '-campusQADisplay'; Report = 'display-checks.txt'; Log = 'display-player.log' }
)) {
    $started = Get-Date
    $modeArguments = @('-campusQA', $test.Flag, '-logFile', ('"' + (Join-Path $qaDirectory $test.Log) + '"'))
    $modeWindowStyle = if ($test.Flag -eq '-campusQADisplay') { 'Normal' } else { 'Hidden' }
    if ($modeWindowStyle -eq 'Hidden') { $modeArguments += '-campusQANoScreen' }
    $process = Start-Process -FilePath $gamePath -ArgumentList $modeArguments -WindowStyle $modeWindowStyle -PassThru
    if (-not $process.WaitForExit(30000)) {
        Stop-Process -Id $process.Id
        throw "$($test.Flag) timed out. See QA/$($test.Log)."
    }
    $modeReport = Join-Path $qaDirectory $test.Report
    if (-not (Test-Path -LiteralPath $modeReport) -or (Get-Item -LiteralPath $modeReport).LastWriteTime -lt $started) {
        throw "$($test.Flag) produced no report. See QA/$($test.Log)."
    }
    Get-Content -LiteralPath $modeReport
    if ($process.ExitCode -ne 0) { throw "$($test.Flag) failed ($($process.ExitCode))." }
}
