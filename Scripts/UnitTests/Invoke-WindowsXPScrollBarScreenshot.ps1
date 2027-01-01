# UnitTest-CI: exclude
<#
.SYNOPSIS
    Captures Windows XP scrollbar screenshots for PR drafts.
.DESCRIPTION
    Loads Debug TestForm and hosts WindowsXPScrollBarDemo for the seven XP Extra
    themes plus Microsoft 365 Blue and Microsoft 365 Black Dark Mode regression shots.
    Saves PrintWindow PNGs under Documents/PR/.
.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-WindowsXPScrollBarScreenshot.ps1
#>
#Requires -Version 5.1
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net472',
    [string]$BinDir
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')
$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration $Configuration -TargetFramework $TargetFramework -BinDir $BinDir
Register-UnitTestAssemblyResolver -BinDir $bin
Initialize-UnitTestNativeInput

foreach ($name in @('Krypton.Shared.dll', 'Krypton.Resources.dll', 'Krypton.Toolkit.dll', 'Krypton.Themes.dll')) {
    $path = Join-Path $bin $name
    if (-not (Test-Path -LiteralPath $path)) {
        throw "Missing $path - build Krypton.Themes Debug $TargetFramework first."
    }
    [void][Reflection.Assembly]::LoadFrom($path)
}

$outDir = Join-Path $repoRoot 'Documents\PR'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

$testFormPath = Join-Path $bin 'TestForm.exe'
if (-not (Test-Path -LiteralPath $testFormPath)) {
    throw "Missing $testFormPath - build TestForm Debug $TargetFramework first."
}

[void][Reflection.Assembly]::LoadFrom($testFormPath)
$demoType = [Type]::GetType('TestForm.WindowsXPScrollBarDemo, TestForm', $true)
$comboField = $demoType.GetField('cmbTheme', [Reflection.BindingFlags]'Instance, NonPublic')
if ($null -eq $comboField) {
    throw 'WindowsXPScrollBarDemo.cmbTheme was not found.'
}

$modes = @(
    @{ File = '4982-windows-xp-scrollbars-luna-blue.png'; Index = 0 },
    @{ File = '4982-windows-xp-scrollbars-luna-olive.png'; Index = 1 },
    @{ File = '4982-windows-xp-scrollbars-luna-silver.png'; Index = 2 },
    @{ File = '4982-windows-xp-scrollbars-royale.png'; Index = 3 },
    @{ File = '4982-windows-xp-scrollbars-royale-noir.png'; Index = 4 },
    @{ File = '4982-windows-xp-scrollbars-zune.png'; Index = 5 },
    @{ File = '4982-windows-xp-scrollbars-embedded.png'; Index = 6 },
    @{ File = '4982-windows-xp-scrollbars-microsoft365-blue.png'; Index = 7 },
    @{ File = '4982-windows-xp-scrollbars-microsoft365-black-dark.png'; Index = 8 }
)

[System.Windows.Forms.Application]::EnableVisualStyles()

foreach ($entry in $modes) {
    $form = [Activator]::CreateInstance($demoType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point(80, 80)
    $form.TopMost = $true
    $form.Show()
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 300

    $combo = $comboField.GetValue($form)
    $combo.SelectedIndex = $entry.Index
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 250

    $out = Join-Path $outDir $entry.File
    Save-UnitTestWindowPng -Form $form -Path $out
    Write-Host "Saved $out"

    $form.Close()
    $form.Dispose()
}
