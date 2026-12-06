#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Text;
using Krypton.Test.Common;
using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Utilities.Tests;

/// <summary>
/// Password tokens are stored as `***`.
/// </summary>
[TestFixture]
[Category("Unit")]
public class LogProtectTests
{
    [Test]
    public void Password_IsStoredAsStars_AndNotInClearText()
    {
        using var temp = new TempDirectory();
        var logPath = Path.Combine(temp.Path, "protect.log");
        var xmlPath = Path.Combine(temp.Path, "protect.xml");
        const string secret = "should-not-appear-in-log";
        var xml = "<kryptonLog minimumLevel=\"Trace\" async=\"false\">\r\n"
                  + "  <writeTo>\r\n"
                  + "    <file path=\"" + logPath + "\" rollOnDate=\"false\" />\r\n"
                  + "  </writeTo>\r\n"
                  + "</kryptonLog>\r\n";

        try
        {
            File.WriteAllText(xmlPath, xml, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            KryptonLog.ConfigureFromXml(xmlPath);
            var logger = KryptonLog.ForContext("UnitTest.4270");
            logger.Write(KryptonLogLevel.Information, "Secret probe {Password} {Number}", secret, 42);
            logger.Write(KryptonLogLevel.Information, "Safe probe {UserName}", "alice");
            KryptonLog.CloseAndFlush();

            Assert.That(File.Exists(logPath), Is.True, "Rolling log file was created");
            var text = File.ReadAllText(logPath);
            Assert.That(text.IndexOf("***", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0), "Password property stored as ***");
            Assert.That(text.IndexOf(secret, StringComparison.Ordinal), Is.LessThan(0), "Password value is not stored in clear text");
            Assert.That(text.IndexOf("42", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0), "Non-secret Number property is stored");
            Assert.That(text.IndexOf("alice", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0), "Non-secret UserName property is stored");
        }
        finally
        {
            try
            {
                KryptonLog.CloseAndFlush();
            }
            catch (Exception)
            {
                // A second flush after the pipeline is already closed should not hide the assertions.
            }
        }
    }
}
