using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Security;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private List<ExpressionNode> GetAssignValue()
    {
        return CollectExpression(
            TokenType.Semicolon,
            "Assign value cannot be empty",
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
        );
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
            List<ExpressionNode> nodes = GetAssignValue();
            Expect(TokenType.Semicolon);

            return new AssignNode(ifn, Collapse(
                nodes,
                null,
                typeof(LiteralNode),
                typeof(NumberNode),
                typeof(BoolLiteralNode),
                typeof(IdentifierNode)
            ));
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