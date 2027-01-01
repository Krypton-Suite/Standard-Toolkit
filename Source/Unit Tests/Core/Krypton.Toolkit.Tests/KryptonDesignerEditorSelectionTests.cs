#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2027. All rights reserved.
 */
#endregion

using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;
using System.Reflection;
using System.Windows.Forms.Design;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[NUnit.Framework.Category("Unit")]
public class KryptonDesignerEditorSelectionTests : KryptonTestFixture
{
    [Test]
    public void UseKryptonEditors_DefaultsToTrue_AndRoundTrips()
    {
        Assert.That(KryptonManager.KryptonEditorStyle, Is.EqualTo(DesignerEditorStyle.Krypton));

        using var manager = new KryptonManager();
        Assert.That(manager.GlobalUseKryptonEditorStyle, Is.EqualTo(DesignerEditorStyle.Krypton));
        Assert.That(manager.IsDefault, Is.True);

        manager.GlobalUseKryptonEditorStyle = DesignerEditorStyle.Win32;
        Assert.That(KryptonManager.KryptonEditorStyle, Is.EqualTo(DesignerEditorStyle.Win32));
        Assert.That(manager.IsDefault, Is.False);

        var property = TypeDescriptor.GetProperties(manager)[nameof(KryptonManager.GlobalUseKryptonEditorStyle)];
        property!.ResetValue(manager);
        Assert.That(manager.GlobalUseKryptonEditorStyle, Is.EqualTo(DesignerEditorStyle.Krypton));
        Assert.That(KryptonManager.KryptonEditorStyle, Is.EqualTo(DesignerEditorStyle.Krypton));
    }

    [Test]
    public void GlobalUseKryptonEditors_SerializesOnlyWhenFalse()
    {
        using var manager = new KryptonManager();
        var property = TypeDescriptor.GetProperties(manager)[nameof(KryptonManager.GlobalUseKryptonEditorStyle)];
        Assert.That(property, Is.Not.Null);
        Assert.That(property!.ShouldSerializeValue(manager), Is.False);

        manager.GlobalUseKryptonEditorStyle = DesignerEditorStyle.Win32;
        Assert.That(property.ShouldSerializeValue(manager), Is.True);

        property.ResetValue(manager);
        Assert.That(manager.GlobalUseKryptonEditorStyle, Is.EqualTo(DesignerEditorStyle.Krypton));
        Assert.That(property.ShouldSerializeValue(manager), Is.False);
    }

    [Test]
    public void MultilineEditor_UsesKryptonFormByDefault_AndNativeFormWhenSwitched()
    {
        using var textBox = new KryptonTextBox { Text = "Sample" };
        var context = new DescriptorContext(textBox, nameof(KryptonTextBox.Text));
        var editor = new KryptonDesignerMultilineStringEditor();

        var kryptonService = new CapturingEditorService();
        var kryptonResult = editor.EditValue(context, kryptonService, textBox.Text);
        Assert.That(kryptonService.ShownFormType, Is.Not.Null);
        Assert.That(kryptonService.ShownFormType!.Name, Does.Contain("VisualMultilineStringEditorForm"));
        Assert.That(kryptonResult, Is.EqualTo(textBox.Text));
        Assert.That(context.ChangedCount, Is.EqualTo(0));

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Win32;
        var nativeService = new CapturingEditorService();
        var nativeResult = editor.EditValue(context, nativeService, textBox.Text);
        Assert.That(nativeService.Captured, Is.True);
        Assert.That(nativeService.ShownFormType?.Name ?? string.Empty, Does.Not.Contain("VisualMultilineStringEditorForm"));
        Assert.That(nativeService.DropDownControlType?.Name ?? string.Empty, Does.Not.Contain("VisualMultilineStringEditorForm"));
        Assert.That(nativeResult, Is.InstanceOf<string>());
        Assert.That(context.Instance, Is.SameAs(textBox));
        Assert.That(context.PropertyDescriptor?.Name, Is.EqualTo(nameof(KryptonTextBox.Text)));
    }

    [Test]
    public void Selector_ReadsModeAtInvocation_WithoutCaching()
    {
        using var textBox = new KryptonTextBox { Text = "One" };
        var context = new DescriptorContext(textBox, nameof(KryptonTextBox.Text));
        var editor = new KryptonDesignerMultilineStringEditor();

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Krypton;
        var first = new CapturingEditorService();
        editor.EditValue(context, first, textBox.Text);
        Assert.That(first.ShownFormType!.Name, Does.Contain("VisualMultilineStringEditorForm"));

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Win32;
        var second = new CapturingEditorService();
        editor.EditValue(context, second, textBox.Text);
        Assert.That(second.Captured, Is.True);
        Assert.That(second.ShownFormType?.Name ?? string.Empty, Does.Not.Contain("VisualMultilineStringEditorForm"));
        Assert.That(second.DropDownControlType?.Name ?? string.Empty, Does.Not.Contain("VisualMultilineStringEditorForm"));

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Krypton;
        var third = new CapturingEditorService();
        editor.EditValue(context, third, textBox.Text);
        Assert.That(third.ShownFormType!.Name, Does.Contain("VisualMultilineStringEditorForm"));
    }

