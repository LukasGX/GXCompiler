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
            throw new ParserException(emptyMessage, MissingPosition);

        return ParseExpression();
    }

    private ExpressionNode ParseExpression()
    {
        return ParseLeftAssociative(ParseAnd, TokenType.Or, TokenType.Xor);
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
        return new UnaryExpressionNode("!", ParseNot()) { Position = not.Position };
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
                Position = tk.Position with { Column = tk.Column + 1 }
            };
            return new UnaryExpressionNode("-", ParsePowerOf(number)) { Position = tk.Position };
        }

        if (Current.TokenType != TokenType.Minus)
            return ParsePowerOf(ParseOperand());

        Token minus = Advance();
        ExpressionNode operand = ParseNegation();

        // Keeps the smallest Int writable, whose positive counterpart does not fit.
        if (operand is NumberNode n && !n.Value.ToString()!.StartsWith('-'))
            return new NumberNode("-" + n.Value) { Position = minus.Position };

        return new UnaryExpressionNode("-", operand) { Position = minus.Position };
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
        Token tk = Advance();

        switch (tk.TokenType)
        {
            case TokenType.Literal: return new LiteralNode(tk.Value) { Position = tk.Position };
            case TokenType.Number: return new NumberNode(tk.Value) { Position = tk.Position };
            case TokenType.BoolLiteral: return new BoolLiteralNode(bool.Parse(tk.Value)) { Position = tk.Position };

            case TokenType.Identifier:
                IdentifierNode identifier = ToIdentifier(tk);

                if (Current.TokenType != TokenType.LeftBracket)
                    return identifier;

                Advance();
                ExpressionNode index = ParseExpression(TokenType.RightBracket, "Array index cannot be empty");
                Expect(TokenType.RightBracket);
                return new ArrayAccessNode(identifier, index) { Position = tk.Position };

            case TokenType.LeftParen:
                ExpressionNode inner = ParseExpression();
                Expect(TokenType.RightParen);
                inner.Start = tk.Position;
                return inner;

            default:
                throw new ParserException($"Unexpected token: {tk.TokenType}", tk.Position);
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
            Position = op.Position,
            Start = left.Start
        };
    }
}
