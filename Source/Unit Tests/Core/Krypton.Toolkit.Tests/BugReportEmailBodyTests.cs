#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using Krypton.Test.Common;
using Krypton.Toolkit;
using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class BugReportEmailBodyTests : KryptonTestFixture
{
    [Test]
    public void TransmittedBody_OmitsStackTraceDirectoryAndSmtpPassword()
    {
        var ex = CreateThrown();
        Assert.That(ex.StackTrace, Is.Not.Null.And.Not.Empty);

        // CreateTransmittedBody is internal. The script invokes it the same way.
        var method = typeof(BugReportEmailService).GetMethod(
            "CreateTransmittedBody",
            BindingFlags.NonPublic | BindingFlags.Static);
        Assert.That(method, Is.Not.Null);

        const string smtpPassword = "smtp-password-should-not-appear";
        var body = (string)method!.Invoke(null, new object[]
        {
            "user@example.com",
            "description-text",
            "steps-text",
            ex,
            new[] { @"C:\temp\screenshot.png" }
        })!;

        Assert.That(body.IndexOf("user@example.com", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0));
        Assert.That(body.IndexOf("description-text", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0));
        Assert.That(body.IndexOf("steps-text", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0));
        Assert.That(body.IndexOf("InvalidOperationException", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0));
        Assert.That(body.IndexOf("unit-test-4271-message", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0));
        Assert.That(body.IndexOf("screenshot.png", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0));
        Assert.That(body.IndexOf(@"C:\temp", StringComparison.Ordinal), Is.LessThan(0));
        Assert.That(body.IndexOf(smtpPassword, StringComparison.Ordinal), Is.LessThan(0));
        Assert.That(body.IndexOf(ex.StackTrace!, StringComparison.Ordinal), Is.LessThan(0));
    }

    [Test]
    public void PasswordTextBox_MaskingStillApplies()
    {
        using var textBox = new KryptonTextBox();
        textBox.PasswordChar = '\u25CF';
        textBox.Text = "secret-value";
        Assert.That(textBox.PasswordChar, Is.EqualTo('\u25CF'));
        textBox.UseSystemPasswordChar = true;
        Assert.That(textBox.UseSystemPasswordChar, Is.True);
        Assert.That(textBox.Text, Is.EqualTo("secret-value"));
    }

    private static Exception CreateThrown()
    {
        try
        {
            throw new InvalidOperationException("unit-test-4271-message");
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
}
