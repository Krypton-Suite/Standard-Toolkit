<#
.SYNOPSIS
    Captures the date-range picker demo in a light and a dark theme.

.DESCRIPTION
    Hosts KryptonDateRangePickerDemo in-process, commits a short range, and writes
    PrintWindow PNGs of the form and of the open popup. Local PR assets only.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-DateRangePickerScreenshots.ps1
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
Initialize-UnitTestCaptureNative
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Themes.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'TestForm.exe'))
[System.Windows.Forms.Application]::EnableVisualStyles()

$formType = $asm.GetType('TestForm.KryptonDateRangePickerDemo')
if (-not $formType) {
    throw 'Type TestForm.KryptonDateRangePickerDemo was not found in TestForm.exe.'
}

function Get-DateRangePickers([System.Windows.Forms.Control]$root) {
    $found = New-Object System.Collections.Generic.List[Krypton.Toolkit.KryptonDateRangePicker]
    $stack = New-Object System.Collections.Generic.Stack[System.Windows.Forms.Control]
    $stack.Push($root)
    while ($stack.Count -gt 0) {
        $current = $stack.Pop()
        if ($current -is [Krypton.Toolkit.KryptonDateRangePicker]) {
            $found.Add($current)
        }

        foreach ($child in $current.Controls) {
            $stack.Push($child)
        }
    }

    return $found
}

function Wait-Paint {
    for ($i = 0; $i -lt 20; $i++) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 40
    }
}

$themes = @(
    @{ Mode = 'Microsoft365Blue'; Suffix = 'light' },
    @{ Mode = 'Microsoft365BlackDarkMode'; Suffix = 'dark' }
)

$paletteType = [Krypton.Toolkit.PaletteMode]
$manager = New-Object Krypton.Toolkit.KryptonManager
$flags = [System.Reflection.BindingFlags]'Instance, NonPublic'
foreach ($theme in $themes) {
    $mode = [Enum]::Parse($paletteType, $theme.Mode)
    $manager.GlobalPaletteMode = $mode
    $form = [System.Activator]::CreateInstance($formType)
    $manager.GlobalPaletteMode = $mode
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.TopMost = $true
    $form.Show()
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    Wait-Paint

    $pickers = @(Get-DateRangePickers $form)
    $picker = $pickers | Where-Object { -not $_.ShowTime -and $_.MinDate.Year -lt 2000 } | Select-Object -First 1
    if (-not $picker) {
        throw 'The demo did not create an unlimited date-only KryptonDateRangePicker.'
    }
    $today = [datetime]::Today
    $picker.Value = [Krypton.Toolkit.KryptonDateRange]::Create($today.AddDays(-6), $today, $false)
    Wait-Paint

    $closed = Join-Path $OutputDirectory ("4725-date-range-picker-closed-{0}.png" -f $theme.Suffix)
    Save-UnitTestWindowPng -Form $form -Path $closed
    Write-Output $closed

    $picker.ShowDropDown()
    Wait-Paint
    $popup = $picker.GetType().GetField('_popup', $flags).GetValue($picker)
    if (-not $popup -or -not $popup.IsHandleCreated) {
        throw 'The date-range popup did not open.'
    }

    $open = Join-Path $OutputDirectory ("4725-date-range-picker-popup-{0}.png" -f $theme.Suffix)
    Save-UnitTestWindowPng -Handle $popup.Handle -Path $open
    Write-Output $open

    $picker.CloseDropDown($false)
    $form.Close()
    $form.Dispose()
    [System.Windows.Forms.Application]::DoEvents()
}

$manager.Dispose()
