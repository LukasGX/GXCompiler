using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Security;
using System.Xml;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private RepeatNode ParseRepeatStmnt()
    {
        Advance();

        Expect(TokenType.LeftParen);
        Token vtk = Expect(TokenType.Number, TokenType.Identifier);

        IdentifierNode? output = null;

        if (Current.TokenType == TokenType.Pipe)
        {
            Expect(TokenType.Pipe);
            Token identifier = Expect(TokenType.Identifier);
            output = new IdentifierNode(identifier.Value);
        }

        Expect(TokenType.RightParen);

        Expect(TokenType.LeftBrace);
        BlockNode body = ParseBlock();
        Expect(TokenType.RightBrace);

        ExpressionNode xpn;

        if (vtk.TokenType == TokenType.Number)
            xpn = new NumberNode(vtk.Value);
        else if (vtk.TokenType == TokenType.Identifier)
            xpn = new IdentifierNode(vtk.Value);
        else
            throw new Exception($"Unexpected token: {vtk.TokenType}");

        return new RepeatNode(xpn, output, body);
    }

    private IterateNode ParseIterateStmnt()
    {
        Advance();

        Expect(TokenType.LeftParen);
        Token arrIdentifier = Expect(TokenType.Identifier);

        IdentifierNode? output = null;

        if (Current.TokenType == TokenType.Pipe)
        {
            Expect(TokenType.Pipe);
            Token identifier = Expect(TokenType.Identifier);
            output = new IdentifierNode(identifier.Value);
        }

        Expect(TokenType.RightParen);

        Expect(TokenType.LeftBrace);
        BlockNode body = ParseBlock();
        Expect(TokenType.RightBrace);

        return new IterateNode(
            new IdentifierNode(arrIdentifier.Value),
            output,
            body
        );
    }
}