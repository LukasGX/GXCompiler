using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private VariableDeclarationNode ParseStrDeclaration()
    {
        Advance();

        Token identifier = Expect(TokenType.Identifier);
        Expect(TokenType.Assign);

        List<ExpressionNode> expressionNodes = [];

        while (Current.TokenType != TokenType.Semicolon && Current.TokenType != TokenType.EOF)
        {
            if (expressionNodes.Count == 0 ||
                expressionNodes.Last() is PlusNode
            )
            {
                expressionNodes.Add(TokenToNode(Expect(TokenType.Literal, TokenType.Identifier)));
            }
            else
            {
                Expect(TokenType.Plus);
                expressionNodes.Add(new PlusNode());
            }
        }

        Expect(TokenType.Semicolon);

        if (expressionNodes.Count == 0)
            throw new Exception("Expression cannot be empty");

        if (expressionNodes.Last() is PlusNode)
            throw new Exception("Expected Semicolon, got Plus");

        if (expressionNodes.Count == 1)
        {
            return new VariableDeclarationNode(
                TokenType.Str.ToString(),
                identifier.Value,
                expressionNodes[0]
            );
        }

        BinaryExpressionNode bxn = new("+");
        bxn.Values.AddRange(expressionNodes.Where(n => n is not PlusNode));

        return new VariableDeclarationNode(
            TokenType.Str.ToString(),
            identifier.Value,
            bxn
        );
    }

    private VariableDeclarationNode ParseNumDeclaration()
    {
        Token btk = Advance();

        Token identifier = Expect(TokenType.Identifier);
        Expect(TokenType.Assign);

        List<ExpressionNode> expressionNodes = CollectExpression(
            TokenType.Semicolon,
            "Expression cannot be empty",
            TokenType.Number,
            TokenType.Identifier,
            TokenType.LeftParen,
            TokenType.RightParen,
            TokenType.Plus,
            TokenType.Minus,
            TokenType.Multiply,
            TokenType.Divide,
            TokenType.Power
        );

        Expect(TokenType.Semicolon);

        return new VariableDeclarationNode(
            btk.TokenType.ToString(),
            identifier.Value,
            Collapse(expressionNodes, "Broken expression", typeof(NumberNode), typeof(IdentifierNode))
        );
    }

    private VariableDeclarationNode ParseBoolDeclaration()
    {
        Advance();

        Token identifier = Expect(TokenType.Identifier);
        Expect(TokenType.Assign);

        List<ExpressionNode> expressionNodes = CollectExpression(
            TokenType.Semicolon,
            "Expression cannot be empty",
            TokenType.BoolLiteral,
            TokenType.Identifier,
            TokenType.Not
        );

        Expect(TokenType.Semicolon);

        return new VariableDeclarationNode(
            TokenType.Bool.ToString(),
            identifier.Value,
            Collapse(expressionNodes, "Broken expression", typeof(BoolLiteralNode), typeof(IdentifierNode))
        );
    }
}
