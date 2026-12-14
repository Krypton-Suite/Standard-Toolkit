#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.ComponentModel;
using System.Reflection;
using Krypton.Navigator;
using Krypton.Ribbon;
using Krypton.Test.Common;
using Krypton.Toolkit;
using Krypton.Toolkit.Utilities;
using Krypton.Workspace;

namespace Krypton.Toolkit.Tests;

/// <summary>
/// Replaces Scripts/UnitTests/UnitTest-DesignerSerializationDefaults.ps1 for the NUnit suite.
/// Assemblies are loaded through project references instead of Bin\.
/// </summary>
[TestFixture]
[NUnit.Framework.Category("Unit")]
public class DesignerSerializationDefaultsTests : KryptonTestFixture
{
    [Test]
    public void FocusedFactoryValues_DoNotLookModified()
    {
        var failures = new List<string>();

        var globalStrings = new KryptonGlobalToolkitStrings();
        var messageBox = globalStrings.MessageBoxStrings;
        var preview = new KryptonPrintPreviewDialogStrings();
        AddSerializeFailure(failures, "ToolkitStrings.MessageBoxStrings", DesignerDefaultAudit.ShouldSerialize(globalStrings, "MessageBoxStrings"));
        AddSerializeFailure(failures, "MessageBoxStrings.MoreDetails", DesignerDefaultAudit.ShouldSerialize(messageBox, "MoreDetails"));
        AddSerializeFailure(failures, "MessageBoxStrings.LessDetails", DesignerDefaultAudit.ShouldSerialize(messageBox, "LessDetails"));
        AddSerializeFailure(failures, "ToolkitStrings.SplashScreenStrings", DesignerDefaultAudit.ShouldSerialize(globalStrings, "SplashScreenStrings"));
        AddSerializeFailure(failures, "ToolkitStrings.PrintPreviewDialogStrings", DesignerDefaultAudit.ShouldSerialize(globalStrings, "PrintPreviewDialogStrings"));
        if (!preview.IsDefault)
        {
            failures.Add("KryptonPrintPreviewDialogStrings.IsDefault is false after construction.");
        }

        if (preview.ZoomInButtonText != "Zoom &In"
            || preview.ZoomOutButtonText != "Zoom &Out"
            || preview.PaginationPartOneText != "Page"
            || preview.PaginationPartTwoText != "of")
        {
            failures.Add(
                "Print preview defaults are ZoomIn='" + preview.ZoomInButtonText
                + "' ZoomOut='" + preview.ZoomOutButtonText
                + "' Page1='" + preview.PaginationPartOneText
                + "' Page2='" + preview.PaginationPartTwoText + "'.");
        }

        using (var progress = new KryptonProgressBar())
        {
            AddSerializeFailure(failures, "KryptonProgressBar.TextShadowColor", DesignerDefaultAudit.ShouldSerialize(progress, "TextShadowColor"));
            AddSerializeFailure(failures, "KryptonProgressBar.TextBackdropColor", DesignerDefaultAudit.ShouldSerialize(progress, "TextBackdropColor"));
            AddSerializeFailure(failures, "KryptonProgressBar.StateCommon.Back.Color1", DesignerDefaultAudit.ShouldSerialize(progress.StateCommon.Back, "Color1"));
        }

        using (var button = new KryptonButton())
        {
            AddSerializeFailure(failures, "KryptonButton.Values.DropDownArrowColor", DesignerDefaultAudit.ShouldSerialize(button.Values, "DropDownArrowColor"));
        }

        using (var scroll = new KryptonHScrollBar())
        {
            AddSerializeFailure(failures, "KryptonHScrollBar.StateNormal.Border.Color1", DesignerDefaultAudit.ShouldSerialize(scroll.StateNormal.Border, "Color1"));
        }

        using (var menuBar = new KryptonMenuBar())
        {
            if (!menuBar.StateBarBackground.IsDefault || menuBar.StateBarBackground.ToString() != string.Empty)
            {
                failures.Add("MenuBar.StateBarBackground display='" + menuBar.StateBarBackground + "' IsDefault=" + menuBar.StateBarBackground.IsDefault);
            }
        }

        using (var ribbon = new KryptonRibbon())
        {
            var bar = ribbon.NotificationBar;
            if (!bar.IsDefault || bar.ToString() != string.Empty)
            {
                failures.Add("NotificationBar fresh display='" + bar + "' IsDefault=" + bar.IsDefault);
            }

            AddSerializeFailure(failures, "KryptonRibbon.NotificationBar", DesignerDefaultAudit.ShouldSerialize(ribbon, "NotificationBar"));
            AddSerializeFailure(failures, "NotificationBar.ActionButtonTexts", DesignerDefaultAudit.ShouldSerialize(bar, "ActionButtonTexts"));
            AddSerializeFailure(failures, "NotificationBar.Icon", DesignerDefaultAudit.ShouldSerialize(bar, "Icon"));
            AddSerializeFailure(failures, "NotificationBar.ActionButtonImages", DesignerDefaultAudit.ShouldSerialize(bar, "ActionButtonImages"));
            AddSerializeFailure(failures, "NotificationBar.ActionButtonCommands", DesignerDefaultAudit.ShouldSerialize(bar, "ActionButtonCommands"));
            AddSerializeFailure(failures, "NotificationBar.CustomBackColor", DesignerDefaultAudit.ShouldSerialize(bar, "CustomBackColor"));
            AddSerializeFailure(failures, "NotificationBar.Padding", DesignerDefaultAudit.ShouldSerialize(bar, "Padding"));
            AddSerializeFailure(failures, "RibbonAppButton.BackColor1", DesignerDefaultAudit.ShouldSerialize(ribbon.StateCommon.RibbonAppButton, "BackColor1"));

            bar.Title = "UPDATES AVAILABLE";
            if (bar.IsDefault || bar.ToString() != "Modified")
            {
                failures.Add("NotificationBar edited display='" + bar + "' IsDefault=" + bar.IsDefault);
            }

            if (!DesignerDefaultAudit.ShouldSerialize(ribbon, "NotificationBar"))
            {
                failures.Add("KryptonRibbon.NotificationBar ShouldSerialize=false after Title change.");
            }

            ribbon.ResetNotificationBar();
            if (!bar.IsDefault || bar.ToString() != string.Empty)
            {
                failures.Add("NotificationBar after reset display='" + bar + "' IsDefault=" + bar.IsDefault);
            }
        }

        Assert.That(failures, Is.Empty, string.Join(Environment.NewLine, failures));
    }

