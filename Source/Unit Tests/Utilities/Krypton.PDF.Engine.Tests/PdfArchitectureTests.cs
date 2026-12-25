using System;
using System.Linq;
using System.Reflection;
using Krypton.PDF.Engine;
using NUnit.Framework;

namespace Krypton.PDF.Engine.Tests
{
    [TestFixture]
    public class PdfArchitectureTests
    {
        [Test]
        public void CoreAssembly_DoesNotReferencePlatformOrKryptonUiAssemblies()
        {
            var names = typeof(PdfDocument).Assembly
                .GetReferencedAssemblies()
                .Select(reference => reference.Name)
                .ToArray();

            Assert.That(names, Does.Not.Contain("System.Windows.Forms"));
            Assert.That(names, Does.Not.Contain("System.Drawing"));
            Assert.That(names, Does.Not.Contain("System.Drawing.Common"));
            Assert.That(names, Does.Not.Contain("WindowsBase"));
            Assert.That(names, Does.Not.Contain("PresentationCore"));
            Assert.That(names, Does.Not.Contain("PresentationFramework"));
            Assert.That(names, Does.Not.Contain("Krypton.Toolkit"));
            Assert.That(names, Does.Not.Contain("Krypton.Toolkit.Utilities"));
            Assert.That(names, Does.Not.Contain("Krypton.Dialogs"));
        }

        [Test]
        public void PublicApi_DoesNotExposeWinFormsOrDrawingTypes()
        {
            var forbiddenNamespaces = new[]
            {
                "System.Windows.Forms",
                "System.Drawing",
                "Microsoft.Win32"
            };

            var exportedTypes = typeof(PdfDocument).Assembly.GetExportedTypes();

            foreach (var type in exportedTypes)
            {
                AssertTypeIsPlatformNeutral(type, forbiddenNamespaces);

                foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
                {
                    AssertTypeIsPlatformNeutral(property.PropertyType, forbiddenNamespaces);
                }

                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
                {
                    AssertTypeIsPlatformNeutral(method.ReturnType, forbiddenNamespaces);

                    foreach (var parameter in method.GetParameters())
                    {
                        AssertTypeIsPlatformNeutral(parameter.ParameterType, forbiddenNamespaces);
                    }
                }
            }
        }

        private static void AssertTypeIsPlatformNeutral(Type type, string[] forbiddenNamespaces)
        {
            if (type.IsArray || type.IsByRef || type.IsPointer)
            {
                type = type.GetElementType();
            }

            if (type.IsGenericType)
            {
                foreach (var argument in type.GetGenericArguments())
                {
                    AssertTypeIsPlatformNeutral(argument, forbiddenNamespaces);
                }
            }

            if (type.Namespace == null)
            {
                return;
            }

            Assert.That(forbiddenNamespaces, Does.Not.Contain(type.Namespace));
            Assert.That(type.Namespace.StartsWith("System.Windows.Forms", StringComparison.Ordinal), Is.False);
            Assert.That(type.Namespace.StartsWith("System.Drawing", StringComparison.Ordinal), Is.False);
        }
    }
}