# UnitTest-CI: exclude
<#
.SYNOPSIS
    Paints magnified Windows XP Luna Blue scrollbar close-ups.
.DESCRIPTION
    DrawToBitmap of 17px and 19px Luna Blue bars, plus crops from the demo
    screenshot, scaled with nearest-neighbour so sprite geometry can be compared
    with official 17px XP chrome.
.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-WindowsXPScrollBarCloseup.ps1
#>
#Requires -Version 5.1
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net472',
    [string]$BinDir,
    [string]$OutputDir
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')
$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration $Configuration -TargetFramework $TargetFramework -BinDir $BinDir
Register-UnitTestAssemblyResolver -BinDir $bin

foreach ($name in @('Krypton.Shared.dll', 'Krypton.Resources.dll', 'Krypton.Toolkit.dll', 'Krypton.Themes.dll')) {
    $path = Join-Path $bin $name
    if (-not (Test-Path -LiteralPath $path)) {
        throw "Missing $path - build Krypton.Themes Debug $TargetFramework first."
    }
    [void][Reflection.Assembly]::LoadFrom($path)
}

if (-not $OutputDir) {
    $OutputDir = Join-Path $env:TEMP '4982-luna-closeups'
}
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

[System.Windows.Forms.Application]::EnableVisualStyles()
$mgr = New-Object Krypton.Toolkit.KryptonManager
$mgr.GlobalPaletteMode = [Krypton.Toolkit.PaletteMode]::WindowsXPLunaBlue

function Save-ScaledBitmap {
    param(
        [System.Drawing.Bitmap]$Source,
        [string]$Path,
        [int]$Scale
    )

    $dest = New-Object System.Drawing.Bitmap ($Source.Width * $Scale), ($Source.Height * $Scale)
    $graphics = [System.Drawing.Graphics]::FromImage($dest)
    $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
    $graphics.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
    $graphics.DrawImage($Source, 0, 0, $dest.Width, $dest.Height)
    $graphics.Dispose()
    $dest.Save($Path, [System.Drawing.Imaging.ImageFormat]::Png)
    $dest.Dispose()
}

function Write-RowSample {
    param(
        [System.Drawing.Bitmap]$Bitmap,
        [int]$Y
    )

    $parts = New-Object System.Collections.Generic.List[string]
    for ($x = 0; $x -lt $Bitmap.Width; $x++) {
        $c = $Bitmap.GetPixel($x, $Y)
        $parts.Add(('{0},{1},{2}' -f $c.R, $c.G, $c.B))
    }
    Write-Host ('  y={0}: {1}' -f $Y, ($parts -join ' '))
}

foreach ($size in 17, 19) {
    $vertical = New-Object Krypton.Toolkit.KryptonVScrollBar
    $vertical.Width = $size
    $vertical.Height = 180
    $vertical.Maximum = 100
    $vertical.LargeChange = 10
    $vertical.Value = 40
    $verticalBitmap = New-Object System.Drawing.Bitmap $vertical.Width, $vertical.Height
    $vertical.DrawToBitmap($verticalBitmap, (New-Object System.Drawing.Rectangle 0, 0, $vertical.Width, $vertical.Height))
    $verticalBitmap.Save((Join-Path $OutputDir "v-$size.png"))
    Save-ScaledBitmap -Source $verticalBitmap -Path (Join-Path $OutputDir "v-$size-x6.png") -Scale 6
    Write-Host ("V {0} actual {1}x{2} dpi={3}" -f $size, $vertical.Width, $vertical.Height, $vertical.DeviceDpi)
    Write-RowSample -Bitmap $verticalBitmap -Y 8
    Write-RowSample -Bitmap $verticalBitmap -Y 40
    $verticalBitmap.Dispose()
    $vertical.Dispose()

    $horizontal = New-Object Krypton.Toolkit.KryptonHScrollBar
    $horizontal.Width = 180
    $horizontal.Height = $size
    $horizontal.Maximum = 100
    $horizontal.LargeChange = 10
    $horizontal.Value = 40
    $horizontalBitmap = New-Object System.Drawing.Bitmap $horizontal.Width, $horizontal.Height
    $horizontal.DrawToBitmap($horizontalBitmap, (New-Object System.Drawing.Rectangle 0, 0, $horizontal.Width, $horizontal.Height))
    $horizontalBitmap.Save((Join-Path $OutputDir "h-$size.png"))
    Save-ScaledBitmap -Source $horizontalBitmap -Path (Join-Path $OutputDir "h-$size-x6.png") -Scale 6
    Write-Host ("H {0} actual {1}x{2}" -f $size, $horizontal.Width, $horizontal.Height)
    $horizontalBitmap.Dispose()
    $horizontal.Dispose()
}

$demoPath = Join-Path $repoRoot 'Documents\PR\4982-windows-xp-scrollbars-luna-blue.png'
if (Test-Path -LiteralPath $demoPath) {
    $demo = [System.Drawing.Bitmap]::FromFile((Resolve-Path -LiteralPath $demoPath))
    $crops = @(
        @{ Name = 'demo-h'; Rect = (New-Object System.Drawing.Rectangle 20, 176, 370, 24) },
        @{ Name = 'demo-v'; Rect = (New-Object System.Drawing.Rectangle 396, 176, 24, 190) },
        @{ Name = 'demo-hosted-v'; Rect = (New-Object System.Drawing.Rectangle 560, 176, 24, 190) }
    )
    foreach ($cropInfo in $crops) {
        $crop = $demo.Clone($cropInfo.Rect, $demo.PixelFormat)
        $crop.Save((Join-Path $OutputDir ($cropInfo.Name + '.png')))
        Save-ScaledBitmap -Source $crop -Path (Join-Path $OutputDir ($cropInfo.Name + '-x4.png')) -Scale 4
        $crop.Dispose()
    }
    $demo.Dispose()
}

$officialPath = 'C:\Users\Peter William Wagner\.cursor\projects\z-Development-Krypton-Standard-Toolkit\assets\744606247-ccbabe00-bd7e-4b99-b6a6-84fc5a4b9f05-daab22de-d502-44e3-a759-d3273737556f.png'
if (Test-Path -LiteralPath $officialPath) {
    $official = [System.Drawing.Bitmap]::FromFile($officialPath)
    Save-ScaledBitmap -Source $official -Path (Join-Path $OutputDir 'official-x6.png') -Scale 6
    $top = $official.Clone((New-Object System.Drawing.Rectangle 0, 0, 17, 80), $official.PixelFormat)
    Save-ScaledBitmap -Source $top -Path (Join-Path $OutputDir 'official-top-x8.png') -Scale 8
    $top.Dispose()
    $shaft = $official.Clone((New-Object System.Drawing.Rectangle 0, 430, 17, 80), $official.PixelFormat)
    Save-ScaledBitmap -Source $shaft -Path (Join-Path $OutputDir 'official-shaft-x8.png') -Scale 8
    $shaft.Dispose()
    $thumb = $official.Clone((New-Object System.Drawing.Rectangle 0, 20, 17, 80), $official.PixelFormat)
    Save-ScaledBitmap -Source $thumb -Path (Join-Path $OutputDir 'official-thumb-x8.png') -Scale 8
    $thumb.Dispose()
    $official.Dispose()
}

$mgr.Dispose()
Write-Host "Wrote close-ups to $OutputDir"
Get-ChildItem -LiteralPath $OutputDir | ForEach-Object { Write-Host $_.Name }
