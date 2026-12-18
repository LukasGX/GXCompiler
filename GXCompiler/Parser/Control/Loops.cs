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

    private WhileNode ParseWhileStmnt()
    {
        Advance();

        Expect(TokenType.LeftParen);
        List<Token> conditionTokens = GetCondition();
        Expect(TokenType.RightParen);

        Expect(TokenType.LeftBrace);
        BlockNode body = ParseBlock();
        Expect(TokenType.RightBrace);

        ExpressionSequenceNode xsn = new();

        foreach (Token tk in conditionTokens)
        {
            TokenType t = tk.TokenType;

            if (t == TokenType.Equal)
                xsn.Values.Add(new EqualNode());
            else if (t == TokenType.NotEqual)
                xsn.Values.Add(new NotEqualNode());
            else if (t == TokenType.Lower)
                xsn.Values.Add(new LowerNode());
            else if (t == TokenType.LowerOrEqual)
                xsn.Values.Add(new LowerOrEqualNode());
            else if (t == TokenType.Greater)
                xsn.Values.Add(new GreaterNode());
            else if (t == TokenType.GreaterOrEqual)
                xsn.Values.Add(new GreaterOrEqualNode());
            else if (t == TokenType.Identifier)
                xsn.Values.Add(new IdentifierNode(tk.Value));
            else if (t == TokenType.Literal)
                xsn.Values.Add(new LiteralNode(tk.Value));
            else if (t == TokenType.Number)
                xsn.Values.Add(new NumberNode(tk.Value));
            else if (t == TokenType.BoolLiteral)
            {
                if (!bool.TryParse(tk.Value, out bool val))
                    throw new Exception($"{tk.Value} is not a valid bool literal");

                xsn.Values.Add(new BoolLiteralNode(val));
            }
            else if (t == TokenType.Not)
                xsn.Values.Add(new NotNode());
            else if (t == TokenType.And)
                xsn.Values.Add(new AndNode());
            else if (t == TokenType.Or)
                xsn.Values.Add(new OrNode());
            else if (t == TokenType.Xor)
                xsn.Values.Add(new XorNode());
            else
                throw new Exception($"Unexpected token: {t}");
        }

        return new WhileNode(xsn, body);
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