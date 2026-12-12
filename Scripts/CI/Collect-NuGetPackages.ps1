# New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
# Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, tobitege et al. 2026 - 2026. All rights reserved.

<#
.SYNOPSIS
Collects NuGet package and symbol packages for GitHub Actions artifacts.

.PARAMETER Configuration
The build configuration whose packages should be collected.

.PARAMETER OutputDirectory
The staging directory used for the workflow artifact.
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrWhiteSpace()]
    [string]$Configuration,

    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrWhiteSpace()]
    [string]$OutputDirectory
)

$ErrorActionPreference = 'Stop'

$packageRootPatterns = @(
    "artifacts/packages/$Configuration/*.nupkg",
    "artifacts/packages/$Configuration/*.snupkg",
    "Artefacts/Packages/$Configuration/*.nupkg",
    "Artefacts/Packages/$Configuration/*.snupkg",
    "Bin/Packages/$Configuration/*.nupkg",
    "Bin/Packages/$Configuration/*.snupkg"
)

$packages = @(
    foreach ($pattern in $packageRootPatterns) {
        Get-ChildItem -Path $pattern -File -ErrorAction SilentlyContinue
    }
) | Sort-Object -Property FullName -Unique

if ($packages.Count -eq 0) {
    throw "No NuGet packages or symbol packages were found for configuration '$Configuration'."
}

New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null

foreach ($stalePackage in Get-ChildItem -LiteralPath $OutputDirectory -File -ErrorAction SilentlyContinue |
    Where-Object { $_.Extension -in '.nupkg', '.snupkg' }) {
    Remove-Item -LiteralPath $stalePackage.FullName -Force
}

$manifest = [System.Collections.Generic.List[string]]::new()
foreach ($package in $packages) {
    Copy-Item -LiteralPath $package.FullName -Destination $OutputDirectory -Force
    $manifest.Add($package.Name)
    Write-Host "Collected $($package.Name)"
}

$manifestPath = Join-Path $OutputDirectory 'nuget-packages.txt'
[System.IO.File]::WriteAllLines($manifestPath, $manifest, (New-Object System.Text.UTF8Encoding $true))

Write-Host "Collected $($packages.Count) NuGet package file(s) in '$OutputDirectory'."
