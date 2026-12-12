#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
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
public class KryptonDateTimePickerShowTimeTests : KryptonTestFixture
{
    private static readonly DateTime Sample = new DateTime(2026, 11, 24, 14, 30, 45, 123, DateTimeKind.Utc);

    [Test]
    public void ShowTime_DefaultsToFalse_AndDoesNotSerialize()
    {
        using var picker = new KryptonDateTimePicker();
        System.ComponentModel.PropertyDescriptor? property = System.ComponentModel.TypeDescriptor.GetProperties(picker)["ShowTime"];

        Assert.That(picker.ShowTime, Is.False);
        Assert.That(property, Is.Not.Null);
        Assert.That(property!.Category, Is.EqualTo("Behavior"));
        Assert.That(property.ShouldSerializeValue(picker), Is.False);

        picker.ShowTime = true;
        Assert.That(property.ShouldSerializeValue(picker), Is.True);
        picker.ShowTime = false;
        Assert.That(property.ShouldSerializeValue(picker), Is.False);
    }

    [Test]
    public void ShowTime_RepeatedAssignment_DoesNotChangeTheStoredValue()
    {
        using var picker = new KryptonDateTimePicker();
        picker.Value = Sample;

        picker.ShowTime = true;
        picker.ShowTime = true;
        picker.ShowTime = false;
        picker.ShowTime = false;

        Assert.That(picker.Value, Is.EqualTo(Sample));
        Assert.That(picker.Value.Kind, Is.EqualTo(DateTimeKind.Utc));
        Assert.That(picker.Value.Millisecond, Is.EqualTo(123));
        Assert.That(picker.Format, Is.EqualTo(DateTimePickerFormat.Long));
        Assert.That(picker.ShowUpDown, Is.False);
        Assert.That(picker.ShowCheckBox, Is.False);
    }

    [Test]
    public void ShowTime_LeavesNullAndCheckedUntouched()
    {
        using var picker = new KryptonDateTimePicker();
        picker.ShowCheckBox = true;
        picker.Checked = false;

        picker.ShowTime = true;

        Assert.That(picker.Checked, Is.False);
        Assert.That(picker.ValueNullable, Is.EqualTo(DBNull.Value));

        picker.Value = Sample;
        picker.ShowTime = false;

        Assert.That(picker.Checked, Is.True);
        Assert.That(picker.Value, Is.EqualTo(Sample));
        Assert.That(picker.ValueNullable, Is.EqualTo(Sample));
    }

    [Test]
    public void Value_CanBeAssignedBeforeOrAfterShowTime()
    {
        using var before = new KryptonDateTimePicker();
        before.Value = Sample;
        before.ShowTime = true;
        Assert.That(before.Value, Is.EqualTo(Sample));

        using var after = new KryptonDateTimePicker();
        after.ShowTime = true;
        after.Value = Sample;
        Assert.That(after.Value, Is.EqualTo(Sample));
        Assert.That(after.Value.Kind, Is.EqualTo(DateTimeKind.Utc));
    }

    [Test]
    public void Display_AppendsShortTime_ForLongShortAndDateOnlyCustom()
    {
        using var host = new PickerHost();
        KryptonDateTimePicker picker = host.Picker;
        picker.Value = Sample;

        picker.Format = DateTimePickerFormat.Long;
        Settle(picker);
        Assert.That(picker.Text, Is.EqualTo(Sample.ToString(CultureInfo.CurrentCulture.DateTimeFormat.LongDatePattern)));
        picker.ShowTime = true;
        Settle(picker);
        Assert.That(picker.Text, Is.EqualTo(Expected(Sample, CultureInfo.CurrentCulture.DateTimeFormat.LongDatePattern)));

        picker.Format = DateTimePickerFormat.Short;
        Settle(picker);
        Assert.That(picker.Text, Is.EqualTo(Expected(Sample, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern)));

        picker.ShowTime = false;
        picker.Format = DateTimePickerFormat.Custom;
        picker.CustomFormat = @"dd/MM/yyyy";
        Settle(picker);
        Assert.That(picker.Text, Is.EqualTo(Sample.ToString(@"dd/MM/yyyy")));
        picker.ShowTime = true;
        Settle(picker);
        Assert.That(picker.Text, Is.EqualTo(Expected(Sample, @"dd/MM/yyyy")));
    }

