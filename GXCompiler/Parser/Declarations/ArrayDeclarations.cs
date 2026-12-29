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

        ArrayNode array = ParseArray(type);
        Expect(TokenType.Semicolon);

        return new VariableDeclarationNode(type, identifier.Value, array) { NameRange = identifier.Range };
    }

    /// <summary>
    /// Parses "[e1, e2, ...]". Every element is an expression.
    /// </summary>
    private ArrayNode ParseArray(string type)
    {
        Token open = Expect(TokenType.LeftBracket);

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
            throw new ParserException("Expected RightBracket, got Comma", tokens[position - 1].Range);

        Token close = Expect(TokenType.RightBracket);

        return new ArrayNode(type, [.. nodes]) { Range = Join(open.Range, close.Range) };
    }
}
