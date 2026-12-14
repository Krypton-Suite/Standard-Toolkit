#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using System.Text;
using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Utilities.Tests;

[Apartment(ApartmentState.STA)]
public class CountryChooserTests
{
    [Test]
    public void BuiltInCatalog_LoadsRequiredFields()
    {
        CountryInfo? unitedKingdom = CountryRepository.GetByAlpha2Code("GB");

        Assert.That(unitedKingdom, Is.Not.Null);
        Assert.That(unitedKingdom!.Name, Is.EqualTo("United Kingdom"));
        Assert.That(unitedKingdom.Alpha3Code, Is.EqualTo("GBR"));
        Assert.That(unitedKingdom.NumericCode, Is.EqualTo("826"));
        Assert.That(unitedKingdom.CallingCode, Is.EqualTo("44"));
        Assert.That(unitedKingdom.Region, Is.Not.Empty);
        Assert.That(unitedKingdom.LargestCity, Is.EqualTo("London"));
        Assert.That(unitedKingdom.Population, Is.EqualTo(66834405));
        string tip = unitedKingdom.FormatTooltipContent();
        Assert.That(tip, Does.Contain("Largest city: London"));
        Assert.That(tip, Does.Contain("Population: 66,834,405"));
        Assert.That(tip, Does.Contain("Currency: GBP British Pound"));
        Assert.That(CountryRepository.GetByAlpha2Code("AU")!.LargestCity, Is.EqualTo("Sydney"));
        Assert.That(CountryRepository.GetByAlpha2Code("US")!.LargestCity, Is.EqualTo("New York"));
        Assert.That(CountryRepository.GetByAlpha2Code("BR")!.LargestCity, Is.EqualTo("São Paulo"));
        Assert.That(CountryRepository.GetByAlpha2Code("BQ")!.Population, Is.Null);
        Assert.That(CountryRepository.GetByAlpha2Code("BQ")!.FormatTooltipContent(), Does.Not.Contain("Largest city"));
        Assert.That(CountryRepository.GetAllCountries().Count, Is.GreaterThan(200));
        Assert.That(CountryRepository.CldrVersion, Is.EqualTo("49"));
    }

    [Test]
    public void Lookup_AcceptsCaseAndNumericPadding()
    {
        Assert.That(CountryRepository.GetByAlpha2Code("gb")!.Alpha3Code, Is.EqualTo("GBR"));
        Assert.That(CountryRepository.GetByAlpha3Code("aus")!.Alpha2Code, Is.EqualTo("AU"));
        Assert.That(CountryRepository.GetByNumericCode("036")!.Alpha2Code, Is.EqualTo("AU"));
        Assert.That(CountryRepository.GetByNumericCode("36")!.Alpha2Code, Is.EqualTo("AU"));
        Assert.That(CountryRepository.GetByAlpha2Code("ZZ"), Is.Null);
    }

