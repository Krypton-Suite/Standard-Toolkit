#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class TagInputTests
{
    [Test]
    public void ToolkitTagInput_MatchesThePublicContract()
    {
        using var form = new Form
        {
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-32000, -32000),
            Size = new Size(400, 200)
        };
        form.Show();
        using var control = new KryptonTagInput();
        form.Controls.Add(control);

        Assert.That(control.Values.IsDefault, Is.True);
        Assert.That(control.StateCommon.IsDefault, Is.True);
        Assert.That(control.Values.InputWidth, Is.EqualTo(120));
        Assert.That(control.Values.MaxTags, Is.EqualTo(0));
        Assert.That(control.Values.CommitOnEnter, Is.True);
        Assert.That(control.Values.CommitOnComma, Is.True);
        Assert.That(control.Values.AllowDuplicates, Is.False);
        Assert.That(control.Values.AllowCustomTags, Is.True);
        Assert.That(control.Values.ShowRemoveButton, Is.True);
        Assert.That(control.Tags, Is.Empty);

        var added = new List<string>();
        var removed = new List<string>();
        var changed = 0;
        control.TagAdded += (_, args) => added.Add(args.Tag);
        control.TagRemoved += (_, args) => removed.Add(args.Tag);
        control.TagsChanged += (_, _) => changed++;
        control.TagAdding += (_, args) =>
        {
            if (string.Equals(args.Tag, "reject", StringComparison.OrdinalIgnoreCase))
            {
                args.Cancel = true;
            }
        };

        Assert.That(control.AddTag("Bug"), Is.True);
        Assert.That(control.AddTag("bug"), Is.False);
        Assert.That(control.AddTag(""), Is.False);
        Assert.That(control.AddTag("reject"), Is.False);
        Assert.That(control.AddTag("Feature"), Is.True);
        Assert.That(control.Tags, Is.EqualTo(new[] { "Bug", "Feature" }));
        Assert.That(added, Has.Count.EqualTo(2));
        Assert.That(changed, Is.GreaterThanOrEqualTo(2));

        control.Values.AllowDuplicates = true;
        Assert.That(control.AddTag("Bug"), Is.True);
        Assert.That(control.Tags, Has.Count.EqualTo(3));
        Assert.That(control.RemoveTag("feature"), Is.True);
        Assert.That(control.Tags, Has.Count.EqualTo(2));
        Assert.That(removed, Has.Count.EqualTo(1));

        control.ClearTags();
        Assert.That(control.Tags, Is.Empty);
        control.Values.AllowDuplicates = true;
        Assert.That(control.AddTag("Dup"), Is.True);
        Assert.That(control.AddTag("Dup"), Is.True);
        Assert.That(control.AddTag("Keep"), Is.True);
        Assert.That(control.RemoveTag("Dup"), Is.True);
        Assert.That(control.Tags[0], Is.EqualTo("Dup"));
        Assert.That(control.Tags[1], Is.EqualTo("Keep"));
        control.Tags[0] = "Replaced";
        Assert.That(control.Tags[0], Is.EqualTo("Replaced"));
        Assert.That(control.Tags, Has.Count.EqualTo(2));

        control.ClearTags();
        control.Values.AllowDuplicates = false;
        control.Values.MaxTags = 1;
        Assert.That(control.AddTag("Only"), Is.True);
        control.Tags[0] = "Swapped";
        Assert.That(control.Tags[0], Is.EqualTo("Swapped"));
        Assert.That(control.AddTag("Two"), Is.False);

        control.SetSuggestions(new[] { "Alpha", "Beta" });
        Assert.That(control.Suggestions, Has.Count.EqualTo(2));
        control.Values.AllowCustomTags = false;
        control.Values.MaxTags = 0;
        control.ClearTags();
        Assert.That(control.AddTag("Gamma"), Is.False);
        Assert.That(control.AddTag("Alpha"), Is.True);
        control.SetCategoryColor("Alpha", Color.SteelBlue);
        Assert.That(control.TryGetCategoryColor("alpha", out var color), Is.True);
        Assert.That(color.ToArgb(), Is.EqualTo(Color.SteelBlue.ToArgb()));

        control.Values.CueHintText = "Add a tag";
        Assert.That(control.Values.IsDefault, Is.False);
        control.Values.Reset();
        Assert.That(control.Values.IsDefault, Is.True);
        form.Close();
    }
}
