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
        Skip();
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
            if (TryReadAddress(out var address))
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
            if (TryReadAddress(out var address))
            {
                return new SpreadsheetToken
                {
                    Kind = SpreadsheetTokenKind.Reference,
                    Sheet = word,
                    Start = address,
                    End = address,
                    Text = word + "!" + _text.Substring(addressStart, _index - addressStart)
                };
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
        if (!TryReadAddress(out var address))
        {
            return new SpreadsheetToken { Kind = SpreadsheetTokenKind.Error, Error = KryptonSpreadsheetErrorKind.Reference, Text = builder.ToString() };
        }

        return new SpreadsheetToken
        {
            Kind = SpreadsheetTokenKind.Reference,
            Sheet = builder.ToString(),
            Start = address,
            End = address,
            Text = builder.ToString()
        };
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
        while (_index < _text.Length && _text[_index] != ',' && _text[_index] != ')' && _text[_index] != '+' && _text[_index] != '-' && !char.IsWhiteSpace(_text[_index]))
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