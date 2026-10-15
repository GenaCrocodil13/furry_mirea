$ErrorActionPreference = 'Stop'
$projectRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$blenderExe = 'C:\Program Files\Blender Foundation\Blender 5.2\blender.exe'
$workshopFile = Join-Path $projectRoot 'ArtSource\Characters\FaceBuilder\fox_facebuilder_work.blend'
$portraitFile = Join-Path $projectRoot 'ArtSource\Characters\FaceBuilder\fox_portrait_v4.blend'
if (Test-Path -LiteralPath $portraitFile) { $workshopFile = $portraitFile }
$userAssemblyFile = Join-Path $projectRoot 'ArtSource\Characters\UserFox\lisa_assembled.blend'
if (Test-Path -LiteralPath $userAssemblyFile) { $workshopFile = $userAssemblyFile }
$startupScript = Join-Path $PSScriptRoot 'start_workshop.py'
if (-not (Test-Path -LiteralPath $blenderExe)) { throw "Blender not found: $blenderExe" }
if (-not (Test-Path -LiteralPath $workshopFile)) { throw "Workshop not found: $workshopFile" }
if (Get-NetTCPConnection -State Listen -LocalPort 9876 -ErrorAction SilentlyContinue) {
    Write-Host 'The Blender MCP workshop is already listening on port 9876. Use the existing Blender window.'
    return
}
$env:DISABLE_TELEMETRY = 'true'
$env:PYTHONIOENCODING = 'utf-8'
# Visible interactive window: this launcher opens the character workshop for the user.
Start-Process -FilePath $blenderExe -ArgumentList @(
    ('"' + $workshopFile + '"'), '--python', ('"' + $startupScript + '"'),
    '--', ('"' + $projectRoot + '"')
)
