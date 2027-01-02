<#
.SYNOPSIS
    Asserts #5022 PaletteMode drop-down enumeration and colour conversion independence.

.DESCRIPTION
    Loads Debug Krypton.Toolkit and Krypton.Themes, then checks that
    PaletteModeConverter.GetStandardValues lists core and extra modes, stays
    deterministic across repeated calls, does not instantiate extra palettes,
    and that stock ColorConverter round-trips do not depend on theme discovery.

    Exit code 0 on success; non-zero on failure.
    Requires an STA apartment (use powershell -STA).

    # UnitTest-CI: include

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\UnitTest-PaletteModeDropdown.ps1
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net472',
    [string]$BinDir
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')

$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration $Configuration -TargetFramework $TargetFramework -BinDir $BinDir
Register-UnitTestAssemblyResolver -BinDir $bin

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
$themesDll = Join-Path $bin 'Krypton.Themes.dll'
if (Test-Path -LiteralPath $themesDll) {
    [void][System.Reflection.Assembly]::LoadFrom($themesDll)
}

$failed = New-Object System.Collections.Generic.List[string]

function Assert-True {
    param([bool]$Condition, [string]$Message)
    if (-not $Condition) {
        $failed.Add($Message)
        Write-Host "FAIL: $Message" -ForegroundColor Red
    }
    else {
        Write-Host "PASS: $Message" -ForegroundColor Green
    }
}

function Get-PaletteModes {
    $converter = New-Object Krypton.Toolkit.PaletteModeConverter
    $values = $converter.GetStandardValues($null)
    $modes = New-Object System.Collections.Generic.List[Krypton.Toolkit.PaletteMode]
    foreach ($value in $values) {
        $modes.Add([Krypton.Toolkit.PaletteMode]$value)
    }
    return $modes
}

function Get-CachedPaletteModes {
    $field = [Krypton.Toolkit.KryptonThemeCatalog].GetField('_instances', [System.Reflection.BindingFlags]'NonPublic,Static')
    $instances = $field.GetValue($null)
    $modes = @()
    foreach ($key in $instances.Keys) {
        $modes += [Krypton.Toolkit.PaletteMode]$key
    }
    return $modes
}

[Krypton.Toolkit.KryptonThemeCatalog]::DiscoverThemes()
$before = Get-CachedPaletteModes
$first = Get-PaletteModes
$second = Get-PaletteModes
$after = Get-CachedPaletteModes

Assert-True ($first.Contains([Krypton.Toolkit.PaletteMode]::Global)) 'GetStandardValues lists Global'
Assert-True ($first.Contains([Krypton.Toolkit.PaletteMode]::Microsoft365Blue)) 'GetStandardValues lists Microsoft365Blue'
Assert-True ($first.Contains([Krypton.Toolkit.PaletteMode]::SparkleBlue)) 'GetStandardValues lists SparkleBlue'
Assert-True ($first.Contains([Krypton.Toolkit.PaletteMode]::VisualStudio2022Dark)) 'GetStandardValues lists extra VisualStudio2022Dark'
Assert-True ($first.Contains([Krypton.Toolkit.PaletteMode]::Custom)) 'GetStandardValues lists Custom'
Assert-True ($first.Count -eq $second.Count) 'Repeated GetStandardValues keeps the same count'
$sameOrder = $true
for ($i = 0; $i -lt $first.Count; $i++) {
    if ($first[$i] -ne $second[$i]) { $sameOrder = $false; break }
}
Assert-True $sameOrder 'Repeated GetStandardValues stays deterministic'

$newlyCreated = @()
foreach ($mode in $after) {
    if (($before -notcontains $mode) -and -not [Krypton.Toolkit.KryptonThemeCatalog]::IsCoreMode($mode)) {
        $newlyCreated += $mode
    }
}
Assert-True ($newlyCreated.Count -eq 0) 'GetStandardValues does not instantiate extra palettes'
Assert-True ([Krypton.Toolkit.KryptonThemeCatalog]::IsImplementationAvailable([Krypton.Toolkit.PaletteMode]::Deuteranopia)) 'Deuteranopia remains available after listing'

$colorConverter = [System.ComponentModel.TypeDescriptor]::GetConverter([System.Drawing.Color])
$emptyText = $colorConverter.ConvertToString([System.Drawing.Color]::Empty)
Assert-True ($null -ne $emptyText) 'ColorConverter.ConvertToString(Empty) returns a string'
$emptyRestored = if ([string]::IsNullOrEmpty($emptyText)) { [System.Drawing.Color]::Empty } else { [System.Drawing.Color]$colorConverter.ConvertFromString($emptyText) }
Assert-True ($emptyRestored.IsEmpty) 'Color.Empty round-trips'
Assert-True (([System.Drawing.Color]$colorConverter.ConvertFromString($colorConverter.ConvertToString([System.Drawing.Color]::Red))) -eq [System.Drawing.Color]::Red) 'Named colour Red round-trips'
$argb = [System.Drawing.Color]::FromArgb(255, 12, 34, 56)
Assert-True (([System.Drawing.Color]$colorConverter.ConvertFromString($colorConverter.ConvertToString($argb))) -eq $argb) 'ARGB colour round-trips'
Assert-True (([System.Drawing.Color]$colorConverter.ConvertFromString($colorConverter.ConvertToString([System.Drawing.SystemColors]::Control))) -eq [System.Drawing.SystemColors]::Control) 'System colour Control round-trips'
Assert-True ($first.Contains([Krypton.Toolkit.PaletteMode]::ProfessionalSystem)) 'Colour conversion still sees core palettes after listing'

if ($failed.Count -gt 0) {
    Write-Host "$($failed.Count) assertion(s) failed." -ForegroundColor Red
    exit 1
}

Write-Host 'UnitTest-PaletteModeDropdown passed.' -ForegroundColor Green
exit 0
