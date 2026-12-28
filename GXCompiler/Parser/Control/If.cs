using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Security;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private ExpressionNode ParseCondition()
    {
        return ParseExpression(TokenType.RightParen, "Condition cannot be empty");
    }

    private IfNode ParseIfStmnt()
    {
        Advance();

        Expect(TokenType.LeftParen);

        ExpressionNode condition = ParseCondition();

        Expect(TokenType.RightParen);
        Expect(TokenType.LeftBrace);

        BlockNode body = ParseBlock();
        Expect(TokenType.RightBrace);

        return new IfNode(
            condition,
            body
        );
    }

    private StatementNode ParseElseStmnt()
    {
        Advance();

        if (Current.TokenType == TokenType.If)
        {
            IfNode ifn = ParseIfStmnt();

            return new ElseIfNode(
                ifn.Condition,
                ifn.Body
            );
        }
        else
        {
            Expect(TokenType.LeftBrace);
            BlockNode body = ParseBlock();
            Expect(TokenType.RightBrace);

            return new ElseNode(body);
        }
    }
}