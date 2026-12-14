#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// A set of words for one purpose (personal, custom, session, or one control), keyed by culture name.
/// A word stored for <c>en-GB</c> is not treated as stored for <c>en-US</c>.
/// The file format is UTF-8, one word per line. A <c># culture:</c> header names the language. Other <c>#</c> lines are ignored.
/// </summary>
public sealed class SpellCheckWordList
{
    private readonly object _gate = new object();
    private readonly Dictionary<string, HashSet<string>> _words = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Adds <paramref name="word"/> for <paramref name="culture"/>.</summary>
    /// <param name="word">The word. Leading and trailing white space is removed.</param>
    /// <param name="culture">The language. Neutral and regional cultures are distinct keys.</param>
    public void Add(string word, CultureInfo culture)
    {
        string stored = Normalize(word, culture);
        lock (_gate)
        {
            Set(culture).Add(stored);
        }
    }

    /// <summary>Removes <paramref name="word"/> for <paramref name="culture"/>.</summary>
    /// <param name="word">The word.</param>
    /// <param name="culture">The language.</param>
    /// <returns>True when the word was present.</returns>
    public bool Remove(string word, CultureInfo culture)
    {
        string stored = Normalize(word, culture);
        lock (_gate)
        {
            return _words.TryGetValue(CultureKey(culture), out HashSet<string>? set) && set.Remove(stored);
        }
    }

    /// <summary>Returns true when <paramref name="word"/> is stored for <paramref name="culture"/>.</summary>
    /// <param name="word">The word.</param>
    /// <param name="culture">The language.</param>
    /// <returns>True when the word is present for that culture only.</returns>
    public bool Contains(string word, CultureInfo culture)
    {
        if (string.IsNullOrWhiteSpace(word) || culture == null)
        {
            return false;
        }

        lock (_gate)
        {
            return _words.TryGetValue(culture.Name, out HashSet<string>? set) && set.Contains(word.Trim());
        }
    }

    /// <summary>Removes every word.</summary>
    public void Clear()
    {
        lock (_gate)
        {
            _words.Clear();
        }
    }

    /// <summary>
    /// Loads words from a UTF-8 file. A <c># culture:</c> header selects the language and wins over <paramref name="culture"/>.
    /// Malformed lines are skipped. Existing words for that culture are kept.
    /// </summary>
    /// <param name="path">The file path.</param>
    /// <param name="culture">The language used when the file has no culture header.</param>
    public void Load(string path, CultureInfo culture)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        ThrowHelper.ThrowIfNull(culture);
        CultureInfo target = culture;
        foreach (string line in File.ReadLines(path))
        {
            string word = line.Trim();
            if (word.Length == 0)
            {
                continue;
            }

            if (word[0] == '#')
            {
                if (TryParseCulture(word, out CultureInfo? header) && header != null)
                {
                    target = header;
                }

                continue;
            }

            Add(word, target);
        }
    }

    /// <summary>Reads a <c># culture:</c> header from a Krypton dictionary file.</summary>
    /// <param name="path">The file path.</param>
    /// <param name="culture">The culture named by the header, when one is present and known.</param>
    /// <returns>True when the file names a known culture.</returns>
    public static bool TryReadCulture(string path, out CultureInfo? culture)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        culture = null;
        foreach (string line in File.ReadLines(path))
        {
            string word = line.Trim();
            if (word.Length == 0)
            {
                continue;
            }

            if (word[0] != '#')
            {
                return false;
            }

            if (TryParseCulture(word, out culture) && culture != null)
            {
                return true;
            }
        }

        return false;
    }

    private static bool TryParseCulture(string line, out CultureInfo? culture)
    {
        culture = null;
        string text = line.Trim().TrimStart('#').Trim();
        const string prefix = "culture:";
        if (!text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        string name = text.Substring(prefix.Length).Trim();
        if (name.Length == 0)
        {
            return false;
        }

        try
        {
            CultureInfo parsed = CultureInfo.GetCultureInfo(name);
            if (string.IsNullOrEmpty(parsed.Name) || parsed.Equals(CultureInfo.InvariantCulture))
            {
                return false;
            }

            CultureInfo[] known = CultureInfo.GetCultures(CultureTypes.SpecificCultures | CultureTypes.NeutralCultures);
            for (int i = 0; i < known.Length; i++)
            {
                if (string.Equals(known[i].Name, parsed.Name, StringComparison.OrdinalIgnoreCase))
                {
                    culture = parsed;
                    return true;
                }
            }
        }
        catch (CultureNotFoundException)
        {
            return false;
        }

        return false;
    }

    /// <summary>Writes the words for <paramref name="culture"/> as UTF-8. The file is replaced.</summary>
    /// <param name="path">The file path.</param>
    /// <param name="culture">The language to write.</param>
    public void Save(string path, CultureInfo culture)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        ThrowHelper.ThrowIfNull(culture);
        var lines = new List<string>
        {
            "# Krypton spell check word list",
            "# culture: " + culture.Name
        };

        lock (_gate)
        {
            if (_words.TryGetValue(culture.Name, out HashSet<string>? set))
            {
                var sorted = new List<string>(set);
                sorted.Sort(StringComparer.Create(culture, true));
                lines.AddRange(sorted);
            }
        }

        var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        File.WriteAllLines(path, lines, encoding);
    }

    private HashSet<string> Set(CultureInfo culture)
    {
        string key = CultureKey(culture);
        if (!_words.TryGetValue(key, out HashSet<string>? set))
        {
            set = new HashSet<string>(StringComparer.Create(culture, ignoreCase: true));
            _words.Add(key, set);
        }

        return set;
    }

    private static string CultureKey(CultureInfo culture)
    {
        ThrowHelper.ThrowIfNull(culture);
        if (string.IsNullOrEmpty(culture.Name))
        {
            ThrowHelper.ThrowArgumentException("A word list needs a specific culture.", nameof(culture));
        }

        return culture.Name;
    }

    private static string Normalize(string word, CultureInfo culture)
    {
        ThrowHelper.ThrowIfNull(culture);
        if (string.IsNullOrWhiteSpace(word))
        {
            ThrowHelper.ThrowArgumentException("The word is empty.", nameof(word));
        }

        return word.Trim();
    }
}
