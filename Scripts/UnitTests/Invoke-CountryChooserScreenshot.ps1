<#
.SYNOPSIS
    Captures the country chooser demo in Microsoft 365 Blue and Black Dark Mode.

.DESCRIPTION
    Hosts TestForm.KryptonCountryChooserDemo and writes PrintWindow PNGs under Documents/PR.
    The standalone world map is on the form, so the still shows flags, filters, and the map.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-CountryChooserScreenshot.ps1
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net10.0-windows',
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

Register-UnitTestAssemblyResolver -BinDir $bin
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Themes.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.Utilities.dll'))
$testFormPath = Join-Path $bin 'TestForm.dll'
if (-not (Test-Path -LiteralPath $testFormPath)) {
    $testFormPath = Join-Path $bin 'TestForm.exe'
}
$testForm = [System.Reflection.Assembly]::LoadFrom($testFormPath)
[System.Windows.Forms.Application]::EnableVisualStyles()

$formType = $testForm.GetType('TestForm.KryptonCountryChooserDemo')
if (-not $formType) {
    throw 'Type TestForm.KryptonCountryChooserDemo was not found.'
}

$themes = @(
    @{ Mode = 'Microsoft365Blue'; File = '4726-country-chooser-light.png' },
    @{ Mode = 'Microsoft365BlackDarkMode'; File = '4726-country-chooser-dark.png' }
)

$manager = New-Object Krypton.Toolkit.KryptonManager
foreach ($theme in $themes) {
    $mode = [Enum]::Parse([Krypton.Toolkit.PaletteMode], $theme.Mode)
    $manager.GlobalPaletteMode = $mode
    $form = [System.Activator]::CreateInstance($formType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.TopMost = $true
    $form.Show()
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    for ($i = 0; $i -lt 20; $i++) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 50
    }

    $path = Join-Path $OutputDirectory $theme.File
    Save-UnitTestWindowPng -Form $form -Path $path
    $form.Close()
    $form.Dispose()
}

Write-Host "Wrote country chooser screenshots to $OutputDirectory"
