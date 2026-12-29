using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

/// <summary>
/// Parses expressions into a tree. One method per precedence level, weakest first:
/// || xor, &amp;&amp;, !, comparison, + -, * /, unary minus, ^.
/// </summary>
public partial class Parser
{
    /// <summary>Like ParseExpression, but with its own message if the expression is missing.</summary>
    private ExpressionNode ParseExpression(TokenType stop, string emptyMessage)
    {
        if (Current.TokenType == stop)
            return MissingExpression(emptyMessage, MissingRange);

        return ParseExpression();
    }

    private ExpressionNode ParseExpression()
    {
        ExpressionNode expression = ParseLeftAssociative(ParseAnd, TokenType.Or, TokenType.Xor);
        Note(Place.AfterValue);

        return IsCutOff() ? new UnreadableExpressionNode(expression) { Range = expression.FullRange } : expression;
    }

    private ExpressionNode ParseAnd()
    {
        return ParseLeftAssociative(ParseNot, TokenType.And);
    }

    private ExpressionNode ParseNot()
    {
        if (Current.TokenType != TokenType.Not)
            return ParseComparison();

        Token not = Advance();
        return Unary(not, "!", ParseNot());
    }

    private ExpressionNode ParseComparison()
    {
        ExpressionNode left = ParseAdditive();

        if (Current.TokenType is not (TokenType.Equal or TokenType.NotEqual
            or TokenType.Lower or TokenType.LowerOrEqual
            or TokenType.Greater or TokenType.GreaterOrEqual))
            return left;

        Token op = Advance();
        return Binary(op, left, ParseAdditive());
    }

    private ExpressionNode ParseAdditive()
    {
        return ParseLeftAssociative(ParseMultiplicative, TokenType.Plus, TokenType.Minus);
    }

    private ExpressionNode ParseMultiplicative()
    {
        return ParseLeftAssociative(ParseNegation, TokenType.Multiply, TokenType.Divide);
    }

    private ExpressionNode ParseNegation()
    {
        // The lexer attaches the minus to the number, but ^ goes first: -2 ^ 2 is -(2 ^ 2).
        if (Current.TokenType == TokenType.Number && Current.Value.StartsWith('-') &&
            tokens[position + 1].TokenType == TokenType.Power)
        {
            Token tk = Advance();
            NumberNode number = new(tk.Value[1..])
            {
                Range = tk.Range with { Start = tk.Position with { Column = tk.Column + 1 } }
            };
            return Unary(tk, "-", ParsePowerOf(number));
        }

        if (Current.TokenType != TokenType.Minus)
            return ParsePowerOf(ParseOperand());

        Token minus = Advance();
        ExpressionNode operand = ParseNegation();

        // Keeps the smallest Int writable, whose positive counterpart does not fit.
        if (operand is NumberNode n && !n.Value.ToString()!.StartsWith('-'))
            return new NumberNode("-" + n.Value) { Range = Join(minus.Range, operand.FullRange) };

        return Unary(minus, "-", operand);
    }

    /// <summary>Parses "^ exponent" if present. Right-associative: 2 ^ 3 ^ 2 is 2 ^ (3 ^ 2).</summary>
    private ExpressionNode ParsePowerOf(ExpressionNode number)
    {
        if (Current.TokenType != TokenType.Power)
            return number;

        Token op = Advance();
        return Binary(op, number, ParseNegation());
    }

    private ExpressionNode ParseOperand()
    {
        Note(Place.Expression);

        if (Current.TokenType is not (TokenType.Literal or TokenType.Number or TokenType.BoolLiteral
            or TokenType.Identifier or TokenType.LeftParen))
            return MissingExpression($"Unexpected token: {Current.TokenType}", Current.Range);

        Token tk = Advance();

        switch (tk.TokenType)
        {
            case TokenType.Literal: return new LiteralNode(tk.Value) { Range = tk.Range };
            case TokenType.Number: return new NumberNode(tk.Value) { Range = tk.Range };
            case TokenType.BoolLiteral: return new BoolLiteralNode(bool.Parse(tk.Value)) { Range = tk.Range };

            case TokenType.Identifier:
                IdentifierNode identifier = ToIdentifier(tk);

                if (Current.TokenType != TokenType.LeftBracket)
                    return identifier;

                Advance();
                ExpressionNode index = ParseExpression(TokenType.RightBracket, "Array index cannot be empty");

                // Without the bracket, the index may contain what should follow it.
                if (Current.TokenType != TokenType.RightBracket)
                {
                    Expect(TokenType.RightBracket);
                    index = new UnreadableExpressionNode(index) { Range = index.FullRange };
                    ArrayAccessNode access = new(identifier, index) { Range = tk.Range };
                    return new UnreadableExpressionNode(access) { Range = tk.Range };
                }

                Token bracket = Advance();
                return new ArrayAccessNode(identifier, index)
                {
                    Range = tk.Range,
                    FullRange = Join(tk.Range, bracket.Range)
                };

            default:
                ExpressionNode inner = ParseExpression();
                Token paren = Expect(TokenType.RightParen);
                inner.FullRange = Join(tk.Range, paren.Range);
                return inner;
        }
    }

    private ExpressionNode ParseLeftAssociative(Func<ExpressionNode> parseOperand, params TokenType[] operators)
    {
        ExpressionNode left = parseOperand();

        while (operators.Contains(Current.TokenType))
        {
            Token op = Advance();
            left = Binary(op, left, parseOperand());
        }

        return left;
    }

    private static BinaryExpressionNode Binary(Token op, ExpressionNode left, ExpressionNode right)
    {
        return new BinaryExpressionNode(op.Value, left, right)
        {
            Range = op.Range,
            FullRange = Join(left.FullRange, right.FullRange)
        };
    }

    /// <summary>The operator is its first character only: in -2 ^ 2, the token also contains the 2.</summary>
    private static UnaryExpressionNode Unary(Token token, string op, ExpressionNode operand)
    {
        return new UnaryExpressionNode(op, operand)
        {
            Range = new Range(token.Position, op.Length),
            FullRange = Join(token.Range, operand.FullRange)
        };
    }
}
