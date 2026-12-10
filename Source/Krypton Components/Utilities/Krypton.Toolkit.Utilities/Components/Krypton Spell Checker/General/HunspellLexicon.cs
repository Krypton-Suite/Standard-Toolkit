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
/// Accepts the surface forms of one Hunspell <c>.dic</c> and its sibling <c>.aff</c>.
/// Suggestions, compounding, and character maps are ignored. Affix continuation is limited to three steps.
/// </summary>
internal sealed class HunspellLexicon
{
    private const int MaxAffixDepth = 3;

    private readonly CultureInfo _culture;
    private readonly Dictionary<string, List<Stem>> _stems;
    private readonly List<AffixRule> _prefixes = new List<AffixRule>();
    private readonly List<AffixRule> _suffixes = new List<AffixRule>();
    private readonly List<string> _aliases = new List<string>();
    private FlagMode _flags = FlagMode.Character;
    private string? _needAffix;
    private string? _forbidden;
    private string? _keepCase;
    private bool _fullStrip;

    private HunspellLexicon(CultureInfo culture)
    {
        _culture = culture;
        _stems = new Dictionary<string, List<Stem>>(StringComparer.Create(culture, ignoreCase: true));
    }

    /// <summary>Gets the language this lexicon was loaded for.</summary>
    public CultureInfo Culture => _culture;

    /// <summary>Reads <paramref name="dictionaryPath"/> with the affix file <paramref name="affixPath"/>.</summary>
    public static HunspellLexicon Load(string dictionaryPath, string affixPath, CultureInfo culture)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(dictionaryPath);
        ThrowHelper.ThrowIfNullOrWhiteSpace(affixPath);
        ThrowHelper.ThrowIfNull(culture);
        if (!File.Exists(affixPath))
        {
            ThrowHelper.ThrowInvalidOperationException("The Hunspell affix file was not found for '" + Path.GetFileName(dictionaryPath) + "'.");
        }

