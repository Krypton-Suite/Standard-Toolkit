<#
.SYNOPSIS
    Captures the spreadsheet demo in Microsoft 365 Blue and Black Dark Mode.

.DESCRIPTION
    Hosts TestForm.KryptonSpreadsheetDemo (#4743) and writes PrintWindow PNGs under Documents/PR.
    The form loads a small workbook (quantities, prices, formulas, a frozen header, a Stock table, spill, LET, LAMBDA, and a second sheet).

    # UnitTest-CI: exclude

.EXAMPLE
    pwsh -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-KryptonSpreadsheetScreenshot.ps1
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net10.0-windows',
    [string]$BinDir,
    [string]$OutputDirectory,
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')

$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration $Configuration -TargetFramework $TargetFramework -BinDir $BinDir
if (-not $OutputDirectory) {
    $OutputDirectory = Join-Path $repoRoot 'Documents\PR'
}

$logPath = Join-Path $OutputDirectory '4743-krypton-spreadsheet-build.txt'
if (-not $SkipBuild) {
    $project = Join-Path $repoRoot 'Source\Krypton Components\Utilities\Krypton.Toolkit.Utilities\Krypton.Toolkit.Utilities.csproj'
    & dotnet build $project -c Debug -f net472 --nologo | Out-File -FilePath $logPath -Encoding utf8
    if ($LASTEXITCODE -ne 0) {
        throw "Utilities net472 build failed. See $logPath"
    }
}

Register-UnitTestAssemblyResolver -BinDir $bin
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Themes.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.Utilities.dll'))
$testFormPath = Join-Path $bin 'TestForm.dll'
if (-not (Test-Path -LiteralPath $testFormPath)) {
    $testFormPath = Join-Path $bin 'TestForm.exe'
}

$testForm = [System.Reflection.Assembly]::LoadFrom($testFormPath)
[System.Windows.Forms.Application]::EnableVisualStyles()

$formType = $testForm.GetType('TestForm.KryptonSpreadsheetDemo')
if (-not $formType) {
    throw 'Type TestForm.KryptonSpreadsheetDemo was not found.'
}

$themes = @(
    @{ Mode = 'Microsoft365Blue'; File = '4743-krypton-spreadsheet-light.png' },
    @{ Mode = 'Microsoft365BlackDarkMode'; File = '4743-krypton-spreadsheet-dark.png' }
)

if (-not $SkipBuild) {
$log = Get-Content -LiteralPath $logPath -Tail 24
$logForm = New-Object Krypton.Toolkit.KryptonForm
$logForm.Text = 'Krypton.Toolkit.Utilities net472 build'
$logForm.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
$logForm.Location = New-Object System.Drawing.Point 80, 80
$logForm.ClientSize = New-Object System.Drawing.Size 920, 420
$box = New-Object Krypton.Toolkit.KryptonTextBox
$box.Multiline = $true
$box.ReadOnly = $true
$box.ScrollBars = [System.Windows.Forms.ScrollBars]::Vertical
$box.Dock = [System.Windows.Forms.DockStyle]::Fill
$box.Text = ($log -join [Environment]::NewLine)
$logForm.Controls.Add($box)
$logForm.Show()
$logForm.TopMost = $true
$logForm.Activate()
[void][UnitTestNative]::SetForegroundWindow($logForm.Handle)
for ($i = 0; $i -lt 12; $i++) {
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 40
}

$buildPng = Join-Path $OutputDirectory '4743-krypton-spreadsheet-build.png'
Save-UnitTestWindowPng -Form $logForm -Path $buildPng
$logForm.Close()
$logForm.Dispose()
Remove-Item -LiteralPath $logPath -ErrorAction SilentlyContinue
}

$manager = New-Object Krypton.Toolkit.KryptonManager
foreach ($theme in $themes) {
    $mode = [Enum]::Parse([Krypton.Toolkit.PaletteMode], $theme.Mode)
    $manager.GlobalPaletteMode = $mode
    $form = [System.Activator]::CreateInstance($formType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.TopMost = $true
    $form.Show()
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    for ($i = 0; $i -lt 30; $i++) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 50
    }

    $path = Join-Path $OutputDirectory $theme.File
    Save-UnitTestWindowPng -Form $form -Path $path
    $form.Close()
    $form.Dispose()
}

Write-Host "Wrote spreadsheet screenshots to $OutputDirectory"
