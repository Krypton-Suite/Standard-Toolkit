#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Drop-down body for <see cref="KryptonCountryChooser"/>: search, list, optional details, and optional map.
/// </summary>
internal sealed class KryptonCountryChooserDropDown : UserControl, IKryptonDropDownUserControl, IKryptonDropDownFilterable
{
    private readonly KryptonCountryChooser _owner;
    private readonly KryptonTextBox _search;
    private readonly KryptonListBox _list;
    private readonly KryptonLabel _details;
    private readonly KryptonLabel _empty;
    private readonly KryptonWorldMap _map;
    private bool _suppressSearch;
    private bool _suppressMap;

    /// <summary>Raised when the user picks a country.</summary>
    public event EventHandler<KryptonDropDownCommitEventArgs>? CommitValue;

    /// <summary>Raised when the popup should close without a new commit.</summary>
    public event EventHandler? RequestClose;

    internal KryptonCountryChooserDropDown(KryptonCountryChooser owner)
    {
        _owner = owner;
        DoubleBuffered = true;

        _search = new KryptonTextBox { Dock = DockStyle.Top, TabIndex = 0 };
        _search.TextChanged += OnSearchTextChanged;
        _search.KeyDown += OnSearchKeyDown;

        _details = new KryptonLabel { Dock = DockStyle.Bottom, AutoSize = false, Height = 36, TabStop = false };

        _empty = new KryptonLabel { Dock = DockStyle.Top, AutoSize = false, Height = 28, Visible = false, TabStop = false };

        _list = new KryptonListBox { Dock = DockStyle.Fill, TabIndex = 1 };
        _list.SelectedIndexChanged += OnListSelectedIndexChanged;
        // KryptonListBox forwards the inner list's Click, not MouseClick.
        _list.Click += OnListClick;
        _list.KeyDown += OnListKeyDown;

        _map = new KryptonWorldMap { Visible = false, TabStop = false };
        _map.SelectedCountryChanged += OnMapSelectedCountryChanged;

        Controls.Add(_list);
        Controls.Add(_empty);
        Controls.Add(_details);
        Controls.Add(_search);
        Controls.Add(_map);
        ApplyChrome();
    }

    internal string? SearchText => _search.Text ?? string.Empty;

    internal void ApplyChrome()
    {
        _search.Visible = _owner.Values.ShowSearchBox;
        _search.CueHint.CueHintText = _owner.Values.Strings.SearchCue;
        _details.Visible = _owner.Values.ShowToolTips;
        _empty.Text = _owner.Values.Strings.NoMatches;
        _map.Visible = _owner.Values.ShowWorldMap;
        _map.Values.ShowTooltip = _owner.Values.ShowToolTips;
        _map.Values.ColorCountries = _owner.Values.MapColorCountries;
        _map.Values.AllowZoom = _owner.Values.MapAllowZoom;
        _map.Values.ShowSatellite = _owner.Values.MapShowSatellite;
        switch (_owner.Values.MapPlacement)
        {
            case CountryMapPlacement.Left:
                _map.Dock = DockStyle.Left;
                _map.Width = Math.Max(80, _owner.Values.MapWidth);
                break;
            case CountryMapPlacement.Above:
                _map.Dock = DockStyle.Top;
                _map.Height = Math.Max(60, _owner.Values.MapHeight);
                break;
            case CountryMapPlacement.Below:
                _map.Dock = DockStyle.Bottom;
                _map.Height = Math.Max(60, _owner.Values.MapHeight);
                break;
            default:
                _map.Dock = DockStyle.Right;
                _map.Width = Math.Max(80, _owner.Values.MapWidth);
                break;
        }

        RefreshList();
    }

    internal void MoveSelection(int delta)
    {
        if (_list.Items.Count == 0)
        {
            return;
        }

        int next = _list.SelectedIndex < 0 ? (delta < 0 ? _list.Items.Count - 1 : 0) : _list.SelectedIndex + delta;
        if (next < 0)
        {
            next = 0;
        }
        else if (next >= _list.Items.Count)
        {
            next = _list.Items.Count - 1;
        }

        _list.SelectedIndex = next;
    }

    internal void MovePage(int direction)
    {
        int page = 8;
        if (_list.Items.Count > 0)
        {
            int itemHeight = Math.Max(1, _list.GetItemHeight(0));
            page = Math.Max(1, _list.ClientSize.Height / itemHeight);
        }

        MoveSelection(direction * page);
    }

    internal void SelectEdge(bool end)
    {
        if (_list.Items.Count == 0)
        {
            return;
        }

        _list.SelectedIndex = end ? _list.Items.Count - 1 : 0;
    }

    internal void ClearSearch()
    {
        _search.Clear();
    }

    internal void SyncMap()
    {
        _suppressMap = true;
        try
        {
            _map.SetSelectedCodeSilently(_owner.Values.SelectedCountryCode);
        }
        finally
        {
            _suppressMap = false;
        }
    }

    /// <inheritdoc />
    public Size GetPreferredDropSize(Size proposedSize)
    {
        int width = Math.Max(proposedSize.Width, 260);
        int height = Math.Max(proposedSize.Height, 220);
        if (_owner.Values.ShowWorldMap)
        {
            if (_owner.Values.MapPlacement == CountryMapPlacement.Left || _owner.Values.MapPlacement == CountryMapPlacement.Right)
            {
                width = Math.Max(width, _owner.Values.MapWidth + 240);
            }
            else
            {
                height = Math.Max(height, _owner.Values.MapHeight + 180);
            }
        }

        int rows = Math.Max(3, _owner.Values.MaxVisibleItems);
        height = Math.Max(height, 36 + (_details.Visible ? _details.Height : 0) + (rows * 22));
        return new Size(width, height);
    }