        var lexicon = new HunspellLexicon(culture);
        byte[] affBytes = File.ReadAllBytes(affixPath);
        Encoding encoding = DetectEncoding(affBytes);
        lexicon.ParseAffix(ReadLines(encoding.GetString(affBytes)));
        lexicon.ParseDictionary(ReadLines(encoding.GetString(File.ReadAllBytes(dictionaryPath))));
        return lexicon;
    }

    /// <summary>Returns true when <paramref name="word"/> is a stem or an inflected form in this lexicon.</summary>
    public bool Accepts(string word)
    {
        if (string.IsNullOrWhiteSpace(word))
        {
            return false;
        }

        word = word.Trim();
        if (IsWholeWord(word))
        {
            return true;
        }

        return TryAffix(word, 0, null);
    }

    private bool IsWholeWord(string word) => TryFind(word, null, allowNeedAffix: false);

    private bool HasFlag(string word, string flag) => TryFind(word, flag, allowNeedAffix: true);

    private bool TryFind(string word, string? requiredFlag, bool allowNeedAffix)
    {
        if (!_stems.TryGetValue(word, out List<Stem>? list))
        {
            return false;
        }

        for (int i = 0; i < list.Count; i++)
        {
            Stem stem = list[i];
            if (stem.Forbidden)
            {
                continue;
            }

            if (!allowNeedAffix && stem.NeedAffix)
            {
                continue;
            }

            if (requiredFlag != null && !stem.Flags.Contains(requiredFlag))
            {
                continue;
            }

            if (stem.KeepCase && !string.Equals(stem.Original, word, StringComparison.Ordinal))
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private bool TryAffix(string word, int depth, string? requiredGrant)
    {
        if (depth >= MaxAffixDepth)
        {
            return false;
        }

        if (TryRules(_suffixes, word, suffix: true, depth, requiredGrant))
        {
            return true;
        }

        if (TryRules(_prefixes, word, suffix: false, depth, requiredGrant))
        {
            return true;
        }

        return TryCross(word, depth, requiredGrant);
    }

    private bool TryRules(List<AffixRule> rules, string word, bool suffix, int depth, string? requiredGrant)
    {
        for (int i = 0; i < rules.Count; i++)
        {
            AffixRule rule = rules[i];
            if (requiredGrant != null && !rule.Grants(requiredGrant))
            {
                continue;
            }

            if (!TryStrip(word, rule, suffix, out string stem) || string.Equals(stem, word, StringComparison.Ordinal))
            {
                continue;
            }

            if (HasFlag(stem, rule.Flag) || TryAffix(stem, depth + 1, rule.Flag))
            {
                return true;
            }
        }

        return false;
    }

    private bool TryCross(string word, int depth, string? requiredGrant)
    {
        if (depth >= MaxAffixDepth)
        {
            return false;
        }

        for (int s = 0; s < _suffixes.Count; s++)
        {
            AffixRule suffix = _suffixes[s];
            if (!suffix.Cross || !TryStrip(word, suffix, suffix: true, out string mid))
            {
                continue;
            }

            for (int p = 0; p < _prefixes.Count; p++)
            {
                AffixRule prefix = _prefixes[p];
                if (!prefix.Cross || !TryStrip(mid, prefix, suffix: false, out string stem))
                {
                    continue;
                }

                if (requiredGrant != null && !suffix.Grants(requiredGrant) && !prefix.Grants(requiredGrant))
                {
                    continue;
                }

                if (HasFlag(stem, suffix.Flag) && HasFlag(stem, prefix.Flag))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool TryStrip(string word, AffixRule rule, bool suffix, out string stem)
    {
        stem = word;
        if (rule.Add.Length == 0 || word.Length < rule.Add.Length)
        {
            return false;
        }

        bool attached = suffix
            ? string.Compare(word, word.Length - rule.Add.Length, rule.Add, 0, rule.Add.Length, _culture, CompareOptions.IgnoreCase) == 0
            : string.Compare(word, 0, rule.Add, 0, rule.Add.Length, _culture, CompareOptions.IgnoreCase) == 0;
        if (!attached)
        {
            return false;
        }

        stem = suffix
            ? word.Substring(0, word.Length - rule.Add.Length) + rule.Strip
            : rule.Strip + word.Substring(rule.Add.Length);
        if (stem.Length == 0 && !_fullStrip)
        {
            return false;
        }

        return rule.Condition.Matches(stem, suffix, _culture);
    }

    private void ParseAffix(List<string> lines)
    {
        for (int i = 0; i < lines.Count; i++)
        {
            string[] parts = Split(lines[i]);
            if (parts.Length == 0)
            {
                continue;
            }

            string kind = parts[0];
            if (kind.Equals("SET", StringComparison.OrdinalIgnoreCase) || kind.Equals("FLAG", StringComparison.OrdinalIgnoreCase))
            {
                if (kind.Equals("FLAG", StringComparison.OrdinalIgnoreCase) && parts.Length > 1)
                {
                    _flags = FlagModeOf(parts[1]);
                }

                continue;
            }

            if (kind.Equals("FULLSTRIP", StringComparison.OrdinalIgnoreCase))
            {
                _fullStrip = true;
                continue;
            }

            if (kind.Equals("NEEDAFFIX", StringComparison.OrdinalIgnoreCase) || kind.Equals("PSEUDOROOT", StringComparison.OrdinalIgnoreCase))
            {
                _needAffix = FirstFlag(parts);
                continue;
            }

            if (kind.Equals("FORBIDDENWORD", StringComparison.OrdinalIgnoreCase))
            {
                _forbidden = FirstFlag(parts);
                continue;
            }

            if (kind.Equals("KEEPCASE", StringComparison.OrdinalIgnoreCase))
            {
                _keepCase = FirstFlag(parts);
                continue;
            }

            if (kind.Equals("AF", StringComparison.OrdinalIgnoreCase))
            {
                i = ReadAliases(lines, i, parts);
                continue;
            }

            if ((kind.Equals("PFX", StringComparison.OrdinalIgnoreCase) || kind.Equals("SFX", StringComparison.OrdinalIgnoreCase)) && parts.Length >= 4)
            {
                i = ReadAffix(lines, i, parts, kind.Equals("PFX", StringComparison.OrdinalIgnoreCase));
            }
        }
    }

    private int ReadAliases(List<string> lines, int index, string[] parts)
    {
        if (parts.Length < 2 || !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) || parts.Length > 2)
        {
            _aliases.Add(parts.Length > 1 ? parts[1] : string.Empty);
            return index;
        }

        int read = 0;
        for (int i = index + 1; i < lines.Count && read < count; i++)
        {
            string[] alias = Split(lines[i]);
            if (alias.Length == 0)
            {
                continue;
            }

            _aliases.Add(alias.Length > 1 && alias[0].Equals("AF", StringComparison.OrdinalIgnoreCase) ? alias[1] : alias[0]);
            read++;
            index = i;
        }

        return index;
    }

    private int ReadAffix(List<string> lines, int index, string[] header, bool prefix)
    {
        string flag = ParseFlags(header[1]).Count > 0 ? ParseFlags(header[1])[0] : header[1];
        bool cross = header[2].Equals("Y", StringComparison.OrdinalIgnoreCase);
        int count = 0;
        int.TryParse(header[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out count);
        List<AffixRule> target = prefix ? _prefixes : _suffixes;
        int read = 0;
        for (int i = index + 1; i < lines.Count && read < count; i++)
        {
            string[] parts = Split(lines[i]);
            if (parts.Length == 0)
            {
                continue;
            }

            if (parts.Length < 4)
            {
                read++;
                index = i;
                continue;
            }

            int field = parts[0].Equals("PFX", StringComparison.OrdinalIgnoreCase) || parts[0].Equals("SFX", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            if (parts.Length <= field + 2)
            {
                read++;
                index = i;
                continue;
            }

            string ruleFlag = ParseFlags(parts[field]).Count > 0 ? ParseFlags(parts[field])[0] : flag;
            string strip = EmptyToken(parts[field + 1]);
            string add = parts[field + 2];
            string condition = parts.Length > field + 3 ? parts[field + 3] : ".";
            var continuations = new HashSet<string>(StringComparer.Ordinal);
            int slash = add.IndexOf('/');
            if (slash >= 0)
            {
                List<string> granted = ParseFlags(add.Substring(slash + 1));
                for (int c = 0; c < granted.Count; c++)
                {
                    continuations.Add(granted[c]);
                }

                add = add.Substring(0, slash);
            }

            add = EmptyToken(add);
            target.Add(new AffixRule(ruleFlag, cross, strip, add, AffixCondition.Parse(condition), continuations));
            read++;
            index = i;
        }

        return index;
    }

    private void ParseDictionary(List<string> lines)
    {
        int start = 0;
        if (lines.Count > 0 && int.TryParse(lines[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            start = 1;
        }

        for (int i = start; i < lines.Count; i++)
        {
            if (!TryReadEntry(lines[i], out string word, out string flagText) || word.Length == 0)
            {
                continue;
            }

            if (_aliases.Count > 0 && int.TryParse(flagText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int alias) && alias > 0 && alias <= _aliases.Count)
            {
                flagText = _aliases[alias - 1];
            }

            List<string> flags = ParseFlags(flagText);
            var set = new HashSet<string>(StringComparer.Ordinal);
            for (int f = 0; f < flags.Count; f++)
            {
                set.Add(flags[f]);
            }

            var stem = new Stem(
                word,
                set,
                _needAffix != null && set.Contains(_needAffix),
                _forbidden != null && set.Contains(_forbidden),
                _keepCase != null && set.Contains(_keepCase));
            if (!_stems.TryGetValue(word, out List<Stem>? list))
            {
                list = new List<Stem>();
                _stems.Add(word, list);
            }

            list.Add(stem);
        }
    }

    private static bool TryReadEntry(string line, out string word, out string flagText)
    {
        word = string.Empty;
        flagText = string.Empty;
        var text = new StringBuilder();
        var flags = new StringBuilder();
        bool inFlags = false;
        for (int i = 0; i < line.Length; i++)
        {
            char ch = line[i];
            if (ch == '\\' && i + 1 < line.Length)
            {
                (inFlags ? flags : text).Append(line[i + 1]);
                i++;
                continue;
            }

            if (ch == '/' && !inFlags)
            {
                inFlags = true;
                continue;
            }

            if (inFlags && char.IsWhiteSpace(ch))
            {
                break;
            }

            (inFlags ? flags : text).Append(ch);
        }

        word = text.ToString().Trim();
        flagText = flags.ToString().Trim();
        return word.Length > 0;
    }

    private List<string> ParseFlags(string text)
    {
        var flags = new List<string>();
        if (string.IsNullOrEmpty(text))
        {
            return flags;
        }

        if (_flags == FlagMode.Number)
        {
            string[] parts = text.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i].Trim();
                if (part.Length > 0)
                {
                    flags.Add(part);
                }
            }

            return flags;
        }

        if (_flags == FlagMode.Long)
        {
            for (int i = 0; i + 1 < text.Length; i += 2)
            {
                flags.Add(text.Substring(i, 2));
            }

            return flags;
        }

        for (int i = 0; i < text.Length; i++)
        {
            flags.Add(text[i].ToString());
        }

        return flags;
    }

    private string? FirstFlag(string[] parts)
    {
        if (parts.Length < 2)
        {
            return null;
        }

        List<string> flags = ParseFlags(parts[1]);
        return flags.Count > 0 ? flags[0] : null;
    }

    private static FlagMode FlagModeOf(string text)
    {
        if (text.Equals("long", StringComparison.OrdinalIgnoreCase))
        {
            return FlagMode.Long;
        }

        if (text.Equals("num", StringComparison.OrdinalIgnoreCase))
        {
            return FlagMode.Number;
        }

        if (text.Equals("UTF-8", StringComparison.OrdinalIgnoreCase) || text.Equals("UTF8", StringComparison.OrdinalIgnoreCase))
        {
            return FlagMode.Utf8;
        }

        return FlagMode.Character;
    }

    private static string EmptyToken(string token) => token == "0" ? string.Empty : token;

    private static string[] Split(string line)
    {
        string trimmed = line.Trim();
        if (trimmed.Length == 0 || trimmed[0] == '#')
        {
            return Array.Empty<string>();
        }

        int comment = trimmed.IndexOf(" #", StringComparison.Ordinal);
        if (comment >= 0)
        {
            trimmed = trimmed.Substring(0, comment);
        }

        var parts = new List<string>();
        int index = 0;
        while (index < trimmed.Length)
        {
            while (index < trimmed.Length && char.IsWhiteSpace(trimmed[index]))
            {
                index++;
            }

            if (index >= trimmed.Length)
            {
                break;
            }

            int start = index;
            while (index < trimmed.Length && !char.IsWhiteSpace(trimmed[index]))
            {
                index++;
            }

            parts.Add(trimmed.Substring(start, index - start));
        }

        return parts.ToArray();
    }

    private static List<string> ReadLines(string text)
    {
        var lines = new List<string>();
        using (var reader = new StringReader(text))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Length > 0 && line[0] == '\uFEFF')
                {
                    line = line.Substring(1);
                }

                string trimmed = line.Trim();
                if (trimmed.Length == 0 || trimmed[0] == '#')
                {
                    continue;
                }

                lines.Add(trimmed);
            }
        }

        return lines;
    }

    private static Encoding DetectEncoding(byte[] data)
    {
        if (data.Length >= 3 && data[0] == 0xEF && data[1] == 0xBB && data[2] == 0xBF)
        {
            return Encoding.UTF8;
        }

        string latin = Encoding.GetEncoding(28591).GetString(data);
        using (var reader = new StringReader(latin))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                string trimmed = line.Trim();
                if (trimmed.StartsWith("SET ", StringComparison.OrdinalIgnoreCase))
                {
                    return EncodingFor(trimmed.Substring(4).Trim());
                }
            }
        }

        return Encoding.GetEncoding(28591);
    }

    private static Encoding EncodingFor(string name)
    {
        if (name.Equals("UTF-8", StringComparison.OrdinalIgnoreCase) || name.Equals("UTF8", StringComparison.OrdinalIgnoreCase))
        {
            return Encoding.UTF8;
        }

        if (name.Equals("ISO8859-1", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("ISO-8859-1", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("LATIN1", StringComparison.OrdinalIgnoreCase))
        {
            return Encoding.GetEncoding(28591);
        }

        try
        {
            return Encoding.GetEncoding(name);
        }
        catch (ArgumentException)
        {
            return Encoding.GetEncoding(28591);
        }
    }

    private enum FlagMode
    {
        Character,
        Long,
        Number,
        Utf8
    }

    private sealed class Stem
    {
        public Stem(string original, HashSet<string> flags, bool needAffix, bool forbidden, bool keepCase)
        {
            Original = original;
            Flags = flags;
            NeedAffix = needAffix;
            Forbidden = forbidden;
            KeepCase = keepCase;
        }

        public string Original { get; }

        public HashSet<string> Flags { get; }

        public bool NeedAffix { get; }

        public bool Forbidden { get; }

        public bool KeepCase { get; }
    }

    private sealed class AffixRule
    {
        public AffixRule(string flag, bool cross, string strip, string add, AffixCondition condition, HashSet<string> continuations)
        {
            Flag = flag;
            Cross = cross;
            Strip = strip;
            Add = add;
            Condition = condition;
            Continuations = continuations;
        }

        public string Flag { get; }

        public bool Cross { get; }

        public string Strip { get; }

        public string Add { get; }

        public AffixCondition Condition { get; }

        public HashSet<string> Continuations { get; }

        public bool Grants(string flag) => Continuations.Contains(flag);
    }

    private sealed class AffixCondition
    {
        private readonly List<Atom> _atoms;

        private AffixCondition(List<Atom> atoms) => _atoms = atoms;

        public static AffixCondition Parse(string pattern)
        {
            var atoms = new List<Atom>();
            if (string.IsNullOrEmpty(pattern) || pattern == ".")
            {
                if (pattern == ".")
                {
                    atoms.Add(Atom.Any);
                }

                return new AffixCondition(atoms);
            }

            for (int i = 0; i < pattern.Length; i++)
            {
                if (pattern[i] == '[')
                {
                    int end = pattern.IndexOf(']', i + 1);
                    if (end < 0)
                    {
                        end = pattern.Length - 1;
                    }

                    string body = pattern.Substring(i + 1, Math.Max(0, end - i - 1));
                    bool negative = body.StartsWith("^", StringComparison.Ordinal);
                    if (negative)
                    {
                        body = body.Substring(1);
                    }

                    atoms.Add(new Atom(false, negative, body));
                    i = end;
                }
                else if (pattern[i] == '.')
                {
                    atoms.Add(Atom.Any);
                }
                else
                {
                    atoms.Add(new Atom(false, false, pattern[i].ToString()));
                }
            }

            return new AffixCondition(atoms);
        }

        public bool Matches(string stem, bool atEnd, CultureInfo culture)
        {
            if (_atoms.Count == 0)
            {
                return true;
            }

            if (stem.Length < _atoms.Count)
            {
                return false;
            }

            int start = atEnd ? stem.Length - _atoms.Count : 0;
            for (int i = 0; i < _atoms.Count; i++)
            {
                if (!_atoms[i].Matches(stem[start + i], culture))
                {
                    return false;
                }
            }

            return true;
        }

        private sealed class Atom
        {
            public static readonly Atom Any = new Atom(true, false, string.Empty);

            private readonly bool _any;
            private readonly bool _negative;
            private readonly string _chars;

            public Atom(bool any, bool negative, string chars)
            {
                _any = any;
                _negative = negative;
                _chars = chars;
            }

            public bool Matches(char value, CultureInfo culture)
            {
                if (_any)
                {
                    return true;
                }

                bool found = false;
                char lower = char.ToLower(value, culture);
                for (int i = 0; i < _chars.Length; i++)
                {
                    if (char.ToLower(_chars[i], culture) == lower)
                    {
                        found = true;
                        break;
                    }
                }

                return _negative ? !found : found;
            }
        }
    }
}