    [Test]
    public void GetEditStyle_QueriesTheActiveImplementation()
    {
        using var textBox = new KryptonTextBox();
        var context = new DescriptorContext(textBox, nameof(KryptonTextBox.Text));
        var editor = new KryptonDesignerMultilineStringEditor();

        Assert.That(editor.GetEditStyle(context), Is.EqualTo(UITypeEditorEditStyle.Modal));

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Win32;
        Assert.That(editor.GetEditStyle(context), Is.EqualTo(UITypeEditorEditStyle.DropDown));
    }

    [Test]
    public void ButtonSpecCollection_UsesNativeCollectionEditorInNativeMode()
    {
        using var textBox = new KryptonTextBox();
        var context = new DescriptorContext(textBox, nameof(KryptonTextBox.ButtonSpecs));
        var editor = new KryptonDesignerButtonSpecAnyCollectionEditor();

        var kryptonService = new CapturingEditorService();
        editor.EditValue(context, kryptonService, textBox.ButtonSpecs);
        Assert.That(kryptonService.ShownFormType, Is.Not.Null);
        Assert.That(kryptonService.ShownFormType!.Namespace, Does.StartWith("Krypton."));

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Win32;
        var nativeService = new CapturingEditorService();
        editor.EditValue(context, nativeService, textBox.ButtonSpecs);
        Assert.That(nativeService.ShownFormType, Is.Not.Null);
        Assert.That(nativeService.ShownFormType!.Namespace, Does.Not.StartWith("Krypton."));
        Assert.That(nativeService.ShownFormType.FullName, Does.Contain("CollectionEditor"));
    }

    [Test]
    public void MixedTypeCollection_StaysKryptonWhenNativeModeIsOn()
    {
        var editor = new KryptonContextMenuCollectionEditor();
        using var menu = new KryptonContextMenu();
        var service = new CapturingEditorService();

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Win32;
        editor.EditValue(null, service, menu.Items);

        Assert.That(service.Captured, Is.True);
        Assert.That(service.ShownFormType, Is.Not.Null);
        Assert.That(service.ShownFormType!.Namespace, Does.StartWith("Krypton."));
    }

    [Test]
    public void StringListCollection_UsesNativeCollectionEditorInNativeMode()
    {
        var editor = new KryptonDesignerStringListCollectionEditor();
        var value = new List<string> { "one" };
        using var host = new KryptonTextBox();
        var context = new DescriptorContext(host, nameof(KryptonTextBox.Lines));

        var kryptonService = new CapturingEditorService();
        editor.EditValue(context, kryptonService, value);
        Assert.That(kryptonService.ShownFormType, Is.Not.Null);
        Assert.That(kryptonService.ShownFormType!.Namespace, Does.StartWith("Krypton."));

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Win32;
        var nativeService = new CapturingEditorService();
        editor.EditValue(context, nativeService, value);
        Assert.That(nativeService.ShownFormType, Is.Not.Null);
        Assert.That(nativeService.ShownFormType!.Namespace, Does.Not.StartWith("Krypton."));
    }

    [Test]
    public void StringArrayEditor_UsesNativeEditorWhenSwitched()
    {
        using var textBox = new KryptonTextBox { Lines = new[] { "First line", "Second line" } };
        var context = new DescriptorContext(textBox, nameof(KryptonTextBox.Lines));
        var editor = new KryptonDesignerStringArrayEditor();

        var kryptonService = new CapturingEditorService();
        editor.EditValue(context, kryptonService, textBox.Lines);
        Assert.That(kryptonService.ShownFormType, Is.Not.Null);
        Assert.That(kryptonService.ShownFormType!.Name, Does.Contain("VisualMultilineStringEditorForm"));

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Win32;
        var nativeService = new CapturingEditorService();
        editor.EditValue(context, nativeService, textBox.Lines);
        Assert.That(nativeService.Captured, Is.True);
        Assert.That(nativeService.ShownFormType, Is.Not.Null);
        Assert.That(nativeService.ShownFormType!.Namespace, Does.Not.StartWith("Krypton."));
        Assert.That(nativeService.ShownFormType.Name, Does.Not.Contain("VisualMultilineStringEditorForm"));
    }

    [Test]
    public void StringCollectionEditor_UsesNativeEditorWhenSwitched()
    {
        var value = new StringCollection { "Alpha", "Beta" };
        using var host = new KryptonTextBox();
        var context = new DescriptorContext(host, nameof(KryptonTextBox.Lines));
        var editor = new KryptonDesignerStringCollectionEditor();

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Win32;
        var nativeService = new CapturingEditorService();
        editor.EditValue(context, nativeService, value);
        Assert.That(nativeService.Captured, Is.True);
        Assert.That(nativeService.ShownFormType, Is.Not.Null);
        Assert.That(nativeService.ShownFormType!.Namespace, Does.Not.StartWith("Krypton."));
    }

