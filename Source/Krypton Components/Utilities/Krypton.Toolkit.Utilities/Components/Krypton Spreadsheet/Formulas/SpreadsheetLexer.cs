#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class SpreadsheetLexer
{
    private readonly string _text;
    private int _index;

    public SpreadsheetLexer(string text)
    {
        _text = text ?? string.Empty;
    }

    public SpreadsheetToken Peek()
    {
        var saved = _index;
        var token = Read();
        _index = saved;
        return token;
    }

    public SpreadsheetToken Read()
    {
        var before = _index;
        Skip();
        var spaced = _index > before;
        var token = ReadCore();
        token.LeadingSpace = spaced;
        return token;
    }

    private SpreadsheetToken ReadCore()
    {
        if (_index >= _text.Length)
        {
            return Kind(SpreadsheetTokenKind.End);
        }

        var ch = _text[_index];
        if (ch == '"')
        {
            return ReadString();
        }

        if (ch == '#')
        {
            return ReadError();
        }

        if (ch == '\'')
        {
            return ReadSheetReference();
        }

        if (char.IsDigit(ch) || ch == '.' && _index + 1 < _text.Length && char.IsDigit(_text[_index + 1]))
        {
            var numberStart = _index;
            var number = ReadNumber();
            if (number.Kind == SpreadsheetTokenKind.Number && IsIntegerText(number.Text) && TryReadWholeRow(numberStart, out var rowToken))
            {
                return rowToken;
            }

            _index = numberStart;
            return ReadNumber();
        }

        if (ch == '$' || char.IsLetter(ch))
        {
            return ReadWordOrReference();
        }

        _index++;
        switch (ch)
        {
            case '+': return Kind(SpreadsheetTokenKind.Plus);
            case '-': return Kind(SpreadsheetTokenKind.Minus);
            case '*': return Kind(SpreadsheetTokenKind.Star);
            case '/': return Kind(SpreadsheetTokenKind.Slash);
            case '^': return Kind(SpreadsheetTokenKind.Caret);
            case '&': return Kind(SpreadsheetTokenKind.Ampersand);
            case '%': return Kind(SpreadsheetTokenKind.Percent);
            case ',': return Kind(SpreadsheetTokenKind.Comma);
            case '(': return Kind(SpreadsheetTokenKind.LParen);
            case ')': return Kind(SpreadsheetTokenKind.RParen);
            case ':': return Kind(SpreadsheetTokenKind.Colon);
            case ';': return Kind(SpreadsheetTokenKind.Semicolon);
            case '{': return Kind(SpreadsheetTokenKind.LBrace);
            case '}': return Kind(SpreadsheetTokenKind.RBrace);
            case '[': return Kind(SpreadsheetTokenKind.LBracket);
            case ']': return Kind(SpreadsheetTokenKind.RBracket);
            case '=': return Kind(SpreadsheetTokenKind.Equal);
            case '<':
                if (Match('=')) return Kind(SpreadsheetTokenKind.LessOrEqual);
                if (Match('>')) return Kind(SpreadsheetTokenKind.NotEqual);
                return Kind(SpreadsheetTokenKind.Less);
            case '>':
                if (Match('=')) return Kind(SpreadsheetTokenKind.GreaterOrEqual);
                return Kind(SpreadsheetTokenKind.Greater);
            default:
                return new SpreadsheetToken { Kind = SpreadsheetTokenKind.Error, Text = ch.ToString(), Error = KryptonSpreadsheetErrorKind.Value };
        }
    }

    public static List<SpreadsheetToken> Tokenize(string formula)
    {
        var lexer = new SpreadsheetLexer(formula);
        var tokens = new List<SpreadsheetToken>();
        while (true)
        {
            var token = lexer.Read();
            tokens.Add(token);
            if (token.Kind == SpreadsheetTokenKind.End || token is { Kind: SpreadsheetTokenKind.Error, Error: KryptonSpreadsheetErrorKind.Value, Text.Length: 1 })
            {
                if (token.Kind == SpreadsheetTokenKind.End)
                {
                    break;
                }
            }

            if (token.Kind == SpreadsheetTokenKind.End)
            {
                break;
            }

            if (tokens.Count > formula.Length + 8)
            {
                break;
            }
        }

        return tokens;
    }

    private SpreadsheetToken ReadWordOrReference()
    {
        var start = _index;
        if (_text[_index] == '$' || LooksLikeCellAt(_index))
        {
            if (TryReadAddress(out var address) && !ContinuesIdentifier(_index))
            {
                var token = new SpreadsheetToken
                {
                    Kind = SpreadsheetTokenKind.Reference,
                    Start = address,
                    End = address,
                    Text = _text.Substring(start, _index - start)
                };
                return token;
            }

            _index = start;
        }

        if (TryReadWholeColumn(_index, out var columnToken))
        {
            return columnToken;
        }

        while (_index < _text.Length && (char.IsLetterOrDigit(_text[_index]) || _text[_index] == '_' || _text[_index] == '.'))
        {
            _index++;
        }

        var word = _text.Substring(start, _index - start);
        Skip();
        if (_index < _text.Length && _text[_index] == '!')
        {
            _index++;
            var addressStart = _index;
            if (TryReadReference(out var reference))
            {
                reference.Sheet = word;
                reference.Text = word + "!" + _text.Substring(addressStart, _index - addressStart);
                return reference;
            }

            return new SpreadsheetToken { Kind = SpreadsheetTokenKind.Error, Error = KryptonSpreadsheetErrorKind.Name, Text = word };
        }

        return new SpreadsheetToken { Kind = SpreadsheetTokenKind.Identifier, Text = word };
    }

    private SpreadsheetToken ReadSheetReference()
    {
        _index++;
        var builder = new StringBuilder();
        while (_index < _text.Length)
        {
            var ch = _text[_index++];
            if (ch == '\'')
            {
                if (_index < _text.Length && _text[_index] == '\'')
                {
                    builder.Append('\'');
                    _index++;
                    continue;
                }

                break;
            }

            builder.Append(ch);
        }

        if (_index >= _text.Length || _text[_index] != '!')
        {
            return new SpreadsheetToken { Kind = SpreadsheetTokenKind.Error, Error = KryptonSpreadsheetErrorKind.Name, Text = builder.ToString() };
        }

        _index++;
        if (!TryReadReference(out var reference))
        {
            return new SpreadsheetToken { Kind = SpreadsheetTokenKind.Error, Error = KryptonSpreadsheetErrorKind.Reference, Text = builder.ToString() };
        }

        reference.Sheet = builder.ToString();
        return reference;
    }

    private bool TryReadReference(out SpreadsheetToken token)
    {
        var start = _index;
        if (TryReadAddress(out var address) && !ContinuesIdentifier(_index))
        {
            token = new SpreadsheetToken
            {
                Kind = SpreadsheetTokenKind.Reference,
                Start = address,
                End = address
            };
            return true;
        }

        _index = start;

        if (TryReadWholeColumn(_index, out token) || TryReadWholeRow(_index, out token))
        {
            return true;
        }

        token = default;
        return false;
    }

    private bool TryReadWholeColumn(int start, out SpreadsheetToken token)
    {
        token = default;
        var index = start;
        if (!TryReadColumnOnly(ref index, out var firstColumn, out var firstAbsolute))
        {
            return false;
        }

        SkipAt(ref index);
        if (index >= _text.Length || _text[index] != ':')
        {
            return false;
        }

        index++;
        SkipAt(ref index);
        if (!TryReadColumnOnly(ref index, out var secondColumn, out var secondAbsolute))
        {
            return false;
        }

        if (index < _text.Length && (char.IsLetterOrDigit(_text[index]) || _text[index] == '$' || _text[index] == '_'))
        {
            return false;
        }

        _index = index;
        token = new SpreadsheetToken
        {
            Kind = SpreadsheetTokenKind.Reference,
            WholeColumn = true,
            IsRange = true,
            Start = new KryptonSpreadsheetAddress(firstColumn, 1, firstAbsolute, false),
            End = new KryptonSpreadsheetAddress(secondColumn, KryptonSpreadsheetLimits.MaxRow, secondAbsolute, false),
            Text = _text.Substring(start, _index - start)
        };
        return true;
    }

    private bool TryReadWholeRow(int start, out SpreadsheetToken token)
    {
        token = default;
        var index = start;
        if (!TryReadRowOnly(ref index, out var firstRow, out var firstAbsolute))
        {
            return false;
        }

        SkipAt(ref index);
        if (index >= _text.Length || _text[index] != ':')
        {
            return false;
        }

        index++;
        SkipAt(ref index);
        if (!TryReadRowOnly(ref index, out var secondRow, out var secondAbsolute))
        {
            return false;
        }

        if (index < _text.Length && (char.IsLetterOrDigit(_text[index]) || _text[index] == '$' || _text[index] == '.'))
        {
            return false;
        }

        _index = index;
        token = new SpreadsheetToken
        {
            Kind = SpreadsheetTokenKind.Reference,
            WholeRow = true,
            IsRange = true,
            Start = new KryptonSpreadsheetAddress(1, firstRow, false, firstAbsolute),
            End = new KryptonSpreadsheetAddress(KryptonSpreadsheetLimits.MaxColumn, secondRow, false, secondAbsolute),
            Text = _text.Substring(start, _index - start)
        };
        return true;
    }

    private bool TryReadColumnOnly(ref int index, out int column, out bool absolute)
    {
        column = 0;
        absolute = KryptonSpreadsheetAddress.ConsumeDollar(_text, ref index);
        if (!KryptonSpreadsheetAddress.TryReadColumn(_text, ref index, out column))
        {
            return false;
        }

        return column >= 1 && column <= KryptonSpreadsheetLimits.MaxColumn;
    }

    private bool TryReadRowOnly(ref int index, out int row, out bool absolute)
    {
        row = 0;
        absolute = KryptonSpreadsheetAddress.ConsumeDollar(_text, ref index);
        return KryptonSpreadsheetAddress.TryReadRow(_text, ref index, out row);
    }

    private void SkipAt(ref int index)
    {
        while (index < _text.Length && char.IsWhiteSpace(_text[index]))
        {
            index++;
        }
    }

    private static bool IsIntegerText(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        for (var i = 0; i < text!.Length; i++)
        {
            if (text[i] < '0' || text[i] > '9')
            {
                return false;
            }
        }

        return true;
    }

    private bool TryReadAddress(out KryptonSpreadsheetAddress address)
    {
        address = default;
        var index = _index;
        var columnAbsolute = KryptonSpreadsheetAddress.ConsumeDollar(_text, ref index);
        if (!KryptonSpreadsheetAddress.TryReadColumn(_text, ref index, out var column))
        {
            return false;
        }

        var rowAbsolute = KryptonSpreadsheetAddress.ConsumeDollar(_text, ref index);
        if (!KryptonSpreadsheetAddress.TryReadRow(_text, ref index, out var row))
        {
            return false;
        }

        if (column > KryptonSpreadsheetLimits.MaxColumn || row > KryptonSpreadsheetLimits.MaxRow)
        {
            return false;
        }

        _index = index;
        address = new KryptonSpreadsheetAddress(column, row, columnAbsolute, rowAbsolute);
        return true;
    }

    private bool ContinuesIdentifier(int index) =>
        index < _text.Length && (char.IsLetterOrDigit(_text[index]) || _text[index] == '_' || _text[index] == '.');

    private bool LooksLikeCellAt(int index)
    {
        if (index >= _text.Length || !char.IsLetter(_text[index]))
        {
            return false;
        }

        var cursor = index;
        if (!KryptonSpreadsheetAddress.TryReadColumn(_text, ref cursor, out _))
        {
            return false;
        }

        if (cursor < _text.Length && _text[cursor] == '$')
        {
            cursor++;
        }

        return cursor < _text.Length && char.IsDigit(_text[cursor]);
    }

    private SpreadsheetToken ReadNumber()
    {
        var start = _index;
        while (_index < _text.Length && char.IsDigit(_text[_index]))
        {
            _index++;
        }

        if (_index < _text.Length && _text[_index] == '.')
        {
            _index++;
            while (_index < _text.Length && char.IsDigit(_text[_index]))
            {
                _index++;
            }
        }

        if (_index < _text.Length && (_text[_index] == 'e' || _text[_index] == 'E'))
        {
            var mark = _index;
            _index++;
            if (_index < _text.Length && (_text[_index] == '+' || _text[_index] == '-'))
            {
                _index++;
            }

            var digits = _index;
            while (_index < _text.Length && char.IsDigit(_text[_index]))
            {
                _index++;
            }

            if (_index == digits)
            {
                _index = mark;
            }
        }

        var text = _text.Substring(start, _index - start);
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
        {
            return new SpreadsheetToken { Kind = SpreadsheetTokenKind.Error, Error = KryptonSpreadsheetErrorKind.Number, Text = text };
        }

        return new SpreadsheetToken { Kind = SpreadsheetTokenKind.Number, Number = number, Text = text };
    }

    private SpreadsheetToken ReadString()
    {
        _index++;
        var builder = new StringBuilder();
        while (_index < _text.Length)
        {
            var ch = _text[_index++];
            if (ch == '"')
            {
                if (_index < _text.Length && _text[_index] == '"')
                {
                    builder.Append('"');
                    _index++;
                    continue;
                }

                return new SpreadsheetToken { Kind = SpreadsheetTokenKind.String, Text = builder.ToString() };
            }

            builder.Append(ch);
        }

        return new SpreadsheetToken { Kind = SpreadsheetTokenKind.Error, Error = KryptonSpreadsheetErrorKind.Value, Text = builder.ToString() };
    }

    private SpreadsheetToken ReadError()
    {
        var start = _index;
        while (_index < _text.Length
            && _text[_index] != ','
            && _text[_index] != ')'
            && _text[_index] != ']'
            && _text[_index] != '['
            && _text[_index] != '+'
            && _text[_index] != '-'
            && _text[_index] != '*'
            && _text[_index] != '/'
            && !char.IsWhiteSpace(_text[_index]))
        {
            _index++;
        }

        var text = _text.Substring(start, _index - start);
        var error = KryptonSpreadsheetValue.ErrorFromDisplay(text);
        if (error == KryptonSpreadsheetErrorKind.None)
        {
            error = KryptonSpreadsheetErrorKind.Name;
        }

        return new SpreadsheetToken { Kind = SpreadsheetTokenKind.Error, Error = error, Text = text };
    }

    private void Skip()
    {
        while (_index < _text.Length && char.IsWhiteSpace(_text[_index]))
        {
            _index++;
        }
    }

    private bool Match(char ch)
    {
        if (_index < _text.Length && _text[_index] == ch)
        {
            _index++;
            return true;
        }

        return false;
    }

    private static SpreadsheetToken Kind(SpreadsheetTokenKind kind) => new SpreadsheetToken { Kind = kind };
}