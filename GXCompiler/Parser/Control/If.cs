using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Security;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private List<Token> GetCondition()
    {
        List<Token> conditionTokens = [];

        while (Current.TokenType != TokenType.RightParen && Current.TokenType != TokenType.EOF)
        {
            conditionTokens.Add(Expect(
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
            ));
        }

        if (conditionTokens.Count == 0)
            throw new Exception("Condition cannot be empty");

        return conditionTokens;
    }

    private IfNode ParseIfStmnt()
    {
        Advance();

        Expect(TokenType.LeftParen);

        List<Token> conditionTokens = GetCondition();

        Expect(TokenType.RightParen);
        Expect(TokenType.LeftBrace);

        BlockNode body = ParseBlock();
        Expect(TokenType.RightBrace);

        if (conditionTokens.Count == 1 &&
            conditionTokens[0].TokenType == TokenType.BoolLiteral)
        {
            if (!bool.TryParse(conditionTokens[0].Value, out bool val))
                throw new Exception($"{conditionTokens[0].Value} is not a valid bool literal");

            return new IfNode(
                new BoolLiteralNode(val),
                body
            );
        }
        else if (conditionTokens.Count == 1 &&
                 conditionTokens[0].TokenType == TokenType.Identifier)
        {
            return new IfNode(
                new IdentifierNode(conditionTokens[0].Value),
                body
            );
        }
        else if (conditionTokens.Count > 1)
        {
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

            return new IfNode(xsn, body);
        }
        else
            throw new Exception("Broken condition");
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