    [Test]
    public void Lookup_RejectsMalformedCodes()
    {
        Assert.Throws<ArgumentNullException>(() => CountryRepository.GetByAlpha2Code(null!));
        Assert.Throws<ArgumentException>(() => CountryRepository.GetByAlpha2Code("   "));
        Assert.Throws<ArgumentException>(() => CountryRepository.GetByAlpha2Code("G"));
        Assert.Throws<ArgumentException>(() => CountryRepository.GetByNumericCode("1234"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CountryInfo(
            "Test", null, "AA", "AAA", "900", "", "", "", "", "", null, CountryKind.Assigned, null, -1));
    }

    [Test]
    public void Create_RejectsDuplicatesAndNullEntries()
    {
        CountryInfo first = Sample("AA", "AAA", "900");
        CountryInfo duplicate = Sample("AA", "AAB", "901");
        Assert.Throws<ArgumentException>(() => CountryRepository.Create(new[] { first, duplicate }));
        Assert.Throws<ArgumentNullException>(() => CountryRepository.Create(new CountryInfo[] { first, null! }));
        Assert.Throws<ArgumentException>(() => Sample("A", "AAA", "900"));
    }

    [Test]
    public void Search_MatchesNamesCodesAndDiacritics()
    {
        Assert.That(CountryRepository.SearchCountries(null).Count, Is.EqualTo(CountryRepository.GetAllCountries().Count));
        Assert.That(CountryRepository.SearchCountries("   ").Count, Is.EqualTo(CountryRepository.GetAllCountries().Count));
        Assert.That(Codes(CountryRepository.SearchCountries("united kingdom")), Does.Contain("GB"));
        Assert.That(Codes(CountryRepository.SearchCountries("GBR")), Does.Contain("GB"));
        Assert.That(Codes(CountryRepository.SearchCountries("44")), Does.Contain("GB"));
        Assert.That(Codes(CountryRepository.SearchCountries("cote")), Does.Contain("CI"));
        Assert.That(Codes(CountryRepository.SearchCountries("Côte")), Does.Contain("CI"));
        Assert.That(Codes(CountryRepository.SearchCountries("Ivory Coast")), Does.Contain("CI"));
        Assert.That(CountryRepository.SearchCountries("zzzz-not-a-country"), Is.Empty);
    }

    [Test]
    public void Chooser_IncludeExcludeAndSelectionEvents()
    {
        using var chooser = new KryptonCountryChooser();
        int changes = 0;
        chooser.SelectedCountryChanged += (_, _) => changes++;

        chooser.Values.IncludedCountryCodes.Add("gb");
        chooser.Values.IncludedCountryCodes.Add("FR");
        chooser.Values.ExcludedCountryCodes.Add("fr");

        chooser.Values.SelectedCountryCode = "GB";
        Assert.That(chooser.Values.SelectedCountry!.Alpha2Code, Is.EqualTo("GB"));
        Assert.That(changes, Is.EqualTo(1));

        chooser.Values.SelectedCountryCode = "gb";
        Assert.That(changes, Is.EqualTo(1));

        Assert.Throws<ArgumentException>(() => chooser.Values.SelectedCountryCode = "FR");
        Assert.Throws<ArgumentException>(() => chooser.Values.SelectedCountryCode = "US");
        Assert.That(chooser.Values.SelectedCountryCode, Is.EqualTo("GB"));
        Assert.That(changes, Is.EqualTo(1));

        chooser.Values.SelectedCountry = null;
        Assert.That(chooser.Values.SelectedCountry, Is.Null);
        Assert.That(changes, Is.EqualTo(2));

        chooser.Values.AllowNullSelection = false;
        chooser.Values.SelectedCountryCode = "GB";
        Assert.Throws<ArgumentException>(() => chooser.Values.SelectedCountry = null);
        Assert.That(chooser.Values.SelectedCountryCode, Is.EqualTo("GB"));
    }

    [Test]
    public void WorldMap_LoadsHitsAndMisses()
    {
        CountryMapGeometry geometry = CountryMapGeometry.Default;
        Assert.That(geometry.FeatureCount, Is.GreaterThan(100));
        Assert.That(geometry.Contains("FR"), Is.True);
        Assert.That(geometry.Contains("GB"), Is.True);
        Assert.That(geometry.Contains("ZZ"), Is.False);

        Assert.That(geometry.HitTest(2.35, 48.86), Is.EqualTo("FR"));
        Assert.That(geometry.HitTest(-0.12, 51.50), Is.EqualTo("GB"));
        Assert.That(geometry.HitTest(-30, 0), Is.Null);
        Assert.That(geometry.Contains("AQ"), Is.True);
        Assert.That(geometry.HitTest(0, -75), Is.EqualTo("AQ"));
        Assert.That(geometry.HitTest(0, -55), Is.Null);

        CountryMapGeometry missing = CountryMapGeometry.FromResource(typeof(CountryChooserTests).Assembly, "missing-world-map");
        Assert.That(missing.FeatureCount, Is.EqualTo(0));
        Assert.That(missing.HitTest(0, 0), Is.Null);

        byte[] bad = Encoding.ASCII.GetBytes("NOPE");
        Assert.Throws<ArgumentException>(() => CountryMapGeometry.Load(new MemoryStream(bad)));

        using var map = new KryptonWorldMap();
        map.Values.SelectedCountryCode = "GB";
        map.Values.ColorCountries = true;
        map.Values.ShowSatellite = true;
        map.Values.Zoom = 4;
        Assert.That(map.Values.Zoom, Is.EqualTo(4));
        map.Values.Zoom = 100;
        Assert.That(map.Values.Zoom, Is.EqualTo(map.Values.MaximumZoom));
        map.ResetZoom();
        Assert.That(map.Values.Zoom, Is.EqualTo(map.Values.MinimumZoom));
        map.Dispose();
    }

    private static CountryInfo Sample(string alpha2, string alpha3, string numeric) =>
        new CountryInfo(alpha2, null, alpha2, alpha3, numeric, "Test", "", "ZZZ", "Test Currency", "", null, CountryKind.Assigned);

    private static string[] Codes(IReadOnlyList<CountryInfo> countries)
    {
        var codes = new string[countries.Count];
        for (int i = 0; i < countries.Count; i++)
        {
            codes[i] = countries[i].Alpha2Code;
        }

        return codes;
    }
}
