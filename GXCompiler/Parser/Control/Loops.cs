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
        canEndWithPipe = true;
        ExpressionNode xpn = ParseExpression();
        canEndWithPipe = false;

        IdentifierNode? output = ParseOutputVariable();

        BlockNode body = ParseBody();

        return new RepeatNode(xpn, output, body);
    }

    /// <summary>
    /// Parses "| name)" or ")". Returns null if there is no name.
    /// The name is empty if there should be one, but it is missing or could not be found.
    /// </summary>
    private IdentifierNode? ParseOutputVariable()
    {
        IdentifierNode? output = null;

        if (Current.TokenType is not (TokenType.Pipe or TokenType.RightParen))
        {
            Report($"Expected {TokenType.RightParen}, got {Current.TokenType}", MissingRange);

            // This may be the name, without the pipe before it.
            if (Current.TokenType == TokenType.Identifier)
                output = ToIdentifier(MissingToken(TokenType.Identifier));

            MoveTo(TokenType.Pipe, TokenType.RightParen);
        }

        if (Current.TokenType == TokenType.Pipe)
        {
            Advance();
            output = ToIdentifier(Expect(TokenType.Identifier));
        }

        Expect(TokenType.RightParen);
        return output;
    }

    private IterateNode ParseIterateStmnt()
    {
        Advance();

        Expect(TokenType.LeftParen);
        Note(Place.ArrayName);
        Token arrIdentifier = Expect(TokenType.Identifier);

        IdentifierNode? output = ParseOutputVariable();

        BlockNode body = ParseBody();

        return new IterateNode(
            ToIdentifier(arrIdentifier),
            output,
            body
        );
    }

    private WhileNode ParseWhileStmnt()
    {
        Advance();

        Expect(TokenType.LeftParen);
        ExpressionNode condition = ParseCondition();
        Expect(TokenType.RightParen);

        BlockNode body = ParseBody();

        return new WhileNode(
            condition,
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