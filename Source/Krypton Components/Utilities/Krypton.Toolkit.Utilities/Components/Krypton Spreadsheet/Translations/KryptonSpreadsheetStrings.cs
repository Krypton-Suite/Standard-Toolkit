#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Localisable text for <see cref="KryptonSpreadsheet"/>.</summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class KryptonSpreadsheetStrings : GlobalId
{
    private const string DefaultReady = "Ready";
    private const string DefaultCut = "Cut";
    private const string DefaultCopy = "Copy";
    private const string DefaultPaste = "Paste";
    private const string DefaultPasteValues = "Paste values";
    private const string DefaultPasteFormulas = "Paste formulas";
    private const string DefaultPasteFormats = "Paste formatting";
    private const string DefaultInsertRow = "Insert row";
    private const string DefaultInsertColumn = "Insert column";
    private const string DefaultDeleteRow = "Delete row";
    private const string DefaultDeleteColumn = "Delete column";
    private const string DefaultClear = "Clear contents";
    private const string DefaultClearFormats = "Clear formatting";
    private const string DefaultSortAscending = "Sort ascending";
    private const string DefaultSortDescending = "Sort descending";
    private const string DefaultFilter = "Filter by this value";
    private const string DefaultClearFilter = "Clear filter";
    private const string DefaultRename = "Rename";
    private const string DefaultDeleteSheet = "Delete";
    private const string DefaultHideSheet = "Hide";
    private const string DefaultInsertSheet = "Insert";

    /// <summary>Initializes strings to their defaults.</summary>
    public KryptonSpreadsheetStrings() => Reset();

    /// <inheritdoc />
    public override string ToString() => IsDefault ? string.Empty : "Modified";

    /// <summary>Gets a value indicating that every string is still the factory value.</summary>
    [Browsable(false)]
    public bool IsDefault =>
        Ready == DefaultReady && Cut == DefaultCut && Copy == DefaultCopy && Paste == DefaultPaste
        && PasteValues == DefaultPasteValues && PasteFormulas == DefaultPasteFormulas && PasteFormats == DefaultPasteFormats
        && InsertRow == DefaultInsertRow && InsertColumn == DefaultInsertColumn && DeleteRow == DefaultDeleteRow
        && DeleteColumn == DefaultDeleteColumn && ClearContents == DefaultClear && ClearFormatting == DefaultClearFormats
        && SortAscending == DefaultSortAscending && SortDescending == DefaultSortDescending && FilterEquals == DefaultFilter
        && ClearFilter == DefaultClearFilter && RenameSheet == DefaultRename && DeleteSheet == DefaultDeleteSheet
        && HideSheet == DefaultHideSheet && InsertSheet == DefaultInsertSheet;

    /// <summary>Status text when the sheet is idle.</summary>
    [DefaultValue(DefaultReady)]
    public string Ready { get; set; } = DefaultReady;

    /// <summary>Cut command.</summary>
    [DefaultValue(DefaultCut)]
    public string Cut { get; set; } = DefaultCut;

    /// <summary>Copy command.</summary>
    [DefaultValue(DefaultCopy)]
    public string Copy { get; set; } = DefaultCopy;

    /// <summary>Paste command.</summary>
    [DefaultValue(DefaultPaste)]
    public string Paste { get; set; } = DefaultPaste;

    /// <summary>Paste values command.</summary>
    [DefaultValue(DefaultPasteValues)]
    public string PasteValues { get; set; } = DefaultPasteValues;

    /// <summary>Paste formulas command.</summary>
    [DefaultValue(DefaultPasteFormulas)]
    public string PasteFormulas { get; set; } = DefaultPasteFormulas;

    /// <summary>Paste formatting command.</summary>
    [DefaultValue(DefaultPasteFormats)]
    public string PasteFormats { get; set; } = DefaultPasteFormats;

    /// <summary>Insert row command.</summary>
    [DefaultValue(DefaultInsertRow)]
    public string InsertRow { get; set; } = DefaultInsertRow;

    /// <summary>Insert column command.</summary>
    [DefaultValue(DefaultInsertColumn)]
    public string InsertColumn { get; set; } = DefaultInsertColumn;

    /// <summary>Delete row command.</summary>
    [DefaultValue(DefaultDeleteRow)]
    public string DeleteRow { get; set; } = DefaultDeleteRow;

    /// <summary>Delete column command.</summary>
    [DefaultValue(DefaultDeleteColumn)]
    public string DeleteColumn { get; set; } = DefaultDeleteColumn;

    /// <summary>Clear contents command.</summary>
    [DefaultValue(DefaultClear)]
    public string ClearContents { get; set; } = DefaultClear;

    /// <summary>Clear formatting command.</summary>
    [DefaultValue(DefaultClearFormats)]
    public string ClearFormatting { get; set; } = DefaultClearFormats;

    /// <summary>Sort ascending command.</summary>
    [DefaultValue(DefaultSortAscending)]
    public string SortAscending { get; set; } = DefaultSortAscending;

    /// <summary>Sort descending command.</summary>
    [DefaultValue(DefaultSortDescending)]
    public string SortDescending { get; set; } = DefaultSortDescending;

    /// <summary>Filter command.</summary>
    [DefaultValue(DefaultFilter)]
    public string FilterEquals { get; set; } = DefaultFilter;

    /// <summary>Clear filter command.</summary>
    [DefaultValue(DefaultClearFilter)]
    public string ClearFilter { get; set; } = DefaultClearFilter;

    /// <summary>Rename sheet command.</summary>
    [DefaultValue(DefaultRename)]
    public string RenameSheet { get; set; } = DefaultRename;

    /// <summary>Delete sheet command.</summary>
    [DefaultValue(DefaultDeleteSheet)]
    public string DeleteSheet { get; set; } = DefaultDeleteSheet;

    /// <summary>Hide sheet command.</summary>
    [DefaultValue(DefaultHideSheet)]
    public string HideSheet { get; set; } = DefaultHideSheet;

    /// <summary>Insert sheet command.</summary>
    [DefaultValue(DefaultInsertSheet)]
    public string InsertSheet { get; set; } = DefaultInsertSheet;

    /// <summary>Restores the factory strings.</summary>
    public void Reset()
    {
        Ready = DefaultReady;
        Cut = DefaultCut;
        Copy = DefaultCopy;
        Paste = DefaultPaste;
        PasteValues = DefaultPasteValues;
        PasteFormulas = DefaultPasteFormulas;
        PasteFormats = DefaultPasteFormats;
        InsertRow = DefaultInsertRow;
        InsertColumn = DefaultInsertColumn;
        DeleteRow = DefaultDeleteRow;
        DeleteColumn = DefaultDeleteColumn;
        ClearContents = DefaultClear;
        ClearFormatting = DefaultClearFormats;
        SortAscending = DefaultSortAscending;
        SortDescending = DefaultSortDescending;
        FilterEquals = DefaultFilter;
        ClearFilter = DefaultClearFilter;
        RenameSheet = DefaultRename;
        DeleteSheet = DefaultDeleteSheet;
        HideSheet = DefaultHideSheet;
        InsertSheet = DefaultInsertSheet;
    }
}
