using System.ComponentModel.Design;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser(List<Token> tks)
{
    private readonly List<Token> tokens = tks;
    private int position = 0;

    private Token Current => tokens[position];

    private Token Advance()
    {
        Token token = Current;
        position++;
        return token;
    }

    /// <summary>
    /// Where something is missing: an empty range directly after the previous token, ignoring comments.
    /// </summary>
    private Range MissingRange
    {
        get
        {
            for (int i = position - 1; i >= 0; i--)
                if (tokens[i].TokenType != TokenType.Comment && tokens[i].End is Position end)
                    return new Range(end, end);

            return Current.Range;
        }
    }

    private static Range? Join(Range? first, Range? last)
    {
        return first is Range f && last is Range l ? new Range(f.Start, l.End) : null;
    }

    private static IdentifierNode ToIdentifier(Token token)
    {
        return new IdentifierNode(token.Value) { Range = token.Range };
    }

    private Token Expect(TokenType type)
    {
        if (Current.TokenType != type)
            throw new ParserException($"Expected {type}, got {Current.TokenType}", MissingRange);

        return Advance();
    }

    private Token Expect(TokenType firstType, params TokenType[] otherTypes)
    {
        if (Current.TokenType != firstType && !otherTypes.Contains(Current.TokenType))
            throw new ParserException($"Expected {firstType} or {string.Join(" or ", otherTypes)}, got {Current.TokenType}", MissingRange);

        return Advance();
    }

    public ProgramNode Parse()
    {
        ProgramNode program = new();

        while (Current.TokenType != TokenType.EOF)
        {
            switch (Current.TokenType)
            {
                case TokenType.Comment:
                    Advance();
                    break;

                case TokenType.Entrypoint:
                    program.Entrypoint = ParseEntrypoint();
                    break;

                // case TokenType.Class:
                //     program.Classes.Add(ParseClass());
                //     break;

                case TokenType.Hashtag:
                    program.Directives.Add(ParseDirective());
                    break;

                default:
                    throw new ParserException(
                        $"Unexpected Token: {Current.TokenType}",
                        Current.Range
                    );
            }
        }

        return program;
    }

    private EntrypointNode ParseEntrypoint()
    {
        Token keyword = Expect(TokenType.Entrypoint);
        Expect(TokenType.LeftParen);
        Expect(TokenType.RightParen);
        Expect(TokenType.LeftBrace);

        BlockNode body = ParseBlock();

        Token close = Expect(TokenType.RightBrace);

        return new EntrypointNode(body) { Range = keyword.Range, FullRange = Join(keyword.Range, close.Range) };
    }

    private BlockNode ParseBlock()
    {
        BlockNode block = new() { Range = Current.Range };

        while (Current.TokenType != TokenType.RightBrace &&
               Current.TokenType != TokenType.EOF)
        {
            StatementNode statement = ParseStatement();

            if (statement is CommentNode)
                continue;
            else
                block.Statements.Add(statement);
        }

        return block;
    }

    private StatementNode ParseStatement()
    {
        Range start = Current.Range;
        StatementNode statement = ParseStatementContent();
        statement.Range = start;
        return statement;
    }

    private StatementNode ParseStatementContent()
    {
        TokenType t = Current.TokenType;

        if (t == TokenType.Comment)
        {
            Advance();
            return new CommentNode();
        }
        else if (t == TokenType.Out)
            return ParseOutStmnt();
        else if (t == TokenType.Shout)
            return ParseShoutStmnt();
        else if (t == TokenType.Exit)
            return ParseExitStmnt();
        else if (t is TokenType.Str or TokenType.Int or TokenType.Dec or TokenType.Bool)
            return ParseDeclaration();
        else if (t == TokenType.Identifier)
            return ParseIdentifierStmnt();
        else if (t == TokenType.If)
            return ParseIfStmnt();
        else if (t == TokenType.Else)
            return ParseElseStmnt();
        else if (t == TokenType.Switch)
            return ParseSwitchStmnt();
        else if (t == TokenType.Case)
            return ParseCaseStmnt();
        else if (t == TokenType.Default)
            return ParseDefaultStmnt();
        else if (t == TokenType.Repeat)
            return ParseRepeatStmnt();
        else if (t == TokenType.Iterate)
            return ParseIterateStmnt();
        else if (t == TokenType.While)
            return ParseWhileStmnt();
        else if (t == TokenType.Continue)
            return ParseContinueStmnt();
        else if (t == TokenType.Break)
            return ParseBreakStmnt();

        throw new ParserException($"Unexpected token: {Current.TokenType}", Current.Range);
    }
}
