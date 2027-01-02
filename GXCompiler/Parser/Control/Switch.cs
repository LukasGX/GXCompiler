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
        Note(Place.SwitchVariable);
        Token identifier = Expect(TokenType.Identifier);
        Expect(TokenType.RightParen);

        BlockNode body = ParseBody();

        return new SwitchNode(
            ToIdentifier(identifier),
            body
        );
    }

    private CaseNode ParseCaseStmnt()
    {
        Advance();
        Note(Place.CaseValue);

        // Only a name, so that an array access is not read as a case value.
        ExpressionNode value = Current.TokenType == TokenType.Identifier
            ? ToIdentifier(Advance())
            : Current.TokenType is TokenType.Literal or TokenType.Number or TokenType.BoolLiteral
            ? ParseOperand()
            : MissingExpression(
                $"Expected {TokenType.Literal} or {TokenType.Number} or {TokenType.BoolLiteral} or {TokenType.Identifier}, got {Current.TokenType}",
                MissingRange);

        return new CaseNode(value, ParseBody());
    }

    private DefaultNode ParseDefaultStmnt()
    {
        Advance();

        BlockNode body = ParseBody();

        return new DefaultNode(body);
    }
}