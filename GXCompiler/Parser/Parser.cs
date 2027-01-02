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

        // The error in the token would cause follow-on errors in the rest of the statement.
        hasError |= token.IsBroken;

        if (token.TokenType != TokenType.EOF)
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

    /// <summary>If the token is missing, this is reported, and the parser continues as if it were there.</summary>
    private Token Expect(TokenType type)
    {
        if (Current.TokenType == type)
            return Advance();

        Report($"Expected {type}, got {Current.TokenType}", MissingRange);
        return MissingToken(type);
    }

    /// <summary>Never fails. Everything that is wrong is in <see cref="Errors"/>.</summary>
    public ProgramNode Parse()
    {
        ProgramNode program = new();
        bool hasReportedOutside = false;

        while (Current.TokenType != TokenType.EOF)
        {
            hasError = false;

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
                    if (ParseDirective() is DirectiveNode directive)
                        program.Directives.Add(directive);
                    break;

                case TokenType.Const:
                    ParseStatement(program.Statements, isTopLevel: true);
                    break;

                default:
                    // One closing brace too many would otherwise cause an error for everything after it.
                    if (!hasReportedOutside)
                        Report($"Unexpected Token: {Current.TokenType}", Current.Range);

                    hasReportedOutside = true;

                    while (Current.TokenType is not (TokenType.Entrypoint or TokenType.Hashtag or TokenType.Const or TokenType.EOF))
                        Advance();

                    Note(Place.Other);
                    break;
            }
        }

        Note(Place.OutsideOfEntrypoint);
        return program;
    }

    private EntrypointNode ParseEntrypoint()
    {
        Token keyword = Expect(TokenType.Entrypoint);
        Expect(TokenType.LeftParen);
        Expect(TokenType.RightParen);
        BlockNode body = ParseBody();

        return new EntrypointNode(body)
        {
            Range = keyword.Range,
            FullRange = new Range(keyword.Position, body.End ?? keyword.Range.End)
        };
    }

    private BlockNode ParseBlock()
    {
        BlockNode block = new() { Range = Current.Range };

        while (Current.TokenType != TokenType.RightBrace &&
               Current.TokenType != TokenType.EOF)
        {
            if (Current.TokenType == TokenType.Comment)
                Advance();
            else
                ParseStatement(block.Statements);
        }

        Note(Place.Statement);
        return block;
    }

    /// <summary>Always moves forward, also if the statement cannot be read.</summary>
    private void ParseStatement(List<StatementNode> statements, bool isTopLevel = false)
    {
        bool outerHasError = hasError;
        hasError = false;

        int start = position;
        Range range = Current.Range;
        StatementNode statement = ParseStatementContent();
        statement.Range = range;
        statements.Add(statement);

        if (hasError)
        {
            SkipStatement(start, isTopLevel);

            // The body of something unknown, such as a keyword with a typing error.
            if (Current.TokenType == TokenType.LeftBrace)
                statements.Add(new UnreadableNode(null, ParseBody()) { Range = range });
        }

        hasError = outerHasError;
    }

    private StatementNode ParseStatementContent()
    {
        TokenType t = Current.TokenType;

        if (t == TokenType.Out)
            return ParseOutStmnt();
        else if (t == TokenType.Shout)
            return ParseShoutStmnt();
        else if (t == TokenType.Exit)
            return ParseExitStmnt();
        else if (IsType(t))
            return ParseDeclaration();
        else if (t == TokenType.Const)
            return ParseConstant();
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

        Report($"Unexpected token: {Current.TokenType}", Current.Range);
        return new UnreadableNode(null, null);
    }
}
