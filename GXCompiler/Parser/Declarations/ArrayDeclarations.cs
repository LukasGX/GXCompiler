using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    /// <summary>
    /// Parses "= [e1, e2, ...];" after the identifier.
    /// Elements are literals of elementType or identifiers (optionally with [index]).
    /// </summary>
    private List<ExpressionNode> ParseArrayElements(TokenType elementType)
    {
        Expect(TokenType.Assign);
        Expect(TokenType.LeftBracket);

        List<ExpressionNode> nodes = [];
        bool expectElement = true;

        while (Current.TokenType != TokenType.RightBracket && Current.TokenType != TokenType.EOF)
        {
            if (expectElement)
                nodes.Add(TokenToNode(Expect(elementType, TokenType.Identifier)));
            else
                Expect(TokenType.Comma);

            expectElement = !expectElement;
        }

        if (nodes.Count > 0 && expectElement)
            throw new Exception("Expected RightBracket, got Comma");

        Expect(TokenType.RightBracket);
        Expect(TokenType.Semicolon);

        return nodes;
    }

    private VariableDeclarationNode ParseStrArrayDeclaration()
    {
        Advance();

        Token identifier = Expect(TokenType.Identifier);
        string type = TokenType.Str.ToString() + "[]";

        return new VariableDeclarationNode(
            type,
            identifier.Value,
            new ArrayNode(type, [.. ParseArrayElements(TokenType.Literal)])
        );
    }

    private VariableDeclarationNode ParseNumArrayDeclaration(TokenType btk)
    {
        Advance();

        Token identifier = Expect(TokenType.Identifier);
        string type = btk.ToString() + "[]";

        return new VariableDeclarationNode(
            type,
            identifier.Value,
            new ArrayNode(type, [.. ParseArrayElements(TokenType.Number)])
        );
    }

    private VariableDeclarationNode ParseBoolArrayDeclaration()
    {
        Advance();

        Token identifier = Expect(TokenType.Identifier);
        string type = TokenType.Bool.ToString() + "[]";

        return new VariableDeclarationNode(
            type,
            identifier.Value,
            new ArrayNode(type, [.. ParseArrayElements(TokenType.BoolLiteral)])
        );
    }
}
