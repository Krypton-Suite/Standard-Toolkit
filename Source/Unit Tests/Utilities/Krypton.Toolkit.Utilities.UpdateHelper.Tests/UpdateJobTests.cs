#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;

namespace Krypton.Toolkit.Utilities.UpdateHelper.Tests;

/// <summary>
/// UpdateJob is internal. These tests call it through reflection so the helper project stays free of InternalsVisibleTo.
/// </summary>
[TestFixture]
[Category("Unit")]
public class UpdateJobTests
{
    [Test]
    public void Load_ReadsTheDocumentedJsonFields()
    {
        var path = Path.Combine(Path.GetTempPath(), "krypton-update-" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, "{\"processId\":42,\"zipPath\":\"C:\\\\pkg.zip\",\"destinationDirectory\":\"C:\\\\app\",\"restartExecutable\":\"app.exe\",\"restartArguments\":\"--updated\",\"waitTimeoutSeconds\":15}");
        try
        {
            var job = Load(path);

            Assert.That(Get<int>(job, "ProcessId"), Is.EqualTo(42));
            Assert.That(Get<string>(job, "ZipPath"), Is.EqualTo("C:\\pkg.zip"));
            Assert.That(Get<string>(job, "DestinationDirectory"), Is.EqualTo("C:\\app"));
            Assert.That(Get<string>(job, "RestartExecutable"), Is.EqualTo("app.exe"));
            Assert.That(Get<string>(job, "RestartArguments"), Is.EqualTo("--updated"));
            Assert.That(Get<int>(job, "WaitTimeoutSeconds"), Is.EqualTo(15));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public void Load_EmptyObject_Throws()
    {
        var path = Path.Combine(Path.GetTempPath(), "krypton-update-" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, "null");
        try
        {
            var exception = Assert.Throws<TargetInvocationException>(() => Load(path));
            Assert.That(exception!.InnerException, Is.InstanceOf<InvalidDataException>());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public void Load_MissingFile_Throws()
    {
        var exception = Assert.Throws<TargetInvocationException>(() => Load(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".json")));
        Assert.That(exception!.InnerException, Is.InstanceOf<FileNotFoundException>().Or.InstanceOf<DirectoryNotFoundException>());
    }

    private static object Load(string path)
    {
        var assembly = LoadHelper();
        var type = assembly.GetType("Krypton.Toolkit.Utilities.UpdateHelper.UpdateJob", throwOnError: true)!;
        var method = type.GetMethod("Load", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
        return method!.Invoke(null, new object[] { path })!;
    }

    private static Assembly LoadHelper()
    {
        var loaded = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(candidate => candidate.GetName().Name == "Krypton.Toolkit.Utilities.UpdateHelper");
        if (loaded != null)
        {
            return loaded;
        }

        var directory = Path.GetDirectoryName(typeof(UpdateJobTests).Assembly.Location) ?? ".";
        var beside = Path.Combine(directory, "Krypton.Toolkit.Utilities.UpdateHelper.exe");
        if (File.Exists(beside))
        {
            return Assembly.LoadFrom(beside);
        }

        var cursor = new DirectoryInfo(directory);
        while (cursor != null)
        {
            var bin = Path.Combine(cursor.FullName, "Bin", "Debug", "net472", "Krypton.Toolkit.Utilities.UpdateHelper.exe");
            if (File.Exists(bin))
            {
                return Assembly.LoadFrom(bin);
            }

            cursor = cursor.Parent;
        }

        throw new FileNotFoundException("Krypton.Toolkit.Utilities.UpdateHelper.exe was not next to the test assembly or under Bin\\Debug\\net472.");
    }

    private static T Get<T>(object instance, string name)
    {
        var property = instance.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
        return (T)property!.GetValue(instance)!;
    }
}
