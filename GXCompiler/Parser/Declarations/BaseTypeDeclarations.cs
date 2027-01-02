using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    /// <summary>
    /// Parses "type name = value;" or "type[] name = [e1, e2, ...];".
    /// </summary>
    private VariableDeclarationNode ParseDeclaration()
    {
        return ParseDeclaration(Advance().TokenType.ToString());
    }

    /// <summary>Parses "const type name = value;".</summary>
    private VariableDeclarationNode ParseConstant()
    {
        Advance();
        Note(Place.ConstantType);
        string type = "";

        if (IsType(Current.TokenType))
            type = Advance().TokenType.ToString();
        else
            Report(
                $"Expected {TokenType.Str} or {TokenType.Int} or {TokenType.Dec} or {TokenType.Bool}, got {Current.TokenType}",
                MissingRange);

        VariableDeclarationNode declaration = ParseDeclaration(type);
        declaration.IsConstant = true;
        return declaration;
    }

    /// <summary>Parses what follows the type. The type is empty if it is missing.</summary>
    private VariableDeclarationNode ParseDeclaration(string type)
    {
        if (Current.TokenType == TokenType.LeftBracket &&
            tokens[position + 1].TokenType == TokenType.RightBracket)
            return ParseArrayDeclaration(type + "[]");

        Token identifier = ParseNewName(ref type);
        Expect(TokenType.Assign);
        ExpressionNode value = ParseExpression(TokenType.Semicolon, "Expression cannot be empty");
        Expect(TokenType.Semicolon);

        return new VariableDeclarationNode(type, identifier.Value, value) { NameRange = identifier.Range };
    }

    /// <summary>
    /// If the name does not follow directly, it is searched before the "=", so that the variable is still known.
    /// Its type is unknown then. If there is no name, the value of the token is empty.
    /// </summary>
    private Token ParseNewName(ref string type)
    {
        if (Current.TokenType == TokenType.Identifier)
            return Advance();

        Token missing = Expect(TokenType.Identifier);
        type = "";

        // Something that is no name, such as a keyword, was used as one.
        if (Current.TokenType != TokenType.EOF && tokens[position + 1].TokenType == TokenType.Assign)
            Advance();

        return MoveTo(TokenType.Identifier, TokenType.Assign) && Current.TokenType == TokenType.Identifier
            ? Advance()
            : missing;
    }
}