    [Test]
    public void FreshToolboxComponents_DoNotReportModifiedStorage()
    {
        TouchAssemblies();

        var hits = new List<string>();
        var errors = new List<string>();
        var created = 0;

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.GetName().Name?.StartsWith("Krypton.", StringComparison.Ordinal) != true)
            {
                continue;
            }

            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException exception)
            {
                types = exception.Types.Where(type => type != null).Cast<Type>().ToArray();
            }

            foreach (var type in types)
            {
                if (type == null || !type.IsClass || type.IsAbstract || type.IsGenericType || !type.IsPublic)
                {
                    continue;
                }

                if (!typeof(Component).IsAssignableFrom(type))
                {
                    continue;
                }

                var toolbox = type.GetCustomAttributes(typeof(ToolboxItemAttribute), true).OfType<ToolboxItemAttribute>().FirstOrDefault();
                if (toolbox != null && toolbox.ToolboxItemType == null)
                {
                    continue;
                }

                var constructor = type.GetConstructor(Type.EmptyTypes);
                if (constructor == null)
                {
                    continue;
                }

                object? instance = null;
                try
                {
                    instance = Activator.CreateInstance(type);
                    created++;
                }
                catch
                {
                    continue;
                }

                try
                {
                    hits.AddRange(DesignerDefaultAudit.Walk(instance!, type.Name));
                }
                catch (Exception exception)
                {
                    errors.Add(type.FullName + ": " + exception.Message);
                }
                finally
                {
                    if (instance is IDisposable disposable)
                    {
                        try
                        {
                            disposable.Dispose();
                        }
                        catch
                        {
                            // Disposal failures are reported only when the walk itself failed.
                        }
                    }
                }
            }
        }

        Assert.That(created, Is.GreaterThan(0), "No toolbox components were constructed.");
        var modified = hits
            .Distinct(StringComparer.Ordinal)
            .Where(hit => hit.EndsWith(" => Modified", StringComparison.Ordinal) || hit.EndsWith(" => IsDefault=false", StringComparison.Ordinal))
            .ToArray();

        Assert.That(errors, Is.Empty, string.Join(Environment.NewLine, errors));
        Assert.That(modified, Is.Empty, string.Join(Environment.NewLine, modified));
    }

    private static void TouchAssemblies()
    {
        _ = typeof(KryptonButton);
        _ = typeof(KryptonRibbon);
        _ = typeof(KryptonNavigator);
        _ = typeof(KryptonWorkspace);
        _ = typeof(Krypton.Docking.KryptonDockingManager);
        _ = typeof(KryptonButton);
        _ = typeof(Krypton.Toolkit.Utilities.KryptonMessageBoxExtended);
        _ = typeof(Krypton.Navigator.Utilities.NavigatorTabGroup);
        _ = typeof(Krypton.Charting.KryptonTimeline);
        _ = typeof(Krypton.Gauges.GaugeRange);
        _ = typeof(Krypton.Drawing.KryptonScreenColorPickerStrings);
        _ = typeof(Krypton.Themes.KryptonExtendedThemeProvider);
    }

    private static void AddSerializeFailure(List<string> failures, string name, bool shouldSerialize)
    {
        if (shouldSerialize)
        {
            failures.Add(name + " ShouldSerialize=true");
        }
    }
}
