#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Dialogs;

namespace Krypton.Dialogs.Tests;

[TestFixture]
[Category("Unit")]
public class FileOperationDefinitionTests
{
    [Test]
    public void OperationKinds_CoverCopyMoveRenameAndDelete()
    {
        Assert.That(Enum.GetNames(typeof(KryptonFileOperationKind)), Is.EqualTo(new[] { "Copy", "Move", "Rename", "Delete" }));
    }

    [Test]
    public void ConflictChoices_CoverReplaceSkipKeepBothAndCancel()
    {
        Assert.That(
            Enum.GetNames(typeof(KryptonFileConflictChoice)),
            Is.EqualTo(new[] { "Replace", "Skip", "KeepBoth", "Cancel" }));
    }

    [Test]
    public void DialogTypes_ArePublicAndDoNotConstructAWindow()
    {
        Assert.That(typeof(KryptonFileConflictDialog).IsAbstract, Is.True, "A static dialog type is abstract at the CLR level.");
        Assert.That(typeof(KryptonFileConflictDialog).IsSealed, Is.True);
        Assert.That(typeof(KryptonFileConflictDialog).IsSealed, Is.True);
        Assert.That(typeof(KryptonDeleteConfirmationDialog).GetConstructor(Type.EmptyTypes), Is.Null);
    }
}
