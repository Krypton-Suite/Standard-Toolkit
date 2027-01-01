<#
.SYNOPSIS
    Hosts KryptonDesignerEditorSelectionDemo and captures light and dark PNGs.

.DESCRIPTION
    Instantiates the #4876 TestForm demo in-process, switches Microsoft365Blue and
    Microsoft365BlackDarkMode, and writes Documents/PR stills with Save-UnitTestWindowPng.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-KryptonDesignerEditorSelectionScreenshot.ps1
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
$prDir = Join-Path $repoRoot 'Documents\PR'
if (-not (Test-Path -LiteralPath $prDir)) {
    New-Item -ItemType Directory -Path $prDir | Out-Null
}

Register-UnitTestAssemblyResolver -BinDir $bin
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.Utilities.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'TestForm.exe'))

[System.Windows.Forms.Application]::EnableVisualStyles()
$formType = $asm.GetType('TestForm.KryptonDesignerEditorSelectionDemo')
if (-not $formType) {
    throw 'Type TestForm.KryptonDesignerEditorSelectionDemo was not found in TestForm.exe.'
}

function Show-Demo([Krypton.Toolkit.PaletteMode]$mode) {
    $form = [System.Activator]::CreateInstance($formType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.Show()
    $manager = New-Object Krypton.Toolkit.KryptonManager
    $manager.GlobalPaletteMode = $mode
    $form.TopMost = $true
    $form.Activate()
    $form.BringToFront()
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 500
    return $form
}

$light = Show-Demo ([Krypton.Toolkit.PaletteMode]::Microsoft365Blue)
Save-UnitTestWindowPng -Form $light -Path (Join-Path $prDir '4876-krypton-native-editor-switch-default-light.png')
$light.Close()
$light.Dispose()

$dark = Show-Demo ([Krypton.Toolkit.PaletteMode]::Microsoft365BlackDarkMode)
Save-UnitTestWindowPng -Form $dark -Path (Join-Path $prDir '4876-krypton-native-editor-switch-default-dark.png')
$dark.Close()
$dark.Dispose()

Write-Host 'Wrote 4876 editor-selection screenshots.'
