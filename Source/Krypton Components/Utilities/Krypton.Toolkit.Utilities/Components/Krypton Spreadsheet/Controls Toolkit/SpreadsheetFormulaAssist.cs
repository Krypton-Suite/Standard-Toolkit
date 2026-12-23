#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Private function-name list shown while a formula is typed.</summary>
internal sealed class SpreadsheetFormulaAssist
{
    private readonly KryptonSpreadsheet _owner;
    private readonly KryptonListBox _list = new KryptonListBox();
    private Control? _editor;
    private int _tokenStart;
    private int _tokenLength;

    public SpreadsheetFormulaAssist(KryptonSpreadsheet owner)
    {
        _owner = owner;
        _list.Visible = false;
        _list.TabStop = true;
        _list.MouseDown += OnListMouseDown;
        owner.Controls.Add(_list);
    }

    public bool IsOpen => _list.Visible;

    public bool ContainsFocus => _list.ContainsFocus;

    public bool PointerOver => _list.Visible && _list.RectangleToScreen(_list.ClientRectangle).Contains(Control.MousePosition);

    public void Attach(Control editor)
    {
        _editor = editor;
    }

    public void Update(string text, int caret)
    {
        if (_editor == null || _owner.Workbook == null || string.IsNullOrEmpty(text) || text[0] != '=' || caret < 1)
        {
            Hide();
            return;
        }

        var end = Math.Min(caret, text.Length);
        var start = end;
        while (start > 0 && (char.IsLetterOrDigit(text[start - 1]) || text[start - 1] == '_' || text[start - 1] == '.'))
        {
            start--;
        }

        if (start == end || start > 0 && (char.IsLetterOrDigit(text[start - 1]) || text[start - 1] == '!'))
        {
            Hide();
            return;
        }

        var prefix = text.Substring(start, end - start);
        var matches = new List<string>();
        foreach (var name in _owner.Workbook!.Functions.Names)
        {
            if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(name);
            }
        }

        foreach (var sheet in _owner.Workbook.Worksheets)
        {
            foreach (var table in sheet.Tables)
            {
                if (table.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    matches.Add(table.Name);
                }
            }
        }

        matches.Sort(StringComparer.OrdinalIgnoreCase);
        _list.Items.Clear();
        foreach (var name in matches)
        {
            _list.Items.Add(name);
        }

        if (_list.Items.Count == 0)
        {
            Hide();
            return;
        }

        _tokenStart = start;
        _tokenLength = end - start;
        _list.SelectedIndex = 0;
        var height = Math.Min(8, _list.Items.Count) * 18 + 4;
        var width = Math.Max(140, _editor.Width / 3);
        var screen = _editor.PointToScreen(new Point(0, _editor.Height));
        var location = _owner.PointToClient(screen);
        if (location.Y + height > _owner.ClientSize.Height)
        {
            location.Y = Math.Max(0, location.Y - _editor.Height - height);
        }

        _list.SetBounds(location.X, location.Y, width, height);
        _list.Visible = true;
        _list.BringToFront();
    }

    public bool HandleKey(KeyEventArgs e)
    {
        if (!_list.Visible)
        {
            return false;
        }

        if (e.KeyCode == Keys.Down)
        {
            _list.SelectedIndex = Math.Min(_list.Items.Count - 1, _list.SelectedIndex + 1);
            return true;
        }

        if (e.KeyCode == Keys.Up)
        {
            _list.SelectedIndex = Math.Max(0, _list.SelectedIndex - 1);
            return true;
        }

        if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
        {
            Accept();
            return true;
        }

        if (e.KeyCode == Keys.Escape)
        {
            Hide();
            return true;
        }

        return false;
    }

    public void Hide()
    {
        _list.Visible = false;
    }

    private void OnListMouseDown(object? sender, MouseEventArgs e)
    {
        var index = _list.IndexFromPoint(e.Location);
        if (index >= 0)
        {
            _list.SelectedIndex = index;
        }

        Accept();
    }

    private bool IsTableName(string name)
    {
        if (_owner.Workbook == null)
        {
            return false;
        }

        foreach (var sheet in _owner.Workbook.Worksheets)
        {
            if (sheet.FindTable(name) != null)
            {
                return true;
            }
        }

        return false;
    }

    private void Accept()
    {
        if (_editor == null || _list.SelectedItem == null)
        {
            Hide();
            return;
        }

        var name = _list.SelectedItem.ToString() ?? string.Empty;
        var text = _editor.Text ?? string.Empty;
        var insert = IsTableName(name) ? name : name + "(";
        var next = text.Substring(0, _tokenStart) + insert + text.Substring(Math.Min(text.Length, _tokenStart + _tokenLength));
        _editor.Text = next;
        if (_editor is KryptonTextBox box)
        {
            box.SelectionStart = _tokenStart + insert.Length;
            box.SelectionLength = 0;
        }
        else if (_editor is TextBox native)
        {
            native.SelectionStart = _tokenStart + insert.Length;
            native.SelectionLength = 0;
        }

        Hide();
        _editor.Focus();
    }
}
