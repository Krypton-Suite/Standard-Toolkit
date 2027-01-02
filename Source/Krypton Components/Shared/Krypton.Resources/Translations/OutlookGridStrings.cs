#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

using System.Collections.Generic;
using System.Reflection;
using Krypton.Toolkit.ResourceFiles.OutlookGrid.Strings;
using Krypton.Translations;

namespace Krypton.Toolkit;

/// <summary>
/// Outlook grid strings. Catalog values override the built-in <c>.resx</c> defaults.
/// </summary>
public sealed class OutlookGridStrings
{
    private readonly Dictionary<string, string> _values = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Initializes values from the resource bank.</summary>
    public OutlookGridStrings() => Reset();

    /// <summary>Gets or sets After next month.</summary>
    public string AFTERNEXTMONTH { get => Get(nameof(AFTERNEXTMONTH)); set => Set(nameof(AFTERNEXTMONTH), value); }

    /// <summary>Gets or sets Alphabetic.</summary>
    public string AlphabeticGroupText { get => Get(nameof(AlphabeticGroupText)); set => Set(nameof(AlphabeticGroupText), value); }

    /// <summary>Gets or sets Data Bars.</summary>
    public string Bar { get => Get(nameof(Bar)); set => Set(nameof(Bar), value); }

    /// <summary>Gets or sets Before previous month.</summary>
    public string BEFOREPREVIOUSMONTH { get => Get(nameof(BEFOREPREVIOUSMONTH)); set => Set(nameof(BEFOREPREVIOUSMONTH), value); }

    /// <summary>Gets or sets Best Fit.</summary>
    public string BESTFIT { get => Get(nameof(BESTFIT)); set => Set(nameof(BESTFIT), value); }

    /// <summary>Gets or sets Best Fit All.</summary>
    public string BESTFITALL { get => Get(nameof(BESTFITALL)); set => Set(nameof(BESTFITALL), value); }

    /// <summary>Gets or sets Cancel.</summary>
    public string Cancel { get => Get(nameof(Cancel)); set => Set(nameof(Cancel), value); }

    /// <summary>Gets or sets Clear Grouping.</summary>
    public string CLEARGROUPING { get => Get(nameof(CLEARGROUPING)); set => Set(nameof(CLEARGROUPING), value); }

    /// <summary>Gets or sets Clear Rules.</summary>
    public string ClearRules { get => Get(nameof(ClearRules)); set => Set(nameof(ClearRules), value); }

    /// <summary>Gets or sets Clear Sorting.</summary>
    public string CLEARSORTING { get => Get(nameof(CLEARSORTING)); set => Set(nameof(CLEARSORTING), value); }

    /// <summary>Gets or sets Collapse.</summary>
    public string COLLAPSE { get => Get(nameof(COLLAPSE)); set => Set(nameof(COLLAPSE), value); }

    /// <summary>Gets or sets Columns.</summary>
    public string COLUMNS { get => Get(nameof(COLUMNS)); set => Set(nameof(COLUMNS), value); }

    /// <summary>Gets or sets Conditional Formatting.</summary>
    public string CONDITIONALFORMATTING { get => Get(nameof(CONDITIONALFORMATTING)); set => Set(nameof(CONDITIONALFORMATTING), value); }

    /// <summary>Gets or sets Custom...</summary>
    public string CustomThreeDots { get => Get(nameof(CustomThreeDots)); set => Set(nameof(CustomThreeDots), value); }

    /// <summary>Gets or sets date group text.</summary>
    public string DateGroupText { get => Get(nameof(DateGroupText)); set => Set(nameof(DateGroupText), value); }

    /// <summary>Gets or sets Day.</summary>
    public string Day { get => Get(nameof(Day)); set => Set(nameof(Day), value); }

    /// <summary>Gets or sets Drag a column header here to group by that column.</summary>
    public string DRAGCOLUMNTOGROUP { get => Get(nameof(DRAGCOLUMNTOGROUP)); set => Set(nameof(DRAGCOLUMNTOGROUP), value); }

    /// <summary>Gets or sets Earlier during this month.</summary>
    public string EARLIERDURINGTHISMONTH { get => Get(nameof(EARLIERDURINGTHISMONTH)); set => Set(nameof(EARLIERDURINGTHISMONTH), value); }

    /// <summary>Gets or sets Earlier this year.</summary>
    public string EARLIERTHISYEAR { get => Get(nameof(EARLIERTHISYEAR)); set => Set(nameof(EARLIERTHISYEAR), value); }

    /// <summary>Gets or sets Expand.</summary>
    public string EXPAND { get => Get(nameof(EXPAND)); set => Set(nameof(EXPAND), value); }

    /// <summary>Gets or sets Finish.</summary>
    public string Finish { get => Get(nameof(Finish)); set => Set(nameof(Finish), value); }

