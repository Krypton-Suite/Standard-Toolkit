#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Shared replacement helper. Uses the control's own selection so rich text outside the span is left alone.</summary>
internal static class SpellCheckTextEdit
{
    public static void Replace(
        string text,
        int caret,
        int start,
        int length,
        string replacement,
        Action<int, int> select,
        Action<string> setSelectedText,
        Action<int> setCaret)
    {
        SpellCheckOffsets.Clamp(text, ref start, ref length);
        select(start, length);
        setSelectedText(replacement ?? string.Empty);
        int delta = (replacement?.Length ?? 0) - length;
        int newCaret;
        if (caret >= start + length)
        {
            newCaret = caret + delta;
        }
        else if (caret > start)
        {
            newCaret = start + (replacement?.Length ?? 0);
        }
        else
        {
            newCaret = caret;
        }

        if (newCaret < 0)
        {
            newCaret = 0;
        }

        setCaret(newCaret);
    }
}

/// <summary>Draws wavy or dotted marks under diagnostics. Colour is not the only difference: spelling is a wave and other kinds are dotted.</summary>
internal static class SpellCheckAdorner
{
    public static void Draw(Graphics graphics, Rectangle client, ISpellCheckerControlAdapter adapter, IReadOnlyList<SpellCheckIssue> issues)
    {
        if (graphics == null || adapter == null || issues == null || issues.Count == 0)
        {
            return;
        }

        int baseline = Math.Max(2, adapter.Control.Font.Height - 2);
        for (int i = 0; i < issues.Count; i++)
        {
            SpellCheckIssue issue = issues[i];
            Point start = adapter.GetPositionFromCharIndex(issue.Start);
            Point end = adapter.GetPositionFromCharIndex(issue.Start + issue.Length);
            int y = start.Y + baseline;
            int x2 = end.X;
            if (end.Y > start.Y + 2 || x2 <= start.X)
            {
                x2 = client.Right - 2;
            }

            if (x2 - start.X < 4)
            {
                x2 = start.X + 4;
            }

            using (var pen = new Pen(MarkColor(adapter.Control, issue.Kind), 1f))
            {
                if (issue.Kind == SpellCheckKind.Spelling || issue.Kind == SpellCheckKind.Contextual)
                {
                    DrawWave(graphics, pen, start.X, x2, y);
                }
                else
                {
                    pen.DashStyle = DashStyle.Dot;
                    graphics.DrawLine(pen, start.X, y, x2, y);
                }
            }
        }
    }

    private static void DrawWave(Graphics graphics, Pen pen, int x1, int x2, int y)
    {
        var points = new List<Point>();
        bool down = true;
        for (int x = x1; x <= x2; x += 2)
        {
            points.Add(new Point(x, down ? y : y + 2));
            down = !down;
        }

        if (points.Count >= 2)
        {
            graphics.DrawLines(pen, points.ToArray());
        }
    }

    private static Color MarkColor(Control control, SpellCheckKind kind)
    {
        if (SystemInformation.HighContrast)
        {
            return SystemColors.WindowFrame;
        }

        GlobalSpellCheckValues settings = GlobalSpellCheckValues.Default;
        Color chosen = kind == SpellCheckKind.Spelling
            ? settings.Spelling
            : kind == SpellCheckKind.Contextual
                ? settings.Contextual
                : settings.Grammar;
        if (!chosen.IsEmpty)
        {
            return chosen;
        }

        PaletteBase palette = PaletteFor(control);
        return kind == SpellCheckKind.Spelling
            ? palette.GetSpellCheckSpellingColor()
            : kind == SpellCheckKind.Contextual
                ? palette.GetSpellCheckContextualColor()
                : palette.GetSpellCheckGrammarColor();
    }

    private static PaletteBase PaletteFor(Control control)
    {
        for (Control? current = control; current != null; current = current.Parent)
        {
            switch (current)
            {
                case VisualControlBase visual:
                    return visual.GetResolvedPalette();
                case VisualContainerControlBase container:
                    return container.GetResolvedPalette();
                case VisualPanel panel:
                    return panel.GetResolvedPalette();
                case KryptonDataGridView grid when grid.GetResolvedPalette() is PaletteBase gridPalette:
                    return gridPalette;
                case VisualForm form:
                    return form.GetResolvedPalette();
            }
        }

        return KryptonManager.CurrentGlobalPalette;
    }

