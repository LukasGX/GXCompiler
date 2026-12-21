using System.Security.Cryptography.X509Certificates;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private OutNode ParseOutStmnt()
    {
        Advance();

        if (Current.TokenType == TokenType.Literal)
        {
            Token value = Expect(TokenType.Literal);
            Expect(TokenType.Semicolon);

            return new OutNode
            {
                Value = new LiteralNode(value.Value)
            };
        }
        else if (Current.TokenType == TokenType.Number)
        {
            Token value = Expect(TokenType.Number);
            Expect(TokenType.Semicolon);

            return new OutNode
            {
                Value = new NumberNode(value.Value)
            };
        }
        else if (Current.TokenType == TokenType.BoolLiteral)
        {
            Token value = Expect(TokenType.BoolLiteral);
            Expect(TokenType.Semicolon);

            if (!bool.TryParse(value.Value, out bool val))
                throw new Exception($"{value.Value} is not a valid bool literal");

            return new OutNode
            {
                Value = new BoolLiteralNode(val)
            };
        }
        else if (Current.TokenType == TokenType.Identifier)
        {
            Token value = Expect(TokenType.Identifier);

            if (Current.TokenType == TokenType.LeftBracket)
                return new OutNode
                {
                    Value = ParseArrayAccess(value)
                };

            Expect(TokenType.Semicolon);

            return new OutNode
            {
                Value = new IdentifierNode(value.Value)
            };
        }
        else
            throw new Exception($"Unexpected token: {Current.TokenType}");
    }

    private ShoutNode ParseShoutStmnt()
    {
        Advance();

        if (Current.TokenType == TokenType.Literal)
        {
            Token value = Expect(TokenType.Literal);
            Expect(TokenType.Semicolon);

            return new ShoutNode
            {
                Value = new LiteralNode(value.Value)
            };
        }
        else if (Current.TokenType == TokenType.Number)
        {
            Token value = Expect(TokenType.Number);
            Expect(TokenType.Semicolon);

            return new ShoutNode
            {
                Value = new NumberNode(value.Value)
            };
        }
        else if (Current.TokenType == TokenType.BoolLiteral)
        {
            Token value = Expect(TokenType.BoolLiteral);
            Expect(TokenType.Semicolon);

            if (!bool.TryParse(value.Value, out bool val))
                throw new Exception($"{value.Value} is not a valid bool literal");

            return new ShoutNode
            {
                Value = new BoolLiteralNode(val)
            };
        }
        else if (Current.TokenType == TokenType.Identifier)
        {
            Token value = Expect(TokenType.Identifier);

            if (Current.TokenType == TokenType.LeftBracket)
                return new ShoutNode
                {
                    Value = ParseArrayAccess(value)
                };

            Expect(TokenType.Semicolon);

            return new ShoutNode
            {
                Value = new IdentifierNode(value.Value)
            };
        }
        else
            throw new Exception($"Unexpected token: {Current.TokenType}");
    }
}