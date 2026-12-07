#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Parents the drop-down time editor onto the context menu popup.
/// </summary>
internal sealed class ViewDrawMenuTimePicker : ViewComposite
{
    private readonly KryptonDateTimePicker _picker;

    /// <summary>
    /// Initialize a new instance of the ViewDrawMenuTimePicker class.
    /// </summary>
    public ViewDrawMenuTimePicker(IContextMenuProvider provider, KryptonContextMenuTimePicker item)
    {
        _picker = item.Editor;
        _picker.Enabled = provider.ProviderEnabled;
    }

    /// <inheritdoc />
    public override string ToString() => $"ViewDrawMenuTimePicker:{Id}";

    /// <inheritdoc />
    public override Size GetPreferredSize([DisallowNull] ViewLayoutContext context)
    {
        Debug.Assert(context != null);
        int dpi = context?.Control?.DeviceDpi ?? 96;
        Size preferred = _picker.GetPreferredSize(Size.Empty);
        return new Size(Math.Max(preferred.Width, Scale(dpi, 120)) + Scale(dpi, 6), preferred.Height + Scale(dpi, 4));
    }

    /// <inheritdoc />
    public override void Layout([DisallowNull] ViewLayoutContext context)
    {
        Debug.Assert(context != null);
        if (context == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(context));
        }

        ClientRectangle = context.DisplayRectangle;
        if (context.Control != null && _picker.Parent != context.Control)
        {
            context.Control.Controls.Add(_picker);
        }

        int dpi = context.Control?.DeviceDpi ?? 96;
        int insetX = Scale(dpi, 3);
        int insetY = Scale(dpi, 2);
        _picker.SetBounds(
            ClientRectangle.X + insetX,
            ClientRectangle.Y + insetY,
            Math.Max(0, ClientRectangle.Width - (insetX * 2)),
            Math.Max(0, ClientRectangle.Height - (insetY * 2)));
        _picker.Visible = Visible;
        base.Layout(context);
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _picker.Parent?.Controls.Remove(_picker);
        }

        base.Dispose(disposing);
    }

    private static int Scale(int dpi, int value) => (int)Math.Round(value * dpi / 96d);
}
