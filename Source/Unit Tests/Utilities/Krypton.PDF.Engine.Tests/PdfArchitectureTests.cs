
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
            "WindowsBase",
            "PresentationCore",
            "PresentationFramework",

            "Krypton.Toolkit",
            "Krypton.Toolkit.Utilities",
            "Krypton.Dialogs",

            "Microsoft.Data.SqlClient",
            "Microsoft.Data.Sqlite",
            "System.Data.SqlClient",
            "System.Data.SQLite",
            "System.Data.Odbc",
            "System.Data.OleDb",
            "System.Data.Common",
            "Npgsql",
            "MySql.Data",
            "Oracle.ManagedDataAccess",
            "FirebirdSql.Data.FirebirdClient",
            "IBM.Data.Db2",
            "Microsoft.EntityFrameworkCore",
            "EntityFramework"
        };

        private static readonly string[] ForbiddenNamespaces =
        {
            "System.Windows.Forms",
            "System.Drawing",
            "Microsoft.Win32",

            "Microsoft.Data.SqlClient",
            "Microsoft.Data.Sqlite",
            "System.Data.SqlClient",
            "System.Data.SQLite",
            "System.Data.Odbc",
            "System.Data.OleDb",
            "System.Data.Common",
            "Npgsql",
            "MySql.Data",
            "Oracle.ManagedDataAccess",
            "FirebirdSql.Data.FirebirdClient",
            "IBM.Data.Db2",
            "Microsoft.EntityFrameworkCore"
        };

        [Test]
        public void CoreAssembly_DoesNotReferenceForbiddenAssemblies()
        {
            var assembly = typeof(PdfDocument).Assembly;

            var violations = assembly.GetReferencedAssemblies()
                .Where(reference => IsForbiddenAssembly(reference.Name))
                .Select(reference => reference.FullName)
                .ToArray();

            Assert.That(
                violations,
                Is.Empty,
                "The PDF engine must not reference platform, Krypton UI, " +
                "or database-provider assemblies.");
        }

        [Test]
        public void PublicApi_DoesNotExposePlatformSpecificTypes()
        {
            var exportedTypes = typeof(PdfDocument)
                .Assembly
                .GetExportedTypes();

            foreach (var type in exportedTypes)
            {
                AssertTypeIsPlatformNeutral(type, type.FullName);

                if (type.BaseType != null)
                {
                    AssertTypeIsPlatformNeutral(
                        type.BaseType,
                        type.FullName + " base type");
                }

                if (type.DeclaringType != null)
                {
                    AssertTypeIsPlatformNeutral(
                        type.DeclaringType,
                        type.FullName + " declaring type");
                }

                foreach (var interfaceType in type.GetInterfaces())
                {
                    AssertTypeIsPlatformNeutral(
                        interfaceType,
                        type.FullName + " interface");
                }

                foreach (var field in type.GetFields(
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly))
                {
                    AssertTypeIsPlatformNeutral(
                        field.FieldType,
                        type.FullName + "." + field.Name);
                }

                foreach (var property in type.GetProperties(
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly))
                {
                    AssertTypeIsPlatformNeutral(
                        property.PropertyType,
                        type.FullName + "." + property.Name);

                    foreach (var parameter in property.GetIndexParameters())
                    {
                        AssertTypeIsPlatformNeutral(
                            parameter.ParameterType,
                            type.FullName + "." + property.Name +
                            " index parameter");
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
                        AssertTypeIsPlatformNeutral(
                            eventInfo.EventHandlerType,
                            type.FullName + "." + eventInfo.Name);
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
                        AssertTypeIsPlatformNeutral(
                            parameter.ParameterType,
                            constructor.ToString());
                    }
                }

                foreach (var method in type.GetMethods(
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly))
                {
                    AssertTypeIsPlatformNeutral(
                        method.ReturnType,
                        method.ToString() + " return type");

                    foreach (var parameter in method.GetParameters())
                    {
                        AssertTypeIsPlatformNeutral(
                            parameter.ParameterType,
                            method.ToString() + " parameter " +
                            parameter.Name);
                    }

                    AssertGenericParameterConstraints(
                        method.GetGenericArguments(),
                        method.ToString());
                }

                AssertGenericParameterConstraints(
                    type.GetGenericArguments(),
                    type.FullName);
            }
        }

        private static bool IsForbiddenAssembly(string assemblyName)
        {
            if (string.IsNullOrEmpty(assemblyName))
            {
                return false;
            }

            return ForbiddenAssemblies.Any(forbidden =>
                assemblyName.Equals(
                    forbidden,
                    StringComparison.OrdinalIgnoreCase) ||
                assemblyName.StartsWith(
                    forbidden + ".",
                    StringComparison.OrdinalIgnoreCase));
        }

        private static void AssertGenericParameterConstraints(
            Type[] genericArguments,
            string context)
        {
            foreach (var argument in genericArguments)
            {
                if (!argument.IsGenericParameter)
                {
                    AssertTypeIsPlatformNeutral(argument, context);
                    continue;
                }

                foreach (var constraint in argument.GetGenericParameterConstraints())
                {
                    AssertTypeIsPlatformNeutral(
                        constraint,
                        context + " generic constraint");
                }
            }
        }

        private static void AssertTypeIsPlatformNeutral(
            Type type,
            string context)
        {
            if (type == null)
            {
                return;
            }

            if (type.IsArray || type.IsByRef || type.IsPointer)
            {
                AssertTypeIsPlatformNeutral(
                    type.GetElementType(),
                    context);

                return;
            }

            if (type.IsGenericParameter)
            {
                foreach (var constraint in type.GetGenericParameterConstraints())
                {
                    AssertTypeIsPlatformNeutral(
                        constraint,
                        context + " generic constraint");
                }

                return;
            }

            if (type.IsGenericType)
            {
                foreach (var argument in type.GetGenericArguments())
                {
                    AssertTypeIsPlatformNeutral(argument, context);
                }
            }

            var typeNamespace = type.Namespace;

            if (string.IsNullOrEmpty(typeNamespace))
            {
                return;
            }

            foreach (var forbiddenNamespace in ForbiddenNamespaces)
            {
                var isForbidden =
                    typeNamespace.Equals(
                        forbiddenNamespace,
                        StringComparison.OrdinalIgnoreCase) ||
                    typeNamespace.StartsWith(
                        forbiddenNamespace + ".",
                        StringComparison.OrdinalIgnoreCase);

                Assert.That(
                    isForbidden,
                    Is.False,
                    "Platform-specific or database-specific type exposed by " +
                    context + ": " + type.FullName);
            }
        }
    }
}
