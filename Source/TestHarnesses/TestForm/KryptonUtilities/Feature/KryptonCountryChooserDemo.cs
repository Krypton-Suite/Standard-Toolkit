#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace TestForm;

/// <summary>
/// Exercises <see cref="Krypton.Toolkit.Utilities.KryptonCountryChooser"/> search, flags, filters, and map sync (issue #4726).
/// </summary>
public partial class KryptonCountryChooserDemo : KryptonForm
{
    private bool _mapEcho;

    public KryptonCountryChooserDemo()
    {
        InitializeComponent();
    }

    private void KryptonCountryChooserDemo_Load(object? sender, EventArgs e)
    {
        chooserFlags.Values.ShowCountryCodes = true;
        chooserFlags.Values.ShowToolTips = true;
        chooserFlags.Values.SelectedCountryCode = @"CA";

        string[] included = { @"DE", @"FR", @"IT", @"ES", @"NL", @"GB" };
        for (int i = 0; i < included.Length; i++)
        {
            chooserFilter.Values.IncludedCountryCodes.Add(included[i]);
        }

        chooserFilter.Values.ExcludedCountryCodes.Add(@"GB");
        chooserFilter.Values.SelectedCountryCode = @"FR";

        chooserDisabled.Values.SelectedCountryCode = @"JP";
        chooserDisabled.Enabled = false;

        kchkColorMap.Checked = true;
        kchkSatellite.Checked = true;
        chooserMap.Values.ShowWorldMap = true;
        chooserMap.Values.MapColorCountries = true;
        chooserMap.Values.MapShowSatellite = true;
        worldMap.Values.ColorCountries = true;
        worldMap.Values.ShowSatellite = true;
        chooserMap.Values.MapWidth = 320;
        chooserMap.DropDownWidth = 680;
        chooserMap.DropDownHeight = 420;
        chooserMap.Values.SelectedCountryCode = @"AU";
        worldMap.Values.SelectedCountryCode = @"AU";

        chooserBasic.SelectedCountryChanged += OnAnyCountryChanged;
        chooserFlags.SelectedCountryChanged += OnAnyCountryChanged;
        chooserFilter.SelectedCountryChanged += OnAnyCountryChanged;
        chooserEmpty.SelectedCountryChanged += OnAnyCountryChanged;
        chooserMap.SelectedCountryChanged += OnChooserMapChanged;
        worldMap.SelectedCountryChanged += OnWorldMapChanged;
        UpdateStatus(@"World map", chooserMap.Values.SelectedCountry);
    }

    private void OnColorCountriesChanged(object? sender, EventArgs e)
    {
        bool color = kchkColorMap.Checked;
        chooserMap.Values.MapColorCountries = color;
        worldMap.Values.ColorCountries = color;
    }

    private void OnAllowZoomChanged(object? sender, EventArgs e)
    {
        bool allow = kchkAllowZoom.Checked;
        chooserMap.Values.MapAllowZoom = allow;
        worldMap.Values.AllowZoom = allow;
    }

    private void OnSatelliteChanged(object? sender, EventArgs e)
    {
        bool satellite = kchkSatellite.Checked;
        chooserMap.Values.MapShowSatellite = satellite;
        worldMap.Values.ShowSatellite = satellite;
    }

    private void OnAnyCountryChanged(object? sender, EventArgs e)
    {
        if (sender is KryptonCountryChooser chooser)
        {
            UpdateStatus(chooser.Name, chooser.Values.SelectedCountry);
        }
    }

    private void OnChooserMapChanged(object? sender, EventArgs e)
    {
        if (_mapEcho)
        {
            return;
        }

        _mapEcho = true;
        try
        {
            worldMap.Values.SelectedCountryCode = chooserMap.Values.SelectedCountryCode;
        }
        finally
        {
            _mapEcho = false;
        }

        UpdateStatus(@"Chooser map", chooserMap.Values.SelectedCountry);
    }

    private void OnWorldMapChanged(object? sender, EventArgs e)
    {
        if (_mapEcho)
        {
            return;
        }

        _mapEcho = true;
        try
        {
            if (string.IsNullOrEmpty(worldMap.Values.SelectedCountryCode))
            {
                chooserMap.Values.SelectedCountry = null;
            }
            else if (chooserMap.Values.Repository.GetByAlpha2(worldMap.Values.SelectedCountryCode) != null)
            {
                chooserMap.Values.SelectedCountryCode = worldMap.Values.SelectedCountryCode;
            }
        }
        catch (ArgumentException)
        {
            worldMap.Values.SelectedCountryCode = chooserMap.Values.SelectedCountryCode;
        }
        finally
        {
            _mapEcho = false;
        }

        UpdateStatus(@"World map", chooserMap.Values.SelectedCountry);
    }

    private void UpdateStatus(string source, CountryInfo? country)
    {
        klblStatus.Values.Text = country == null
            ? source + @": (none)"
            : source + @": " + country.Name + @" (" + country.Alpha2Code + @")";
    }
}
