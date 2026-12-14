#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

// Not ported from UnitTest-ResourcesFallback.ps1. The script renames Bin\Krypton.Resources.dll, which would
// break the shared output used by the rest of the suite:
// - Krypton.Resources.dll is absent beside Krypton.Toolkit.dll
// - Krypton.Toolkit loads in a process that never saw the real resource DLL
// - The loaded Krypton.Resources assembly is the embedded placeholder (KryptonResourceFallback / IsPlaceholder)
// - The optional desktop screenshot of a form running without the DLL
// The checks below run in-process against the already loaded resource assembly and do not move Bin files.
// Image getters are internal, so they are read with the same reflection the script uses.
[TestFixture]
[Category("Unit")]
public class ResourcesFallbackTests : KryptonTestFixture
{
    [Test]
    public void LoadedResources_KeepTextSchemaGridAndImages()
    {
        using (var label = new KryptonLabel())
        {
            label.Text = "Still visible";
            Assert.That(label.Text, Is.EqualTo("Still visible"));
        }

        var resources = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(assembly => assembly.GetName().Name == "Krypton.Resources");
        if (resources == null)
        {
            resources = Assembly.Load("Krypton.Resources");
        }

        Assert.That(resources, Is.Not.Null);

        var schemaType = resources!.GetType("Krypton.Toolkit.ResourceFiles.PaletteSchemas.PaletteSchemaResources", true);
        var schema = (string?)schemaType!
            .GetProperty("CurrentSupportedPaletteSchema", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!
            .GetValue(null);
        Assert.That(string.IsNullOrWhiteSpace(schema), Is.False);
        Assert.That(schema, Does.Contain("KryptonPalette"));

        var gridType = resources.GetType("Krypton.Toolkit.ResourceFiles.OutlookGrid.Strings.OutlookGridStringResources", true);
        var today = (string?)gridType!
            .GetProperty("TODAY", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!
            .GetValue(null);
        Assert.That(string.IsNullOrWhiteSpace(today), Is.False);

        var imageType = resources.GetType("Krypton.Toolkit.ResourceFiles.Generic.GenericImageResources", true);
        var imageProp = imageType!.GetProperty("ButtonImageSmall", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
            ?? imageType.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                .FirstOrDefault(property => property.PropertyType == typeof(Bitmap));
        Assert.That(imageProp, Is.Not.Null);
        var bitmap = (Bitmap?)imageProp!.GetValue(null);
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap!.Width, Is.GreaterThan(0));
        Assert.That(bitmap.Height, Is.GreaterThan(0));
        Assert.That(HasDrawnPixel(bitmap), Is.True);

        var checkType = resources.GetType("Krypton.Toolkit.ResourceFiles.CheckBoxes.CheckBoxStripResources", true);
        var checkBitmap = (Bitmap?)checkType!
            .GetProperty("CheckBoxStrip2010Blue", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!
            .GetValue(null);
        Assert.That(checkBitmap, Is.Not.Null);
        Assert.That(checkBitmap!.Width, Is.EqualTo(156));
        Assert.That(checkBitmap.Height, Is.EqualTo(13));
        Assert.That(HasDrawnPixel(checkBitmap), Is.True);
    }

    private static bool HasDrawnPixel(Bitmap bitmap)
    {
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                var color = bitmap.GetPixel(x, y);
                var magenta = color.R > 200 && color.B > 200 && color.G < 80;
                if (color.A > 200 && !magenta)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
