using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private VariableDeclarationNode ParseArrayDeclaration(string type)
    {
        Expect(TokenType.LeftBracket);
        Expect(TokenType.RightBracket);

        string arrayType = type;
        Token identifier = ParseNewName(ref type);
        Expect(TokenType.Assign);

        ArrayNode array = ParseArray(arrayType);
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
            {
                int start = position;
                ExpressionNode element = ParseExpression();

                // Nothing here can be an element.
                if (position == start)
                    break;

                nodes.Add(element);
            }
            else
                Expect(TokenType.Comma);

            expectElement = !expectElement;
        }

        if (expectElement)
            Note(Place.Expression);

        if (nodes.Count > 0 && expectElement && Current.TokenType == TokenType.RightBracket)
            Report("Expected RightBracket, got Comma", tokens[position - 1].Range);

        Token close = Expect(TokenType.RightBracket);

        return new ArrayNode(type, [.. nodes])
        {
            Range = Join(open.Range, close.Range),
            IsComplete = !hasError
        };
    }
}
