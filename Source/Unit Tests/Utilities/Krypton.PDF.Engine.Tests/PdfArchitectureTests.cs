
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
        private static readonly string[] ForbiddenAssemblies =
        {
            "System.Windows.Forms",
            "System.Drawing",
            "System.Drawing.Common",
            "WindowsBase",
            "PresentationCore",
            "PresentationFramework",

            "Krypton.Toolkit",
            "Krypton.Toolkit.Utilities",
            "Krypton.Dialogs",

            "Microsoft.Data.SqlClient",
            "System.Data.SqlClient",
            "Npgsql",
            "MySql.Data",
            "Oracle.ManagedDataAccess",
            "Microsoft.EntityFrameworkCore",
            "EntityFramework"
        };

        private static readonly string[] ForbiddenNamespaces =
        {
            "System.Windows.Forms",
            "System.Drawing",
            "Microsoft.Win32",

            "Microsoft.Data.SqlClient",
            "System.Data.SqlClient",
            "Npgsql",
            "MySql.Data",
            "Oracle.ManagedDataAccess",
            "Microsoft.EntityFrameworkCore"
        };

        [Test]
        public void CoreAssembly_DoesNotReferencePlatformOrKryptonUiAssemblies()
        {
            var assembly = typeof(PdfDocument).Assembly;

            var referencedAssemblies = assembly
                .GetReferencedAssemblies()
                .Select(reference => reference.Name)
                .ToArray();

            foreach (var forbiddenAssembly in ForbiddenAssemblies)
            {
                Assert.That(
                    referencedAssemblies,
                    Does.Not.Contain(forbiddenAssembly),
                    "The PDF engine must not reference " + forbiddenAssembly);
            }
        }

        [Test]
        public void CoreAssembly_DoesNotReferenceKryptonPresentationAssemblies()
        {
            var assembly = typeof(PdfDocument).Assembly;

            var referencedAssemblies = assembly
                .GetReferencedAssemblies()
                .Select(reference => reference.Name)
                .ToArray();

            Assert.That(
                referencedAssemblies,
                Does.Not.Contain("Krypton.Toolkit"));

            Assert.That(
                referencedAssemblies,
                Does.Not.Contain("Krypton.Toolkit.Utilities"));

            Assert.That(
                referencedAssemblies,
                Does.Not.Contain("Krypton.Dialogs"));
        }

        [Test]
        public void PublicApi_DoesNotExposePlatformSpecificTypes()
        {
            var exportedTypes = typeof(PdfDocument)
                .Assembly
                .GetExportedTypes();

            foreach (var type in exportedTypes)
            {
                AssertTypeIsPlatformNeutral(type);

                if (type.BaseType != null)
                {
                    AssertTypeIsPlatformNeutral(type.BaseType);
                }

                foreach (var interfaceType in type.GetInterfaces())
                {
                    AssertTypeIsPlatformNeutral(interfaceType);
                }

                foreach (var field in type.GetFields(
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly))
                {
                    AssertTypeIsPlatformNeutral(field.FieldType);
                }

                foreach (var property in type.GetProperties(
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly))
                {
                    AssertTypeIsPlatformNeutral(property.PropertyType);

                    foreach (var parameter in property.GetIndexParameters())
                    {
                        AssertTypeIsPlatformNeutral(parameter.ParameterType);
                    }
                }

                foreach (var eventInfo in type.GetEvents(
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly))
                {
                    if (eventInfo.EventHandlerType != null)
                    {
                        AssertTypeIsPlatformNeutral(eventInfo.EventHandlerType);
                    }
                }

                foreach (var constructor in type.GetConstructors(
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly))
                {
                    foreach (var parameter in constructor.GetParameters())
                    {
                        AssertTypeIsPlatformNeutral(parameter.ParameterType);
                    }
                }

                foreach (var method in type.GetMethods(
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly))
                {
                    AssertTypeIsPlatformNeutral(method.ReturnType);

                    foreach (var parameter in method.GetParameters())
                    {
                        AssertTypeIsPlatformNeutral(parameter.ParameterType);
                    }
                }
            }
        }

        private static void AssertTypeIsPlatformNeutral(Type type)
        {
            if (type == null)
            {
                return;
            }

            if (type.IsArray || type.IsByRef || type.IsPointer)
            {
                AssertTypeIsPlatformNeutral(type.GetElementType());
                return;
            }

            if (type.IsGenericType)
            {
                foreach (var argument in type.GetGenericArguments())
                {
                    AssertTypeIsPlatformNeutral(argument);
                }
            }

            var typeNamespace = type.Namespace;

            if (string.IsNullOrEmpty(typeNamespace))
            {
                return;
            }

            foreach (var forbiddenNamespace in ForbiddenNamespaces)
            {
                Assert.That(
                    typeNamespace.Equals(
                        forbiddenNamespace,
                        StringComparison.Ordinal) ||
                    typeNamespace.StartsWith(
                        forbiddenNamespace + ".",
                        StringComparison.Ordinal),
                    Is.False,
                    "Platform-specific type exposed by the PDF engine: " +
                    type.FullName);
            }
        }
    }
}
