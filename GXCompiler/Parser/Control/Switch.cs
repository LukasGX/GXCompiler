using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Security;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private SwitchNode ParseSwitchStmnt()
    {
        Advance();

        Expect(TokenType.LeftParen);
        Token identifier = Expect(TokenType.Identifier);
        Expect(TokenType.RightParen);

        Expect(TokenType.LeftBrace);
        BlockNode body = ParseBlock();
        Expect(TokenType.RightBrace);

        return new SwitchNode(
            ToIdentifier(identifier),
            body
        );
    }

    private CaseNode ParseCaseStmnt()
    {
        Advance();

        Token vtk = Expect(TokenType.Literal, TokenType.Number, TokenType.BoolLiteral);

        Expect(TokenType.LeftBrace);
        BlockNode body = ParseBlock();
        Expect(TokenType.RightBrace);

        ExpressionNode xpn;

        if (vtk.TokenType == TokenType.Literal)
            xpn = new LiteralNode(vtk.Value);
        else if (vtk.TokenType == TokenType.Number)
            xpn = new NumberNode(vtk.Value);
        else if (vtk.TokenType == TokenType.BoolLiteral)
        {
            if (!bool.TryParse(vtk.Value, out bool val))
                throw new ParserException($"{vtk.Value} is not a valid bool literal", vtk.Position);

            xpn = new BoolLiteralNode(val);
        }
        else
            throw new ParserException($"Unexpected token: {vtk.TokenType}", vtk.Position);

        xpn.Position = vtk.Position;

        return new CaseNode(
            xpn,
            body
        );
    }

    private DefaultNode ParseDefaultStmnt()
    {
        Advance();

        Expect(TokenType.LeftBrace);
        BlockNode body = ParseBlock();
        Expect(TokenType.RightBrace);

        return new DefaultNode(body);
    }
}