<#
.SYNOPSIS
    Opens Bug5022DesignerDropdownDemo and captures light and dark PNGs.

.DESCRIPTION
    Loads TestForm assemblies in-process (STA), shows the issue #5022 demo in
    Microsoft365Blue and Microsoft365BlackDarkMode, and writes PrintWindow captures
    under Documents/PR.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-Bug5022DropdownScreenshot.ps1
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
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Themes.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'TestForm.exe'))

[System.Windows.Forms.Application]::EnableVisualStyles()
$formType = $asm.GetType('TestForm.Bug5022DesignerDropdownDemo')
if (-not $formType) {
    throw 'Type TestForm.Bug5022DesignerDropdownDemo was not found in TestForm.exe.'
}

$toolkitAsm = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
$managerType = $toolkitAsm.GetType('Krypton.Toolkit.KryptonManager')
$paletteModeType = $toolkitAsm.GetType('Krypton.Toolkit.PaletteMode')
$manager = [System.Activator]::CreateInstance($managerType)
$modes = @(
    @{ Name = 'light'; Mode = [enum]::Parse($paletteModeType, 'Microsoft365Blue') },
    @{ Name = 'dark'; Mode = [enum]::Parse($paletteModeType, 'Microsoft365BlackDarkMode') }
)

foreach ($entry in $modes) {
    $managerType.GetProperty('GlobalPaletteMode').SetValue($manager, $entry.Mode)
    $form = [System.Activator]::CreateInstance($formType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.TopMost = $true
    $form.Show()
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 400

    $outputPath = Join-Path $prDir ("5022-designer-dropdowns-{0}.png" -f $entry.Name)
    Save-UnitTestWindowPng -Form $form -Path $outputPath -SettleMs 200

    $form.Close()
    $form.Dispose()
}
