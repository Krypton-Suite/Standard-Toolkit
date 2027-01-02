<#
.SYNOPSIS
    Hosts LibraryTranslationCatalogsDemo and captures light / dark PNGs for issue #4996.

.DESCRIPTION
    Loads TestForm in-process (STA), sets Microsoft 365 Blue and Microsoft 365 Black Dark Mode,
    and writes Documents/PR/4996-library-translation-catalogs-default-light.png and
    Documents/PR/4996-library-translation-catalogs-default-dark.png (or -OutputDir).

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-LibraryTranslationCatalogsScreenshot.ps1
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
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Themes.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Translations.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Docking.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Workspace.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Navigator.dll'))
$testFormPath = Join-Path $bin 'TestForm.exe'
$asm = [System.Reflection.Assembly]::LoadFrom($testFormPath)

[System.Windows.Forms.Application]::EnableVisualStyles()
$formType = $asm.GetType('TestForm.LibraryTranslationCatalogsDemo')
if (-not $formType) {
    throw 'Type TestForm.LibraryTranslationCatalogsDemo was not found in TestForm.exe.'
}

$manager = New-Object Krypton.Toolkit.KryptonManager
$modes = @(
    @{ Name = 'Microsoft365Blue'; Suffix = 'light' },
    @{ Name = 'Microsoft365BlackDarkMode'; Suffix = 'dark' }
)

foreach ($mode in $modes) {
    $manager.GlobalPaletteMode = [Enum]::Parse([Krypton.Toolkit.PaletteMode], $mode.Name)
    $form = [System.Activator]::CreateInstance($formType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.TopMost = $true
    $form.Show()
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    for ($i = 0; $i -lt 8; $i++) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 50
    }

    $path = Join-Path $OutputDir ("4996-library-translation-catalogs-default-{0}.png" -f $mode.Suffix)
    Save-UnitTestWindowPng -Form $form -Path $path -SettleMs 400
    $form.Close()
    $form.Dispose()
    Write-Output $path
}