    /// <inheritdoc />
    public void OnDropDownOpening(object owner)
    {
        ApplyChrome();
        SyncMap();
        SelectCurrent();
    }

    /// <inheritdoc />
    public void OnDropDownOpened(object owner)
    {
        if (_search.Visible)
        {
            _search.Focus();
        }
        else
        {
            _list.Focus();
        }
    }

    /// <inheritdoc />
    public void OnDropDownClosing(object owner, ref bool cancel)
    {
    }

    /// <inheritdoc />
    public void OnDropDownClosed(object owner)
    {
    }

    /// <inheritdoc />
    public bool ApplyFilter(string? text)
    {
        _suppressSearch = true;
        try
        {
            _search.Text = text ?? string.Empty;
        }
        finally
        {
            _suppressSearch = false;
        }

        RefreshList();
        return _list.Items.Count > 0;
    }

    /// <inheritdoc />
    public void NavigateSelection(int direction) => MoveSelection(direction);

    /// <inheritdoc />
    public bool CommitSelection() => CommitSelected(keepOpen: !_owner.Values.AutoCloseOnSelection);

    private void RefreshList()
    {
        string previous = CurrentCode();
        _list.BeginUpdate();
        try
        {
            _list.Items.Clear();
            IReadOnlyList<CountryInfo> matches = _owner.Values.Repository.Search(_search.Text);
            foreach (var country in matches)
            {
                if (_owner.Accepts(country))
                {
                    _list.Items.Add(new CountryListItem(_owner, country));
                }
            }
        }
        finally
        {
            _list.EndUpdate();
        }

        _empty.Visible = _list.Items.Count == 0;
        if (!string.IsNullOrEmpty(previous))
        {
            SelectCode(previous);
        }
        else if (_list.Items.Count > 0 && _list.SelectedIndex < 0)
        {
            _list.SelectedIndex = 0;
        }

        UpdateDetails();
    }

    private void SelectCurrent()
    {
        if (!SelectCode(_owner.Values.SelectedCountryCode) && _list.Items.Count > 0)
        {
            _list.SelectedIndex = 0;
        }
    }

    private bool SelectCode(string? alpha2Code)
    {
        if (string.IsNullOrEmpty(alpha2Code))
        {
            return false;
        }

        for (int i = 0; i < _list.Items.Count; i++)
        {
            if (_list.Items[i] is CountryListItem item
                && string.Equals(item.Country.Alpha2Code, alpha2Code, StringComparison.OrdinalIgnoreCase))
            {
                _list.SelectedIndex = i;
                return true;
            }
        }

        return false;
    }

    private string CurrentCode()
    {
        return _list.SelectedItem is CountryListItem item ? item.Country.Alpha2Code : string.Empty;
    }

    private void UpdateDetails()
    {
        _details.Text = _list.SelectedItem is CountryListItem item ? _owner.Describe(item.Country) : string.Empty;
    }

    private bool CommitSelected(bool keepOpen)
    {
        if (!(_list.SelectedItem is CountryListItem item))
        {
            return false;
        }

        CommitValue?.Invoke(this, new KryptonDropDownCommitEventArgs(item.Country, _owner.FormatCountry(item.Country))
        {
            KeepOpen = keepOpen
        });
        return true;
    }

    private void OnSearchTextChanged(object? sender, EventArgs e)
    {
        if (_suppressSearch)
        {
            return;
        }

        RefreshList();
        _owner.RaiseSearchTextChanged();
    }

    private void OnSearchKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Down)
        {
            MoveSelection(1);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Up)
        {
            MoveSelection(-1);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Home)
        {
            SelectEdge(false);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.End)
        {
            SelectEdge(true);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.PageDown)
        {
            MovePage(1);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.PageUp)
        {
            MovePage(-1);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Enter)
        {
            CommitSelected(!_owner.Values.AutoCloseOnSelection);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Escape)
        {
            RequestClose?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e is { Control: true, KeyCode: Keys.Back })
        {
            ClearSearch();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e is { Control: true, KeyCode: Keys.Delete })
        {
            ClearCommittedSelection();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void OnListKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            CommitSelected(!_owner.Values.AutoCloseOnSelection);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Escape)
        {
            RequestClose?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e is { Control: true, KeyCode: Keys.Delete })
        {
            ClearCommittedSelection();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e is { Control: true, KeyCode: Keys.Back })
        {
            ClearSearch();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void OnListClick(object? sender, EventArgs e)
    {
        // The inner list selects the row on mouse down, then forwards Click. MouseClick on this control does not run.
        if (_list.SelectedIndex < 0)
        {
            return;
        }

        CommitSelected(!_owner.Values.AutoCloseOnSelection);
    }

    private void ClearCommittedSelection()
    {
        if (_owner.Values.AllowNullSelection)
        {
            _owner.Values.SelectedCountry = null;
        }
    }

    private void OnListSelectedIndexChanged(object? sender, EventArgs e) => UpdateDetails();

    private void OnMapSelectedCountryChanged(object? sender, EventArgs e)
    {
        if (_suppressMap || string.IsNullOrEmpty(_map.Values.SelectedCountryCode))
        {
            return;
        }

        CountryInfo? country = _owner.Values.Repository.GetByAlpha2(_map.Values.SelectedCountryCode);
        if (country == null || !_owner.Accepts(country))
        {
            return;
        }

        SelectCode(country.Alpha2Code);
        CommitSelected(!_owner.Values.AutoCloseOnSelection);
    }
}
