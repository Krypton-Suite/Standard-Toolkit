<#
.SYNOPSIS
    Captures the font combo TestForm demo in light and dark palettes.

.DESCRIPTION
    Hosts TestForm.KryptonFontComboBoxDemo in-process and writes PrintWindow PNGs
    next to the local PR description.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-FontComboScreenshots.ps1 -TargetFramework net472
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net472',
    [string]$BinDir,
    [string]$OutputDirectory
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')

$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration $Configuration -TargetFramework $TargetFramework -BinDir $BinDir
if (-not $OutputDirectory) {
    $OutputDirectory = Join-Path $repoRoot 'Documents\PR'
}

$themes = @(
    @{ Mode = 'Microsoft365Blue'; File = '4727-font-combo-default-light.png' },
    @{ Mode = 'Microsoft365BlackDarkMode'; File = '4727-font-combo-default-dark.png' }
)

Register-UnitTestAssemblyResolver -BinDir $bin
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Themes.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Ribbon.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.Utilities.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'TestForm.exe'))
[System.Windows.Forms.Application]::EnableVisualStyles()

$formType = $asm.GetType('TestForm.KryptonFontComboBoxDemo')
if (-not $formType) {
    throw 'Type TestForm.KryptonFontComboBoxDemo was not found in TestForm.exe.'
}

$paletteType = [Krypton.Toolkit.PaletteMode]
$manager = New-Object Krypton.Toolkit.KryptonManager
foreach ($theme in $themes) {
    $mode = [Enum]::Parse($paletteType, $theme.Mode)
    $manager.GlobalPaletteMode = $mode
    $form = [System.Activator]::CreateInstance($formType)
    $manager.GlobalPaletteMode = $mode
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.Show()
    $form.Refresh()
    for ($i = 0; $i -lt 12; $i++) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 40
    }

    $path = Join-Path $OutputDirectory $theme.File
    Save-UnitTestWindowPng -Form $form -Path $path
    $form.Dispose()
    $manager.GlobalPaletteMode = [Krypton.Toolkit.PaletteMode]::Microsoft365Blue
}

Write-Output "Wrote font combo screenshots to $OutputDirectory"
