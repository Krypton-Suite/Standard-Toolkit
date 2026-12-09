#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Arguments for a paint pass over the native text surface.
/// </summary>
internal sealed class KryptonTextSurfacePaintEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonTextSurfacePaintEventArgs"/> class.
    /// </summary>
    /// <param name="graphics">Graphics for the text surface, in client coordinates.</param>
    /// <param name="clientRectangle">Client rectangle of the text surface.</param>
    public KryptonTextSurfacePaintEventArgs(Graphics graphics, Rectangle clientRectangle)
    {
        Graphics = graphics;
        ClientRectangle = clientRectangle;
    }

    /// <summary>Gets the graphics surface for the text.</summary>
    public Graphics Graphics { get; }

    /// <summary>Gets the client rectangle of the text surface.</summary>
    public Rectangle ClientRectangle { get; }
}

/// <summary>
/// Arguments for a paint pass over the text a closed combo draws itself.
/// </summary>
internal sealed class KryptonClosedTextPaintEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonClosedTextPaintEventArgs"/> class.
    /// </summary>
    /// <param name="graphics">Graphics used to draw the text.</param>
    /// <param name="bounds">Bounds passed to the text renderer.</param>
    /// <param name="text">The text that was drawn.</param>
    /// <param name="font">The font used to draw the text.</param>
    /// <param name="rightToLeft">True when the text is drawn from the right.</param>
    /// <param name="alignment">Horizontal alignment used for the text.</param>
    public KryptonClosedTextPaintEventArgs(Graphics graphics, Rectangle bounds, string text, Font font, bool rightToLeft, StringAlignment alignment)
    {
        Graphics = graphics;
        Bounds = bounds;
        Text = text ?? string.Empty;
        Font = font;
        RightToLeft = rightToLeft;
        Alignment = alignment;
    }

    /// <summary>Gets the graphics used to draw the text.</summary>
    public Graphics Graphics { get; }

    /// <summary>Gets the bounds passed to the text renderer.</summary>
    public Rectangle Bounds { get; }

    /// <summary>Gets the text that was drawn.</summary>
    public string Text { get; }

    /// <summary>Gets the font used to draw the text.</summary>
    public Font Font { get; }

    /// <summary>Gets a value indicating that the text is drawn from the right.</summary>
    public bool RightToLeft { get; }

    /// <summary>Gets the horizontal alignment used to draw the text.</summary>
    public StringAlignment Alignment { get; }
}

/// <summary>
/// Arguments for a context menu about to open on a text surface.
/// </summary>
internal sealed class KryptonTextContextMenuEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonTextContextMenuEventArgs"/> class.
    /// </summary>
    /// <param name="screenLocation">Menu location in screen coordinates.</param>
    /// <param name="clientLocation">Menu location in text-surface client coordinates.</param>
    /// <param name="charIndex">Character index under the pointer, or the caret when <paramref name="keyboard"/> is true.</param>
    /// <param name="keyboard">True when the menu was opened from the keyboard.</param>
    public KryptonTextContextMenuEventArgs(Point screenLocation, Point clientLocation, int charIndex, bool keyboard)
    {
        ScreenLocation = screenLocation;
        ClientLocation = clientLocation;
        CharIndex = charIndex;
        Keyboard = keyboard;
    }

    /// <summary>Gets the menu location in screen coordinates.</summary>
    public Point ScreenLocation { get; }

    /// <summary>Gets the menu location in text-surface client coordinates.</summary>
    public Point ClientLocation { get; }

    /// <summary>Gets the character index under the pointer or at the caret.</summary>
    public int CharIndex { get; }

    /// <summary>Gets a value indicating the menu was opened from the keyboard.</summary>
    public bool Keyboard { get; }

    /// <summary>Gets or sets a value indicating that the subscriber showed a menu and the native menu should not open.</summary>
    public bool Handled { get; set; }
}

/// <summary>
/// Shared paint helper for the text-surface hooks. No work is done when nobody is subscribed.
/// </summary>
internal static class KryptonTextSurfaceHook
{
    /// <summary>
    /// Draws nothing itself. Raises <paramref name="handler"/> over a device context for <paramref name="windowHandle"/>.
    /// </summary>
    /// <param name="sender">Control that owns the text surface.</param>
    /// <param name="windowHandle">HWND of the native text surface.</param>
    /// <param name="handler">Subscriber. When null, this method returns.</param>
    internal static void Paint(object sender, IntPtr windowHandle, EventHandler<KryptonTextSurfacePaintEventArgs>? handler)
    {
        if (handler == null || windowHandle == IntPtr.Zero)
        {
            return;
        }

        var hdc = PI.GetDC(windowHandle);
        if (hdc == IntPtr.Zero)
        {
            return;
        }

        try
        {
            using (Graphics graphics = Graphics.FromHdc(hdc))
            {
                PI.GetClientRect(windowHandle, out PI.RECT rect);
                var client = new Rectangle(rect.left, rect.top, Math.Max(0, rect.right - rect.left), Math.Max(0, rect.bottom - rect.top));
                handler(sender, new KryptonTextSurfacePaintEventArgs(graphics, client));
            }
        }
        finally
        {
            PI.ReleaseDC(windowHandle, hdc);
        }
    }
}
