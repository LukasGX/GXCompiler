using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Security;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private List<Token> GetAssignValue()
    {
        List<Token> assignValue = [];

        while (Current.TokenType != TokenType.Semicolon && Current.TokenType != TokenType.EOF)
        {
            assignValue.Add(Expect(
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
                TokenType.Xor,
                TokenType.Plus,
                TokenType.Minus,
                TokenType.Multiply,
                TokenType.Divide,
                TokenType.Power,
                TokenType.LeftParen,
                TokenType.RightParen
            ));
        }

        if (assignValue.Count == 0)
            throw new Exception("Assign value cannot be empty");

        return assignValue;
    }

    private StatementNode ParseIdentifierStmnt()
    {
        Token vtk = Advance();

        IdentifierNode ifn = new(vtk.Value);

        if (Current.TokenType == TokenType.Plus)
        {
            Expect(TokenType.Plus);
            Expect(TokenType.Plus);
            Expect(TokenType.Semicolon);

            return new IncrementNode(new IdentifierNode(vtk.Value));
        }
        else if (Current.TokenType == TokenType.Minus)
        {
            Expect(TokenType.Minus);
            Expect(TokenType.Minus);
            Expect(TokenType.Semicolon);

            return new DecrementNode(new IdentifierNode(vtk.Value));
        }
        else if (Current.TokenType == TokenType.Assign)
        {
            Expect(TokenType.Assign);
            List<Token> tks = GetAssignValue();
            Expect(TokenType.Semicolon);

            if (tks.Count == 1 &&
                tks[0].TokenType == TokenType.Literal
            )
                return new AssignNode(ifn, new LiteralNode(tks[0].Value));
            else if (tks.Count == 1 &&
                    tks[0].TokenType == TokenType.Number
            )
                return new AssignNode(ifn, new NumberNode(tks[0].Value));
            else if (tks.Count == 1 &&
                    tks[0].TokenType == TokenType.BoolLiteral
            )
            {
                if (!bool.TryParse(tks[0].Value, out bool val))
                    throw new Exception($"{tks[0].Value} is not a valid bool literal.");

                return new AssignNode(ifn, new BoolLiteralNode(val));
            }
            else if (tks.Count == 1 &&
                    tks[0].TokenType == TokenType.Identifier
            )
                return new AssignNode(ifn, new IdentifierNode(tks[0].Value));
            else
            {
                ExpressionSequenceNode xsn = new();

                foreach (Token tk in tks)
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
                            throw new Exception($"{tk.Value} is not a valid bool literal.");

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
                    else if (t == TokenType.Plus)
                        xsn.Values.Add(new PlusNode());
                    else if (t == TokenType.Minus)
                        xsn.Values.Add(new MinusNode());
                    else if (t == TokenType.Multiply)
                        xsn.Values.Add(new MultiplyNode());
                    else if (t == TokenType.Divide)
                        xsn.Values.Add(new DivideNode());
                    else if (t == TokenType.Power)
                        xsn.Values.Add(new PowerNode());
                    else if (t == TokenType.LeftParen)
                        xsn.Values.Add(new LeftParenNode());
                    else if (t == TokenType.RightParen)
                        xsn.Values.Add(new RightParenNode());
                    else
                        throw new Exception($"Unexpected token: {t}");
                }

                return new AssignNode(ifn, xsn);
            }
        }
        else if (Current.TokenType == TokenType.PlusAssign)
        {
            Expect(TokenType.PlusAssign);
            Token tk = Expect(TokenType.Number);
            Expect(TokenType.Semicolon);

            return new PlusAssignNode(ifn, new NumberNode(tk.Value));
        }
        else if (Current.TokenType == TokenType.MinusAssign)
        {
            Expect(TokenType.MinusAssign);
            Token tk = Expect(TokenType.Number);
            Expect(TokenType.Semicolon);

            return new MinusAssignNode(ifn, new NumberNode(tk.Value));
        }
        else if (Current.TokenType == TokenType.MultiplyAssign)
        {
            Expect(TokenType.MultiplyAssign);
            Token tk = Expect(TokenType.Number);
            Expect(TokenType.Semicolon);

            return new MultiplyAssignNode(ifn, new NumberNode(tk.Value));
        }
        else if (Current.TokenType == TokenType.DivideAssign)
        {
            Expect(TokenType.DivideAssign);
            Token tk = Expect(TokenType.Number);
            Expect(TokenType.Semicolon);

            return new DivideAssignNode(ifn, new NumberNode(tk.Value));
        }
        else if (Current.TokenType == TokenType.PowerAssign)
        {
            Expect(TokenType.PowerAssign);
            Token tk = Expect(TokenType.Number);
            Expect(TokenType.Semicolon);

            return new PowerAssignNode(ifn, new NumberNode(tk.Value));
        }
        else
            throw new Exception($"Unexpected token: {Current.TokenType}");
    }
}