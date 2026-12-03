<#
.SYNOPSIS
    Hosts AcrylicMicaCompositionDemo and writes light and dark PrintWindow PNGs.

.DESCRIPTION
    Loads the Debug TestForm build in-process (STA). Applies Microsoft365Blue and
    Microsoft365BlackDarkMode before the form is created. The demo selects Mica when
    this OS supports it. Writes Documents/PR/4721-acrylic-mica-mica-light.png and
    4721-acrylic-mica-mica-dark.png via Save-UnitTestWindowPng.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-AcrylicMicaScreenshot.ps1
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

Register-UnitTestAssemblyResolver -BinDir $bin
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Themes.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'TestForm.exe'))
[System.Windows.Forms.Application]::EnableVisualStyles()

$formType = $asm.GetType('TestForm.AcrylicMicaCompositionDemo')
if (-not $formType) {
    throw 'Type TestForm.AcrylicMicaCompositionDemo was not found in TestForm.exe.'
}

$shots = @(
    @{ Mode = 'Microsoft365Blue'; File = '4721-acrylic-mica-mica-light.png' },
    @{ Mode = 'Microsoft365BlackDarkMode'; File = '4721-acrylic-mica-mica-dark.png' }
)

$manager = New-Object Krypton.Toolkit.KryptonManager
foreach ($shot in $shots) {
    $mode = [Enum]::Parse([Krypton.Toolkit.PaletteMode], $shot.Mode)
    $manager.GlobalPaletteMode = $mode
    $form = [System.Activator]::CreateInstance($formType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.TopMost = $true
    $form.Show()
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 700
    [System.Windows.Forms.Application]::DoEvents()

    $path = Join-Path $OutputDirectory $shot.File
    Save-UnitTestWindowPng -Form $form -Path $path -SettleMs 300
    Write-Output "Wrote $path"
    Write-Output ([Krypton.Toolkit.KryptonWindowComposition]::Describe($form))
    $form.Close()
    $form.Dispose()
}

$manager.Dispose()
