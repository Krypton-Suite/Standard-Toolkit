#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>XML and JSON serialization for generic translation catalog documents.</summary>
public static class TranslationSerializer
{
    /// <summary>Loads a document from <paramref name="path"/> using the file extension.</summary>
    public static TranslationDocument LoadFile(string path)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        EnsureFileSize(path);
        string extension = Path.GetExtension(path);
        if (string.Equals(extension, @".json", StringComparison.OrdinalIgnoreCase))
        {
            return LoadJson(File.ReadAllText(path, Encoding.UTF8));
        }

        using (FileStream stream = File.OpenRead(path))
        {
            return LoadXml(stream);
        }
    }

    /// <summary>Saves a document to <paramref name="path"/> using the file extension.</summary>
    public static void SaveFile(string path, TranslationDocument document)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        ThrowHelper.ThrowIfNull(document);
        var store = new TranslationFileStore(Path.GetDirectoryName(Path.GetFullPath(path)) ?? AppDomain.CurrentDomain.BaseDirectory);
        string extension = Path.GetExtension(path);
        string contents = string.Equals(extension, @".json", StringComparison.OrdinalIgnoreCase)
            ? SaveJson(document)
            : SaveXml(document);
        store.WriteAtomic(path, contents);
    }

    /// <summary>Parses a generic XML catalog. DTDs and external resolvers are disabled.</summary>
    public static TranslationDocument LoadXml(Stream stream)
    {
        ThrowHelper.ThrowIfNull(stream);
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            IgnoreComments = true,
            IgnoreWhitespace = true,
            MaxCharactersFromEntities = 1024,
            MaxCharactersInDocument = TranslationLimits.MaxFileBytes
        };

        var document = new TranslationDocument();
        // Detect UTF-8/UTF-16 from the BOM so a mismatched XML declaration cannot block import.
        using (var textReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true))
        using (XmlReader reader = XmlReader.Create(textReader, settings))
        {
            if (!reader.ReadToFollowing(@"TranslationCatalog"))
            {
                ThrowHelper.ThrowInvalidOperationException(@"XML root element must be TranslationCatalog.");
            }

            document.CatalogId = reader.GetAttribute(@"id") ?? string.Empty;
            document.Culture = reader.GetAttribute(@"culture") ?? string.Empty;
            string? schema = reader.GetAttribute(@"schemaVersion");
            document.SchemaVersion = ParseSchemaVersion(schema);

            if (!string.IsNullOrEmpty(document.CatalogId))
            {
                TranslationIdentifier.ValidateCatalogId(document.CatalogId);
            }

            while (reader.Read())
            {
                if (reader.NodeType != XmlNodeType.Element || !string.Equals(reader.Name, @"Translation", StringComparison.Ordinal))
                {
                    continue;
                }

                string? key = reader.GetAttribute(@"key");
                TranslationIdentifier.ValidateKey(key);
                string value = reader.GetAttribute(@"value") ?? reader.ReadElementContentAsString();
                if (document.Translations.ContainsKey(key!))
                {
                    ThrowHelper.ThrowInvalidOperationException(@"Duplicate translation key '" + key + @"'.");
                }

                document.Translations[key!] = value ?? string.Empty;
                if (document.Translations.Count > TranslationLimits.MaxEntries)
                {
                    ThrowHelper.ThrowInvalidOperationException(@"Translation file exceeds the maximum entry count.");
                }
            }
        }

        return document;
    }

    /// <summary>Writes a generic XML catalog.</summary>
    public static string SaveXml(TranslationDocument document)
    {
        ThrowHelper.ThrowIfNull(document);
        var settings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(false),
            Indent = true,
            OmitXmlDeclaration = false
        };

        // Write through a UTF-8 stream. XmlWriter on a StringBuilder emits encoding="utf-16".
        using (var stream = new MemoryStream())
        {
            using (var writer = XmlWriter.Create(stream, settings))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement(@"TranslationCatalog");
                writer.WriteAttributeString(@"id", document.CatalogId ?? string.Empty);
                writer.WriteAttributeString(@"culture", document.Culture ?? string.Empty);
                writer.WriteAttributeString(@"schemaVersion", document.SchemaVersion.ToString(CultureInfo.InvariantCulture));
                writer.WriteStartElement(@"Translations");
                foreach (KeyValuePair<string, string> pair in document.Translations)
                {
                    writer.WriteStartElement(@"Translation");
                    writer.WriteAttributeString(@"key", pair.Key);
                    writer.WriteAttributeString(@"value", pair.Value ?? string.Empty);
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }

            return Encoding.UTF8.GetString(stream.ToArray());
        }
    }

    /// <summary>Parses a generic JSON catalog.</summary>
    public static TranslationDocument LoadJson(string json)
    {
        ThrowHelper.ThrowIfNull(json);
        if (json.Length > TranslationLimits.MaxFileBytes)
        {
            ThrowHelper.ThrowInvalidOperationException(@"JSON translation file exceeds the maximum size.");
        }

        using (JsonDocument parsed = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 16 }))
        {
            JsonElement root = parsed.RootElement;
            var document = new TranslationDocument
            {
                CatalogId = ReadString(root, @"catalogId"),
                Culture = ReadString(root, @"culture"),
                SchemaVersion = root.TryGetProperty(@"schemaVersion", out JsonElement schema)
                    ? schema.GetInt32()
                    : TranslationLimits.CurrentSchemaVersion
            };

            if (document.SchemaVersion != TranslationLimits.CurrentSchemaVersion)
            {
                ThrowHelper.ThrowInvalidOperationException(@"Unsupported translation schema version.");
            }

            if (!string.IsNullOrEmpty(document.CatalogId))
            {
                TranslationIdentifier.ValidateCatalogId(document.CatalogId);
            }

            if (!root.TryGetProperty(@"translations", out JsonElement translations) || translations.ValueKind != JsonValueKind.Object)
            {
                ThrowHelper.ThrowInvalidOperationException(@"JSON catalog must contain a translations object.");
            }

            foreach (JsonProperty property in translations.EnumerateObject())
            {
                TranslationIdentifier.ValidateKey(property.Name);
                if (document.Translations.ContainsKey(property.Name))
                {
                    ThrowHelper.ThrowInvalidOperationException(@"Duplicate translation key '" + property.Name + @"'.");
                }

                document.Translations[property.Name] = property.Value.ValueKind == JsonValueKind.Null
                    ? string.Empty
                    : property.Value.GetString() ?? string.Empty;

                if (document.Translations.Count > TranslationLimits.MaxEntries)
                {
                    ThrowHelper.ThrowInvalidOperationException(@"Translation file exceeds the maximum entry count.");
                }
            }

            return document;
        }
    }

    /// <summary>Writes a generic JSON catalog.</summary>
    public static string SaveJson(TranslationDocument document)
    {
        ThrowHelper.ThrowIfNull(document);
        using (var stream = new MemoryStream())
        {
            using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
            {
                writer.WriteStartObject();
                writer.WriteString(@"catalogId", document.CatalogId ?? string.Empty);
                writer.WriteString(@"culture", document.Culture ?? string.Empty);
                writer.WriteNumber(@"schemaVersion", document.SchemaVersion);
                writer.WriteStartObject(@"translations");
                foreach (KeyValuePair<string, string> pair in document.Translations)
                {
                    writer.WriteString(pair.Key, pair.Value ?? string.Empty);
                }

                writer.WriteEndObject();
                writer.WriteEndObject();
            }

            return Encoding.UTF8.GetString(stream.ToArray());
        }
    }

    private static int ParseSchemaVersion(string? schema)
    {
        int version = TranslationLimits.CurrentSchemaVersion;
        if (!string.IsNullOrWhiteSpace(schema) &&
            !int.TryParse(schema, NumberStyles.Integer, CultureInfo.InvariantCulture, out version))
        {
            ThrowHelper.ThrowInvalidOperationException(@"schemaVersion is not a valid integer.");
        }

        if (version != TranslationLimits.CurrentSchemaVersion)
        {
            ThrowHelper.ThrowInvalidOperationException(@"Unsupported translation schema version.");
        }

        return version;
    }

    private static string ReadString(JsonElement root, string name) =>
        root.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;

    private static void EnsureFileSize(string path)
    {
        var info = new FileInfo(path);
        if (!info.Exists)
        {
            ThrowHelper.ThrowInvalidOperationException(@"Translation file was not found.");
        }

        if (info.Length > TranslationLimits.MaxFileBytes)
        {
            ThrowHelper.ThrowInvalidOperationException(@"Translation file exceeds the maximum size.");
        }
    }
}