    [Test]
    public void Display_KeepsExistingTimeFormats()
    {
        using var host = new PickerHost();
        KryptonDateTimePicker picker = host.Picker;
        picker.Value = Sample;

        picker.Format = DateTimePickerFormat.Time;
        Settle(picker);
        string timeOnly = picker.Text;
        picker.ShowTime = true;
        Settle(picker);
        Assert.That(picker.Text, Is.EqualTo(timeOnly));
        Assert.That(picker.Text, Is.EqualTo(Sample.ToString(CultureInfo.CurrentCulture.DateTimeFormat.LongTimePattern)));

        picker.Format = DateTimePickerFormat.Custom;
        picker.CustomFormat = @"HH:mm";
        Settle(picker);
        Assert.That(picker.Text, Is.EqualTo(Sample.ToString(@"HH:mm")));

        picker.CustomFormat = @"'h' dd/MM/yyyy";
        Settle(picker);
        Assert.That(picker.Text, Is.EqualTo(Expected(Sample, @"'h' dd/MM/yyyy")));
    }

    [Test]
    public void Display_UsesTheCurrentCultureShortTime()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo german = CultureInfo.GetCultureInfo("de-DE");
            CultureInfo.CurrentCulture = german;
            using var host = new PickerHost();
            host.Picker.Format = DateTimePickerFormat.Short;
            host.Picker.ShowTime = true;
            host.Picker.Value = Sample;
            Settle(host.Picker);

