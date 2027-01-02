#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege et al. 2026 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Registry of builtin palette implementations (core plus auto-discovered extra assemblies).
/// </summary>
public static class KryptonThemeCatalog
{
    private const string ThemesAssemblyFileName = @"Krypton.Themes.dll";

    /// <summary>
    /// Gets the number of palettes registered as core in <c>Krypton.Toolkit</c>.
    /// </summary>
    public static int CorePaletteCount
    {
        get
        {
            EnsureCoreRegistered();
            lock (_sync)
            {
                var count = 0;
                foreach (var descriptor in _descriptors.Values)
                {
                    if (descriptor.IsCore)
                    {
                        count++;
                    }
                }

                return count;
            }
        }
    }

    private static readonly object _sync = new object();
    private static readonly Dictionary<PaletteMode, KryptonThemeDescriptor> _descriptors =
        new Dictionary<PaletteMode, KryptonThemeDescriptor>();
    private static readonly Dictionary<Type, PaletteMode> _typeToMode = new Dictionary<Type, PaletteMode>();
    private static readonly Dictionary<PaletteMode, PaletteBase> _instances = new Dictionary<PaletteMode, PaletteBase>();
    private static readonly HashSet<string> _loadedAssemblies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    private static bool _coreRegistered;
    private static bool _fileProbeAttempted;
    private static bool _themesNameLoadAttempted;
    private static int _discovering;

    private static readonly HashSet<PaletteMode> _warnedMissingModes = new HashSet<PaletteMode>();

    /// <summary>
    /// Gets or sets whether a warning dialog is displayed when an extra theme is requested but <c>Krypton.Themes.dll</c> is unavailable.
    /// Defaults to <see langword="true"/> (opt-out).
    /// </summary>
    public static bool ShowMissingThemeWarningDialog { get; set; } = true;

    /// <summary>
    /// Occurs when providers are registered (core or extra). Theme selectors should rebuild.
    /// </summary>
    public static event EventHandler? CatalogChanged;

    /// <summary>
    /// Gets whether an implementation is registered for <paramref name="mode"/>.
    /// </summary>
    /// <param name="mode">Palette mode.</param>
    /// <returns><see langword="true"/> when a factory is available.</returns>
    public static bool IsImplementationAvailable(PaletteMode mode)
    {
        if (mode == PaletteMode.Global || mode == PaletteMode.Custom)
        {
            return true;
        }

        EnsureReady();
        return IsRegistered(mode);
    }

    /// <summary>
    /// Gets whether a factory is already registered for <paramref name="mode"/> without loading extra theme assemblies.
    /// </summary>
    /// <param name="mode">Palette mode.</param>
    /// <returns><see langword="true"/> when a factory is already catalogued.</returns>
    internal static bool IsRegistered(PaletteMode mode)
    {
        if (mode == PaletteMode.Global || mode == PaletteMode.Custom)
        {
            return true;
        }

        EnsureCoreRegistered();
        lock (_sync)
        {
            return _descriptors.ContainsKey(mode);
        }
    }

    /// <summary>
    /// Gets whether <paramref name="mode"/> is a core (Toolkit) palette.
    /// </summary>
    /// <param name="mode">Palette mode.</param>
    /// <returns><see langword="true"/> for Professional, Sparkle Blue/Orange/Purple, and Office 2007/2010/Microsoft 365 Blue, Silver, and Black.</returns>
    public static bool IsCoreMode(PaletteMode mode)
    {
        EnsureCoreRegistered();
        lock (_sync)
        {
            return _descriptors.TryGetValue(mode, out var descriptor) && descriptor.IsCore;
        }
    }

