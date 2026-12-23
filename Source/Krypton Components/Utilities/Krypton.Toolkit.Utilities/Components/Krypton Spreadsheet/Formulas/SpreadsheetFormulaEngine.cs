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
        return Rewrite(formula, token => AdjustToken(token, columnDelta, rowDelta), (start, end) =>
        {
            if (!start.TryOffset(columnDelta, rowDelta, out var nextStart) || !end.TryOffset(columnDelta, rowDelta, out var nextEnd))
            {
                return "#REF!";
            }

            return nextStart + ":" + nextEnd;
        }, (start, unusedColumn, unusedRow) => start.TryOffset(columnDelta, rowDelta, out var next) ? next.ToString() : "#REF!");
    }

    public static string Shift(string? formula, bool rows, int index, int count, bool delete)
    {
        return Rewrite(formula, token => ShiftWhole(token, rows, index, count, delete), (start, end) => RewriteShift(start, end, true, rows, index, count, delete), (start, unusedColumn, unusedRow) => RewriteShift(start, start, false, rows, index, count, delete));
    }

    private static string Rewrite(
        string? formula,
        Func<SpreadsheetToken, string> rewriteWhole,
        Func<KryptonSpreadsheetAddress, KryptonSpreadsheetAddress, string> rewriteRange,
        Func<KryptonSpreadsheetAddress, int, int, string> rewriteCell)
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

            if (token.LeadingSpace && builder.Length > 0 && builder[builder.Length - 1] != '=')
            {
                builder.Append(' ');
            }

            if (token.Kind == SpreadsheetTokenKind.Reference && (token.WholeColumn || token.WholeRow))
            {
                builder.Append(Qualify(token.Sheet, rewriteWhole(token)));
                continue;
            }

            if (token.Kind == SpreadsheetTokenKind.Reference
                && i + 2 < tokens.Count
                && tokens[i + 1].Kind == SpreadsheetTokenKind.Colon
                && tokens[i + 2].Kind == SpreadsheetTokenKind.Reference
                && string.Equals(token.Sheet, tokens[i + 2].Sheet, StringComparison.OrdinalIgnoreCase))
            {
                builder.Append(Qualify(token.Sheet, rewriteRange(token.Start, tokens[i + 2].Start)));
                i += 2;
                continue;
            }

            if (token.Kind == SpreadsheetTokenKind.Reference)
            {
                builder.Append(Qualify(token.Sheet, rewriteCell(token.Start, 0, 0)));
                continue;
            }

            if (token.Kind == SpreadsheetTokenKind.Identifier
                && (string.Equals(token.Text, "INDIRECT", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(token.Text, "OFFSET", StringComparison.OrdinalIgnoreCase))
                && i + 1 < tokens.Count
                && tokens[i + 1].Kind == SpreadsheetTokenKind.LParen)
            {
                builder.Append(Render(token));
                i = RewriteCall(tokens, i + 1, builder, rewriteWhole, rewriteRange, rewriteCell);
                continue;
            }

            builder.Append(Render(token));
        }

        return builder.ToString();
    }

    private static int RewriteCall(
        List<SpreadsheetToken> tokens,
        int start,
        StringBuilder builder,
        Func<SpreadsheetToken, string> rewriteWhole,
        Func<KryptonSpreadsheetAddress, KryptonSpreadsheetAddress, string> rewriteRange,
        Func<KryptonSpreadsheetAddress, int, int, string> rewriteCell)
    {
        var depth = 0;
        for (var i = start; i < tokens.Count; i++)
        {
            var token = tokens[i];
            if (token.Kind == SpreadsheetTokenKind.End)
            {
                return i;
            }

            if (token.LeadingSpace && builder.Length > 0 && builder[builder.Length - 1] != '(' && builder[builder.Length - 1] != ',')
            {
                builder.Append(' ');
            }

            if (token.Kind == SpreadsheetTokenKind.LParen)
            {
                depth++;
                builder.Append('(');
                continue;
            }

            if (token.Kind == SpreadsheetTokenKind.RParen)
            {
                depth--;
                builder.Append(')');
                if (depth == 0)
                {
                    return i;
                }

                continue;
            }

            if (depth == 1 && token.Kind == SpreadsheetTokenKind.String && TryRewriteIndirectText(token.Text, rewriteWhole, rewriteRange, rewriteCell, out var rewritten))
            {
                builder.Append('"');
                builder.Append(rewritten.Replace("\"", "\"\""));
                builder.Append('"');
                continue;
            }

            if (token.Kind == SpreadsheetTokenKind.Reference && (token.WholeColumn || token.WholeRow))
            {
                builder.Append(Qualify(token.Sheet, rewriteWhole(token)));
                continue;
            }

            if (token.Kind == SpreadsheetTokenKind.Reference
                && i + 2 < tokens.Count
                && tokens[i + 1].Kind == SpreadsheetTokenKind.Colon
                && tokens[i + 2].Kind == SpreadsheetTokenKind.Reference
                && string.Equals(token.Sheet, tokens[i + 2].Sheet, StringComparison.OrdinalIgnoreCase))
            {
                builder.Append(Qualify(token.Sheet, rewriteRange(token.Start, tokens[i + 2].Start)));
                i += 2;
                continue;
            }

            if (token.Kind == SpreadsheetTokenKind.Reference)
            {
                builder.Append(Qualify(token.Sheet, rewriteCell(token.Start, 0, 0)));
                continue;
            }

            builder.Append(Render(token));
        }

        return tokens.Count - 1;
    }

    private static bool TryRewriteIndirectText(
        string text,
        Func<SpreadsheetToken, string> rewriteWhole,
        Func<KryptonSpreadsheetAddress, KryptonSpreadsheetAddress, string> rewriteRange,
        Func<KryptonSpreadsheetAddress, int, int, string> rewriteCell,
        out string rewritten)
    {
        rewritten = text;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var tokens = SpreadsheetLexer.Tokenize(text);
        if (tokens.Count < 2 || tokens[tokens.Count - 1].Kind != SpreadsheetTokenKind.End)
        {
            return false;
        }

        var only = tokens[0];
        if (tokens.Count == 2 && only.Kind == SpreadsheetTokenKind.Reference && (only.WholeColumn || only.WholeRow))
        {
            rewritten = Qualify(only.Sheet, rewriteWhole(only));
            return rewritten != text;
        }

        if (tokens.Count == 2 && only.Kind == SpreadsheetTokenKind.Reference)
        {
            rewritten = Qualify(only.Sheet, rewriteCell(only.Start, 0, 0));
            return true;
        }

        if (tokens.Count == 4
            && tokens[0].Kind == SpreadsheetTokenKind.Reference
            && tokens[1].Kind == SpreadsheetTokenKind.Colon
            && tokens[2].Kind == SpreadsheetTokenKind.Reference)
        {
            rewritten = Qualify(tokens[0].Sheet, rewriteRange(tokens[0].Start, tokens[2].Start));
            return true;
        }

        return false;
    }

    private static string AdjustToken(SpreadsheetToken token, int columnDelta, int rowDelta)
    {
        if (token.WholeColumn)
        {
            if (!TryOffsetColumn(token.Start, columnDelta, out var start) || !TryOffsetColumn(token.End, columnDelta, out var end))
            {
                return "#REF!";
            }

            return ColumnText(start) + ":" + ColumnText(end);
        }

        if (!TryOffsetRow(token.Start, rowDelta, out var rowStart) || !TryOffsetRow(token.End, rowDelta, out var rowEnd))
        {
            return "#REF!";
        }

        return RowText(rowStart) + ":" + RowText(rowEnd);
    }

    private static string ShiftWhole(SpreadsheetToken token, bool rows, int index, int count, bool delete)
    {
        if (token.WholeColumn)
        {
            if (rows)
            {
                return ColumnText(token.Start) + ":" + ColumnText(token.End);
            }

            if (!TryShiftAddress(token.Start, false, index, count, delete, out var start)
                || !TryShiftAddress(token.End, false, index, count, delete, out var end))
            {
                return "#REF!";
            }

            return ColumnText(start) + ":" + ColumnText(end);
        }

        if (!rows)
        {
            return RowText(token.Start) + ":" + RowText(token.End);
        }

        if (!TryShiftAddress(token.Start, true, index, count, delete, out var rowStart)
            || !TryShiftAddress(token.End, true, index, count, delete, out var rowEnd))
        {
            return "#REF!";
        }

        return RowText(rowStart) + ":" + RowText(rowEnd);
    }

    private static bool TryOffsetColumn(KryptonSpreadsheetAddress address, int columnDelta, out KryptonSpreadsheetAddress shifted)
    {
        var column = address.ColumnAbsolute ? address.Column : address.Column + columnDelta;
        if (column < 1 || column > KryptonSpreadsheetLimits.MaxColumn)
        {
            shifted = default;
            return false;
        }

        shifted = new KryptonSpreadsheetAddress(column, address.Row, address.ColumnAbsolute, address.RowAbsolute);
        return true;
    }

    private static bool TryOffsetRow(KryptonSpreadsheetAddress address, int rowDelta, out KryptonSpreadsheetAddress shifted)
    {
        var row = address.RowAbsolute ? address.Row : address.Row + rowDelta;
        if (row < 1 || row > KryptonSpreadsheetLimits.MaxRow)
        {
            shifted = default;
            return false;
        }

        shifted = new KryptonSpreadsheetAddress(address.Column, row, address.ColumnAbsolute, address.RowAbsolute);
        return true;
    }

    private static string ColumnText(KryptonSpreadsheetAddress address) =>
        (address.ColumnAbsolute ? "$" : string.Empty) + KryptonSpreadsheetAddress.ColumnName(address.Column);

    private static string RowText(KryptonSpreadsheetAddress address) =>
        (address.RowAbsolute ? "$" : string.Empty) + address.Row.ToString(CultureInfo.InvariantCulture);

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
            SpreadsheetTokenKind.Semicolon => ";",
            SpreadsheetTokenKind.LBrace => "{",
            SpreadsheetTokenKind.RBrace => "}",
            SpreadsheetTokenKind.LBracket => "[",
            SpreadsheetTokenKind.RBracket => "]",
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
            var left = ParsePostfix(ParsePrefix());
            while (true)
            {
                if (left.IsReferenceLike && _current.LeadingSpace && StartsReference(_current))
                {
                    var right = ParseReferenceExpression();
                    left = new IntersectionNode(left, right);
                    continue;
                }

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
                    return new ReferenceNode(token.Sheet, token.Start, token.End, token.WholeColumn, token.WholeRow);
                case SpreadsheetTokenKind.LBrace:
                    return ParseArray();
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

                    if (_current.Kind == SpreadsheetTokenKind.LBracket)
                    {
                        return ParseStructured(token.Text);
                    }

                    return new NameNode(token.Text);
                case SpreadsheetTokenKind.Plus:
                case SpreadsheetTokenKind.Minus:
                    Advance();
                    return new UnaryNode(token.Kind, ParseExpression(40));
                case SpreadsheetTokenKind.LParen:
                    Advance();
                    var inner = ParseExpression(0);
                    if (_current.Kind == SpreadsheetTokenKind.Comma)
                    {
                        return ParseUnion(inner);
                    }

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

        private FormulaNode ParseReferenceExpression()
        {
            var node = ParsePrefix();
            if (_current.Kind == SpreadsheetTokenKind.Colon)
            {
                node = ParseInfix(node, Precedence(SpreadsheetTokenKind.Colon));
            }

            return node;
        }

        private FormulaNode ParseUnion(FormulaNode first)
        {
            var parts = new List<FormulaNode> { first };
            while (_current.Kind == SpreadsheetTokenKind.Comma)
            {
                Advance();
                parts.Add(ParseExpression(0));
            }

            Expect(SpreadsheetTokenKind.RParen);
            foreach (var part in parts)
            {
                if (!part.IsReferenceLike)
                {
                    return new ErrorNode(KryptonSpreadsheetErrorKind.Value);
                }
            }

            return new UnionNode(parts.ToArray());
        }

        private FormulaNode ParseArray()
        {
            Expect(SpreadsheetTokenKind.LBrace);
            var values = new List<KryptonSpreadsheetValue>();
            var columns = 0;
            var rows = 0;
            var rowWidth = 0;
            while (true)
            {
                values.Add(ParseArrayLiteral());
                rowWidth++;
                if (_current.Kind == SpreadsheetTokenKind.Comma)
                {
                    Advance();
                    continue;
                }

                if (columns == 0)
                {
                    columns = rowWidth;
                }
                else if (rowWidth != columns)
                {
                    throw new SpreadsheetParseException();
                }

                rows++;
                rowWidth = 0;
                if (_current.Kind != SpreadsheetTokenKind.Semicolon)
                {
                    break;
                }

                Advance();
            }

            Expect(SpreadsheetTokenKind.RBrace);
            return new ArrayNode(values.ToArray(), rows, columns);
        }

        private KryptonSpreadsheetValue ParseArrayLiteral()
        {
            var sign = 1d;
            if (_current.Kind == SpreadsheetTokenKind.Minus)
            {
                sign = -1d;
                Advance();
            }
            else if (_current.Kind == SpreadsheetTokenKind.Plus)
            {
                Advance();
            }

            var token = _current;
            Advance();
            if (token.Kind == SpreadsheetTokenKind.Number)
            {
                return KryptonSpreadsheetValue.FromNumber(sign * token.Number);
            }

            if (sign < 0d)
            {
                throw new SpreadsheetParseException();
            }

            if (token.Kind == SpreadsheetTokenKind.String)
            {
                return KryptonSpreadsheetValue.FromText(token.Text);
            }

            if (token.Kind == SpreadsheetTokenKind.Error)
            {
                return KryptonSpreadsheetValue.FromError(token.Error);
            }

            if (token.Kind == SpreadsheetTokenKind.Identifier && string.Equals(token.Text, "TRUE", StringComparison.OrdinalIgnoreCase))
            {
                return KryptonSpreadsheetValue.FromBoolean(true);
            }

            if (token.Kind == SpreadsheetTokenKind.Identifier && string.Equals(token.Text, "FALSE", StringComparison.OrdinalIgnoreCase))
            {
                return KryptonSpreadsheetValue.FromBoolean(false);
            }

            throw new SpreadsheetParseException();
        }

        private static bool StartsReference(SpreadsheetToken token) =>
            token.Kind == SpreadsheetTokenKind.Reference
            || token.Kind == SpreadsheetTokenKind.Identifier
            && !string.Equals(token.Text, "TRUE", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(token.Text, "FALSE", StringComparison.OrdinalIgnoreCase);

        private FormulaNode ParsePostfix(FormulaNode node)
        {
            while (_current.Kind == SpreadsheetTokenKind.LParen)
            {
                node = new InvokeNode(node, ParseArgumentList());
            }

            return node;
        }

        private FormulaNode ParseStructured(string table)
        {
            Expect(SpreadsheetTokenKind.LBracket);
            var specifier = new StringBuilder();
            var depth = 1;
            while (_current.Kind != SpreadsheetTokenKind.End && depth > 0)
            {
                if (_current.Kind == SpreadsheetTokenKind.LBracket)
                {
                    depth++;
                    specifier.Append('[');
                    Advance();
                    continue;
                }

                if (_current.Kind == SpreadsheetTokenKind.RBracket)
                {
                    depth--;
                    if (depth == 0)
                    {
                        Advance();
                        break;
                    }

                    specifier.Append(']');
                    Advance();
                    continue;
                }

                if (specifier.Length > 0 && _current.Kind == SpreadsheetTokenKind.Comma)
                {
                    specifier.Append(',');
                    Advance();
                    continue;
                }

                if (_current.LeadingSpace && specifier.Length > 0)
                {
                    specifier.Append(' ');
                }

                specifier.Append(Render(_current));
                Advance();
            }

            if (depth != 0)
            {
                throw new SpreadsheetParseException();
            }

            return new StructuredRefNode(table, specifier.ToString());
        }

        private FormulaNode ParseFunction(string name)
        {
            return new FunctionNode(name, ParseArgumentList());
        }

        private FormulaNode[] ParseArgumentList()
        {
            Expect(SpreadsheetTokenKind.LParen);
            var args = new List<FormulaNode>();
            if (_current.Kind != SpreadsheetTokenKind.RParen)
            {
                while (true)
                {
                    if (_current.Kind == SpreadsheetTokenKind.LBracket)
                    {
                        args.Add(ParseOptionalName());
                    }
                    else
                    {
                        args.Add(ParseExpression(0));
                    }

                    if (_current.Kind != SpreadsheetTokenKind.Comma)
                    {
                        break;
                    }

                    Advance();
                }
            }

            Expect(SpreadsheetTokenKind.RParen);
            return args.ToArray();
        }

        private FormulaNode ParseOptionalName()
        {
            Expect(SpreadsheetTokenKind.LBracket);
            if (_current.Kind != SpreadsheetTokenKind.Identifier)
            {
                throw new SpreadsheetParseException();
            }

            var name = _current.Text;
            Advance();
            Expect(SpreadsheetTokenKind.RBracket);
            return new NameNode("[" + name + "]");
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
