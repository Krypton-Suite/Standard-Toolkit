#region BSD License
/*
 *
 * New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 * Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege et al. 2026 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Krypton-themed designer editor for image-list indices and keys.
/// </summary>
public sealed class KryptonDesignerImageIndexEditor : UITypeEditor
{
    #region Instance Fields
    private ImageList? _currentImageList;
    private object? _currentInstance;
    private UITypeEditor? _imageEditor;
    #endregion

    #region Identity
    /// <inheritdoc />
    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext? context) =>
        KryptonDesignerEditorSelector.SelectEditStyle(
            this,
            KryptonDesignerEditorCatalog.ImageIndex,
            context,
            context?.Instance is not null ? UITypeEditorEditStyle.DropDown : base.GetEditStyle(context));

    /// <inheritdoc />
    public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value)
    {
        if (KryptonDesignerEditorSelector.TryEditNative(this, KryptonDesignerEditorCatalog.ImageIndex, context, provider, value, out var nativeResult))
        {
            return nativeResult;
        }

        if (context?.Instance is null
            || provider.GetService(typeof(IWindowsFormsEditorService)) is not IWindowsFormsEditorService editorService)
        {
            return value;
        }

        var imageList = GetImageList(context);
        if (imageList is null)
        {
            return value;
        }

        using var dropDown = new InternalDesignerImageIndexDropDown(imageList, value);
        editorService.DropDownControl(dropDown);
        return dropDown.SelectedValue ?? value;
    }

    /// <inheritdoc />
    public override bool GetPaintValueSupported(ITypeDescriptorContext? context) =>
        KryptonDesignerEditorSelector.SelectPaintValueSupported(
            this,
            KryptonDesignerEditorCatalog.ImageIndex,
            context,
            ImageEditor.GetPaintValueSupported(context));

    /// <inheritdoc />
    public override void PaintValue(PaintValueEventArgs e)
    {
        if (KryptonDesignerEditorSelector.TryPaintNative(this, KryptonDesignerEditorCatalog.ImageIndex, e))
        {
            return;
        }

        if (e.Context is null)
        {
            return;
        }

        Image? image = null;
        if (e.Value is int index)
        {
            image = GetImage(e.Context, index, null, true);
        }
        else if (e.Value is string key)
        {
            image = GetImage(e.Context, -1, key, false);
        }

        if (image is not null)
        {
            ImageEditor.PaintValue(new PaintValueEventArgs(e.Context, image, e.Graphics, e.Bounds));
        }
    }
    #endregion

    #region Implementation
    private UITypeEditor ImageEditor =>
        _imageEditor ??= new KryptonDesignerImageEditor();

    private ImageList? GetImageList(ITypeDescriptorContext context)
    {
        var instance = context.Instance;
        if (instance is null || context.PropertyDescriptor is null)
        {
            return null;
        }

        var owner = instance;
        var property = GetImageListProperty(context.PropertyDescriptor, ref owner);
        return property?.GetValue(owner) as ImageList;
    }

    private Image? GetImage(ITypeDescriptorContext context, int index, string? key, bool useIntIndex)
    {
        var instance = context.Instance;
        if (instance is object[] || (index < 0 && key is null))
        {
            return null;
        }

        if (_currentImageList is null || !ReferenceEquals(instance, _currentInstance))
        {
            _currentInstance = instance;
            _currentImageList = GetImageList(context);
        }

        if (_currentImageList is null)
        {
            return null;
        }

        if (useIntIndex)
        {
            return index >= 0 && index < _currentImageList.Images.Count
                ? _currentImageList.Images[index]
                : null;
        }

        return _currentImageList.Images[key!];
    }

    private static PropertyDescriptor? GetImageListProperty(PropertyDescriptor currentComponent, ref object? instance)
    {
        if (instance is object[]
            || currentComponent.Attributes[typeof(RelatedImageListAttribute)] is not RelatedImageListAttribute imageListAttribute
            || imageListAttribute.RelatedImageList is null)
        {
            return null;
        }

        var parentInstance = instance;
        var pathInfo = imageListAttribute.RelatedImageList.Split('.');
        for (var i = 0; i < pathInfo.Length; i++)
        {
            if (parentInstance is null)
            {
                break;
            }

            var property = TypeDescriptor.GetProperties(parentInstance)[pathInfo[i]];
            if (property is null)
            {
                break;
            }

            if (i == pathInfo.Length - 1)
            {
                if (typeof(ImageList).IsAssignableFrom(property.PropertyType))
                {
                    instance = parentInstance;
                    return property;
                }
            }
            else
            {
                parentInstance = property.GetValue(parentInstance);
            }
        }

        return null;
    }
    #endregion
}