    /// <summary>
    /// Tries to resolve the <see cref="PaletteMode"/> for a concrete palette type.
    /// </summary>
    /// <param name="paletteType">Palette class type.</param>
    /// <param name="mode">Resolved mode.</param>
    /// <returns><see langword="true"/> when the type is catalogued.</returns>
    public static bool TryGetMode(Type? paletteType, out PaletteMode mode)
    {
        mode = PaletteMode.Global;
        if (paletteType is null)
        {
            return false;
        }

        EnsureReady();
        lock (_sync)
        {
            if (_typeToMode.TryGetValue(paletteType, out mode))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the selector display name for <paramref name="mode"/>.
    /// </summary>
    public static string GetDisplayName(PaletteMode mode) =>
        PaletteModeStrings.SupportedThemes.SecondToFirst.TryGetValue(mode, out var name)
            ? name
            : mode.ToString();

    /// <summary>
    /// Gets a snapshot of registered descriptors (core and extra).
    /// </summary>
    public static KryptonThemeDescriptor[] GetDescriptors()
    {
        EnsureReady();
        lock (_sync)
        {
            var copy = new KryptonThemeDescriptor[_descriptors.Count];
            _descriptors.Values.CopyTo(copy, 0);
            return copy;
        }
    }

    /// <summary>
    /// Gets distinct family keys currently registered, ordered by name.
    /// </summary>
    public static string[] GetFamilies()
    {
        EnsureReady();
        lock (_sync)
        {
            return _descriptors.Values
                .Select(d => d.Family)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
    }

    /// <summary>
    /// Gets the family key for a mode when it is catalogued.
    /// </summary>
    /// <param name="mode">Palette mode.</param>
    /// <returns>Family name, or <see langword="null"/>.</returns>
    public static string? GetFamily(PaletteMode mode)
    {
        EnsureReady();
        return GetRegisteredFamily(mode);
    }

    /// <summary>
    /// Gets the family key for a mode when it is already catalogued, without discovering extra themes.
    /// </summary>
    /// <param name="mode">Palette mode.</param>
    /// <returns>Family name, or <see langword="null"/>.</returns>
    internal static string? GetRegisteredFamily(PaletteMode mode)
    {
        EnsureCoreRegistered();
        lock (_sync)
        {
            return _descriptors.TryGetValue(mode, out var descriptor) ? descriptor.Family : null;
        }
    }

    /// <summary>
    /// Tries to get the registered descriptor for <paramref name="mode"/>.
    /// </summary>
    /// <param name="mode">Palette mode.</param>
    /// <param name="descriptor">The descriptor when registered.</param>
    /// <returns><see langword="true"/> when the mode is catalogued.</returns>
    /// <remarks>
    /// A core mode is resolved from <c>Krypton.Toolkit</c> only. An extra mode calls <see cref="DiscoverThemes()"/>.
    /// </remarks>
    public static bool TryGetDescriptor(PaletteMode mode, out KryptonThemeDescriptor? descriptor)
    {
        descriptor = null;
        if (mode == PaletteMode.Global || mode == PaletteMode.Custom)
        {
            return false;
        }

        if (TryGetRegisteredDescriptor(mode, coreOnly: true, out descriptor))
        {
            return true;
        }

        EnsureReady();
        return TryGetRegisteredDescriptor(mode, coreOnly: false, out descriptor);
    }

    private static bool TryGetRegisteredDescriptor(PaletteMode mode, bool coreOnly, out KryptonThemeDescriptor? descriptor)
    {
        EnsureCoreRegistered();
        lock (_sync)
        {
            if (_descriptors.TryGetValue(mode, out var found) && (!coreOnly || found.IsCore))
            {
                descriptor = found;
                return true;
            }
        }

        descriptor = null;
        return false;
    }

    /// <summary>
    /// Occurs when an extra <see cref="PaletteMode"/> is requested but no implementation is registered.
    /// The catalog then paints with <see cref="ToolkitStaticConstants.GLOBAL_DEFAULT_PALETTE_MODE"/>.
    /// </summary>
    public static event EventHandler<KryptonMissingThemeEventArgs>? MissingThemeFallback;

    /// <summary>
    /// Gets or creates the singleton palette for <paramref name="mode"/>.
    /// </summary>
    /// <param name="mode">Requested mode.</param>
    /// <returns>Palette instance. Extra modes without <c>Krypton.Themes</c> return Microsoft 365 Blue.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The mode is not a builtin palette.</exception>
    /// <remarks>
    /// A core mode does not load <c>Krypton.Themes.dll</c>. An extra mode calls <see cref="DiscoverThemes()"/> first.
    /// </remarks>
    public static PaletteBase GetPalette(PaletteMode mode)
    {
        if (mode == PaletteMode.Global || mode == PaletteMode.Custom)
        {
            return KryptonManager.CurrentGlobalPalette;
        }

        // Core factories must not call DiscoverThemes. CurrentGlobalPalette's field initializer
        // reaches this method before KryptonManager's static constructor has finished.
        EnsureCoreRegistered();
        var core = TryGetOrCreatePalette(mode, coreOnly: true);
        if (core != null)
        {
            return core;
        }

        DiscoverThemes();
        var palette = TryGetOrCreatePalette(mode, coreOnly: false);
        if (palette != null)
        {
            return palette;
        }

        if (IsKnownExtraMode(mode))
        {
            return FallbackMissingExtra(mode);
        }

        throw new ArgumentOutOfRangeException(nameof(mode), mode, @"mode must be a PaletteMode value.");
    }

    private static PaletteBase? TryGetOrCreatePalette(PaletteMode mode, bool coreOnly)
    {
        lock (_sync)
        {
            if (_instances.TryGetValue(mode, out var existing))
            {
                return existing;
            }

            if (!_descriptors.TryGetValue(mode, out var descriptor))
            {
                return null;
            }

            if (coreOnly && !descriptor.IsCore)
            {
                return null;
            }

            var created = descriptor.Factory();
            _instances[mode] = created;
            return created;
        }
    }

    private static PaletteBase FallbackMissingExtra(PaletteMode requestedMode)
    {
        var fallback = ToolkitStaticConstants.GLOBAL_DEFAULT_PALETTE_MODE;
        var requestedDisplayName = GetDisplayName(requestedMode);
        var fallbackDisplayName = GetDisplayName(fallback);
        var messageTemplate = KryptonManager.Strings.MiscellaneousThemeStrings.ThemeFallbackWarningMessage;
        string reason;
        try
        {
            reason = string.Format(messageTemplate, requestedDisplayName, requestedMode, fallbackDisplayName, fallback);
        }
        catch (FormatException)
        {
            reason = $"The requested theme '{requestedDisplayName}' ('{requestedMode}') requires the 'Krypton.Themes' assembly ('Krypton.Themes.dll'), which is not loaded or could not be found in the application directory. The theme has reverted to '{fallbackDisplayName}' ('{fallback}').";
        }

        Debug.WriteLine(
            @"KryptonThemeCatalog: extra palette '" + requestedMode +
            @"' is not available (Krypton.Themes.dll not loaded). Falling back to " + fallback + @".");
        Trace.TraceWarning(@"[KryptonThemeCatalog] " + reason);

        var eventArgs = new KryptonMissingThemeEventArgs(requestedMode, fallback, reason);
        MissingThemeFallback?.Invoke(null, eventArgs);

        if (ShowMissingThemeWarningDialog
            && !eventArgs.Handled
            && SystemInformation.UserInteractive
            && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            var shouldWarn = false;
            lock (_sync)
            {
                shouldWarn = _warnedMissingModes.Add(requestedMode);
            }

            if (shouldWarn)
            {
                try
                {
                    var title = KryptonManager.Strings.MiscellaneousThemeStrings.ThemeFallbackWarningTitle;
                    KryptonMessageBox.Show(
                        reason,
                        title,
                        KryptonMessageBoxButtons.OK,
                        KryptonMessageBoxIcon.Warning,
                        showCopyButton: true);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(@"KryptonThemeCatalog.FallbackMissingExtra dialog: " + ex.Message);
                }
            }
        }

        return GetPalette(fallback);
    }

    /// <summary>
    /// Registers all themes from <paramref name="provider"/>. Existing modes are not replaced.
    /// </summary>
    /// <param name="provider">Theme provider.</param>
    public static void Register(IKryptonThemeProvider provider)
    {
        if (provider is null)
        {
            throw new ArgumentNullException(nameof(provider));
        }

        var themes = provider.GetThemes();
        if (themes is null)
        {
            return;
        }

        var added = false;
        lock (_sync)
        {
            foreach (var descriptor in themes)
            {
                if (descriptor is null)
                {
                    continue;
                }

                if (_descriptors.ContainsKey(descriptor.Mode))
                {
                    continue;
                }

                _descriptors[descriptor.Mode] = descriptor;
                _typeToMode[descriptor.PaletteType] = descriptor.Mode;
                added = true;
            }
        }

        if (added)
        {
            OnCatalogChanged();
        }
    }

    /// <summary>
    /// Loads <c>Krypton.Themes.dll</c> from already-loaded assemblies and the application base directory.
    /// </summary>
    public static void DiscoverThemes() => DiscoverThemes(null);

    /// <summary>
    /// Loads <c>Krypton.Themes.dll</c> from already-loaded assemblies, the application base directory,
    /// and, when <paramref name="services"/> is a designer host, the project reference resolved by
    /// <see cref="ITypeResolutionService"/>.
    /// </summary>
    /// <param name="services">
    /// Designer <see cref="IServiceProvider"/> (typically <see cref="ITypeDescriptorContext"/>).
    /// Pass <see langword="null"/> for the runtime probe only.
    /// </param>
    /// <remarks>
    /// Creating the default core palette does not call this method. The first <see cref="Application.Idle"/>
    /// does, unless <see cref="KryptonManager.AutoDiscoverThemes"/> is <see langword="false"/> or the caller is
    /// the designer. Extra modes, theme lists, and the <see cref="PaletteMode"/> drop-down also call it, so a
    /// request that arrives before idle still resolves. Property-grid calls pass the designer service so extra
    /// palettes appear when the project references <c>Krypton.Themes</c>, including when the assembly was not
    /// beside the IDE. After <c>Krypton.Themes</c> is registered, later calls only scan already-loaded
    /// assemblies. Nested calls return immediately so a PropertyGrid refresh cannot start a second load.
    /// In the designer, <see cref="ITypeResolutionService"/> is tried before <c>Assembly.LoadFrom</c>.
    /// </remarks>
    public static void DiscoverThemes(IServiceProvider? services)
    {
        if (!KryptonManager.AutoDiscoverThemes)
        {
            EnsureCoreRegistered();
            return;
        }

        EnsureCoreRegistered();

        // A nested PropertyGrid refresh must not start a second Themes load on the designer thread.
        if (Interlocked.CompareExchange(ref _discovering, 1, 0) != 0)
        {
            return;
        }

        try
        {
            DiscoverThemesCore(services);
        }
        finally
        {
            Interlocked.Exchange(ref _discovering, 0);
        }
    }

    private static void DiscoverThemesCore(IServiceProvider? services)
    {
        try
        {
            ScanLoadedAssemblies();

            // After Krypton.Themes is registered, later drop-downs only need already-loaded assemblies.
            if (IsThemesAssemblyRegistered())
            {
                return;
            }

            var resolver = TryGetDesignerResolver(services);
            if (resolver != null)
            {
                TryRegisterFromDesignerResolver(resolver);
                if (IsThemesAssemblyRegistered())
                {
                    return;
                }
            }

            // Runtime probe, or designer fallback when the resolver is missing or did not supply Themes.
            // Extra palettes must still appear in the drop-down.
            TryLoadThemesByNameOnce();
            TryProbeThemesFileOnce();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"KryptonThemeCatalog.DiscoverThemes: " + ex.Message);

            KryptonExceptionHandler.CaptureException(ex);
        }

        if (!IsThemesAssemblyRegistered())
        {
            TryDiscoverFromDesigner(services);
        }
    }

    private static void ScanLoadedAssemblies()
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            TryRegisterFromAssembly(assembly);
        }
    }

