#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

using Krypton.Docking;
using Krypton.Navigator;
using Krypton.Workspace;

namespace TestForm;

/// <summary>Demo for independent per-library translation catalogs (#4996).</summary>
public sealed class LibraryTranslationCatalogsDemo : KryptonForm
{
    private readonly KryptonWrapLabel _status;
    private readonly KryptonWrapLabel _toolkitValue;
    private readonly KryptonWrapLabel _dockingValue;
    private readonly KryptonWrapLabel _workspaceValue;
    private readonly KryptonWrapLabel _navigatorValue;

    /// <summary>Initializes the catalog demo.</summary>
    public LibraryTranslationCatalogsDemo()
    {
        Text = @"Library Translation Catalogs (#4996)";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(960, 520);
        MinimumSize = new Size(860, 460);

        var instructions = new KryptonWrapLabel
        {
            Dock = DockStyle.Top,
            Height = 96,
            Padding = new Padding(12),
            Text =
                @"Each library owns a catalog. Load a generic XML/JSON file, switch catalog culture, and confirm thread UI culture stays unchanged." + Environment.NewLine +
                @"Existing ToolkitTranslations.xml and RibbonTranslations.xml files continue to work from the earlier translation demos." + Environment.NewLine +
                @"Docking, Workspace, and Navigator catalogs can be changed independently."
        };

        _toolkitValue = CreateValueLabel();
        _dockingValue = CreateValueLabel();
        _workspaceValue = CreateValueLabel();
        _navigatorValue = CreateValueLabel();
        _status = new KryptonWrapLabel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(12) };

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(12)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        AddRow(table, 0, @"Toolkit OK", _toolkitValue);
        AddRow(table, 1, @"Docking Close", _dockingValue);
        AddRow(table, 2, @"Workspace Close", _workspaceValue);
        AddRow(table, 3, @"Navigator More Buttons", _navigatorValue);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            Padding = new Padding(12, 8, 12, 8),
            WrapContents = true
        };
        buttons.Controls.Add(CreateButton(@"Refresh", 90, (_, _) => RefreshValues()));
        buttons.Controls.Add(CreateButton(@"Translate Docking Close", 190, (_, _) => TranslateDocking()));
        buttons.Controls.Add(CreateButton(@"Export Toolkit Catalog", 180, (_, _) => ExportToolkit()));
        buttons.Controls.Add(CreateButton(@"Reset Catalogs", 130, (_, _) => ResetCatalogs()));

        Controls.Add(table);
        Controls.Add(buttons);
        Controls.Add(_status);
        Controls.Add(instructions);

        ToolkitTranslationCatalog.Ensure();
        DockingTranslationCatalog.Ensure();
        WorkspaceTranslationCatalog.Ensure();
        NavigatorTranslationCatalog.Ensure();
        RefreshValues();
    }

    private static KryptonWrapLabel CreateValueLabel() =>
        new KryptonWrapLabel { Dock = DockStyle.Fill, AutoSize = false };

    private static void AddRow(TableLayoutPanel table, int row, string caption, Control value)
    {
        table.Controls.Add(new KryptonWrapLabel { Dock = DockStyle.Fill, Text = caption }, 0, row);
        table.Controls.Add(value, 1, row);
    }

    private static KryptonButton CreateButton(string text, int width, EventHandler click)
    {
        var button = new KryptonButton
        {
            Text = text,
            AutoSize = false,
            Width = width,
            Height = 28,
            Margin = new Padding(0, 0, 8, 0)
        };
        button.Click += click;
        return button;
    }

    private void RefreshValues()
    {
        _toolkitValue.Text = KryptonManager.Strings.GeneralStrings.OK;
        _dockingValue.Text = DockingTranslationCatalog.Strings.TextClose;
        _workspaceValue.Text = WorkspaceTranslationCatalog.Strings.TextClose;
        _navigatorValue.Text = NavigatorTranslationCatalog.Strings.TextMoreButtons;
        _status.Text = @"UI culture: " + CultureInfo.CurrentUICulture.Name +
                       @"    Catalogs: " + KryptonTranslationManager.GetCatalogs().Count;
    }

    private void TranslateDocking()
    {
        DockingTranslationCatalog.Strings.TextClose = @"Schließen";
        RefreshValues();
        _status.Text = @"Docking catalog updated. Workspace and Navigator values stayed independent. UI culture: " +
                       CultureInfo.CurrentUICulture.Name;
    }

    private void ExportToolkit()
    {
        string path = Path.Combine(Path.GetTempPath(), @"Krypton.Toolkit.xml");
        KryptonManager.SaveLibraryCatalogToFile(path);
        RefreshValues();
        _status.Text = @"Exported Toolkit catalog to " + path;
    }

    private void ResetCatalogs()
    {
        KryptonManager.Strings.Reset();
        DockingTranslationCatalog.Strings.Reset();
        WorkspaceTranslationCatalog.Strings.Reset();
        NavigatorTranslationCatalog.Strings.Reset();
        RefreshValues();
    }
}
