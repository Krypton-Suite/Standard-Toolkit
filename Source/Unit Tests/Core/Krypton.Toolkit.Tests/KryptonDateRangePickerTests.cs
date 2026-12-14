#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class KryptonDateRangePickerTests : KryptonTestFixture
{
    [Test]
    public void Cancel_LeavesValueAndDoesNotRaiseValueChanged()
    {
        using var host = new PickerHost();
        int changes = 0;
        host.Picker.ValueChanged += (_, _) => changes++;
        KryptonDateRange original = host.Picker.Value!;

        host.Picker.ShowDropDown();
        KryptonMonthCalendar calendar = host.RequireCalendar();
        calendar.SetSelectionRange(original.Start.AddDays(3), original.End.AddDays(10));
        host.Picker.CloseDropDown(false);

        Assert.That(host.Picker.Value, Is.EqualTo(original));
        Assert.That(changes, Is.EqualTo(0));
        Assert.That(host.Picker.IsDropped, Is.False);
    }

    [Test]
    public void Escape_DoesNotApplyTheDraft()
    {
        using var host = new PickerHost();
        int changes = 0;
        host.Picker.ValueChanged += (_, _) => changes++;
        KryptonDateRange original = host.Picker.Value!;

        host.Picker.ShowDropDown();
        Control popup = host.RequirePopup();
        MethodInfo? processDialogKey = popup.GetType().GetMethod("ProcessDialogKey", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(processDialogKey, Is.Not.Null);
        processDialogKey!.Invoke(popup, new object[] { Keys.Escape });

        Assert.That(host.Picker.Value, Is.EqualTo(original));
        Assert.That(changes, Is.EqualTo(0));
        Assert.That(host.Picker.IsDropped, Is.False);
    }

    [Test]
    public void WeekendDaysFor_FollowsTheCulture()
    {
        Assert.That(KryptonDateRangePicker.WeekendDaysFor(new CultureInfo("ar-SA")),
            Is.EqualTo(KryptonWeekendDays.Friday | KryptonWeekendDays.Saturday));
        Assert.That(KryptonDateRangePicker.WeekendDaysFor(new CultureInfo("en-GB")),
            Is.EqualTo(KryptonWeekendDays.Saturday | KryptonWeekendDays.Sunday));
    }

    [Test]
    public void DropDown_ExposesTheCalendarInTheAccessibilityTree()
    {
        using var host = new PickerHost();
        Assert.That(host.Picker.AccessibilityObject.GetChildCount(), Is.EqualTo(1));

        host.Picker.ShowDropDown();

        Assert.That(host.Picker.AccessibilityObject.GetChildCount(), Is.EqualTo(2));
        AccessibleObject? calendar = host.Picker.AccessibilityObject.GetChild(1);
        Assert.That(calendar, Is.Not.Null);
        Assert.That(calendar!.Parent, Is.SameAs(host.Picker.AccessibilityObject));
        Assert.That(calendar.GetChildCount(), Is.GreaterThan(0));
    }

    [Test]
    public void Binding_NullSource_DoesNotThrowWhenTheFormIsShown()
    {
        using var host = new PickerHost();
        host.Picker.Value = null;
        var model = new RangeModel();
        var source = new BindingSource { DataSource = model };
        var binding = new Binding(nameof(KryptonDateRangePicker.Value), source, nameof(RangeModel.Range), true, DataSourceUpdateMode.OnPropertyChanged)
        {
            DataSourceNullValue = null
        };

        Assert.That(() => host.Picker.DataBindings.Add(binding), Throws.Nothing);
        Application.DoEvents();
        Assert.That(host.Picker.Value, Is.Null);
        Assert.That(model.Range, Is.Null);
    }

    [Test]
    public void EmptyPicker_ScalingDoesNotCollapseItsHeight()
    {
        using var form = new Form();
        using var picker = new KryptonDateRangePicker();
        form.Controls.Add(picker);
        _ = picker.Handle;
        int initialHeight = picker.Height;

        picker.Scale(new SizeF(1.5f, 1.5f));

        Assert.That(picker.Height, Is.GreaterThanOrEqualTo(initialHeight));
        Assert.That(picker.GetPreferredSize(Size.Empty).Height, Is.GreaterThanOrEqualTo(initialHeight));
    }

    [Test]
    public void Apply_CommitsTheDraftAndUpdatesTheBinding()
    {
        using var host = new PickerHost();
        var model = new RangeModel { Range = host.Picker.Value };
        var source = new BindingSource { DataSource = model };
        var binding = new Binding(nameof(KryptonDateRangePicker.Value), source, nameof(RangeModel.Range), true, DataSourceUpdateMode.OnPropertyChanged)
        {
            DataSourceNullValue = null
        };
        host.Picker.DataBindings.Add(binding);
        int changes = 0;
        host.Picker.ValueChanged += (_, _) => changes++;

        host.Picker.ShowDropDown();
        host.RequireCalendar().SetSelectionRange(new DateTime(2026, 3, 1), new DateTime(2026, 3, 5));
        host.Picker.CloseDropDown(false);
        Assert.That(model.Range, Is.EqualTo(KryptonDateRange.Create(new DateTime(2026, 1, 1), new DateTime(2026, 1, 7), false)));
        Assert.That(changes, Is.EqualTo(0));

        host.Picker.ShowDropDown();
        host.RequireCalendar().SetSelectionRange(new DateTime(2026, 3, 1), new DateTime(2026, 3, 5));
        bool applied = false;
        host.Picker.CloseUp += (_, args) => applied = args.Applied;
        host.Picker.CloseDropDown(true);

        KryptonDateRange expected = KryptonDateRange.Create(new DateTime(2026, 3, 1), new DateTime(2026, 3, 5), false);
        Assert.That(host.Picker.Value, Is.EqualTo(expected));
        Assert.That(model.Range, Is.EqualTo(expected));
        Assert.That(changes, Is.EqualTo(1));
        Assert.That(applied, Is.True);
    }

    [Test]
    public void StartDate_ThrowsWhenItWouldInvertTheRange()
    {
        using var picker = new KryptonDateRangePicker
        {
            Value = KryptonDateRange.Create(new DateTime(2026, 5, 1), new DateTime(2026, 5, 4), false)
        };

        Assert.That(() => picker.StartDate = new DateTime(2026, 5, 9), Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(picker.StartDate, Is.EqualTo(new DateTime(2026, 5, 1)));
    }

    private sealed class RangeModel
    {
        public KryptonDateRange? Range { get; set; }
    }

    private sealed class PickerHost : IDisposable
    {
        private readonly Form _form;

        public PickerHost()
        {
            _form = new Form
            {
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Location = new Point(-2000, -2000),
                Size = new Size(320, 120)
            };
            Picker = new KryptonDateRangePicker
            {
                Value = KryptonDateRange.Create(new DateTime(2026, 1, 1), new DateTime(2026, 1, 7), false),
                Size = new Size(240, 28)
            };
            _form.Controls.Add(Picker);
            _form.Show();
            Application.DoEvents();
        }

        public KryptonDateRangePicker Picker { get; }

        public Control RequirePopup()
        {
            object? popup = typeof(KryptonDateRangePicker)
                .GetField("_popup", BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(Picker);
            Assert.That(popup, Is.InstanceOf<Control>());
            return (Control)popup!;
        }

        public KryptonMonthCalendar RequireCalendar()
        {
            KryptonMonthCalendar? calendar = FindCalendar(RequirePopup());
            Assert.That(calendar, Is.Not.Null);
            return calendar!;
        }

        public void Dispose()
        {
            Picker.CloseDropDown(false);
            _form.Dispose();
        }

        private static KryptonMonthCalendar? FindCalendar(Control root)
        {
            foreach (Control child in root.Controls)
            {
                if (child is KryptonMonthCalendar calendar)
                {
                    return calendar;
                }

                KryptonMonthCalendar? nested = FindCalendar(child);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }
    }
}
