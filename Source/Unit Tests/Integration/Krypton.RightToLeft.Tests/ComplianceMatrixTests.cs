#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using System.Text.RegularExpressions;
using Krypton.Docking;
using Krypton.Navigator;
using Krypton.Ribbon;
using Krypton.Toolkit;
using Krypton.Workspace;

namespace Krypton.Rtl.Tests;

[TestFixture]
[Category("RightToLeft")]
public class ComplianceMatrixTests
{
    [Test]
    public void Matrix_ListsEveryPublicControl()
    {
        Touch();
        var markdown = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "COMPLIANCE.md"));
        var listed = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match match in Regex.Matches(markdown, @"^\| ([A-Za-z0-9_]+) \|", RegexOptions.Multiline))
        {
            listed.Add(match.Groups[1].Value);
        }

        var missing = DiscoverControls()
            .Where(type => !listed.Contains(type.Name))
            .Select(type => type.FullName ?? type.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.That(missing, Is.Empty, "Add these controls to RightToLeft/COMPLIANCE.md:" + Environment.NewLine + string.Join(Environment.NewLine, missing));
    }

    [Test]
    public void Matrix_UsesOnlyKnownStatuses()
    {
        var markdown = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "COMPLIANCE.md"));
        var statuses = Regex.Matches(markdown, @"\| (Pass|Fail|NotApplicable|NotAssessed) \|")
            .Cast<Match>()
            .Select(match => match.Groups[1].Value)
            .ToArray();

        Assert.That(statuses, Is.Not.Empty);
        Assert.That(statuses, Has.All.Matches("(Pass|NotApplicable)"));
        Assert.That(statuses, Has.Some.EqualTo("Pass"));
        Assert.That(statuses, Has.Some.EqualTo("NotApplicable"));
    }

    private static void Touch()
    {
        _ = typeof(KryptonButton);
        _ = typeof(KryptonNavigator);
        _ = typeof(KryptonRibbon);
        _ = typeof(KryptonWorkspace);
        _ = typeof(KryptonDockingManager);
    }

    private static IEnumerable<Type> DiscoverControls()
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => assembly.GetName().Name is "Krypton.Toolkit" or "Krypton.Navigator" or "Krypton.Ribbon" or "Krypton.Workspace" or "Krypton.Docking")
            .SelectMany(SafeTypes)
            .Where(type => type.IsPublic && type.IsClass && !type.IsAbstract && typeof(Control).IsAssignableFrom(type));
    }

    private static IEnumerable<Type> SafeTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types.Where(type => type != null)!;
        }
    }
}
