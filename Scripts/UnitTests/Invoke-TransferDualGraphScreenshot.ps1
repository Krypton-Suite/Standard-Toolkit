<#
.SYNOPSIS
    Hosts TransferProgressPanelDemo and captures transfer-graph stills.

.DESCRIPTION
    Loads the Debug TestForm build in-process (STA), seeds speed/progress samples,
    and writes Documents/PR stills via PrintWindow. Local PR assets only; do not commit them.

    Default captures keep the #4669 DualSeries Microsoft 365 Blue / Black Dark Mode pair
    and also write #4985 shots for Microsoft 365 Black, SideBySide, empty, unknown total,
    and a runtime palette switch. #4987 adds 0/25/50/75/99/100 percent SideBySide and
    DualSeries stills in Microsoft 365 Blue and Black Dark Mode.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-TransferDualGraphScreenshot.ps1
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net472',
    [string]$BinDir,
    [string]$OutputDirectory,
    [switch]$PercentOnly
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
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.Utilities.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Graphs.dll'))
$themesPath = Join-Path $bin 'Krypton.Themes.dll'
if (Test-Path -LiteralPath $themesPath) {
    [void][System.Reflection.Assembly]::LoadFrom($themesPath)
}

$testFormPath = Join-Path $bin 'TestForm.dll'
if (-not (Test-Path -LiteralPath $testFormPath)) {
    $testFormPath = Join-Path $bin 'TestForm.exe'
}

$asm = [System.Reflection.Assembly]::LoadFrom($testFormPath)
[System.Windows.Forms.Application]::EnableVisualStyles()
$formType = $asm.GetType('TestForm.TransferProgressPanelDemo')
if (-not $formType) {
    throw 'Type TestForm.TransferProgressPanelDemo was not found.'
}

$paletteType = [Krypton.Toolkit.PaletteMode]
$layoutType = [Krypton.Graphs.TransferProgressChartLayout]
$manager = New-Object Krypton.Toolkit.KryptonManager
$flags = [System.Reflection.BindingFlags]'Instance,NonPublic'
[void][Krypton.Toolkit.KryptonThemeCatalog]::DiscoverThemes()

function Get-DemoPanel {
    param($Form, $FormType)
    return $FormType.GetField('transferProgressPanel', $flags).GetValue($Form)
}

function Set-DemoLayout {
    param($Form, $FormType, [string]$LayoutName)

    $panel = Get-DemoPanel -Form $Form -FormType $FormType
    $layoutCombo = $FormType.GetField('kcmbLayout', $flags).GetValue($Form)
    $layout = [Enum]::Parse($layoutType, $LayoutName)
    $panel.ChartLayout = $layout
    if ($null -ne $layoutCombo) {
        $layoutCombo.SelectedItem = $layout
    }
}

