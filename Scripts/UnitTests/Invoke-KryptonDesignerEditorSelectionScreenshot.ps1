<#
.SYNOPSIS
    Hosts KryptonDesignerEditorSelectionDemo and captures light and dark PNGs.

.DESCRIPTION
    Instantiates the #4876 TestForm demo in-process, switches Microsoft365Blue and
    Microsoft365BlackDarkMode, and writes Documents/PR stills with Save-UnitTestWindowPng.
    Also opens ButtonSpecs in native mode and captures the stock Collection Editor.

    # UnitTest-CI: exclude

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-KryptonDesignerEditorSelectionScreenshot.ps1
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net472',
    [string]$BinDir
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')

$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration $Configuration -TargetFramework $TargetFramework -BinDir $BinDir
$prDir = Join-Path $repoRoot 'Documents\PR'
if (-not (Test-Path -LiteralPath $prDir)) {
    New-Item -ItemType Directory -Path $prDir | Out-Null
}

Register-UnitTestAssemblyResolver -BinDir $bin
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Initialize-UnitTestNativeInput
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'Krypton.Toolkit.Utilities.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'TestForm.exe'))

[System.Windows.Forms.Application]::EnableVisualStyles()
$formType = $asm.GetType('TestForm.KryptonDesignerEditorSelectionDemo')
if (-not $formType) {
    throw 'Type TestForm.KryptonDesignerEditorSelectionDemo was not found in TestForm.exe.'
}

function Show-Demo([Krypton.Toolkit.PaletteMode]$mode) {
    $form = [System.Activator]::CreateInstance($formType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point 80, 80
    $form.Show()
    $manager = New-Object Krypton.Toolkit.KryptonManager
    $manager.GlobalPaletteMode = $mode
    $form.TopMost = $true
    $form.Activate()
    $form.BringToFront()
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 500
    return $form
}

$light = Show-Demo ([Krypton.Toolkit.PaletteMode]::Microsoft365Blue)
Save-UnitTestWindowPng -Form $light -Path (Join-Path $prDir '4876-krypton-native-editor-switch-default-light.png')
$light.Close()
$light.Dispose()

$dark = Show-Demo ([Krypton.Toolkit.PaletteMode]::Microsoft365BlackDarkMode)
Save-UnitTestWindowPng -Form $dark -Path (Join-Path $prDir '4876-krypton-native-editor-switch-default-dark.png')
$dark.Close()
$dark.Dispose()

if (-not ('EditorSelectionScreenshotNative' -as [type])) {
    Add-Type -ReferencedAssemblies System.Windows.Forms, System.Drawing, System -TypeDefinition @'
using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

public sealed class EditorSelectionScreenshotContext : ITypeDescriptorContext
{
    public EditorSelectionScreenshotContext(object instance, string propertyName)
    {
        Instance = instance;
        PropertyDescriptor = TypeDescriptor.GetProperties(instance)[propertyName];
    }

    public IContainer Container { get { return null; } }
    public object Instance { get; private set; }
    public PropertyDescriptor PropertyDescriptor { get; private set; }
    public object GetService(Type serviceType) { return null; }
    public void OnComponentChanged() { }
    public bool OnComponentChanging() { return true; }
}

public sealed class EditorSelectionScreenshotService : IWindowsFormsEditorService, IServiceProvider
{
    public Form ShownForm;
    public DialogResult ShowDialog(Form dialog)
    {
        ShownForm = dialog;
        dialog.StartPosition = FormStartPosition.Manual;
        dialog.Location = new System.Drawing.Point(120, 120);
        dialog.TopMost = true;
        var timer = new Timer { Interval = 900 };
        timer.Tick += (sender, args) =>
        {
            timer.Stop();
            timer.Dispose();
            dialog.DialogResult = DialogResult.Cancel;
            dialog.Close();
        };
        timer.Start();
        return dialog.ShowDialog();
    }

    public void CloseDropDown() { }
    public void DropDownControl(Control control) { }
    public object GetService(Type serviceType)
    {
        return serviceType == typeof(IWindowsFormsEditorService) ? this : null;
    }
}

public static class EditorSelectionScreenshotHost
{
    public static Form OpenNativeButtonSpecs(object sample)
    {
        var property = TypeDescriptor.GetProperties(sample)["ButtonSpecs"];
        var editor = (UITypeEditor)property.GetEditor(typeof(UITypeEditor));
        var context = new EditorSelectionScreenshotContext(sample, "ButtonSpecs");
        var service = new EditorSelectionScreenshotService();
        editor.EditValue(context, service, property.GetValue(sample));
        return service.ShownForm;
    }
}
'@
}

function Save-NativeButtonSpecs([Krypton.Toolkit.PaletteMode]$mode, [string]$path) {
    $form = Show-Demo $mode
    $check = $form.Controls.Find('kchkUseKryptonEditors', $true) | Select-Object -First 1
    if (-not $check) { throw 'Use Krypton editors checkbox was not found.' }
    $check.Checked = $false
    [System.Windows.Forms.Application]::DoEvents()
    $grid = $form.Controls.Find('kpgSample', $true) | Select-Object -First 1
    if (-not $grid) { throw 'Sample property grid was not found.' }
    $sample = $grid.SelectedObject
    [Krypton.Toolkit.KryptonManager]::KryptonEditorStyle = [Krypton.Toolkit.DesignerEditorStyle]::Win32
    $script:nativeDialog = $null
    $timer = New-Object System.Windows.Forms.Timer
    $timer.Interval = 400
    $timer.Add_Tick({
        $timer.Stop()
        $openForms = [System.Windows.Forms.Application]::OpenForms
        foreach ($candidate in $openForms) {
            if ($candidate -ne $form -and $candidate.Visible) {
                $script:nativeDialog = $candidate
                Save-UnitTestWindowPng -Form $candidate -Path $path
                $candidate.DialogResult = [System.Windows.Forms.DialogResult]::Cancel
                $candidate.Close()
            }
        }
    })
    $timer.Start()
    [void][EditorSelectionScreenshotHost]::OpenNativeButtonSpecs($sample)
    $timer.Dispose()
    if (-not (Test-Path -LiteralPath $path)) {
        throw "Native ButtonSpecs screenshot was not written: $path"
    }
    $form.Close()
    $form.Dispose()
    [Krypton.Toolkit.KryptonManager]::KryptonEditorStyle = [Krypton.Toolkit.DesignerEditorStyle]::Krypton
}

Save-NativeButtonSpecs ([Krypton.Toolkit.PaletteMode]::Microsoft365Blue) (Join-Path $prDir '4876-krypton-native-editor-switch-buttonspecs-native-light.png')
Save-NativeButtonSpecs ([Krypton.Toolkit.PaletteMode]::Microsoft365BlackDarkMode) (Join-Path $prDir '4876-krypton-native-editor-switch-buttonspecs-native-dark.png')

Write-Host 'Wrote 4876 editor-selection screenshots.'
