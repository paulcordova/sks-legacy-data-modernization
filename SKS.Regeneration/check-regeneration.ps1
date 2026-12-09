# Verifica que la regeneracion de Studio no toco la capa custom.
# Uso:
#   .\check-regeneration.ps1 -Baseline     fija el estado actual de SKS.Data\Custom
#   .\check-regeneration.ps1               compara contra el baseline (exit 1 si cambio)
param(
    [string]$Root = (Split-Path $PSScriptRoot -Parent),
    [switch]$Baseline
)

$ErrorActionPreference = 'Stop'
$custom = Join-Path $Root 'SKS.Data\Custom'
$state = Join-Path $PSScriptRoot 'custom.sha256'

if (-not (Test-Path $custom)) { throw "No existe $custom" }

$files = Get-ChildItem $custom -Recurse -File -Filter *.cs | Sort-Object FullName
$lines = $files | ForEach-Object {
    '{0}  {1}' -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash, $_.FullName.Substring($custom.Length + 1)
}

if ($Baseline) {
    Set-Content -Path $state -Value $lines -Encoding utf8
    Write-Host "Baseline: $($files.Count) archivos en SKS.Data\Custom"
    exit 0
}

if (-not (Test-Path $state)) {
    Write-Host "Falta el baseline. Corre: .\check-regeneration.ps1 -Baseline"
    exit 2
}

$prev = Get-Content $state -Encoding utf8
$diff = Compare-Object $prev $lines
if ($diff) {
    Write-Host "CUSTOM CAMBIO tras regenerar:" -ForegroundColor Red
    $diff | Format-Table -AutoSize
    exit 1
}

Write-Host "Custom intacto: $($files.Count) archivos" -ForegroundColor Green
exit 0