    private static ITypeResolutionService? TryGetDesignerResolver(IServiceProvider? services)
    {
        if (services is null)
        {
            return null;
        }

        try
        {
            return services.GetService(typeof(ITypeResolutionService)) as ITypeResolutionService;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"KryptonThemeCatalog designer ITypeResolutionService: " + ex.Message);
            KryptonExceptionHandler.CaptureException(ex);
            return null;
        }
    }

    private static void TryLoadThemesByNameOnce()
    {
        bool loadByName;
        lock (_sync)
        {
            loadByName = !_themesNameLoadAttempted;
            _themesNameLoadAttempted = true;
        }

        if (!loadByName)
        {
            return;
        }

        try
        {
            TryRegisterFromAssembly(Assembly.Load(new AssemblyName(@"Krypton.Themes")));
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"KryptonThemeCatalog Assembly.Load(Krypton.Themes): " + ex.Message);
        }
    }

    private static void TryProbeThemesFileOnce()
    {
        bool probeFile;
        lock (_sync)
        {
            probeFile = !_fileProbeAttempted;
            _fileProbeAttempted = true;
        }

        if (!probeFile)
        {
            return;
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var directory in GetThemesProbeDirectories())
        {
            if (!seen.Add(directory))
            {
                continue;
            }

            TryLoadThemesAssembly(Path.Combine(directory, ThemesAssemblyFileName));
        }
    }

    private static void TryDiscoverFromDesigner(IServiceProvider? services)
    {
        if (services is null || IsThemesAssemblyRegistered())
        {
            return;
        }

        var resolver = TryGetDesignerResolver(services);
        if (resolver != null)
        {
            TryRegisterFromDesignerResolver(resolver);
        }
    }

    private static void TryRegisterFromDesignerResolver(ITypeResolutionService resolver)
    {
        try
        {
            var themes = resolver.GetAssembly(new AssemblyName(@"Krypton.Themes"), false);
            if (themes != null)
            {
                TryRegisterFromAssembly(themes);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"KryptonThemeCatalog designer ITypeResolutionService: " + ex.Message);
            KryptonExceptionHandler.CaptureException(ex);
        }
    }

    private static bool IsThemesAssemblyRegistered()
    {
        lock (_sync)
        {
            foreach (var name in _loadedAssemblies)
            {
                if (name.StartsWith(@"Krypton.Themes,", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, @"Krypton.Themes", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }

    internal static void EnsureReady()
    {
        EnsureCoreRegistered();
        if (KryptonManager.AutoDiscoverThemes)
        {
            DiscoverThemes();
        }
    }

    /// <summary>
    /// Forwards system preference changes to cached extra palettes.
    /// </summary>
    internal static void NotifyUserPreferenceChanged()
    {
        lock (_sync)
        {
            foreach (var palette in _instances.Values)
            {
                palette.UserPreferenceChanged();
            }
        }
    }

    internal static void EnsureCoreRegistered()
    {
        lock (_sync)
        {
            if (_coreRegistered)
            {
                return;
            }

            _coreRegistered = true;
        }

        Register(new KryptonCoreThemeProvider());
    }

    /// <summary>
    /// Builtin <see cref="PaletteMode"/> values that have no registered implementation after discovery.
    /// </summary>
    /// <returns>Empty when core plus discovered extra providers cover the enum (except <see cref="PaletteMode.Global"/> / <see cref="PaletteMode.Custom"/>).</returns>
    public static PaletteMode[] GetUnimplementedBuiltinModes()
    {
        EnsureReady();
        var missing = new List<PaletteMode>();
        foreach (PaletteMode mode in Enum.GetValues(typeof(PaletteMode)))
        {
            if (mode == PaletteMode.Global || mode == PaletteMode.Custom)
            {
                continue;
            }

            lock (_sync)
            {
                if (!_descriptors.ContainsKey(mode))
                {
                    missing.Add(mode);
                }
            }
        }

        return missing.ToArray();
    }

    private static IEnumerable<string> GetThemesProbeDirectories()
    {
        var directories = new List<string>();
        if (!string.IsNullOrEmpty(AppContext.BaseDirectory))
        {
            directories.Add(AppContext.BaseDirectory);
        }

        try
        {
            var toolkitDir = Path.GetDirectoryName(typeof(KryptonThemeCatalog).Assembly.Location);
            if (toolkitDir is { Length: > 0 })
            {
                directories.Add(toolkitDir);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"KryptonThemeCatalog toolkit directory: " + ex.Message);
        }

        try
        {
            var entry = Assembly.GetEntryAssembly();
            var entryDir = entry is null ? null : Path.GetDirectoryName(entry.Location);
            if (entryDir is { Length: > 0 })
            {
                directories.Add(entryDir);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"KryptonThemeCatalog entry directory: " + ex.Message);
        }

        return directories;
    }

    private static void TryLoadThemesAssembly(string path)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            return;
        }

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (string.Equals(assembly.GetName().Name, @"Krypton.Themes", StringComparison.OrdinalIgnoreCase))
            {
                TryRegisterFromAssembly(assembly);
                return;
            }
        }

        try
        {
            var assemblyName = AssemblyName.GetAssemblyName(path);
            if (!string.Equals(assemblyName.Name, @"Krypton.Themes", StringComparison.OrdinalIgnoreCase)
                || !PublicKeyTokenMatchesToolkit(assemblyName))
            {
                Debug.WriteLine(@"KryptonThemeCatalog skipped unsigned or unexpected assembly at " + path);
                return;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"KryptonThemeCatalog could not read " + path + @": " + ex.Message);
            return;
        }

        try
        {
            var loaded = Assembly.LoadFrom(path);
            if (!PublicKeyTokenMatchesToolkit(loaded.GetName()))
            {
                Debug.WriteLine(@"KryptonThemeCatalog rejected " + path + @" after load (public key token).");
                return;
            }

            TryRegisterFromAssembly(loaded);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"KryptonThemeCatalog could not load " + path + @": " + ex.Message);
        }
    }

    private static bool PublicKeyTokenMatchesToolkit(AssemblyName assemblyName)
    {
        var actual = assemblyName.GetPublicKeyToken();
        var expected = typeof(KryptonThemeCatalog).Assembly.GetName().GetPublicKeyToken();
        if (actual is null || expected is null || actual.Length != expected.Length)
        {
            return false;
        }

        for (int i = 0; i < actual.Length; i++)
        {
            if (actual[i] != expected[i])
            {
                return false;
            }
        }

        return true;
    }

    private static void TryRegisterFromAssembly(Assembly? assembly)
    {
        if (assembly is null || assembly.IsDynamic)
        {
            return;
        }

        var name = assembly.FullName ?? assembly.GetName().Name;
        if (string.IsNullOrEmpty(name))
        {
            return;
        }

        lock (_sync)
        {
            if (!_loadedAssemblies.Add(name))
            {
                return;
            }
        }

        try
        {
            var attributes = assembly.GetCustomAttributes(typeof(KryptonThemeProviderAttribute), false);
            foreach (var raw in attributes)
            {
                if (raw is KryptonThemeProviderAttribute attribute)
                {
                    TryCreateAndRegister(attribute.ProviderType);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"KryptonThemeCatalog.TryRegisterFromAssembly: " + ex.Message);
        }
    }

    private static void TryCreateAndRegister(Type? providerType)
    {
        if (providerType is null || !typeof(IKryptonThemeProvider).IsAssignableFrom(providerType))
        {
            return;
        }

        try
        {
            if (Activator.CreateInstance(providerType) is IKryptonThemeProvider provider)
            {
                Register(provider);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"KryptonThemeCatalog.TryCreateAndRegister: " + ex.Message);
        }
    }

    private static void OnCatalogChanged()
    {
        CatalogChanged?.Invoke(null, EventArgs.Empty);
        ThemeManager.NotifyThemeListChanged();
    }

    private static bool IsKnownExtraMode(PaletteMode mode) =>
        mode != PaletteMode.Global
        && mode != PaletteMode.Custom
        && !IsCoreMode(mode)
        && PaletteModeStrings.SupportedThemes.SecondToFirst.ContainsKey(mode);
}
