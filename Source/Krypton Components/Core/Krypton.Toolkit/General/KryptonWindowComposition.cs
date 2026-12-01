#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Applies a window backdrop to a <see cref="KryptonForm"/> or an ordinary <see cref="Form"/>.
/// The binding reapplies the last request when the handle is recreated and removes native state on dispose.
/// Ordinary forms swallow background erase while a native material is applied. They do not gain Krypton caption buttons.
/// </summary>
public static class KryptonWindowComposition
{
    private static readonly ConditionalWeakTable<Form, FormBinding> _bindings = new ConditionalWeakTable<Form, FormBinding>();

    /// <summary>Support for <paramref name="backdrop"/> on this operating system.</summary>
    public static WindowCompositionDecision GetSupport(WindowBackdropType backdrop) =>
        WindowCompositionPolicy.Select(WindowCompositionEnvironment.Current, backdrop);

    /// <summary>
    /// Stores <paramref name="request"/> on <paramref name="form"/> and applies it when the handle exists.
    /// Returns <see langword="false"/> when the material could not be applied.
    /// </summary>
    public static bool TryApply(Form form, WindowBackdropRequest request)
    {
        if (form == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(form));
        }

        if (request == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(request));
        }

        FormBinding binding = GetOrCreate(form);
        binding.Request = request.Copy();
        return binding.ApplyNow();
    }

    /// <summary>Removes the backdrop and the stored request. Safe to call when no backdrop was applied.</summary>
    public static void Clear(Form form)
    {
        if (form == null)
        {
            return;
        }

        FormBinding? binding;
        if (!_bindings.TryGetValue(form, out binding) || binding == null)
        {
            return;
        }

        binding.Request = new WindowBackdropRequest();
        binding.ClearNow();
    }

    /// <summary>Diagnostics for <paramref name="form"/>, or a default instance when nothing has been applied.</summary>
    public static WindowCompositionDiagnostics GetDiagnostics(Form form)
    {
        FormBinding? binding;
        if (form != null && _bindings.TryGetValue(form, out binding) && binding != null)
        {
            return binding.Controller.Diagnostics;
        }

        return new WindowCompositionDiagnostics
        {
            Detail = "No backdrop has been requested."
        };
    }

    /// <summary><see langword="true"/> when the last native apply for <paramref name="form"/> was accepted.</summary>
    public static bool IsApplied(Form form)
    {
        FormBinding? binding;
        return form != null && _bindings.TryGetValue(form, out binding) && binding != null && binding.Controller.IsBackdropApplied;
    }

    /// <summary>Records that custom chrome could not leave the caption transparent.</summary>
    public static void ReportCaptionFallback(Form form)
    {
        FormBinding? binding;
        if (form != null && _bindings.TryGetValue(form, out binding) && binding != null)
        {
            binding.Controller.NoteCaptionOpaqueFallback();
        }
    }

    /// <summary>
    /// <see langword="true"/> when the form's caption should skip the opaque caption blit.
    /// </summary>
    public static bool WantsBackdropCaption(Form form)
    {
        WindowCompositionDiagnostics diagnostics = GetDiagnostics(form);
        return diagnostics.IsApplied && diagnostics.Caption == CaptionComposition.BackdropCaption;
    }

    /// <summary>Text for a diagnostics pane: Windows build, runtime, request, backend, and fallback.</summary>
    public static string Describe(Form form)
    {
        WindowCompositionEnvironment environment = WindowCompositionEnvironment.Current;
        WindowCompositionDiagnostics diagnostics = GetDiagnostics(form);
        var text = new StringBuilder();
        text.Append("Windows ");
        text.Append(environment.Major);
        text.Append('.');
        text.Append(environment.Minor);
        text.Append(" build ");
        text.Append(environment.Build);
        text.Append(Environment.NewLine);
        text.Append(".NET ");
        text.Append(Environment.Version);
        text.Append(Environment.NewLine);
        text.Append(diagnostics);
        return text.ToString();
    }

    private static FormBinding GetOrCreate(Form form)
    {
        FormBinding? binding;
        if (_bindings.TryGetValue(form, out binding) && binding != null)
        {
            return binding;
        }

        binding = new FormBinding(form);
        _bindings.Add(form, binding);
        return binding;
    }

    private static bool IsDesignMode(Form form) => form.Site != null && form.Site.DesignMode;

    private static bool ResolvePaletteIsDark(Form form)
    {
        if (form is VisualForm visual)
        {
            PaletteBase palette = visual.GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette;
            Color surface = palette.GetBackColor1(PaletteBackStyle.HeaderForm, PaletteState.Normal);
            if (surface.IsEmpty || surface.A == 0)
            {
                surface = palette.GetBackColor1(PaletteBackStyle.PanelClient, PaletteState.Normal);
            }

            return WindowCompositionPolicy.PaletteIsDark(surface);
        }

        return WindowCompositionPolicy.PaletteIsDark(form.BackColor);
    }

    private sealed class FormBinding
    {
        private Form? _form;
        private readonly CompositionEraseWindow? _erase;
        private bool _detached;

        public FormBinding(Form form)
        {
            _form = form;
            Controller = new WindowCompositionController(new DwmWindowCompositionNative());
            Request = new WindowBackdropRequest();
            _form.HandleCreated += OnHandleCreated;
            _form.HandleDestroyed += OnHandleDestroyed;
            _form.Disposed += OnDisposed;
            SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
            // KryptonForm already swallows WM_ERASEBKGND and suppresses its client panel.
            if (!(form is KryptonForm))
            {
                _erase = new CompositionEraseWindow(this);
                if (_form.IsHandleCreated)
                {
                    _erase.AssignHandle(_form.Handle);
                }
            }
        }

        public WindowCompositionController Controller { get; }

        public WindowBackdropRequest Request { get; set; }

        public bool ApplyNow()
        {
            Form? form = _form;
            if (_detached || form == null || form.IsDisposed)
            {
                return false;
            }

            if (IsDesignMode(form))
            {
                Controller.HandleDestroyed();
                Controller.Diagnostics.Requested = Request.Backdrop;
                Controller.Diagnostics.Detail = "Design mode does not apply window composition.";
                Controller.Diagnostics.Caption = CaptionComposition.NotRequested;
                return false;
            }

            if (!form.IsHandleCreated || form.Handle == IntPtr.Zero)
            {
                return Controller.Apply(IntPtr.Zero, Request, ResolvePaletteIsDark(form));
            }

            return Controller.Apply(form.Handle, Request, ResolvePaletteIsDark(form));
        }

        public void ClearNow()
        {
            Form? form = _form;
            if (form != null && form.IsHandleCreated && form.Handle != IntPtr.Zero)
            {
                Controller.Clear(form.Handle);
            }
            else
            {
                Controller.HandleDestroyed();
            }
        }

        private void OnHandleCreated(object? sender, EventArgs e)
        {
            Form? form = _form;
            if (_erase != null && form != null && form.IsHandleCreated)
            {
                _erase.AssignHandle(form.Handle);
            }

            ApplyNow();
        }

        private void OnHandleDestroyed(object? sender, EventArgs e)
        {
            if (_erase != null)
            {
                _erase.ReleaseHandle();
            }

            Controller.HandleDestroyed();
        }

        private void OnUserPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category == UserPreferenceCategory.Color
                || e.Category == UserPreferenceCategory.VisualStyle
                || e.Category == UserPreferenceCategory.General)
            {
                ApplyNow();
            }
        }

        private void OnDisposed(object? sender, EventArgs e)
        {
            if (_detached)
            {
                return;
            }

            _detached = true;
            Form? form = _form;
            if (form != null)
            {
                form.HandleCreated -= OnHandleCreated;
                form.HandleDestroyed -= OnHandleDestroyed;
                form.Disposed -= OnDisposed;
                if (form.IsHandleCreated && form.Handle != IntPtr.Zero)
                {
                    Controller.Clear(form.Handle);
                }
            }

            SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
            Controller.Dispose();
            if (_erase != null)
            {
                _erase.ReleaseHandle();
            }

            // ConditionalWeakTable has no Remove on net472. Drop the form reference so the
            // entry can be collected with the form. Events are already unhooked.
            _form = null;
        }
    }

    /// <summary>
    /// Swallows <c>WM_ERASEBKGND</c> for an ordinary form while a native backdrop is applied,
    /// so the system material is not covered by an opaque background fill.
    /// </summary>
    private sealed class CompositionEraseWindow : NativeWindow
    {
        private const int WM_ERASEBKGND = 0x0014;
        private readonly FormBinding _binding;

        public CompositionEraseWindow(FormBinding binding)
        {
            _binding = binding;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_ERASEBKGND && _binding.Controller.IsBackdropApplied)
            {
                m.Result = (IntPtr)1;
                return;
            }

            base.WndProc(ref m);
        }
    }
}
