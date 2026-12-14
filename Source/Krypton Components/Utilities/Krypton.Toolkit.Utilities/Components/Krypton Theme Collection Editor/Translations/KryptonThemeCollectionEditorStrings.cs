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
/// Localisable strings for <see cref="KryptonThemeCollectionEditor"/>.
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class KryptonThemeCollectionEditorStrings : GlobalId
{
    private const string DefaultWindowTitle = @"Manage .ktheme collection";
    private const string DefaultCollectionFileLabel = @"Collection file";
    private const string DefaultBrowse = @"Browse...";
    private const string DefaultCollectionNameLabel = @"Collection name";
    private const string DefaultSaveName = @"Save name";
    private const string DefaultThemesLabel = @"Themes in collection";
    private const string DefaultExtract = @"Extract...";
    private const string DefaultAdd = @"Add...";
    private const string DefaultRemove = @"Remove";
    private const string DefaultEdit = @"Edit";
    private const string DefaultClose = @"Close";
    private const string DefaultViewDetails = @"Details";
    private const string DefaultViewLargeIcons = @"Large icons";
    private const string DefaultViewSmallIcons = @"Small icons";
    private const string DefaultViewList = @"List";
    private const string DefaultViewTiles = @"Tiles";
    private const string DefaultColumnTheme = @"Theme";
    private const string DefaultColumnFolder = @"Folder";
    private const string DefaultStatusChooseThenAdd = @"Choose a .ktheme collection, then add .kthemex files.";
    private const string DefaultCollectionMissing = @"The collection file does not exist yet. Add a theme to create it.";
    private const string DefaultOpenCollectionTitle = @"Open .ktheme collection";
    private const string DefaultCreateCollectionTitle = @"Create .ktheme collection";
    private const string DefaultThemeContainerFilter = @"Krypton theme containers (*.ktheme)|*.ktheme";
    private const string DefaultAllFilesFilter = @"All files (*.*)|*.*";
    private const string DefaultCollectionFileStem = @"Themes";
    private const string DefaultAddThemeBeforeSavingName = @"Add a theme before saving the collection name.";
    private const string DefaultSavedArchiveNameFormat = @"Saved archive name '{0}'.";
    private const string DefaultSavedCollectionNameFormat = @"Saved collection name '{0}'.";
    private const string DefaultSaveArchiveNameTitle = @"Save archive name";
    private const string DefaultSaveCollectionNameTitle = @"Save collection name";
    private const string DefaultAddThemesTitle = @"Add themes";
    private const string DefaultNoThemesAdded = @"No themes were added.";
    private const string DefaultAddedFilesFormat = @"Added {0} file(s).";
    private const string DefaultSelectThemeToRemove = @"Select a theme to remove.";
    private const string DefaultRemovedThemeFormat = @"Removed '{0}'.";
    private const string DefaultRemoveFromCollectionTitle = @"Remove from collection";
    private const string DefaultChooseCollectionFirst = @"Choose a .ktheme collection first.";
    private const string DefaultSelectThemeToEdit = @"Select a theme to edit.";
    private const string DefaultStoredFileHasNoTheme = @"That stored file does not contain a palette theme.";
    private const string DefaultOpenedArchiveFormat = @"Opened '{0}'. Save writes that file back into the archive.";
    private const string DefaultOpenedCollectionFormat = @"Opened '{0}'. Save writes it back into the collection.";
    private const string DefaultSelectThemeTitle = @"Select collection theme";
    private const string DefaultSelectThemePromptFormat = @"'{0}' contains {1} themes. Choose one to edit.";
    private const string DefaultOk = @"OK";
    private const string DefaultCancel = @"Cancel";
    private const string DefaultExtractTitle = @"Extract to folder";
    private const string DefaultExtractedFormat = @"Extracted to '{0}'.";
    private const string DefaultExtractErrorTitle = @"Extract to folder";
    private const string DefaultReplaceExistingTheme = @"Replace the existing theme?";
    private const string DefaultDuplicateThemeTitle = @"Duplicate theme";
    private const string DefaultAddToCollectionTitle = @"Add to collection";
    private const string DefaultReplaceExistingFile = @"Replace the existing file?";
    private const string DefaultDuplicateArchiveFileTitle = @"Duplicate archive file";
    private const string DefaultAddToArchiveTitle = @"Add to archive";
    private const string DefaultArchiveFileCountFormat = @"{0} file(s) in this version 2 archive.";
    private const string DefaultCollectionKindCollection = @"collection";
    private const string DefaultCollectionKindSingle = @"single theme";
    private const string DefaultThemeCountFormat = @"{0} theme(s) in this {1}.";
    private const string DefaultOpenCollectionErrorTitle = @"Open collection";
    private const string DefaultDragThemeTitle = @"Drag theme";
    private const string DefaultDragCopiedButStayed = @"The file was copied out and the theme stayed in the collection.";
    private const string DefaultReorderTitle = @"Reorder collection";
    private const string DefaultMovedFormat = @"Moved '{0}'.";
    private const string DefaultMoveToEndFormat = @"Move '{0}' to the end.";
    private const string DefaultMoveBeforeFormat = @"Move '{0}'. '{1}' will sit after it.";
    private const string DefaultParentItem = @"..";
    private const string DefaultParentTooltipFormat = @"Up to {0}.";
    private const string DefaultOpenFolderStatusFormat = @"{0} - {1}";

    /// <summary>Initializes a new instance of the <see cref="KryptonThemeCollectionEditorStrings"/> class.</summary>
    public KryptonThemeCollectionEditorStrings() => Reset();

    /// <inheritdoc />
    public override string ToString() => !IsDefault ? @"Modified" : string.Empty;

    /// <summary>Gets a value indicating whether all values are default.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDefault =>
        WindowTitle == DefaultWindowTitle
        && CollectionFileLabel == DefaultCollectionFileLabel
        && Browse == DefaultBrowse
        && CollectionNameLabel == DefaultCollectionNameLabel
        && SaveName == DefaultSaveName
        && ThemesLabel == DefaultThemesLabel
        && Extract == DefaultExtract
        && Add == DefaultAdd
        && Remove == DefaultRemove
        && Edit == DefaultEdit
        && Close == DefaultClose
        && ViewDetails == DefaultViewDetails
        && ViewLargeIcons == DefaultViewLargeIcons
        && ViewSmallIcons == DefaultViewSmallIcons
        && ViewList == DefaultViewList
        && ViewTiles == DefaultViewTiles
        && ColumnTheme == DefaultColumnTheme
        && ColumnFolder == DefaultColumnFolder
        && StatusChooseThenAdd == DefaultStatusChooseThenAdd
        && CollectionMissing == DefaultCollectionMissing
        && OpenCollectionTitle == DefaultOpenCollectionTitle
        && CreateCollectionTitle == DefaultCreateCollectionTitle
        && ThemeContainerFilter == DefaultThemeContainerFilter
        && AllFilesFilter == DefaultAllFilesFilter
        && CollectionFileStem == DefaultCollectionFileStem
        && AddThemeBeforeSavingName == DefaultAddThemeBeforeSavingName
        && SavedArchiveNameFormat == DefaultSavedArchiveNameFormat
        && SavedCollectionNameFormat == DefaultSavedCollectionNameFormat
        && SaveArchiveNameTitle == DefaultSaveArchiveNameTitle
        && SaveCollectionNameTitle == DefaultSaveCollectionNameTitle
        && AddThemesTitle == DefaultAddThemesTitle
        && NoThemesAdded == DefaultNoThemesAdded
        && AddedFilesFormat == DefaultAddedFilesFormat
        && SelectThemeToRemove == DefaultSelectThemeToRemove
        && RemovedThemeFormat == DefaultRemovedThemeFormat
        && RemoveFromCollectionTitle == DefaultRemoveFromCollectionTitle
        && ChooseCollectionFirst == DefaultChooseCollectionFirst
        && SelectThemeToEdit == DefaultSelectThemeToEdit
        && StoredFileHasNoTheme == DefaultStoredFileHasNoTheme
        && OpenedArchiveFormat == DefaultOpenedArchiveFormat
        && OpenedCollectionFormat == DefaultOpenedCollectionFormat
        && SelectThemeTitle == DefaultSelectThemeTitle
        && SelectThemePromptFormat == DefaultSelectThemePromptFormat
        && Ok == DefaultOk
        && Cancel == DefaultCancel
        && ExtractTitle == DefaultExtractTitle
        && ExtractedFormat == DefaultExtractedFormat
        && ExtractErrorTitle == DefaultExtractErrorTitle
        && ReplaceExistingTheme == DefaultReplaceExistingTheme
        && DuplicateThemeTitle == DefaultDuplicateThemeTitle
        && AddToCollectionTitle == DefaultAddToCollectionTitle
        && ReplaceExistingFile == DefaultReplaceExistingFile
        && DuplicateArchiveFileTitle == DefaultDuplicateArchiveFileTitle
        && AddToArchiveTitle == DefaultAddToArchiveTitle
        && ArchiveFileCountFormat == DefaultArchiveFileCountFormat
        && CollectionKindCollection == DefaultCollectionKindCollection
        && CollectionKindSingle == DefaultCollectionKindSingle
        && ThemeCountFormat == DefaultThemeCountFormat
        && OpenCollectionErrorTitle == DefaultOpenCollectionErrorTitle
        && DragThemeTitle == DefaultDragThemeTitle
        && DragCopiedButStayed == DefaultDragCopiedButStayed
        && ReorderTitle == DefaultReorderTitle
        && MovedFormat == DefaultMovedFormat
        && MoveToEndFormat == DefaultMoveToEndFormat
        && MoveBeforeFormat == DefaultMoveBeforeFormat
        && ParentItem == DefaultParentItem
        && ParentTooltipFormat == DefaultParentTooltipFormat
        && OpenFolderStatusFormat == DefaultOpenFolderStatusFormat;

    /// <summary>Resets all strings to defaults.</summary>
    public void Reset()
    {
        WindowTitle = DefaultWindowTitle;
        CollectionFileLabel = DefaultCollectionFileLabel;
        Browse = DefaultBrowse;
        CollectionNameLabel = DefaultCollectionNameLabel;
        SaveName = DefaultSaveName;
        ThemesLabel = DefaultThemesLabel;
        Extract = DefaultExtract;
        Add = DefaultAdd;
        Remove = DefaultRemove;
        Edit = DefaultEdit;
        Close = DefaultClose;
        ViewDetails = DefaultViewDetails;
        ViewLargeIcons = DefaultViewLargeIcons;
        ViewSmallIcons = DefaultViewSmallIcons;
        ViewList = DefaultViewList;
        ViewTiles = DefaultViewTiles;
        ColumnTheme = DefaultColumnTheme;
        ColumnFolder = DefaultColumnFolder;
        StatusChooseThenAdd = DefaultStatusChooseThenAdd;
        CollectionMissing = DefaultCollectionMissing;
        OpenCollectionTitle = DefaultOpenCollectionTitle;
        CreateCollectionTitle = DefaultCreateCollectionTitle;
        ThemeContainerFilter = DefaultThemeContainerFilter;
        AllFilesFilter = DefaultAllFilesFilter;
        CollectionFileStem = DefaultCollectionFileStem;
        AddThemeBeforeSavingName = DefaultAddThemeBeforeSavingName;
        SavedArchiveNameFormat = DefaultSavedArchiveNameFormat;
        SavedCollectionNameFormat = DefaultSavedCollectionNameFormat;
        SaveArchiveNameTitle = DefaultSaveArchiveNameTitle;
        SaveCollectionNameTitle = DefaultSaveCollectionNameTitle;
        AddThemesTitle = DefaultAddThemesTitle;
        NoThemesAdded = DefaultNoThemesAdded;
        AddedFilesFormat = DefaultAddedFilesFormat;
        SelectThemeToRemove = DefaultSelectThemeToRemove;
        RemovedThemeFormat = DefaultRemovedThemeFormat;
        RemoveFromCollectionTitle = DefaultRemoveFromCollectionTitle;
        ChooseCollectionFirst = DefaultChooseCollectionFirst;
        SelectThemeToEdit = DefaultSelectThemeToEdit;
        StoredFileHasNoTheme = DefaultStoredFileHasNoTheme;
        OpenedArchiveFormat = DefaultOpenedArchiveFormat;
        OpenedCollectionFormat = DefaultOpenedCollectionFormat;
        SelectThemeTitle = DefaultSelectThemeTitle;
        SelectThemePromptFormat = DefaultSelectThemePromptFormat;
        Ok = DefaultOk;
        Cancel = DefaultCancel;
        ExtractTitle = DefaultExtractTitle;
        ExtractedFormat = DefaultExtractedFormat;
        ExtractErrorTitle = DefaultExtractErrorTitle;
        ReplaceExistingTheme = DefaultReplaceExistingTheme;
        DuplicateThemeTitle = DefaultDuplicateThemeTitle;
        AddToCollectionTitle = DefaultAddToCollectionTitle;
        ReplaceExistingFile = DefaultReplaceExistingFile;
        DuplicateArchiveFileTitle = DefaultDuplicateArchiveFileTitle;
        AddToArchiveTitle = DefaultAddToArchiveTitle;
        ArchiveFileCountFormat = DefaultArchiveFileCountFormat;
        CollectionKindCollection = DefaultCollectionKindCollection;
        CollectionKindSingle = DefaultCollectionKindSingle;
        ThemeCountFormat = DefaultThemeCountFormat;
        OpenCollectionErrorTitle = DefaultOpenCollectionErrorTitle;
        DragThemeTitle = DefaultDragThemeTitle;
        DragCopiedButStayed = DefaultDragCopiedButStayed;
        ReorderTitle = DefaultReorderTitle;
        MovedFormat = DefaultMovedFormat;
        MoveToEndFormat = DefaultMoveToEndFormat;
        MoveBeforeFormat = DefaultMoveBeforeFormat;
        ParentItem = DefaultParentItem;
        ParentTooltipFormat = DefaultParentTooltipFormat;
        OpenFolderStatusFormat = DefaultOpenFolderStatusFormat;
    }

    /// <summary>Gets the combined collection-file dialog filter.</summary>
    [Browsable(false)]
    public string ThemeContainerDialogFilter => ThemeContainerFilter + @"|" + AllFilesFilter;

    /// <summary>Gets or sets the window title.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultWindowTitle)]
    public string WindowTitle { get; set; }

    /// <summary>Gets or sets the collection file path label.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultCollectionFileLabel)]
    public string CollectionFileLabel { get; set; }

    /// <summary>Gets or sets the Browse button text.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultBrowse)]
    public string Browse { get; set; }

    /// <summary>Gets or sets the collection name label.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultCollectionNameLabel)]
    public string CollectionNameLabel { get; set; }

    /// <summary>Gets or sets the Save name button text.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultSaveName)]
    public string SaveName { get; set; }

    /// <summary>Gets or sets the themes list label.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultThemesLabel)]
    public string ThemesLabel { get; set; }

    /// <summary>Gets or sets the Extract button text.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultExtract)]
    public string Extract { get; set; }

    /// <summary>Gets or sets the Add button text.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultAdd)]
    public string Add { get; set; }

    /// <summary>Gets or sets the Remove button text.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultRemove)]
    public string Remove { get; set; }

    /// <summary>Gets or sets the Edit button text.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultEdit)]
    public string Edit { get; set; }

    /// <summary>Gets or sets the Close button text.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultClose)]
    public string Close { get; set; }

    /// <summary>Gets or sets the Details view name.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultViewDetails)]
    public string ViewDetails { get; set; }

    /// <summary>Gets or sets the large-icons view name.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultViewLargeIcons)]
    public string ViewLargeIcons { get; set; }

    /// <summary>Gets or sets the small-icons view name.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultViewSmallIcons)]
    public string ViewSmallIcons { get; set; }

    /// <summary>Gets or sets the List view name.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultViewList)]
    public string ViewList { get; set; }

    /// <summary>Gets or sets the Tiles view name.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultViewTiles)]
    public string ViewTiles { get; set; }

    /// <summary>Gets or sets the theme column heading.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultColumnTheme)]
    public string ColumnTheme { get; set; }

    /// <summary>Gets or sets the folder column heading.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultColumnFolder)]
    public string ColumnFolder { get; set; }

    /// <summary>Gets or sets the status shown when no collection path is set.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultStatusChooseThenAdd)]
    public string StatusChooseThenAdd { get; set; }

    /// <summary>Gets or sets the status when the collection file does not exist yet.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultCollectionMissing)]
    public string CollectionMissing { get; set; }

    /// <summary>Gets or sets the open-collection dialog title.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultOpenCollectionTitle)]
    public string OpenCollectionTitle { get; set; }

    /// <summary>Gets or sets the create-collection dialog title.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultCreateCollectionTitle)]
    public string CreateCollectionTitle { get; set; }

    /// <summary>Gets or sets the <c>.ktheme</c> dialog filter entry (keep the <c>|*.ktheme</c> pattern).</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultThemeContainerFilter)]
    public string ThemeContainerFilter { get; set; }

    /// <summary>Gets or sets the all-files dialog filter entry (keep the <c>|*.*</c> pattern).</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultAllFilesFilter)]
    public string AllFilesFilter { get; set; }

    /// <summary>Gets or sets the suggested collection file name without an extension.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultCollectionFileStem)]
    public string CollectionFileStem { get; set; }

    /// <summary>Gets or sets the status when saving a name before any theme exists.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultAddThemeBeforeSavingName)]
    public string AddThemeBeforeSavingName { get; set; }

    /// <summary>Gets or sets the status after saving an archive name. <c>{0}</c> is the name.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultSavedArchiveNameFormat)]
    public string SavedArchiveNameFormat { get; set; }

    /// <summary>Gets or sets the status after saving a collection name. <c>{0}</c> is the name.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultSavedCollectionNameFormat)]
    public string SavedCollectionNameFormat { get; set; }

    /// <summary>Gets or sets the error title when saving an archive name fails.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultSaveArchiveNameTitle)]
    public string SaveArchiveNameTitle { get; set; }

    /// <summary>Gets or sets the error title when saving a collection name fails.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultSaveCollectionNameTitle)]
    public string SaveCollectionNameTitle { get; set; }

    /// <summary>Gets or sets the add-files dialog title.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultAddThemesTitle)]
    public string AddThemesTitle { get; set; }

    /// <summary>Gets or sets the status when no files were added.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultNoThemesAdded)]
    public string NoThemesAdded { get; set; }

    /// <summary>Gets or sets the status after adding files. <c>{0}</c> is the count.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultAddedFilesFormat)]
    public string AddedFilesFormat { get; set; }

    /// <summary>Gets or sets the status when Remove is used with no selection.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultSelectThemeToRemove)]
    public string SelectThemeToRemove { get; set; }

    /// <summary>Gets or sets the status after a removal. <c>{0}</c> is the theme or stored path.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultRemovedThemeFormat)]
    public string RemovedThemeFormat { get; set; }

    /// <summary>Gets or sets the error title when removal fails.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultRemoveFromCollectionTitle)]
    public string RemoveFromCollectionTitle { get; set; }

    /// <summary>Gets or sets the status when an action needs a collection path.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultChooseCollectionFirst)]
    public string ChooseCollectionFirst { get; set; }

    /// <summary>Gets or sets the status when Edit is used with no selection.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultSelectThemeToEdit)]
    public string SelectThemeToEdit { get; set; }

    /// <summary>Gets or sets the status when a stored file contains no theme.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultStoredFileHasNoTheme)]
    public string StoredFileHasNoTheme { get; set; }

    /// <summary>Gets or sets the status after opening an archive theme. <c>{0}</c> is the theme name.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultOpenedArchiveFormat)]
    public string OpenedArchiveFormat { get; set; }

    /// <summary>Gets or sets the status after opening a collection theme. <c>{0}</c> is the theme name.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultOpenedCollectionFormat)]
    public string OpenedCollectionFormat { get; set; }

    /// <summary>Gets or sets the title of the theme-choice dialog.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultSelectThemeTitle)]
    public string SelectThemeTitle { get; set; }

    /// <summary>Gets or sets the theme-choice prompt. <c>{0}</c> is the stored path and <c>{1}</c> is the count.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultSelectThemePromptFormat)]
    public string SelectThemePromptFormat { get; set; }

    /// <summary>Gets or sets the OK button text.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultOk)]
    public string Ok { get; set; }

    /// <summary>Gets or sets the Cancel button text.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultCancel)]
    public string Cancel { get; set; }

    /// <summary>Gets or sets the extract-folder dialog title.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultExtractTitle)]
    public string ExtractTitle { get; set; }

    /// <summary>Gets or sets the status after extract. <c>{0}</c> is the destination.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultExtractedFormat)]
    public string ExtractedFormat { get; set; }

    /// <summary>Gets or sets the error title when extract fails.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultExtractErrorTitle)]
    public string ExtractErrorTitle { get; set; }

    /// <summary>Gets or sets the question shown for a duplicate theme name.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultReplaceExistingTheme)]
    public string ReplaceExistingTheme { get; set; }

    /// <summary>Gets or sets the duplicate-theme dialog title.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultDuplicateThemeTitle)]
    public string DuplicateThemeTitle { get; set; }

    /// <summary>Gets or sets the error title when adding to a collection fails.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultAddToCollectionTitle)]
    public string AddToCollectionTitle { get; set; }

    /// <summary>Gets or sets the question shown for a duplicate archive path.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultReplaceExistingFile)]
    public string ReplaceExistingFile { get; set; }

    /// <summary>Gets or sets the duplicate-archive-file dialog title.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultDuplicateArchiveFileTitle)]
    public string DuplicateArchiveFileTitle { get; set; }

    /// <summary>Gets or sets the error title when adding to an archive fails.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultAddToArchiveTitle)]
    public string AddToArchiveTitle { get; set; }

    /// <summary>Gets or sets the archive status. <c>{0}</c> is the file count.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultArchiveFileCountFormat)]
    public string ArchiveFileCountFormat { get; set; }

    /// <summary>Gets or sets the word used for a multi-theme pack in the status line.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultCollectionKindCollection)]
    public string CollectionKindCollection { get; set; }

    /// <summary>Gets or sets the words used for a single theme in the status line.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultCollectionKindSingle)]
    public string CollectionKindSingle { get; set; }

    /// <summary>Gets or sets the theme-count status. <c>{0}</c> is the count and <c>{1}</c> is the kind.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultThemeCountFormat)]
    public string ThemeCountFormat { get; set; }

    /// <summary>Gets or sets the error title when the collection cannot be opened.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultOpenCollectionErrorTitle)]
    public string OpenCollectionErrorTitle { get; set; }

    /// <summary>Gets or sets the error title when a drag fails.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultDragThemeTitle)]
    public string DragThemeTitle { get; set; }

    /// <summary>Gets or sets the message when a copied file cannot be removed.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultDragCopiedButStayed)]
    public string DragCopiedButStayed { get; set; }

    /// <summary>Gets or sets the error title when reorder fails.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultReorderTitle)]
    public string ReorderTitle { get; set; }

    /// <summary>Gets or sets the status after a move. <c>{0}</c> is the moved item.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultMovedFormat)]
    public string MovedFormat { get; set; }

    /// <summary>Gets or sets the drag status for a move to the end. <c>{0}</c> is the item.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultMoveToEndFormat)]
    public string MoveToEndFormat { get; set; }

    /// <summary>Gets or sets the drag status. <c>{0}</c> is the moved item and <c>{1}</c> is the neighbour.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultMoveBeforeFormat)]
    public string MoveBeforeFormat { get; set; }

    /// <summary>Gets or sets the parent-folder row. Double-click returns to the folder above.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultParentItem)]
    public string ParentItem { get; set; }

    /// <summary>Gets or sets the parent-row tooltip. <c>{0}</c> is the folder above, or the collection file name at the top.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultParentTooltipFormat)]
    public string ParentTooltipFormat { get; set; }

    /// <summary>Gets or sets the status while a folder is open. <c>{0}</c> is the folder and <c>{1}</c> is the collection summary.</summary>
    [Localizable(true)]
    [Category(@"Visuals")]
    [DefaultValue(DefaultOpenFolderStatusFormat)]
    public string OpenFolderStatusFormat { get; set; }
}