    /// <summary>Gets or sets Full Collapse.</summary>
    public string FULLCOLLAPSE { get => Get(nameof(FULLCOLLAPSE)); set => Set(nameof(FULLCOLLAPSE), value); }

    /// <summary>Gets or sets Full Expand.</summary>
    public string FULLEXPAND { get => Get(nameof(FULLEXPAND)); set => Set(nameof(FULLEXPAND), value); }

    /// <summary>Gets or sets Gradient Fill.</summary>
    public string GradientFill { get => Get(nameof(GradientFill)); set => Set(nameof(GradientFill), value); }

    /// <summary>Gets or sets Group.</summary>
    public string GROUP { get => Get(nameof(GROUP)); set => Set(nameof(GROUP), value); }

    /// <summary>Gets or sets Group Interval.</summary>
    public string GROUPINTERVAL { get => Get(nameof(GROUPINTERVAL)); set => Set(nameof(GROUPINTERVAL), value); }

    /// <summary>Gets or sets Hide Group Box.</summary>
    public string HIDEGROUPBOX { get => Get(nameof(HIDEGROUPBOX)); set => Set(nameof(HIDEGROUPBOX), value); }

    /// <summary>Gets or sets In three weeks.</summary>
    public string INTHREEWEEKS { get => Get(nameof(INTHREEWEEKS)); set => Set(nameof(INTHREEWEEKS), value); }

    /// <summary>Gets or sets In two weeks.</summary>
    public string INTWOWEEKS { get => Get(nameof(INTWOWEEKS)); set => Set(nameof(INTWOWEEKS), value); }

    /// <summary>Gets or sets Later during this month.</summary>
    public string LATERDURINGTHISMONTH { get => Get(nameof(LATERDURINGTHISMONTH)); set => Set(nameof(LATERDURINGTHISMONTH), value); }

    /// <summary>Gets or sets Month.</summary>
    public string Month { get => Get(nameof(Month)); set => Set(nameof(Month), value); }

    /// <summary>Gets or sets Next month.</summary>
    public string NEXTMONTH { get => Get(nameof(NEXTMONTH)); set => Set(nameof(NEXTMONTH), value); }

    /// <summary>Gets or sets Next week.</summary>
    public string NEXTWEEK { get => Get(nameof(NEXTWEEK)); set => Set(nameof(NEXTWEEK), value); }

    /// <summary>Gets or sets No date.</summary>
    public string NODATE { get => Get(nameof(NODATE)); set => Set(nameof(NODATE), value); }

    /// <summary>Gets or sets Older.</summary>
    public string OLDER { get => Get(nameof(OLDER)); set => Set(nameof(OLDER), value); }

    /// <summary>Gets or sets One Item.</summary>
    public string OneItem { get => Get(nameof(OneItem)); set => Set(nameof(OneItem), value); }

    /// <summary>Gets or sets Other.</summary>
    public string Other { get => Get(nameof(Other)); set => Set(nameof(Other), value); }

    /// <summary>Gets or sets Custom palette.</summary>
    public string PaletteCustom { get => Get(nameof(PaletteCustom)); set => Set(nameof(PaletteCustom), value); }

    /// <summary>Gets or sets Custom palette heading.</summary>
    public string PaletteCustomHeading { get => Get(nameof(PaletteCustomHeading)); set => Set(nameof(PaletteCustomHeading), value); }

    /// <summary>Gets or sets Previous month.</summary>
    public string PREVIOUSMONTH { get => Get(nameof(PREVIOUSMONTH)); set => Set(nameof(PREVIOUSMONTH), value); }

    /// <summary>Gets or sets Previous week.</summary>
    public string PREVIOUSWEEK { get => Get(nameof(PREVIOUSWEEK)); set => Set(nameof(PREVIOUSWEEK), value); }

    /// <summary>Gets or sets Previous year.</summary>
    public string PREVIOUSYEAR { get => Get(nameof(PREVIOUSYEAR)); set => Set(nameof(PREVIOUSYEAR), value); }

    /// <summary>Gets or sets Q1.</summary>
    public string Q1 { get => Get(nameof(Q1)); set => Set(nameof(Q1), value); }

    /// <summary>Gets or sets Q2.</summary>
    public string Q2 { get => Get(nameof(Q2)); set => Set(nameof(Q2), value); }

    /// <summary>Gets or sets Q3.</summary>
    public string Q3 { get => Get(nameof(Q3)); set => Set(nameof(Q3), value); }

    /// <summary>Gets or sets Q4.</summary>
    public string Q4 { get => Get(nameof(Q4)); set => Set(nameof(Q4), value); }

    /// <summary>Gets or sets Quarter.</summary>
    public string Quarter { get => Get(nameof(Quarter)); set => Set(nameof(Quarter), value); }

