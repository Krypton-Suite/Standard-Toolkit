#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal static class SpreadsheetFormulaEngine
{
    public static bool TryParse(string formula, out FormulaNode? node)
    {
        node = null;
        if (string.IsNullOrWhiteSpace(formula))
        {
            return false;
        }

        var source = formula.Trim();
        if (source.StartsWith(@"=", StringComparison.Ordinal))
        {
            source = source.Substring(1);
        }

        if (source.Length > KryptonSpreadsheetLimits.MaxFormulaLength)
        {
            node = new ErrorNode(KryptonSpreadsheetErrorKind.Value);
            return true;
        }

        try
        {
            var parser = new Parser(source);
            node = parser.Parse();
            return parser.Consumed;
        }
        catch (SpreadsheetParseException)
        {
            node = new ErrorNode(KryptonSpreadsheetErrorKind.Value);
            return true;
        }
    }

    public static string Adjust(string? formula, int columnDelta, int rowDelta)
    {
        return Rewrite(formula, (start, end, isRange) =>
        {
            if (!start.TryOffset(columnDelta, rowDelta, out var nextStart))
            {
                return "#REF!";
            }

            if (!isRange)
            {
                return nextStart.ToString();
            }

            if (!end.TryOffset(columnDelta, rowDelta, out var nextEnd))
            {
                return "#REF!";
            }

            return nextStart + ":" + nextEnd;
        });
    }

    public static string Shift(string? formula, bool rows, int index, int count, bool delete)
    {
        return Rewrite(formula, (start, end, isRange) => RewriteShift(start, end, isRange, rows, index, count, delete));
    }

    private static string Rewrite(string? formula, Func<KryptonSpreadsheetAddress, KryptonSpreadsheetAddress, bool, string> rewriteReference)
    {
        if (string.IsNullOrEmpty(formula))
        {
            return formula ?? string.Empty;
        }

        var source = formula!.Trim();
        var leading = source.StartsWith("=", StringComparison.Ordinal);
        if (leading)
        {
            source = source.Substring(1);
        }

        var tokens = SpreadsheetLexer.Tokenize(source);
        var builder = new StringBuilder();
        if (leading)
        {
            builder.Append('=');
        }

        for (var i = 0; i < tokens.Count; i++)
        {
            var token = tokens[i];
            if (token.Kind == SpreadsheetTokenKind.End)
            {
                break;
            }

            if (token.Kind == SpreadsheetTokenKind.Reference
                && i + 2 < tokens.Count
                && tokens[i + 1].Kind == SpreadsheetTokenKind.Colon
                && tokens[i + 2].Kind == SpreadsheetTokenKind.Reference
                && string.Equals(token.Sheet, tokens[i + 2].Sheet, StringComparison.OrdinalIgnoreCase))
            {
                var replaced = rewriteReference(token.Start, tokens[i + 2].Start, true);
                builder.Append(Qualify(token.Sheet, replaced));
                i += 2;
                continue;
            }

            if (token.Kind == SpreadsheetTokenKind.Reference)
            {
                builder.Append(Qualify(token.Sheet, rewriteReference(token.Start, token.Start, false)));
                continue;
            }

            builder.Append(Render(token));
        }

        return builder.ToString();
    }

    private static string RewriteShift(KryptonSpreadsheetAddress start, KryptonSpreadsheetAddress end, bool isRange, bool rows, int index, int count, bool delete)
    {
        if (!TryShiftAddress(start, rows, index, count, delete, out var nextStart)
            || !TryShiftAddress(isRange ? end : start, rows, index, count, delete, out var nextEnd))
        {
            return "#REF!";
        }

        if (!isRange || nextStart.Row == nextEnd.Row && nextStart.Column == nextEnd.Column)
        {
            return nextStart.ToString();
        }

        return nextStart + ":" + nextEnd;
    }

    private static bool TryShiftAddress(KryptonSpreadsheetAddress address, bool rows, int index, int count, bool delete, out KryptonSpreadsheetAddress shifted)
    {
        var position = rows ? address.Row : address.Column;
        var next = position;
        if (delete)
        {
            if (position >= index && position < index + count)
            {
                shifted = default;
                return false;
            }

            if (position >= index + count)
            {
                next = position - count;
            }
        }
        else if (position >= index)
        {
            next = position + count;
        }

        var column = rows ? address.Column : next;
        var row = rows ? next : address.Row;
        if (column < 1 || column > KryptonSpreadsheetLimits.MaxColumn || row < 1 || row > KryptonSpreadsheetLimits.MaxRow)
        {
            shifted = default;
            return false;
        }

        shifted = new KryptonSpreadsheetAddress(column, row, address.ColumnAbsolute, address.RowAbsolute);
        return true;
    }

    private static string Qualify(string sheet, string reference)
    {
        if (reference == "#REF!" || string.IsNullOrEmpty(sheet))
        {
            return reference;
        }

        if (sheet.IndexOf(' ') >= 0 || sheet.IndexOf('\'') >= 0)
        {
            return "'" + sheet.Replace("'", "''") + "'!" + reference;
        }

        return sheet + "!" + reference;
    }

    private static string Render(SpreadsheetToken token) =>
        token.Kind switch
        {
            SpreadsheetTokenKind.Number or SpreadsheetTokenKind.Identifier or SpreadsheetTokenKind.Error =>
                token.Text ?? string.Empty,
            SpreadsheetTokenKind.String => "\"" + (token.Text ?? string.Empty).Replace("\"", "\"\"") + "\"",
            SpreadsheetTokenKind.Plus => "+",
            SpreadsheetTokenKind.Minus => "-",
            SpreadsheetTokenKind.Star => "*",
            SpreadsheetTokenKind.Slash => "/",
            SpreadsheetTokenKind.Caret => "^",
            SpreadsheetTokenKind.Ampersand => "&",
            SpreadsheetTokenKind.Equal => "=",
            SpreadsheetTokenKind.NotEqual => "<>",
            SpreadsheetTokenKind.Less => "<",
            SpreadsheetTokenKind.Greater => ">",
            SpreadsheetTokenKind.LessOrEqual => "<=",
            SpreadsheetTokenKind.GreaterOrEqual => ">=",
            SpreadsheetTokenKind.Percent => "%",
            SpreadsheetTokenKind.Comma => ",",
            SpreadsheetTokenKind.LParen => "(",
            SpreadsheetTokenKind.RParen => ")",
            SpreadsheetTokenKind.Colon => ":",
            _ => string.Empty
        };

    private sealed class Parser
    {
        private readonly SpreadsheetLexer _lexer;
        private SpreadsheetToken _current;

        public Parser(string text)
        {
            _lexer = new SpreadsheetLexer(text);
            _current = _lexer.Read();
        }

        public bool Consumed => _current.Kind == SpreadsheetTokenKind.End;

        public FormulaNode Parse()
        {
            var node = ParseExpression(0);
            if (_current.Kind != SpreadsheetTokenKind.End)
            {
                throw new SpreadsheetParseException();
            }

            return node;
        }

        private FormulaNode ParseExpression(int minPrecedence)
        {
            var left = ParsePrefix();
            while (true)
            {
                var precedence = Precedence(_current.Kind);
                if (precedence == 0 || precedence < minPrecedence)
                {
                    break;
                }

                left = ParseInfix(left, precedence);
            }

            return left;
        }

        private FormulaNode ParsePrefix()
        {
            var token = _current;
            switch (token.Kind)
            {
                case SpreadsheetTokenKind.Number:
                    Advance();
                    return new LiteralNode(KryptonSpreadsheetValue.FromNumber(token.Number));
                case SpreadsheetTokenKind.String:
                    Advance();
                    return new LiteralNode(KryptonSpreadsheetValue.FromText(token.Text));
                case SpreadsheetTokenKind.Error:
                    Advance();
                    return new ErrorNode(token.Error);
                case SpreadsheetTokenKind.Reference:
                    Advance();
                    return new ReferenceNode(token.Sheet, token.Start, token.End);
                case SpreadsheetTokenKind.Identifier:
                    Advance();
                    if (string.Equals(token.Text, "TRUE", StringComparison.OrdinalIgnoreCase))
                    {
                        return new LiteralNode(KryptonSpreadsheetValue.FromBoolean(true));
                    }

                    if (string.Equals(token.Text, "FALSE", StringComparison.OrdinalIgnoreCase))
                    {
                        return new LiteralNode(KryptonSpreadsheetValue.FromBoolean(false));
                    }

                    if (_current.Kind == SpreadsheetTokenKind.LParen)
                    {
                        return ParseFunction(token.Text);
                    }

                    return new NameNode(token.Text);
                case SpreadsheetTokenKind.Plus:
                case SpreadsheetTokenKind.Minus:
                    Advance();
                    return new UnaryNode(token.Kind, ParseExpression(40));
                case SpreadsheetTokenKind.LParen:
                    Advance();
                    var inner = ParseExpression(0);
                    Expect(SpreadsheetTokenKind.RParen);
                    return inner;
                default:
                    throw new SpreadsheetParseException();
            }
        }

        private FormulaNode ParseInfix(FormulaNode left, int precedence)
        {
            var op = _current.Kind;
            Advance();
            if (op == SpreadsheetTokenKind.Percent)
            {
                return new UnaryNode(SpreadsheetTokenKind.Percent, left);
            }

            if (op == SpreadsheetTokenKind.Colon)
            {
                var right = ParsePrefix();
                var end = right as ReferenceNode;
                var start = left as ReferenceNode;
                if (start == null || end == null || start.IsRange || end.IsRange
                    || !string.Equals(start.Sheet, end.Sheet, StringComparison.OrdinalIgnoreCase))
                {
                    throw new SpreadsheetParseException();
                }

                return new ReferenceNode(start.Sheet, start.Start, end.Start);
            }

            var next = op == SpreadsheetTokenKind.Caret ? precedence : precedence + 1;
            var rhs = ParseExpression(next);
            return new BinaryNode(op, left, rhs);
        }

        private FormulaNode ParseFunction(string name)
        {
            Expect(SpreadsheetTokenKind.LParen);
            var args = new List<FormulaNode>();
            if (_current.Kind != SpreadsheetTokenKind.RParen)
            {
                while (true)
                {
                    args.Add(ParseExpression(0));
                    if (_current.Kind != SpreadsheetTokenKind.Comma)
                    {
                        break;
                    }

                    Advance();
                }
            }

            Expect(SpreadsheetTokenKind.RParen);
            return new FunctionNode(name, args.ToArray());
        }

        private void Expect(SpreadsheetTokenKind kind)
        {
            if (_current.Kind != kind)
            {
                throw new SpreadsheetParseException();
            }

            Advance();
        }

        private void Advance()
        {
            _current = _lexer.Read();
        }

        private static int Precedence(SpreadsheetTokenKind kind)
        {
            return kind switch
            {
                SpreadsheetTokenKind.Colon => 60,
                SpreadsheetTokenKind.Percent => 50,
                SpreadsheetTokenKind.Caret => 30,
                SpreadsheetTokenKind.Star or SpreadsheetTokenKind.Slash => 20,
                SpreadsheetTokenKind.Plus or SpreadsheetTokenKind.Minus => 10,
                SpreadsheetTokenKind.Ampersand => 8,
                SpreadsheetTokenKind.Equal or SpreadsheetTokenKind.NotEqual or SpreadsheetTokenKind.Less
                    or SpreadsheetTokenKind.Greater or SpreadsheetTokenKind.LessOrEqual
                    or SpreadsheetTokenKind.GreaterOrEqual => 5,
                _ => 0
            };
        }
    }

    private sealed class SpreadsheetParseException : Exception
    {
    }
}