    /// <summary>Draws diagnostics under <paramref name="text"/> laid out in <paramref name="bounds"/>. <paramref name="owner"/> supplies the palette colours.</summary>
    public static void DrawOver(
        Graphics graphics,
        string text,
        Font font,
        Rectangle bounds,
        DataGridViewContentAlignment alignment,
        bool rightToLeft,
        IReadOnlyList<SpellCheckIssue> issues,
        Control owner)
    {
        if (graphics == null || font == null || owner == null || issues == null || issues.Count == 0 || string.IsNullOrEmpty(text))
        {
            return;
        }

        if (alignment == DataGridViewContentAlignment.NotSet)
        {
            alignment = DataGridViewContentAlignment.TopLeft;
        }

        bool right = rightToLeft ||
                     alignment == DataGridViewContentAlignment.TopRight ||
                     alignment == DataGridViewContentAlignment.MiddleRight ||
                     alignment == DataGridViewContentAlignment.BottomRight;
        bool center = !right &&
                      (alignment == DataGridViewContentAlignment.TopCenter ||
                       alignment == DataGridViewContentAlignment.MiddleCenter ||
                       alignment == DataGridViewContentAlignment.BottomCenter);
        bool bottom = alignment == DataGridViewContentAlignment.BottomLeft ||
                      alignment == DataGridViewContentAlignment.BottomCenter ||
                      alignment == DataGridViewContentAlignment.BottomRight;
        bool middle = alignment == DataGridViewContentAlignment.MiddleLeft ||
                      alignment == DataGridViewContentAlignment.MiddleCenter ||
                      alignment == DataGridViewContentAlignment.MiddleRight;
        var flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;
        Size full = TextRenderer.MeasureText(graphics, text, font, new Size(int.MaxValue, int.MaxValue), flags);
        int origin = right
            ? bounds.Right - full.Width
            : center
                ? bounds.Left + Math.Max(0, (bounds.Width - full.Width) / 2)
                : bounds.Left;
        int textTop = bottom
            ? bounds.Bottom - font.Height
            : middle
                ? bounds.Top + Math.Max(0, (bounds.Height - font.Height) / 2)
                : bounds.Top;
        int y = textTop + Math.Max(2, font.Height - 2);
        for (int i = 0; i < issues.Count; i++)
        {
            SpellCheckIssue issue = issues[i];
            int start = Math.Max(0, Math.Min(text.Length, issue.Start));
            int end = Math.Max(start, Math.Min(text.Length, issue.Start + issue.Length));
            int x1 = origin + TextRenderer.MeasureText(graphics, text.Substring(0, start), font, new Size(int.MaxValue, int.MaxValue), flags).Width;
            int x2 = origin + TextRenderer.MeasureText(graphics, text.Substring(0, end), font, new Size(int.MaxValue, int.MaxValue), flags).Width;
            if (x2 - x1 < 4)
            {
                x2 = x1 + 4;
            }

            using (var pen = new Pen(MarkColor(owner, issue.Kind), 1f))
            {
                if (issue.Kind == SpellCheckKind.Spelling || issue.Kind == SpellCheckKind.Contextual)
                {
                    DrawWave(graphics, pen, x1, x2, y);
                }
                else
                {
                    pen.DashStyle = DashStyle.Dot;
                    graphics.DrawLine(pen, x1, y, x2, y);
                }
            }
        }
    }
}

internal sealed class KryptonTextBoxSpellCheckAdapter : ISpellCheckerControlAdapter
{
    private readonly KryptonTextBox _box;

    public KryptonTextBoxSpellCheckAdapter(KryptonTextBox box) =>
        _box = box ?? ThrowHelper.ThrowArgumentNullException(box);

    public Control Control => _box;

    public bool CanCheck => _box.Enabled && !_box.ReadOnly && !_box.UseSystemPasswordChar && _box.PasswordChar == '\0';

    public string GetText() => _box.Text ?? string.Empty;

    public void GetSelection(out int start, out int length)
    {
        start = _box.SelectionStart;
        length = _box.SelectionLength;
    }

    public void Replace(int start, int length, string replacement)
    {
        int caret = _box.SelectionStart;
        SpellCheckTextEdit.Replace(GetText(), caret, start, length, replacement, _box.Select, value => _box.SelectedText = value, value => _box.SelectionStart = value);
        _box.SelectionLength = 0;
    }

    public int GetCharIndexFromClientPoint(Point clientPoint) => _box.GetCharIndexFromPosition(clientPoint);

    public Point GetPositionFromCharIndex(int index) => _box.GetPositionFromCharIndex(Math.Max(0, index));

    public event EventHandler? TextChanged
    {
        add => _box.TextChanged += value;
        remove => _box.TextChanged -= value;
    }

    public void ApplyDiagnostics(IReadOnlyList<SpellCheckIssue> issues) => _box.TextBox.Invalidate();

    public void ClearDiagnostics() => _box.TextBox.Invalidate();
}

internal sealed class KryptonRichTextBoxSpellCheckAdapter : ISpellCheckerControlAdapter
{
    private readonly KryptonRichTextBox _box;

    public KryptonRichTextBoxSpellCheckAdapter(KryptonRichTextBox box) =>
        _box = box ?? ThrowHelper.ThrowArgumentNullException(box);