            string expected = Sample.ToString(german.DateTimeFormat.ShortDatePattern + " " + german.DateTimeFormat.ShortTimePattern, german);
            Assert.That(host.Picker.Text, Is.EqualTo(expected));
            Assert.That(host.Picker.Text, Does.Not.Contain("AM"));
            Assert.That(host.Picker.Text, Does.Not.Contain("PM"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Test]
    public void Calendar_PreservesTime_AndKindOnlyWhenShowTime()
    {
        using var host = new PickerHost();
        KryptonDateTimePicker picker = host.Picker;
        picker.Value = Sample;
        using KryptonContextMenu menu = OpenDropDown(picker);
        KryptonContextMenuMonthCalendar calendar = CalendarOf(picker);

        calendar.SetSelectionRange(new DateTime(2026, 11, 25), new DateTime(2026, 11, 25));

        Assert.That(picker.Value.Date, Is.EqualTo(new DateTime(2026, 11, 25)));
        Assert.That(picker.Value.Hour, Is.EqualTo(14));
        Assert.That(picker.Value.Minute, Is.EqualTo(30));
        Assert.That(picker.Value.Second, Is.EqualTo(45));
        Assert.That(picker.Value.Millisecond, Is.EqualTo(123));
        Assert.That(picker.Value.Kind, Is.EqualTo(DateTimeKind.Unspecified));

        menu.Close();
        picker.Value = Sample;
        picker.ShowTime = true;
        using KryptonContextMenu timeMenu = OpenDropDown(picker);
        CalendarOf(picker).SetSelectionRange(new DateTime(2026, 11, 26), new DateTime(2026, 11, 26));

        Assert.That(picker.Value.Date, Is.EqualTo(new DateTime(2026, 11, 26)));
        Assert.That(picker.Value.TimeOfDay, Is.EqualTo(Sample.TimeOfDay));
        Assert.That(picker.Value.Kind, Is.EqualTo(DateTimeKind.Utc));
        Assert.That(timeMenu, Is.Not.Null);
    }

    [Test]
    public void TimeEditor_PreservesDateSecondsMillisecondsAndKind()
    {
        using var host = new PickerHost();
        KryptonDateTimePicker picker = host.Picker;
        picker.ShowTime = true;
        picker.Value = Sample;
        int changes = 0;
        picker.ValueChanged += (_, _) => changes++;
        using KryptonContextMenu menu = OpenDropDown(picker);

        KryptonDateTimePicker editor = EditorOf(picker);
        editor.Value = new DateTime(1999, 1, 1, 15, 45, 1);

        Assert.That(changes, Is.EqualTo(1));
        Assert.That(picker.Value.Date, Is.EqualTo(Sample.Date));
        Assert.That(picker.Value.Hour, Is.EqualTo(15));
        Assert.That(picker.Value.Minute, Is.EqualTo(45));
        Assert.That(picker.Value.Second, Is.EqualTo(45));
        Assert.That(picker.Value.Millisecond, Is.EqualTo(123));
        Assert.That(picker.Value.Kind, Is.EqualTo(DateTimeKind.Utc));
        Assert.That(menu, Is.Not.Null);

        editor.Value = picker.Value;
        Assert.That(changes, Is.EqualTo(1));
    }

    [Test]
    public void TimeEditor_ClampsToMinAndMax()
    {
        using var host = new PickerHost();
        KryptonDateTimePicker picker = host.Picker;
        picker.ShowTime = true;
        picker.MinDate = new DateTime(2026, 11, 24, 10, 30, 0);
        picker.MaxDate = new DateTime(2026, 11, 24, 16, 0, 0);
        picker.Value = new DateTime(2026, 11, 24, 14, 30, 0);
        using KryptonContextMenu menu = OpenDropDown(picker);
        KryptonDateTimePicker editor = EditorOf(picker);

        editor.Value = new DateTime(2026, 11, 24, 9, 30, 0);
        Assert.That(picker.Value, Is.EqualTo(picker.MinDate));

        editor.Value = new DateTime(2026, 11, 24, 17, 0, 0);
        Assert.That(picker.Value, Is.EqualTo(picker.MaxDate));
        Assert.That(menu, Is.Not.Null);
    }

    [Test]
    public void DropDown_OmitsTheTimeEditor_WhenShowTimeIsFalse()
    {
        using var host = new PickerHost();
        using KryptonContextMenu menu = OpenDropDown(host.Picker);

        Assert.That(TimeItemOf(host.Picker), Is.Null);
        Assert.That(menu.Items.OfType<KryptonContextMenuMonthCalendar>().Count(), Is.EqualTo(1));
    }

    [Test]
    public void ShowUpDown_DisplaysTheTime_WhenShowTimeIsTrue()
    {
        using var host = new PickerHost();
        KryptonDateTimePicker picker = host.Picker;
        picker.ShowUpDown = true;
        picker.ShowTime = true;
        picker.Value = Sample;
        Settle(picker);

        Assert.That(picker.ShowUpDown, Is.True);
        Assert.That(picker.Text, Is.EqualTo(Expected(Sample, CultureInfo.CurrentCulture.DateTimeFormat.LongDatePattern)));
        Assert.That(picker.Value, Is.EqualTo(Sample));
    }

    private static void Settle(KryptonDateTimePicker picker)
    {
        picker.PerformLayout();
        Application.DoEvents();
    }

    private static string Expected(DateTime value, string datePattern) =>
        value.ToString(datePattern + " " + CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern);

    private static KryptonContextMenu OpenDropDown(KryptonDateTimePicker picker)
    {
        KryptonContextMenu? menu = null;
        void OnDropDown(object? sender, DateTimePickerDropArgs e) => menu = e.KryptonContextMenu;
        picker.DropDown += OnDropDown;
        try
        {
            typeof(KryptonDateTimePicker).GetMethod("OnDropDownClick", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(picker, new object[] { picker, EventArgs.Empty });
        }
        finally
        {
            picker.DropDown -= OnDropDown;
        }

        Assert.That(menu, Is.Not.Null);
        return menu!;
    }

    private static KryptonContextMenuMonthCalendar CalendarOf(KryptonDateTimePicker picker) =>
        (KryptonContextMenuMonthCalendar)typeof(KryptonDateTimePicker)
            .GetField("_kmc", BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(picker)!;

    private static object? TimeItemOf(KryptonDateTimePicker picker) =>
        typeof(KryptonDateTimePicker).GetField("_timeItem", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(picker);

    private static KryptonDateTimePicker EditorOf(KryptonDateTimePicker picker)
    {
        object item = TimeItemOf(picker)!;
        return (KryptonDateTimePicker)item.GetType().GetProperty("Editor", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(item)!;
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
                Location = new Point(-2400, -2400),
                Size = new Size(420, 160)
            };
            Picker = new KryptonDateTimePicker
            {
                Location = new Point(12, 12),
                Size = new Size(280, 28)
            };
            _form.Controls.Add(Picker);
            _form.Show();
            Application.DoEvents();
            Picker.PerformLayout();
        }

        public KryptonDateTimePicker Picker { get; }

        public void Dispose() => _form.Dispose();
    }
}
