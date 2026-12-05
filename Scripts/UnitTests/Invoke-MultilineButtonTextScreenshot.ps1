<#
.SYNOPSIS
    Hosts the rounded-button centering demo and writes light/dark PNGs for issue #4767.

.DESCRIPTION
    Loads TestForm in-process (STA) and shows Bug3381KryptonButtonRoundedTextCenteringDemo,
    including the Hours / Work Forms pairs at rounding 0, 10, and 15, under Microsoft 365 Blue
    and Microsoft 365 Black Dark Mode.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-MultilineButtonTextScreenshot.ps1
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net472',
    [string]$BinDir,
    [string]$OutputDir
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')

$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration $Configuration -TargetFramework $TargetFramework -BinDir $BinDir
if (-not $OutputDir) {
    $OutputDir = Join-Path $repoRoot 'Documents\PR'
}
if (-not (Test-Path -LiteralPath $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir | Out-Null
}

Register-UnitTestAssemblyResolver -BinDir $bin
Initialize-UnitTestNativeInput
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Shared.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
$themesDll = Join-Path $bin 'Krypton.Themes.dll'
if (Test-Path -LiteralPath $themesDll) {
    [void][System.Reflection.Assembly]::LoadFrom($themesDll)
}
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.Utilities.dll'))
$testFormPath = Join-Path $bin 'TestForm.dll'
if (-not (Test-Path -LiteralPath $testFormPath)) {
    $testFormPath = Join-Path $bin 'TestForm.exe'
}
if (-not (Test-Path -LiteralPath $testFormPath)) {
    throw "TestForm was not found in $bin."
}
$asm = [System.Reflection.Assembly]::LoadFrom($testFormPath)

[System.Windows.Forms.Application]::EnableVisualStyles()
$formType = $asm.GetType('TestForm.Bug3381KryptonButtonRoundedTextCenteringDemo')
if (-not $formType) {
    throw 'Type TestForm.Bug3381KryptonButtonRoundedTextCenteringDemo was not found in TestForm.'
}

$shots = @(
    @{ Mode = [Krypton.Toolkit.PaletteMode]::Microsoft365Blue; Name = '4767-multiline-button-rounding-light.png' }
    @{ Mode = [Krypton.Toolkit.PaletteMode]::Microsoft365BlackDarkMode; Name = '4767-multiline-button-rounding-dark.png' }
)

$mgr = New-Object Krypton.Toolkit.KryptonManager
foreach ($shot in $shots) {
    $mgr.GlobalPaletteMode = $shot.Mode
    [System.Windows.Forms.Application]::DoEvents()

    $form = [Activator]::CreateInstance($formType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 40
    # Keep the multi-line row and the live controls inside the client. A short
    # window clips the new #4767 row against the percent-sized live section.
    $form.ClientSize = New-Object System.Drawing.Size 980, 1100
    $form.Show()
    $form.TopMost = $true
    $form.Activate()
    $form.BringToFront()
    if ($form.Handle -ne [IntPtr]::Zero) {
        [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    }
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 500
    [System.Windows.Forms.Application]::DoEvents()

    $path = Join-Path $OutputDir $shot.Name
    # PrintWindow of this KryptonForm returns the unpainted DWM surface (title bar
    # plus a flat client). DrawToBitmap paints the control tree that is on screen.
    $bitmap = New-Object System.Drawing.Bitmap $form.ClientSize.Width, $form.ClientSize.Height
    try {
        $form.DrawToBitmap($bitmap, (New-Object System.Drawing.Rectangle 0, 0, $bitmap.Width, $bitmap.Height))
        $bitmap.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    }
    finally {
        $bitmap.Dispose()
    }
    Write-Host "Wrote $path (mode=$($shot.Mode))"
    $form.Close()
    $form.Dispose()
}

Write-Host 'Done.'
