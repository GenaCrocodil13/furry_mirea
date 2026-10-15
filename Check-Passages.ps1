$ErrorActionPreference='Stop'
$passageGame=Join-Path $PSScriptRoot 'Builds/Windows-Optimized/Furr.exe'
foreach($passageCheck in @(
    @{Flag='-campusQAPassages';Report='Passages/checks.txt';Log='Passages/player.log'},
    @{Flag='-campusQADoor';Report='door-checks.txt';Log='door-player.log'},
    @{Flag='-campusQAEntrance';Report='entrance-checks.txt';Log='entrance-player.log'}
)) {
    $passageLog=Join-Path $PSScriptRoot ('QA/'+$passageCheck.Log)
    New-Item -ItemType Directory -Force -Path (Split-Path $passageLog) | Out-Null
    $passageStart=Get-Date
    $passageCheckArgs=@('-campusQA',$passageCheck.Flag,'-campusQANoScreen','-screen-fullscreen','0','-screen-width','1280','-screen-height','720','-logFile',('"'+$passageLog+'"'))
    $passageRun=Start-Process -FilePath $passageGame -ArgumentList $passageCheckArgs -WindowStyle Hidden -PassThru
    if(-not $passageRun.WaitForExit(60000)){Stop-Process -Id $passageRun.Id;throw "Timed out: $($passageCheck.Flag)"}
    $passageReport=Join-Path $PSScriptRoot ('QA/'+$passageCheck.Report)
    if(-not(Test-Path -LiteralPath $passageReport) -or (Get-Item -LiteralPath $passageReport).LastWriteTime -lt $passageStart){throw "No fresh report: $passageReport"}
    Get-Content -LiteralPath $passageReport -Encoding UTF8
    if($passageRun.ExitCode -ne 0){throw "Check failed: $($passageCheck.Flag)"}
}
