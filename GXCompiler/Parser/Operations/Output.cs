using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private OutNode ParseOutStmnt()
    {
        Advance();
        ExpressionNode value = ParseExpression();
        Expect(TokenType.Semicolon);

        return new OutNode { Value = value };
    }

    private ShoutNode ParseShoutStmnt()
    {
        Advance();
        ExpressionNode value = ParseExpression();
        Expect(TokenType.Semicolon);

        return new ShoutNode { Value = value };
    }
}
