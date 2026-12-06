using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Utilities.Tests;

[TestFixture]
[Category("Unit")]
public class SystemInformationApiTests
{
    [Test]
    public void CatalogId_AndStrings_ArePublic()
    {
        Assert.That(SystemInformationCategoryId.ComponentsNetworkConfiguration, Is.EqualTo("components-network-configuration"));
        Assert.That(KryptonSystemInformation.Strings, Is.Not.Null);
        Assert.That(typeof(KryptonSystemInformation).GetMethods().Any(method => method.Name == "Show"), Is.True);
    }
}