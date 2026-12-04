<#
.SYNOPSIS
    Captures KryptonThemeCollectionEditor in the light and dark baseline themes.

.DESCRIPTION
    Hosts TestForm.ThemeCollectionEditorDemo, opens the sample version 2 archive
    inside the Office folder, and writes PrintWindow PNGs of the collection editor.
    Local PR assets; do not commit.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-ThemeCollectionEditorScreenshot.ps1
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
    @{ Mode = 'Microsoft365Blue'; File = 'ktheme-collection-editor-folder-light.png' },
    @{ Mode = 'Microsoft365BlackDarkMode'; File = 'ktheme-collection-editor-folder-dark.png' }
)

Register-UnitTestAssemblyResolver -BinDir $bin
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput
Initialize-UnitTestCaptureNative
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Themes.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.Utilities.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'TestForm.exe'))
[System.Windows.Forms.Application]::EnableVisualStyles()

$formType = $asm.GetType('TestForm.ThemeCollectionEditorDemo')
if (-not $formType) {
    throw 'Type TestForm.ThemeCollectionEditorDemo was not found in TestForm.exe.'
}

$paletteType = [Krypton.Toolkit.PaletteMode]
$manager = New-Object Krypton.Toolkit.KryptonManager
foreach ($theme in $themes) {
    $mode = [Enum]::Parse($paletteType, $theme.Mode)
    $manager.GlobalPaletteMode = $mode
    $form = [System.Activator]::CreateInstance($formType)
    $manager.GlobalPaletteMode = $mode
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 40, 40
    $form.Show()
    $form.OpenSampleEditor()
    $editor = $null
    foreach ($open in [System.Windows.Forms.Application]::OpenForms) {
        if ($open.GetType().FullName -eq 'Krypton.Toolkit.Utilities.VisualKryptonThemeCollectionEditorForm') {
            $editor = $open
        }
    }

    if (-not $editor) {
        throw 'KryptonThemeCollectionEditor did not open.'
    }

    $flags = [System.Reflection.BindingFlags]::Instance -bor [System.Reflection.BindingFlags]::NonPublic
    $showFolder = $editor.GetType().GetMethod('ShowFolder', $flags)
    if (-not $showFolder) {
        throw 'ShowFolder was not found on the collection editor.'
    }

    [void]$showFolder.Invoke($editor, @('Office'))
    $editor.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $editor.Location = New-Object System.Drawing.Point 80, 80
    $editor.TopMost = $true
    $editor.Activate()
    $editor.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($editor.Handle)
    for ($i = 0; $i -lt 12; $i++) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 40
    }

    $path = Join-Path $OutputDirectory $theme.File
    Save-UnitTestWindowPng -Form $editor -Path $path
    Write-Output $path
    $editor.Close()
    $form.Close()
    $editor.Dispose()
    $form.Dispose()
    [System.Windows.Forms.Application]::DoEvents()
}
