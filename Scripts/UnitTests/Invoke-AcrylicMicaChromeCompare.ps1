# UnitTest-CI: exclude
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')
$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration 'Debug' -TargetFramework 'net472'
Register-UnitTestAssemblyResolver -BinDir $bin
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Themes.dll'))
[System.Windows.Forms.Application]::EnableVisualStyles()

$manager = New-Object Krypton.Toolkit.KryptonManager
$manager.GlobalPaletteMode = [Krypton.Toolkit.PaletteMode]::Microsoft365Blue
$form = New-Object Krypton.Toolkit.KryptonForm
$form.Text = 'Plain Krypton'
$form.ClientSize = New-Object System.Drawing.Size 420, 180
$form.StartPosition = 'Manual'
$form.Location = New-Object System.Drawing.Point 80, 80
$form.TopMost = $true
$form.Show()
$form.Activate()
[void][UnitTestNative]::SetForegroundWindow($form.Handle)
[System.Windows.Forms.Application]::DoEvents()
Start-Sleep -Milliseconds 500
$path = Join-Path $repoRoot 'Documents\PR\4721-plain-form.png'
Save-UnitTestWindowPng -Form $form -Path $path -SettleMs 200
$bounds = $form.Bounds
$pad = 16
$bmp = New-Object System.Drawing.Bitmap ($bounds.Width + ($pad * 2)), ($bounds.Height + ($pad * 2))
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.CopyFromScreen(($bounds.X - $pad), ($bounds.Y - $pad), 0, 0, $bmp.Size)
$g.Dispose()
$live = Join-Path $repoRoot 'Documents\PR\4721-plain-live.png'
$bmp.Save($live, [System.Drawing.Imaging.ImageFormat]::Png)
$c1 = $bmp.GetPixel(0, 8)
$c2 = $bmp.GetPixel($pad, $pad)
Write-Output ("plain outside={0},{1},{2} corner={3},{4},{5}" -f $c1.R,$c1.G,$c1.B,$c2.R,$c2.G,$c2.B)
$bmp.Dispose()
Write-Output "Wrote $path backdrop=$($form.Backdrop)"
$form.Close()
$form.Dispose()

$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'TestForm.exe'))
$demoType = $asm.GetType('TestForm.AcrylicMicaCompositionDemo')
$demo = [System.Activator]::CreateInstance($demoType)
$demo.StartPosition = 'Manual'
$demo.Location = New-Object System.Drawing.Point 80, 80
$demo.TopMost = $true
$demo.Show()
$demo.Activate()
[void][UnitTestNative]::SetForegroundWindow($demo.Handle)
for ($i = 0; $i -lt 12; $i++) {
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 40
}
$bounds = $demo.Bounds
$bmp = New-Object System.Drawing.Bitmap ($bounds.Width + ($pad * 2)), ($bounds.Height + ($pad * 2))
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.CopyFromScreen(($bounds.X - $pad), ($bounds.Y - $pad), 0, 0, $bmp.Size)
$g.Dispose()
$live = Join-Path $repoRoot 'Documents\PR\4721-demo-live.png'
$bmp.Save($live, [System.Drawing.Imaging.ImageFormat]::Png)
$corner = $bmp.Clone((New-Object System.Drawing.Rectangle 0, 0, 80, 80), $bmp.PixelFormat)
$zoom = New-Object System.Drawing.Bitmap 240, 240
$zg = [System.Drawing.Graphics]::FromImage($zoom)
$zg.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
$zg.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
$zg.DrawImage($corner, 0, 0, 240, 240)
$zg.Dispose()
$zoom.Save((Join-Path $repoRoot 'Documents\PR\4721-demo-corner.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$zoom.Dispose(); $corner.Dispose()
Write-Output ("demo corner px " + $bmp.GetPixel($pad, $pad).R + ',' + $bmp.GetPixel($pad, $pad).G + ',' + $bmp.GetPixel($pad, $pad).B)
$bmp.Dispose()
$demo.Close()
$demo.Dispose()
$manager.Dispose()