    [Test]
    public void NativeBridge_CreatesStringArrayAndImageEditors()
    {
        var tryCreate = typeof(KryptonTextBox).Assembly
            .GetType("Krypton.Toolkit.KryptonDesignerNativeEditorBridge", throwOnError: true)!
            .GetMethod("TryCreateUITypeEditor", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.That(tryCreate, Is.Not.Null);

        var stringArray = tryCreate!.Invoke(null, new object?[] { "System.Windows.Forms.Design.StringArrayEditor", typeof(string[]) });
        var image = tryCreate.Invoke(null, new object?[] { "System.Drawing.Design.ImageEditor", null });
        Assert.That(stringArray, Is.Not.Null);
        Assert.That(stringArray!.GetType().FullName, Is.EqualTo("System.Windows.Forms.Design.StringArrayEditor"));
        Assert.That(image, Is.Not.Null);
        Assert.That(image!.GetType().FullName, Is.EqualTo("System.Drawing.Design.ImageEditor"));

        var tryCreateCollection = typeof(KryptonTextBox).Assembly
            .GetType("Krypton.Toolkit.KryptonDesignerNativeEditorBridge", throwOnError: true)!
            .GetMethod("TryCreateCollectionEditor", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.That(tryCreateCollection, Is.Not.Null);

        using var host = new KryptonTextBox();
        var nativeButtonSpecs = tryCreateCollection!.Invoke(null, new object[] { "System.ComponentModel.Design.CollectionEditor", host.ButtonSpecs.GetType() });
        Assert.That(nativeButtonSpecs, Is.Not.Null);
        var itemType = nativeButtonSpecs!.GetType()
            .GetProperty("CollectionItemType", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!
            .GetValue(nativeButtonSpecs, null);
        Assert.That(itemType, Is.EqualTo(typeof(ButtonSpecAny)));
    }

    [Test]
    public void NativeBridge_MissingType_ReturnsNullInsteadOfThrowing()
    {
        var tryCreate = typeof(KryptonTextBox).Assembly
            .GetType("Krypton.Toolkit.KryptonDesignerNativeEditorBridge", throwOnError: true)!
            .GetMethod("TryCreateUITypeEditor", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public, binder: null, types: new[] { typeof(string), typeof(Type) }, modifiers: null);
        Assert.That(tryCreate, Is.Not.Null);

        var missing = tryCreate!.Invoke(null, new object?[] { "Krypton.Toolkit.Tests.DoesNotExistEditor", null });
        Assert.That(missing, Is.Null);
    }

    [Test]
    public void NativeDispatch_DoesNotRecurseIntoTheRegisteredKryptonType()
    {
        using var textBox = new KryptonTextBox { Text = "Safe" };
        var context = new DescriptorContext(textBox, nameof(KryptonTextBox.Text));
        var editor = new KryptonDesignerMultilineStringEditor();
        var service = new CapturingEditorService();

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Win32;
        Assert.DoesNotThrow(() => editor.EditValue(context, service, textBox.Text));
        Assert.That(service.Captured, Is.True);
        Assert.That(service.ShownFormType, Is.Not.EqualTo(typeof(KryptonDesignerMultilineStringEditor)));
    }

    [Test]
    public void ImageEditor_ForwardsPaintSupport()
    {
        var editor = new KryptonDesignerImageEditor();
        Assert.That(editor.GetPaintValueSupported(null), Is.True);

        KryptonManager.KryptonEditorStyle = DesignerEditorStyle.Win32;
        Assert.That(editor.GetPaintValueSupported(null), Is.True);
    }

    private sealed class CapturingEditorService : IWindowsFormsEditorService, IServiceProvider
    {
        public bool Captured { get; private set; }

        public Type? ShownFormType { get; private set; }

        public Type? DropDownControlType { get; private set; }

        public void CloseDropDown()
        {
        }

        public void DropDownControl(Control control)
        {
            Captured = true;
            DropDownControlType = control.GetType();
        }

        public DialogResult ShowDialog(Form dialog)
        {
            Captured = true;
            ShownFormType = dialog.GetType();
            return DialogResult.Cancel;
        }

        public object? GetService(Type serviceType) =>
            serviceType == typeof(IWindowsFormsEditorService) ? this : null;
    }

    private sealed class DescriptorContext : ITypeDescriptorContext
    {
        public DescriptorContext(object instance, string propertyName)
        {
            Instance = instance;
            PropertyDescriptor = TypeDescriptor.GetProperties(instance)[propertyName];
        }

        public int ChangedCount { get; private set; }

        public IContainer? Container => null;

        public object Instance { get; }

        public PropertyDescriptor? PropertyDescriptor { get; }

        public object? GetService(Type serviceType) => null;

        public bool OnComponentChanging() => true;

        public void OnComponentChanged() => ChangedCount++;
    }
}