function Update-DemoStatus {
    param($Form, $FormType, $Panel, [long]$Received, [string]$TotalText)

    $status = $FormType.GetField('kwlblStatus', $flags).GetValue($Form)
    if ($null -ne $status) {
        $status.Text = ("Received {0:N0} of {1} bytes. Layout={2}; Mode={3}; ShowProgress={4}; Status={5}; Theme={6}." -f `
            $Received, $TotalText, $Panel.ChartLayout, $Panel.ProgressSampleMode, $Panel.ShowProgressGraph, $Panel.Status, [Krypton.Toolkit.KryptonManager]::CurrentGlobalPaletteMode)
    }
}

function Seed-Samples {
    param(
        $Form,
        $FormType,
        [switch]$UnknownTotal,
        [switch]$Empty
    )

    $panel = Get-DemoPanel -Form $Form -FormType $FormType
    $unknown = $FormType.GetField('chkUnknownTotal', $flags).GetValue($Form)
    $panel.ShowProgressGraph = $true
    $panel.Clear()
    $panel.Resume()

    if ($null -ne $unknown) {
        $unknown.Checked = [bool]$UnknownTotal
    }

    if ($Empty) {
        Update-DemoStatus -Form $Form -FormType $FormType -Panel $panel -Received 0 -TotalText $(if ($UnknownTotal) { 'unknown' } else { '10,000,000' })
        [System.Windows.Forms.Application]::DoEvents()
        return
    }

    [long]$received = 0
    [long]$total = 10000000
    $rand = New-Object System.Random 42
    for ($i = 0; $i -lt 40; $i++) {
        $delta = 180000 + $rand.Next(0, 80000)
        $received += $delta
        if (-not $UnknownTotal -and $received -gt $total) { $received = $total }
        if ($UnknownTotal) {
            $panel.SetProgress($received, $null)
        }
        else {
            $panel.SetProgress($received, $total)
        }
        $panel.AddSample([double]($delta / 0.28))
    }

    $totalText = if ($UnknownTotal) { 'unknown' } else { '{0:N0}' -f $total }
    Update-DemoStatus -Form $Form -FormType $FormType -Panel $panel -Received $received -TotalText $totalText
    [System.Windows.Forms.Application]::DoEvents()
}

function Seed-Percent {
    param(
        $Form,
        $FormType,
        [int]$Percent
    )

    $panel = Get-DemoPanel -Form $Form -FormType $FormType
    $unknown = $FormType.GetField('chkUnknownTotal', $flags).GetValue($Form)
    $panel.ShowProgressGraph = $true
    $panel.Clear()
    $panel.Resume()

    if ($null -ne $unknown) {
        $unknown.Checked = $false
    }

    [long]$total = 10000000
    [long]$target = [long][Math]::Round($total * ($Percent / 100.0))
    $steps = 40
    $rand = New-Object System.Random 42
    for ($i = 1; $i -le $steps; $i++) {
        [long]$received = [long][Math]::Round($target * ($i / [double]$steps))
        $delta = 180000 + $rand.Next(0, 80000)
        $panel.SetProgress($received, $total)
        $panel.AddSample([double]($delta / 0.28))
    }

    Update-DemoStatus -Form $Form -FormType $FormType -Panel $panel -Received $target -TotalText ('{0:N0}' -f $total)
    [System.Windows.Forms.Application]::DoEvents()
}

function Show-DemoForm {
    param($Form)

    $Form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $Form.Location = New-Object System.Drawing.Point 60, 60
    $Form.TopMost = $true
    $Form.Show()
    $Form.Activate()
    $Form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($Form.Handle)
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 350
}

function Capture-Theme {
    param(
        [string]$ModeName,
        [string]$FileName,
        [string]$LayoutName = 'DualSeries',
        [switch]$UnknownTotal,
        [switch]$Empty,
        [int]$Percent = -1,
        [ValidateSet('Normal', 'Paused', 'Cancelled', 'Error')]
        [string]$StatusName = 'Normal'
    )

    $mode = [Enum]::Parse($paletteType, $ModeName)
    $manager.GlobalPaletteMode = $mode
    $form = [System.Activator]::CreateInstance($formType)
    try {
        Show-DemoForm -Form $form
        Set-DemoLayout -Form $form -FormType $formType -LayoutName $LayoutName
        if ($Percent -ge 0) {
            Seed-Percent -Form $form -FormType $formType -Percent $Percent
        }
        else {
            Seed-Samples -Form $form -FormType $formType -UnknownTotal:$UnknownTotal -Empty:$Empty
        }
        $panel = Get-DemoPanel -Form $form -FormType $formType
        switch ($StatusName) {
            'Paused' { $panel.Pause() }
            'Cancelled' { $panel.Cancel() }
            'Error' { $panel.SetError() }
        }
        if ($Percent -lt 0) {
            Update-DemoStatus -Form $form -FormType $formType -Panel $panel -Received 8557433 -TotalText '10,000,000'
        }
        Start-Sleep -Milliseconds 250
        $path = Join-Path $OutputDirectory $FileName
        Save-UnitTestWindowPng -Form $form -Path $path -SettleMs 200
        Write-Host "Wrote $path"
    }
    finally {
        $form.Close()
        $form.Dispose()
    }
}

function Capture-RuntimeSwitch {
    $manager.GlobalPaletteMode = [Enum]::Parse($paletteType, 'Microsoft365Blue')
    $form = [System.Activator]::CreateInstance($formType)
    try {
        Show-DemoForm -Form $form
        Set-DemoLayout -Form $form -FormType $formType -LayoutName 'SideBySide'
        Seed-Samples -Form $form -FormType $formType
        Start-Sleep -Milliseconds 250
        $lightPath = Join-Path $OutputDirectory '4985-transfer-graph-switch-light.png'
        Save-UnitTestWindowPng -Form $form -Path $lightPath -SettleMs 200
        Write-Host "Wrote $lightPath"

        $manager.GlobalPaletteMode = [Enum]::Parse($paletteType, 'Microsoft365BlackDarkMode')
        $themeCombo = $formType.GetField('kcmbTheme', $flags).GetValue($form)
        if ($null -ne $themeCombo) {
            $themeCombo.SelectedItem = 'Microsoft 365 - Black (Dark Mode)'
        }
        $panel = Get-DemoPanel -Form $form -FormType $formType
        Update-DemoStatus -Form $form -FormType $formType -Panel $panel -Received 8557433 -TotalText '10,000,000'
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 250
        $darkPath = Join-Path $OutputDirectory '4985-transfer-graph-switch-dark.png'
        Save-UnitTestWindowPng -Form $form -Path $darkPath -SettleMs 200
        Write-Host "Wrote $darkPath"
    }
    finally {
        $form.Close()
        $form.Dispose()
    }
}

if (-not (Test-Path -LiteralPath $OutputDirectory)) {
    New-Item -ItemType Directory -Path $OutputDirectory | Out-Null
}

if (-not $PercentOnly) {
    Capture-Theme -ModeName 'Microsoft365Blue' -FileName '4669-transfer-dual-graph-default-light.png'
    Capture-Theme -ModeName 'Microsoft365BlackDarkMode' -FileName '4669-transfer-dual-graph-default-dark.png'
    Capture-Theme -ModeName 'Microsoft365Blue' -FileName '4985-transfer-graph-dual-light.png'
    Capture-Theme -ModeName 'Microsoft365BlackDarkMode' -FileName '4985-transfer-graph-dual-dark.png'
    Capture-Theme -ModeName 'Microsoft365Black' -FileName '4985-transfer-graph-dual-black.png'
    Capture-Theme -ModeName 'Microsoft365Blue' -FileName '4985-transfer-graph-side-light.png' -LayoutName 'SideBySide'
    Capture-Theme -ModeName 'Microsoft365BlackDarkMode' -FileName '4985-transfer-graph-side-dark.png' -LayoutName 'SideBySide'
    Capture-Theme -ModeName 'Microsoft365Black' -FileName '4985-transfer-graph-side-black.png' -LayoutName 'SideBySide'
    Capture-Theme -ModeName 'Microsoft365BlackDarkMode' -FileName '4985-transfer-graph-empty-dark.png' -Empty
    Capture-Theme -ModeName 'Microsoft365BlackDarkMode' -FileName '4985-transfer-graph-unknown-dark.png' -UnknownTotal
    Capture-RuntimeSwitch
    Capture-Theme -ModeName 'Microsoft365Blue' -FileName '4985-transfer-graph-paused-light.png' -StatusName 'Paused'
    Capture-Theme -ModeName 'Microsoft365BlackDarkMode' -FileName '4985-transfer-graph-paused-dark.png' -StatusName 'Paused'
    Capture-Theme -ModeName 'Microsoft365Blue' -FileName '4985-transfer-graph-cancelled-light.png' -StatusName 'Cancelled'
    Capture-Theme -ModeName 'Microsoft365BlackDarkMode' -FileName '4985-transfer-graph-cancelled-dark.png' -StatusName 'Cancelled'
    Capture-Theme -ModeName 'Microsoft365Blue' -FileName '4985-transfer-graph-error-light.png' -StatusName 'Error'
    Capture-Theme -ModeName 'Microsoft365BlackDarkMode' -FileName '4985-transfer-graph-error-dark.png' -StatusName 'Error'
}

foreach ($percent in 0, 25, 50, 75, 99, 100) {
    foreach ($layout in 'SideBySide', 'DualSeries') {
        $layoutTag = if ($layout -eq 'SideBySide') { 'side' } else { 'dual' }
        Capture-Theme -ModeName 'Microsoft365Blue' -FileName ("4987-transfer-graph-{0}-p{1}-light.png" -f $layoutTag, $percent) -LayoutName $layout -Percent $percent
        Capture-Theme -ModeName 'Microsoft365BlackDarkMode' -FileName ("4987-transfer-graph-{0}-p{1}-dark.png" -f $layoutTag, $percent) -LayoutName $layout -Percent $percent
    }
}

Write-Host 'Transfer graph screenshots complete.'