    public Control Control => _box;

    public bool CanCheck => _box.Enabled && !_box.ReadOnly;

    public string GetText() => _box.Text ?? string.Empty;

    public void GetSelection(out int start, out int length)
    {
        start = _box.SelectionStart;
        length = _box.SelectionLength;
    }

    public void Replace(int start, int length, string replacement)
    {
        int caret = _box.SelectionStart;
        SpellCheckTextEdit.Replace(GetText(), caret, start, length, replacement, _box.Select, value => _box.SelectedText = value, value => _box.SelectionStart = value);
        _box.SelectionLength = 0;
    }

    public int GetCharIndexFromClientPoint(Point clientPoint) => _box.GetCharIndexFromPosition(clientPoint);

    public Point GetPositionFromCharIndex(int index) => _box.GetPositionFromCharIndex(Math.Max(0, index));

    public event EventHandler? TextChanged
    {
        add => _box.TextChanged += value;
        remove => _box.TextChanged -= value;
    }

    public void ApplyDiagnostics(IReadOnlyList<SpellCheckIssue> issues) => _box.RichTextBox.Invalidate();

    public void ClearDiagnostics() => _box.RichTextBox.Invalidate();
}

internal sealed class KryptonComboBoxSpellCheckAdapter : ISpellCheckerControlAdapter
{
    private readonly KryptonComboBox _box;

    public KryptonComboBoxSpellCheckAdapter(KryptonComboBox box) =>
        _box = box ?? ThrowHelper.ThrowArgumentNullException(box);

    public Control Control => _box;

    public bool CanCheck => _box.Enabled && _box.DropDownStyle != ComboBoxStyle.DropDownList;

    public string GetText() => _box.Text ?? string.Empty;

    public void GetSelection(out int start, out int length)
    {
        if (_box.DropDownStyle == ComboBoxStyle.DropDownList)
        {
            start = 0;
            length = 0;
            return;
        }

        start = _box.SelectionStart;
        length = _box.SelectionLength;
    }

    public void Replace(int start, int length, string replacement)
    {
        if (_box.DropDownStyle == ComboBoxStyle.DropDownList)
        {
            return;
        }

        int caret = _box.SelectionStart;
        SpellCheckTextEdit.Replace(GetText(), caret, start, length, replacement, _box.Select, value => _box.SelectedText = value, value => _box.SelectionStart = value);
        _box.SelectionLength = 0;
    }

    public int GetCharIndexFromClientPoint(Point clientPoint) => _box.CharIndexFromText(clientPoint, false);

    public Point GetPositionFromCharIndex(int index)
    {
        string text = GetText();
        if (index < 0)
        {
            index = 0;
        }

        if (index > text.Length)
        {
            index = text.Length;
        }

        Size size = TextRenderer.MeasureText(
            text.Substring(0, index),
            _box.Font,
            new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        return new Point(size.Width, 0);
    }

    public event EventHandler? TextChanged
    {
        add => _box.TextChanged += value;
        remove => _box.TextChanged -= value;
    }

    public void ApplyDiagnostics(IReadOnlyList<SpellCheckIssue> issues) => _box.Invalidate(true);

    public void ClearDiagnostics() => _box.Invalidate(true);
}

/// <summary>Adapter for the live grid editor only. Idle cells are not wrapped by this type.</summary>
internal sealed class TextBoxSpellCheckAdapter : ISpellCheckerControlAdapter
{
    private readonly TextBox _box;

    public TextBoxSpellCheckAdapter(TextBox box) =>
        _box = box ?? ThrowHelper.ThrowArgumentNullException(box);

    public Control Control => _box;

    public bool CanCheck => _box.Enabled && !_box.ReadOnly && _box.PasswordChar == '\0';

    public string GetText() => _box.Text ?? string.Empty;

    public void GetSelection(out int start, out int length)
    {
        start = _box.SelectionStart;
        length = _box.SelectionLength;
    }

    public void Replace(int start, int length, string replacement)
    {
        int caret = _box.SelectionStart;
        SpellCheckTextEdit.Replace(GetText(), caret, start, length, replacement, _box.Select, value => _box.SelectedText = value, value => _box.SelectionStart = value);
        _box.SelectionLength = 0;
    }

    public int GetCharIndexFromClientPoint(Point clientPoint) => _box.GetCharIndexFromPosition(clientPoint);

    public Point GetPositionFromCharIndex(int index) => _box.GetPositionFromCharIndex(Math.Max(0, index));

    public event EventHandler? TextChanged
    {
        add => _box.TextChanged += value;
        remove => _box.TextChanged -= value;
    }

    public void ApplyDiagnostics(IReadOnlyList<SpellCheckIssue> issues) => _box.Invalidate();

    public void ClearDiagnostics() => _box.Invalidate();
}
