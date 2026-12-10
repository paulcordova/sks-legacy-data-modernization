# Verifies that regenerating with the generator did not modify the custom layer.
# Usage:
#   .\check-regeneration.ps1 -Baseline     snapshot the current state of SKS.Data\Custom
#   .\check-regeneration.ps1               compare against the baseline (exit 1 if changed)
param(
    [string]$Root = (Split-Path $PSScriptRoot -Parent),
    [switch]$Baseline
)

$ErrorActionPreference = 'Stop'
$custom = Join-Path $Root 'SKS.Data\Custom'
$state = Join-Path $PSScriptRoot 'custom.sha256'

if (-not (Test-Path $custom)) { throw "Not found: $custom" }

$files = Get-ChildItem $custom -Recurse -File -Filter *.cs | Sort-Object FullName
$lines = $files | ForEach-Object {
    '{0}  {1}' -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash, $_.FullName.Substring($custom.Length + 1)
}

if ($Baseline) {
    Set-Content -Path $state -Value $lines -Encoding utf8
    Write-Host "Baseline: $($files.Count) files in SKS.Data\Custom"
    exit 0
}

if (-not (Test-Path $state)) {
    Write-Host "Missing baseline. Run: .\check-regeneration.ps1 -Baseline"
    exit 2
}

$prev = Get-Content $state -Encoding utf8
$diff = Compare-Object $prev $lines
if ($diff) {
    Write-Host "CUSTOM CHANGED after regeneration:" -ForegroundColor Red
    $diff | Format-Table -AutoSize
    exit 1
}

Write-Host "Custom intact: $($files.Count) files" -ForegroundColor Green
exit 0