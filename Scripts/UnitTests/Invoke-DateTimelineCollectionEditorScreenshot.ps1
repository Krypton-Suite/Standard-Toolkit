# UnitTest-CI: exclude
#Requires -Version 5.1
<#
.SYNOPSIS
    Opens the date-timeline item collection editor and captures light and dark PNGs.

.DESCRIPTION
    Hosts Bug4746DateTimelineCollectionEditorDemo under Microsoft 365 Blue and
    Microsoft 365 Black Dark Mode. While the editor is open, captures the dialog
    with Save-UnitTestWindowPng and then closes it.

    Writes Documents/PR/4746-date-timeline-item-editor-light.png and
    Documents/PR/4746-date-timeline-item-editor-dark.png.

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-DateTimelineCollectionEditorScreenshot.ps1
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net472',
    [string]$BinDir,
    [string]$OutDir
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')

$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration $Configuration -TargetFramework $TargetFramework -BinDir $BinDir
if (-not $OutDir) {
    $OutDir = Join-Path $repoRoot 'Documents\PR'
}
if (-not (Test-Path -LiteralPath $OutDir)) {
    New-Item -ItemType Directory -Path $OutDir | Out-Null
}

Register-UnitTestAssemblyResolver -BinDir $bin
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput

[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Shared.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
$themesPath = Join-Path $bin 'Krypton.Themes.dll'
if (Test-Path -LiteralPath $themesPath) {
    [void][System.Reflection.Assembly]::LoadFrom($themesPath)
}
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Charting.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'TestForm.exe'))
[void][Krypton.Toolkit.KryptonThemeCatalog]::DiscoverThemes()

[System.Windows.Forms.Application]::EnableVisualStyles()
[System.Windows.Forms.Application]::SetCompatibleTextRenderingDefault($false)

$manager = New-Object Krypton.Toolkit.KryptonManager
$modes = @(
    @{ Name = 'light'; Mode = [Krypton.Toolkit.PaletteMode]::Microsoft365Blue },
    @{ Name = 'dark'; Mode = [Krypton.Toolkit.PaletteMode]::Microsoft365BlackDarkMode }
)

foreach ($entry in $modes) {
    $manager.GlobalPaletteMode = $entry.Mode
    $form = New-Object TestForm.Bug4746DateTimelineCollectionEditorDemo
    try {
        $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
        $form.Location = New-Object System.Drawing.Point 80, 80
        $form.TopMost = $true
        $form.Show()
        $form.Activate()
        $form.BringToFront()
        [void][UnitTestNative]::SetForegroundWindow($form.Handle)
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 300

        $script:shotPath = Join-Path $OutDir ("4746-date-timeline-item-editor-{0}.png" -f $entry.Name)
        $script:captured = $false
        $script:dialogTicks = 0
        $timer = New-Object System.Windows.Forms.Timer
        $timer.Interval = 300
        $timer.Add_Tick({
            $script:dialogTicks++
            foreach ($open in [System.Windows.Forms.Application]::OpenForms) {
                if ($open.GetType().Name -ne 'VisualStandardCollectionForm') {
                    continue
                }

                if ($open.ClientSize.Width -lt 400 -and $script:dialogTicks -lt 15) {
                    return
                }

                $timer.Stop()
                $open.TopMost = $true
                $open.Activate()
                $open.BringToFront()
                [void][UnitTestNative]::SetForegroundWindow($open.Handle)
                [System.Windows.Forms.Application]::DoEvents()
                Save-UnitTestWindowPng -Form $open -Path $script:shotPath -SettleMs 300
                $script:captured = $true
                $open.DialogResult = [System.Windows.Forms.DialogResult]::Cancel
                $open.Close()
                return
            }

            if ($script:dialogTicks -gt 40) {
                $timer.Stop()
            }
        })
        $timer.Start()
        $form.OpenCollectionEditor()
        $timer.Stop()
        $timer.Dispose()
        if (-not $script:captured) {
            throw "The date-timeline item editor did not appear for $($entry.Name)."
        }

        Write-Output "Wrote $($script:shotPath)"
    }
    finally {
        if ($form -ne $null) {
            $form.Dispose()
        }
    }
}

$manager.Dispose()
