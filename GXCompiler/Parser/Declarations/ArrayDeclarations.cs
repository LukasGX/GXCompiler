using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private VariableDeclarationNode ParseArrayDeclaration(string type)
    {
        Expect(TokenType.LeftBracket);
        Expect(TokenType.RightBracket);

        Token identifier = Expect(TokenType.Identifier);
        Expect(TokenType.Assign);

        Position arrayStart = Current.Position;

        return new VariableDeclarationNode(
            type,
            identifier.Value,
            new ArrayNode(type, [.. ParseArrayElements()]) { Position = arrayStart }
        ) { NamePosition = identifier.Position };
    }

    /// <summary>
    /// Parses "[e1, e2, ...];". Every element is an expression.
    /// </summary>
    private List<ExpressionNode> ParseArrayElements()
    {
        Expect(TokenType.LeftBracket);

        List<ExpressionNode> nodes = [];
        bool expectElement = true;

        while (Current.TokenType != TokenType.RightBracket && Current.TokenType != TokenType.EOF)
        {
            if (expectElement)
                nodes.Add(ParseExpression());
            else
                Expect(TokenType.Comma);

            expectElement = !expectElement;
        }

        if (nodes.Count > 0 && expectElement)
            throw new ParserException("Expected RightBracket, got Comma", tokens[position - 1].Position);

        Expect(TokenType.RightBracket);
        Expect(TokenType.Semicolon);

        return nodes;
    }
}
