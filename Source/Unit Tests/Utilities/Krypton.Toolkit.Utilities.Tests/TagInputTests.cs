#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Utilities.Tests;

/// <summary>
/// `KryptonTagInputControl` defaults, add/remove, duplicates, max tags, and events.
/// SetSuggestions, category colours, empty AddTag, and event counts are asserted on KryptonTagInput
/// in Krypton.Toolkit.Tests.TagInputTests.
/// AllowCustomTags and Values.Reset are included here because the control exposes the same API.
/// </summary>
[TestFixture]
[Category("Unit")]
public class TagInputTests
{
    [Test]
    public void Defaults_Duplicates_Cancel_MaxTags_AllowCustomTags_AndReset()
    {
        using var form = new Form
        {
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-32000, -32000),
            Size = new Size(400, 200)
        };
        using var control = new KryptonTagInputControl();
        form.Controls.Add(control);
        form.Show();
        for (var i = 0; i < 4; i++)
        {
            Application.DoEvents();
        }

        Assert.That(control.Values.IsDefault, Is.True, "Utilities Values.IsDefault is true");
        Assert.That(control.Tags, Is.Empty, "Utilities Tags collection is empty");

        control.TagAdding += (_, e) =>
        {
            if (string.Equals(e.Tag, "reject", StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true;
            }
        };

        Assert.That(control.AddTag("Bug"), Is.True, "Utilities AddTag Bug succeeds");
        Assert.That(control.AddTag("bug"), Is.False, "Utilities duplicate Bug is rejected");
        Assert.That(control.AddTag("reject"), Is.False, "Utilities TagAdding can cancel");
        control.Values.AllowDuplicates = true;
        Assert.That(control.AddTag("Bug"), Is.True, "Utilities duplicate allowed");
        Assert.That(control.AddTag("Keep"), Is.True, "Utilities Keep succeeds");
        Assert.That(control.RemoveTag("Bug"), Is.True, "Utilities RemoveTag removes the first Bug only");
        Assert.That(control.Tags[0], Is.EqualTo("Bug"), "Utilities remaining Bug stays at index 0");
        Assert.That(control.Tags[1], Is.EqualTo("Keep"), "Utilities Keep is still the last tag");

        control.ClearTags();
        control.Values.AllowDuplicates = false;
        control.Values.MaxTags = 1;
        Assert.That(control.AddTag("Only"), Is.True, "Utilities first tag under MaxTags=1 succeeds");
        control.Tags[0] = "Swapped";
        Assert.That(control.Tags[0], Is.EqualTo("Swapped"), "Utilities replace under MaxTags=1 succeeds");
        Assert.That(control.AddTag("Two"), Is.False, "Utilities second tag under MaxTags=1 is rejected");

        control.ClearTags();
        control.Values.MaxTags = 0;
        control.SetSuggestions(new[] { "Alpha", "Beta" });
        control.Values.AllowCustomTags = false;
        Assert.That(control.AddTag("Gamma"), Is.False, "Custom tag rejected when AllowCustomTags is false");
        Assert.That(control.AddTag("Alpha"), Is.True, "Suggestion Alpha accepted when AllowCustomTags is false");

        control.Values.CueHintText = "Add a tag";
        Assert.That(control.Values.IsDefault, Is.False, "Values.IsDefault is false after CueHintText change");
        control.Values.Reset();
        Assert.That(control.Values.IsDefault, Is.True, "Values.Reset restores IsDefault");
    }
}
