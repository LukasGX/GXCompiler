using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Security;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private List<ExpressionNode> GetCondition()
    {
        return CollectExpression(
            TokenType.RightParen,
            "Condition cannot be empty",
            TokenType.Equal,
            TokenType.NotEqual,
            TokenType.Lower,
            TokenType.LowerOrEqual,
            TokenType.Greater,
            TokenType.GreaterOrEqual,
            TokenType.Identifier,
            TokenType.Literal,
            TokenType.Number,
            TokenType.BoolLiteral,
            TokenType.Not,
            TokenType.And,
            TokenType.Or,
            TokenType.Xor
        );
    }

    private IfNode ParseIfStmnt()
    {
        Advance();

        Expect(TokenType.LeftParen);

        List<ExpressionNode> conditionNodes = GetCondition();

        Expect(TokenType.RightParen);
        Expect(TokenType.LeftBrace);

        BlockNode body = ParseBlock();
        Expect(TokenType.RightBrace);

        return new IfNode(
            Collapse(conditionNodes, "Broken condition", typeof(BoolLiteralNode), typeof(IdentifierNode)),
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