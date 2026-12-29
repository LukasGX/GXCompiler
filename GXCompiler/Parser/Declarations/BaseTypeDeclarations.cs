using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    /// <summary>
    /// Parses "type name = value;" or "type[] name = [e1, e2, ...];".
    /// </summary>
    private VariableDeclarationNode ParseDeclaration()
    {
        string type = Advance().TokenType.ToString();

        if (Current.TokenType == TokenType.LeftBracket &&
            tokens[position + 1].TokenType == TokenType.RightBracket)
            return ParseArrayDeclaration(type + "[]");

        Token identifier = Expect(TokenType.Identifier);
        Expect(TokenType.Assign);
        ExpressionNode value = ParseExpression(TokenType.Semicolon, "Expression cannot be empty");
        Expect(TokenType.Semicolon);

        return new VariableDeclarationNode(type, identifier.Value, value) { NamePosition = identifier.Position };
    }
}
