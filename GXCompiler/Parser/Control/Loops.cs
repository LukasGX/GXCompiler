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
        ExpressionNode xpn = TokenToNode(Expect(TokenType.Number, TokenType.Identifier));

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

    private WhileNode ParseWhileStmnt()
    {
        Advance();

        Expect(TokenType.LeftParen);
        List<ExpressionNode> conditionNodes = GetCondition();
        Expect(TokenType.RightParen);

        Expect(TokenType.LeftBrace);
        BlockNode body = ParseBlock();
        Expect(TokenType.RightBrace);

        return new WhileNode(
            Collapse(conditionNodes, null, typeof(BoolLiteralNode), typeof(IdentifierNode)),
            body
        );
    }

    private ContinueNode ParseContinueStmnt()
    {
        Advance();
        Expect(TokenType.Semicolon);

        return new ContinueNode();
    }

    private BreakNode ParseBreakStmnt()
    {
        Advance();
        Expect(TokenType.Semicolon);

        return new BreakNode();
    }
}