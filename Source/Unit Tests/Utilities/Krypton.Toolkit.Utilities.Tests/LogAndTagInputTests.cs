#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Utilities.Tests;

[TestFixture]
[Category("Unit")]
public class UtilitiesTagInputTests
{
    [Test]
    public void UtilitiesTagInput_RejectsDuplicatesAndHonoursMaxTags()
    {
        using var form = new Form
        {
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-32000, -32000),
            Size = new Size(400, 200)
        };
        form.Show();
        using var control = new KryptonTagInputControl();
        form.Controls.Add(control);
        Assert.That(control.Values.IsDefault, Is.True);
        Assert.That(control.Tags, Is.Empty);

        control.TagAdding += (_, args) =>
        {
            if (string.Equals(args.Tag, "reject", StringComparison.OrdinalIgnoreCase))
            {
                args.Cancel = true;
            }
        };

        Assert.That(control.AddTag("Bug"), Is.True);
        Assert.That(control.AddTag("bug"), Is.False);
        Assert.That(control.AddTag("reject"), Is.False);
        control.Values.AllowDuplicates = true;
        Assert.That(control.AddTag("Bug"), Is.True);
        Assert.That(control.AddTag("Keep"), Is.True);
        Assert.That(control.RemoveTag("Bug"), Is.True);
        Assert.That(control.Tags[0], Is.EqualTo("Bug"));
        Assert.That(control.Tags[1], Is.EqualTo("Keep"));

        control.ClearTags();
        control.Values.AllowDuplicates = false;
        control.Values.MaxTags = 1;
        Assert.That(control.AddTag("Only"), Is.True);
        control.Tags[0] = "Swapped";
        Assert.That(control.Tags[0], Is.EqualTo("Swapped"));
        Assert.That(control.AddTag("Two"), Is.False);
        form.Close();
    }
}
