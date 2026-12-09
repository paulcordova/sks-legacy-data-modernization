# Downloads (or copies) the sample database used by the tests.
# Usage:
#   pwsh data/prepare-data.ps1
#   pwsh data/prepare-data.ps1 -Source "C:\path\to\Orders.db"
param(
    [string]$Source = "",
    [string]$Out = (Join-Path $PSScriptRoot 'Orders.db')
)

$ErrorActionPreference = 'Stop'

if ($Source) {
    if (-not (Test-Path $Source)) { throw "Not found: $Source" }
    Copy-Item $Source $Out -Force
    Write-Host "Copied from $Source"
}
else {
    $url = 'https://raw.githubusercontent.com/MobilizeNet/SKSVB6/master/Orders.db'
    Invoke-WebRequest -Uri $url -OutFile $Out -UseBasicParsing
    Write-Host "Downloaded from $url"
}

Write-Host "OK  $Out"