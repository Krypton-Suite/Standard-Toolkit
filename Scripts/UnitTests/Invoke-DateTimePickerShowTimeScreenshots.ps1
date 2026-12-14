<#
.SYNOPSIS
    Captures the optional date-and-time picker demo in a light and a dark theme.

.DESCRIPTION
    Hosts DateTimePickerShowTimeDemo in-process and writes PrintWindow PNGs of the
    closed form and of the open calendar-plus-time popup. When the Standard-Toolkit-Demos
    example has been built, also writes example-showtime-light.png and
    example-showtime-dark.png into that example folder.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-DateTimePickerShowTimeScreenshots.ps1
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

$formType = $asm.GetType('TestForm.DateTimePickerShowTimeDemo')
if (-not $formType) {
    throw 'Type TestForm.DateTimePickerShowTimeDemo was not found in TestForm.exe.'
}

function Wait-Paint {
    for ($i = 0; $i -lt 20; $i++) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 40
    }
}

function Get-ShowTimePicker([System.Windows.Forms.Control]$root) {
    $stack = New-Object System.Collections.Generic.Stack[System.Windows.Forms.Control]
    $stack.Push($root)
    while ($stack.Count -gt 0) {
        $current = $stack.Pop()
        if ($current -is [Krypton.Toolkit.KryptonDateTimePicker] -and $current.ShowTime -and -not $current.ShowUpDown) {
            return $current
        }

        foreach ($child in $current.Controls) {
            $stack.Push($child)
        }
    }

    return $null
}

function Get-VisualContextMenu($menu) {
    $flags = [System.Reflection.BindingFlags]'Instance, Public, NonPublic'
    $type = $menu.GetType()
    while ($null -ne $type) {
        $property = $type.GetProperty('VisualContextMenu', $flags)
        if ($null -ne $property) {
            return $property.GetValue($menu, $null)
        }

        $type = $type.BaseType
    }

    return $null
}

$themes = @(
    @{ Mode = 'Microsoft365Blue'; Suffix = 'light' },
    @{ Mode = 'Microsoft365BlackDarkMode'; Suffix = 'dark' }
)

$paletteType = [Krypton.Toolkit.PaletteMode]
$manager = New-Object Krypton.Toolkit.KryptonManager
$dropFlags = [System.Reflection.BindingFlags]'Instance, NonPublic'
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

    $closed = Join-Path $OutputDirectory ("4724-datetimepicker-show-time-closed-{0}.png" -f $theme.Suffix)
    Save-UnitTestWindowPng -Form $form -Path $closed
    Write-Output $closed

    $picker = Get-ShowTimePicker $form
    if (-not $picker) {
        throw 'The demo did not create a calendar KryptonDateTimePicker with ShowTime.'
    }

    $captured = New-Object System.Collections.Generic.List[object]
    $picker.add_DropDown({
            param($sender, $eventArgs)
            $captured.Add($eventArgs.KryptonContextMenu)
        }.GetNewClosure())
    $drop = $picker.GetType().GetMethod('OnDropDownClick', $dropFlags)
    [void]$drop.Invoke($picker, @($null, [System.EventArgs]::Empty))
    Wait-Paint
    if ($captured.Count -eq 0 -or $null -eq $captured[0]) {
        throw 'The date-time drop-down did not open.'
    }

    $openMenu = $captured[0]
    $popup = Get-VisualContextMenu $openMenu
    if ($null -eq $popup -or -not $popup.IsHandleCreated) {
        throw 'The date-time popup did not create a window.'
    }

    $open = Join-Path $OutputDirectory ("4724-datetimepicker-show-time-popup-{0}.png" -f $theme.Suffix)
    Save-UnitTestWindowPng -Handle $popup.Handle -Path $open
    Write-Output $open

    $openMenu.Close()
    $form.Close()
    $form.Dispose()
    [System.Windows.Forms.Application]::DoEvents()
}

$demosRoot = Join-Path (Split-Path $repoRoot -Parent) 'Standard-Toolkit-Demos'
$exampleDir = Join-Path $demosRoot 'Source\Krypton Toolkit Examples\KryptonDateTimePicker Examples'
$demoExe = Get-ChildItem -LiteralPath (Join-Path $demosRoot 'Binaries\Krypton Demos') -Filter 'Krypton DateTimePicker Examples.exe' -Recurse -ErrorAction SilentlyContinue |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1
if ($null -eq $demoExe) {
    Write-Output 'Demos example executable was not found; gallery images were not refreshed.'
    return
}

$demoAsm = [System.Reflection.Assembly]::LoadFrom($demoExe.FullName)
$demoType = $demoAsm.GetType('KryptonDateTimePickerExamples.Form1')
if (-not $demoType) {
    throw 'Type KryptonDateTimePickerExamples.Form1 was not found.'
}

function Set-OwnedPalette([System.Windows.Forms.Control]$root, $mode) {
    $property = $root.GetType().GetProperty('PaletteMode')
    if ($null -ne $property -and $property.CanWrite -and $property.PropertyType -eq [Krypton.Toolkit.PaletteMode]) {
        $property.SetValue($root, $mode, $null)
    }

    foreach ($child in @($root.Controls)) {
        Set-OwnedPalette $child $mode
    }
}

foreach ($theme in $themes) {
    $mode = [Enum]::Parse($paletteType, $theme.Mode)
    $manager.GlobalPaletteMode = $mode
    $form = [System.Activator]::CreateInstance($demoType)
    $manager.GlobalPaletteMode = $mode
    Set-OwnedPalette $form $mode
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 40, 40
    $form.TopMost = $true
    $form.Show()
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    Wait-Paint

    $path = Join-Path $exampleDir ("example-showtime-{0}.png" -f $theme.Suffix)
    Save-UnitTestWindowPng -Form $form -Path $path
    Write-Output $path

    $form.Close()
    $form.Dispose()
    [System.Windows.Forms.Application]::DoEvents()
}
