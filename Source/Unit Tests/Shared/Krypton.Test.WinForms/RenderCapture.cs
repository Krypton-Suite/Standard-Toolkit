#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

namespace Krypton.Test.WinForms;

/// <summary>
/// Captures a control with <see cref="Control.DrawToBitmap(Bitmap, Rectangle)"/>.
/// </summary>
public static class RenderCapture
{
    /// <summary>
    /// Draws <paramref name="control"/> into a bitmap the size of its client area.
    /// </summary>
    public static Bitmap Capture(Control control)
    {
        if (control == null)
        {
            throw new ArgumentNullException(nameof(control));
        }

        UiThread.EnsureHandle(control);
        var width = Math.Max(1, control.ClientSize.Width);
        var height = Math.Max(1, control.ClientSize.Height);
        var bitmap = new Bitmap(width, height);
        control.DrawToBitmap(bitmap, new Rectangle(0, 0, width, height));
        return bitmap;
    }

    /// <summary>
    /// Counts pixels whose colour differs between two equal-sized bitmaps.
    /// </summary>
    public static int CountDifferentPixels(Bitmap left, Bitmap right)
    {
        if (left == null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right == null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        if (left.Width != right.Width || left.Height != right.Height)
        {
            throw new ArgumentException("Bitmaps must be the same size.");
        }

        var different = 0;
        for (var y = 0; y < left.Height; y++)
        {
            for (var x = 0; x < left.Width; x++)
            {
                if (left.GetPixel(x, y).ToArgb() != right.GetPixel(x, y).ToArgb())
                {
                    different++;
                }
            }
        }

        return different;
    }

    /// <summary>
    /// Average X of pixels that are not the given background, or -1 when none qualify.
    /// </summary>
    public static double InkCenterX(Bitmap bitmap, Color background)
    {
        if (bitmap == null)
        {
            throw new ArgumentNullException(nameof(bitmap));
        }

        long sum = 0;
        var count = 0;
        var backgroundArgb = background.ToArgb();
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                if (bitmap.GetPixel(x, y).ToArgb() != backgroundArgb)
                {
                    sum += x;
                    count++;
                }
            }
        }

        return count == 0 ? -1d : sum / (double)count;
    }
}
