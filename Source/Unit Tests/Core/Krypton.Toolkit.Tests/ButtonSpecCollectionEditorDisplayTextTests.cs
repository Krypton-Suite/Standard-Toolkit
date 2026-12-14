#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.ComponentModel;
using System.Reflection;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[NUnit.Framework.Category("Unit")]
public class ButtonSpecCollectionEditorDisplayTextTests
{
    [Test]
    public void DisplayText_UsesSiteNameAndLeavesUniqueName()
    {
        const string guidName = "2dea0edf052e49c18c582399c403b6b7";
        var editor = new KryptonDesignerButtonSpecAnyCollectionEditor();
        var method = FindDisplayText(editor.GetType());
        var sited = new ButtonSpecAny();
        var unsited = new ButtonSpecAny();
        try
        {
            sited.UniqueName = guidName;
            sited.Text = "Save";
            sited.Site = new ButtonSpecDisplayTextSite(sited, "buttonSpecAny1");
            unsited.UniqueName = guidName;
            unsited.Text = "Save";

            var sitedLabel = (string?)method.Invoke(editor, new object[] { sited });
            var unsitedLabel = (string?)method.Invoke(editor, new object[] { unsited });
            Assert.That(sitedLabel, Is.EqualTo("buttonSpecAny1"));
            Assert.That(sited.UniqueName, Is.EqualTo(guidName));
            Assert.That(unsitedLabel, Is.EqualTo("ButtonSpecAny"));
            Assert.That(unsited.Name, Is.Empty);
            sited.Name = "buttonSpecAny9";
            var renamedLabel = (string?)method.Invoke(editor, new object[] { sited });
            Assert.That(sited.Name, Is.EqualTo("buttonSpecAny9"));
            Assert.That(renamedLabel, Is.EqualTo("buttonSpecAny9"));
        }
        finally
        {
            sited.Dispose();
            unsited.Dispose();
        }
    }

    private static MethodInfo FindDisplayText(Type type)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        for (var current = type; current != null && current != typeof(object); current = current.BaseType)
        {
            var method = current.GetMethod("GetDesignerDisplayText", flags, null, new[] { typeof(object) }, null);
            if (method != null)
            {
                return method;
            }
        }

        throw new MissingMethodException(type.FullName, "GetDesignerDisplayText");
    }

    private sealed class ButtonSpecDisplayTextSite : ISite
    {
        private readonly IComponent _component;
        private string _name;

        public ButtonSpecDisplayTextSite(IComponent component, string name)
        {
            _component = component;
            _name = name;
        }

        public IComponent Component => _component;

        public IContainer? Container => null;

        public bool DesignMode => true;

        public string? Name
        {
            get => _name;
            set => _name = value ?? string.Empty;
        }

        public object? GetService(Type serviceType) => null;
    }
}
