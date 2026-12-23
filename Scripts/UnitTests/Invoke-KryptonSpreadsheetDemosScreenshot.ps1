<#
.SYNOPSIS
    Captures the Standard-Toolkit-Demos spreadsheet example in light and dark themes.

.DESCRIPTION
    Hosts KryptonSpreadsheetExample.Form1 and writes PrintWindow PNGs into the example project folder.

    # UnitTest-CI: exclude

.EXAMPLE
    pwsh -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-KryptonSpreadsheetDemosScreenshot.ps1
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net10.0-windows'
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')

$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration $Configuration -TargetFramework $TargetFramework
$demosRoot = Join-Path (Split-Path $repoRoot -Parent) 'Standard-Toolkit-Demos'
$exampleDir = Join-Path $demosRoot 'Binaries\Krypton Demos\Debug\net10.0-windows'
$outDir = Join-Path $demosRoot 'Source\Krypton Toolkit Utilities Examples\KryptonSpreadsheet Example'

Register-UnitTestAssemblyResolver -BinDir $bin
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Themes.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.Utilities.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $exampleDir 'Krypton Spreadsheet Example.dll'))
$formType = $asm.GetType('KryptonSpreadsheetExample.Form1')
if (-not $formType) {
    throw 'Type KryptonSpreadsheetExample.Form1 was not found.'
}

[System.Windows.Forms.Application]::EnableVisualStyles()
$manager = New-Object Krypton.Toolkit.KryptonManager
$themes = @(
    @{ Mode = 'Microsoft365Blue'; File = 'example-light.png' },
    @{ Mode = 'Microsoft365BlackDarkMode'; File = 'example-dark.png' }
)

foreach ($theme in $themes) {
    $manager.GlobalPaletteMode = [Enum]::Parse([Krypton.Toolkit.PaletteMode], $theme.Mode)
    $form = [System.Activator]::CreateInstance($formType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.TopMost = $true
    $form.Show()
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    for ($i = 0; $i -lt 30; $i++) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 50
    }

    Save-UnitTestWindowPng -Form $form -Path (Join-Path $outDir $theme.File)
    $form.Close()
    $form.Dispose()
}

$manager.Dispose()
Write-Host "Wrote Demos gallery images to $outDir"
