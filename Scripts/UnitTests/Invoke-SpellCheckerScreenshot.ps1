<#
.SYNOPSIS
    Captures the Krypton spell checker demo in light and dark themes.

.DESCRIPTION
    Hosts TestForm.KryptonSpellCheckerDemo and writes PrintWindow PNGs next to the local PR description.
    Also writes a build-log still from the utilities net472 build output.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-SpellCheckerScreenshot.ps1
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

New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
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

$formType = $asm.GetType('TestForm.KryptonSpellCheckerDemo')
if (-not $formType) {
    throw 'Type TestForm.KryptonSpellCheckerDemo was not found in TestForm.exe.'
}

$paletteType = [Krypton.Toolkit.PaletteMode]
$manager = New-Object Krypton.Toolkit.KryptonManager
$shots = @(
    @{ Mode = 'Microsoft365Blue'; File = '4750-krypton-spell-checker-default-light.png' },
    @{ Mode = 'Microsoft365BlackDarkMode'; File = '4750-krypton-spell-checker-default-dark.png' }
)

foreach ($shot in $shots) {
    $mode = [Enum]::Parse($paletteType, $shot.Mode)
    $manager.GlobalPaletteMode = $mode
    $form = [System.Activator]::CreateInstance($formType)
    $manager.GlobalPaletteMode = $mode
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.Show()
    $form.TopMost = $true
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    $watch = [System.Diagnostics.Stopwatch]::StartNew()
    while ($watch.ElapsedMilliseconds -lt 2000) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 40
    }

    $path = Join-Path $OutputDirectory $shot.File
    Save-UnitTestWindowPng -Form $form -Path $path
    Write-Output $path
    $form.Close()
    $form.Dispose()
    [System.Windows.Forms.Application]::DoEvents()
}

$logPath = Join-Path $OutputDirectory '4750-krypton-spell-checker-build.txt'
$project = Join-Path $repoRoot 'Source\Krypton Components\Utilities\Krypton.Toolkit.Utilities\Krypton.Toolkit.Utilities.csproj'
& dotnet build $project -c Debug -f net472 --nologo --no-restore | Out-File -FilePath $logPath -Encoding utf8
$log = Get-Content -LiteralPath $logPath -Tail 28
$logForm = New-Object Krypton.Toolkit.KryptonForm
$logForm.Text = 'Krypton.Toolkit.Utilities net472 build'
$logForm.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
$logForm.Location = New-Object System.Drawing.Point 80, 80
$logForm.ClientSize = New-Object System.Drawing.Size 860, 420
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
for ($i = 0; $i -lt 8; $i++) {
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 40
}

$buildPng = Join-Path $OutputDirectory '4750-krypton-spell-checker-build.png'
Save-UnitTestWindowPng -Form $logForm -Path $buildPng
Write-Output $buildPng
$logForm.Close()
$logForm.Dispose()
Remove-Item -LiteralPath $logPath -ErrorAction SilentlyContinue
