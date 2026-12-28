using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Security;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    /// <summary>Parses the value after an assignment operator, up to and including the semicolon.</summary>
    private ExpressionNode ParseAssignValue()
    {
        ExpressionNode value = ParseExpression(TokenType.Semicolon, "Assign value cannot be empty");
        Expect(TokenType.Semicolon);
        return value;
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
            return new AssignNode(ifn, ParseAssignValue());
        }
        else if (Current.TokenType == TokenType.PlusAssign)
        {
            Expect(TokenType.PlusAssign);
            return new PlusAssignNode(ifn, ParseAssignValue());
        }
        else if (Current.TokenType == TokenType.MinusAssign)
        {
            Expect(TokenType.MinusAssign);
            return new MinusAssignNode(ifn, ParseAssignValue());
        }
        else if (Current.TokenType == TokenType.MultiplyAssign)
        {
            Expect(TokenType.MultiplyAssign);
            return new MultiplyAssignNode(ifn, ParseAssignValue());
        }
        else if (Current.TokenType == TokenType.DivideAssign)
        {
            Expect(TokenType.DivideAssign);
            return new DivideAssignNode(ifn, ParseAssignValue());
        }
        else if (Current.TokenType == TokenType.PowerAssign)
        {
            Expect(TokenType.PowerAssign);
            return new PowerAssignNode(ifn, ParseAssignValue());
        }
        else
            throw new ParserException($"Unexpected token: {Current.TokenType}");
    }
}