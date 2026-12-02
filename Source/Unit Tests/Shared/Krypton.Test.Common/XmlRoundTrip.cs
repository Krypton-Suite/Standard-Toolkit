#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.IO;
using System.Text;
using System.Xml;

namespace Krypton.Test.Common;

/// <summary>
/// Small XML helpers shared by persistence tests.
/// </summary>
public static class XmlRoundTrip
{
    /// <summary>
    /// Writes a document with the caller's element writer and returns the XML text.
    /// </summary>
    public static string Capture(Action<XmlWriter> write)
    {
        if (write == null)
        {
            throw new ArgumentNullException(nameof(write));
        }

        var settings = new XmlWriterSettings
        {
            OmitXmlDeclaration = false,
            ConformanceLevel = ConformanceLevel.Document
        };

        var builder = new StringBuilder();
        using (var writer = XmlWriter.Create(builder, settings))
        {
            writer.WriteStartDocument();
            write(writer);
            writer.WriteEndDocument();
        }

        return builder.ToString();
    }

    /// <summary>
    /// Positions a reader on the first content element of <paramref name="xml"/>.
    /// </summary>
    public static XmlReader Open(string xml)
    {
        if (xml == null)
        {
            throw new ArgumentNullException(nameof(xml));
        }

        var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings
        {
            IgnoreWhitespace = true,
            IgnoreComments = true,
            ConformanceLevel = ConformanceLevel.Document
        });
        reader.MoveToContent();
        return reader;
    }
}
