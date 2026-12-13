# Locates VsixPublisher.exe from an installed Visual Studio instance.
# Marketplace publication uses the -oidc option; therefore the selected Visual Studio
# installation must include a Visual Studio SDK version whose VsixPublisher supports OIDC.
# Prefer the latest installed Visual Studio instance and report its file version for diagnostics.

$ErrorActionPreference = 'Stop'

function Find-Publisher([string] $InstallationPath) {
    if ([string]::IsNullOrWhiteSpace($InstallationPath)) {
        return $null
    }

    $candidate = Join-Path $InstallationPath 'VSSDK\VisualStudioIntegration\Tools\Bin\VsixPublisher.exe'
    if (Test-Path -LiteralPath $candidate -PathType Leaf) {
        return $candidate
    }

    return $null
}

$programFilesX86 = ${env:ProgramFiles(x86)}
if ([string]::IsNullOrWhiteSpace($programFilesX86)) {
    throw 'ProgramFiles(x86) is not defined; cannot locate the Visual Studio Installer.'
}

$vswhere = Join-Path $programFilesX86 'Microsoft Visual Studio\Installer\vswhere.exe'
if (-not (Test-Path -LiteralPath $vswhere -PathType Leaf)) {
    throw "vswhere.exe was not found at '$vswhere'. Visual Studio Installer is required to locate VsixPublisher.exe."
}

# Ask vswhere for the newest complete Visual Studio installation first.
$installations = @(& $vswhere -latest -products '*' -property installationPath 2>$null |
    Where-Object { -not [string]::IsNullOrWhiteSpace($_) })

# If the latest instance does not contain the SDK tool, inspect all installed instances.
if ($installations.Count -eq 0) {
    $installations = @(& $vswhere -all -products '*' -property installationPath 2>$null |
        Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
}

$found = $null
foreach ($install in $installations) {
    $found = Find-Publisher $install
    if ($found) {
        break
    }
}

if (-not $found) {
    $allInstalls = @(& $vswhere -all -products '*' -property installationPath 2>$null |
        Where-Object { -not [string]::IsNullOrWhiteSpace($_) })

    foreach ($install in $allInstalls) {
        $found = Find-Publisher $install
        if ($found) {
            break
        }
    }
}

if (-not $found) {
    throw "VsixPublisher.exe was not found in any Visual Studio installation. Install or update the Visual Studio SDK (Visual Studio extension development workload)."
}

$fileVersion = (Get-Item -LiteralPath $found).VersionInfo.FileVersion
$productVersion = (Get-Item -LiteralPath $found).VersionInfo.ProductVersion

Write-Host "Found VsixPublisher.exe: $found"
Write-Host "VsixPublisher file version: $fileVersion"
Write-Host "VsixPublisher product version: $productVersion"
Write-Host "Marketplace publishing requires this version to support the -oidc option."

Write-Output $found