    /// <summary>Gets or sets Show Group Box.</summary>
    public string SHOWGROUPBOX { get => Get(nameof(SHOWGROUPBOX)); set => Set(nameof(SHOWGROUPBOX), value); }

    /// <summary>Gets or sets Smart.</summary>
    public string Smart { get => Get(nameof(Smart)); set => Set(nameof(Smart), value); }

    /// <summary>Gets or sets Solid Fill.</summary>
    public string SolidFill { get => Get(nameof(SolidFill)); set => Set(nameof(SolidFill), value); }

    /// <summary>Gets or sets Sort Ascending.</summary>
    public string SORTASCENDING { get => Get(nameof(SORTASCENDING)); set => Set(nameof(SORTASCENDING), value); }

    /// <summary>Gets or sets Sort By Summary Count.</summary>
    public string SORTBYSUMMARYCOUNT { get => Get(nameof(SORTBYSUMMARYCOUNT)); set => Set(nameof(SORTBYSUMMARYCOUNT), value); }

    /// <summary>Gets or sets Sort Descending.</summary>
    public string SORTDESCENDING { get => Get(nameof(SORTDESCENDING)); set => Set(nameof(SORTDESCENDING), value); }

    /// <summary>Gets or sets Three Color Range.</summary>
    public string ThreeColorsRange { get => Get(nameof(ThreeColorsRange)); set => Set(nameof(ThreeColorsRange), value); }

    /// <summary>Gets or sets Three weeks ago.</summary>
    public string THREEWEEKSAGO { get => Get(nameof(THREEWEEKSAGO)); set => Set(nameof(THREEWEEKSAGO), value); }

    /// <summary>Gets or sets Today.</summary>
    public string TODAY { get => Get(nameof(TODAY)); set => Set(nameof(TODAY), value); }

    /// <summary>Gets or sets Tomorrow.</summary>
    public string TOMORROW { get => Get(nameof(TOMORROW)); set => Set(nameof(TOMORROW), value); }

    /// <summary>Gets or sets Two Color Range.</summary>
    public string TwoColorsRange { get => Get(nameof(TwoColorsRange)); set => Set(nameof(TwoColorsRange), value); }

    /// <summary>Gets or sets Two weeks ago.</summary>
    public string TWOWEEKSAGO { get => Get(nameof(TWOWEEKSAGO)); set => Set(nameof(TWOWEEKSAGO), value); }

    /// <summary>Gets or sets Ungroup.</summary>
    public string UNGROUP { get => Get(nameof(UNGROUP)); set => Set(nameof(UNGROUP), value); }

    /// <summary>Gets or sets Unknown.</summary>
    public string UNKNOWN { get => Get(nameof(UNKNOWN)); set => Set(nameof(UNKNOWN), value); }

    /// <summary>Gets or sets {0} Items.</summary>
    public string XXXItems { get => Get(nameof(XXXItems)); set => Set(nameof(XXXItems), value); }

    /// <summary>Gets or sets Year.</summary>
    public string Year { get => Get(nameof(Year)); set => Set(nameof(Year), value); }

    /// <summary>Gets or sets year group text.</summary>
    public string YearGroupText { get => Get(nameof(YearGroupText)); set => Set(nameof(YearGroupText), value); }

    /// <summary>Gets or sets Yesterday.</summary>
    public string YESTERDAY { get => Get(nameof(YESTERDAY)); set => Set(nameof(YESTERDAY), value); }

    /// <summary>Restores values from the built-in resource bank.</summary>
    public void Reset()
    {
        _values.Clear();
        PropertyInfo[] properties = typeof(OutlookGridStringResources).GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        for (int i = 0; i < properties.Length; i++)
        {
            PropertyInfo property = properties[i];
            if (property.PropertyType != typeof(string) || !property.CanRead)
            {
                continue;
            }

            _values[property.Name] = property.GetValue(null, null) as string ?? string.Empty;
        }
    }

    /// <summary>Returns a catalog override or the resource-bank fallback.</summary>
    public string GetString(string key)
    {
        ResourcesTranslationCatalog.Ensure();
        return Get(key);
    }

    private string Get(string key) =>
        _values.TryGetValue(key, out string? value) ? value : string.Empty;

    private void Set(string key, string value) => _values[key] = value ?? string.Empty;
}

/// <summary>Resources library translation catalog.</summary>
public static class ResourcesTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Resources";

    /// <summary>Gets the Outlook grid catalog strings.</summary>
    public static OutlookGridStrings Strings { get; } = new OutlookGridStrings();

    /// <summary>Registers the Resources catalog and auto-discovers <c>ResourcesTranslations</c> files.</summary>
    public static ITranslationCatalog Ensure() =>
        TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            Strings,
            @"ResourcesTranslations",
            Strings.Reset);
}
