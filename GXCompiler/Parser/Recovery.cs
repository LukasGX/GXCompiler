using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

/// <summary>What can be written at the end of the source code. Only used to complete code while it is typed.</summary>
public enum Place
{
    /// <summary>Nothing that could be suggested, such as a new name or a certain symbol.</summary>
    Other,
    OutsideOfEntrypoint,
    DirectiveType,
    Statement,
    AfterElse,
    ConstantType,
    ConversionType,
    Expression,
    AfterValue,
    ArrayName,
    SwitchVariable,
    CaseValue
}

/// <summary>
/// Continues after syntax errors, so that the rest of the source code can still be understood.
/// Every statement reports at most one error. The statements in its body have their own.
/// </summary>
public partial class Parser
{
    /// <summary>The current statement has an error already, so any further one is probably a follow-on error.</summary>
    private bool hasError = false;

    private bool hasErrorAtEnd = false;

    /// <summary>How many more closing than opening braces there are.</summary>
    private int missingOpeningBraces =
        tks.Count(t => t.TokenType == TokenType.RightBrace) - tks.Count(t => t.TokenType == TokenType.LeftBrace);

    public List<SourceError> Errors { get; } = [];

    /// <summary>The place that the parser had reached when the source code ended.</summary>
    public Place? PlaceAtEnd { get; private set; }

    private void Note(Place place)
    {
        if (Current.TokenType == TokenType.EOF)
            PlaceAtEnd ??= place;
    }

    private void Report(string message, Range range)
    {
        Note(Place.Other);

        if (!hasError && !hasErrorAtEnd && !Current.IsBroken)
        {
            Errors.Add(new SourceError(message, range));
            hasErrorAtEnd = Current.TokenType == TokenType.EOF;
        }

        hasError = true;
    }

    /// <summary>Stands for a token that is missing, so that the parser can continue as if it were there.</summary>
    private Token MissingToken(TokenType type)
    {
        Range range = MissingRange;
        return new Token(type, "", range.Start.Line, range.Start.Column) { End = range.End };
    }

    private UnreadableExpressionNode MissingExpression(string message, Range range)
    {
        Report(message, range);
        return new UnreadableExpressionNode(null) { Range = range };
    }

    /// <summary>If something else follows in the same line, only the beginning of the expression could be read.</summary>
    private bool IsCutOff()
    {
        return !IsFirstInLine() && !StartsStatement(Current.TokenType) && Current.TokenType is not (
            TokenType.Semicolon or TokenType.Comma or TokenType.Pipe or TokenType.Comment or TokenType.EOF
            or TokenType.RightParen or TokenType.RightBracket or TokenType.LeftBrace or TokenType.RightBrace);
    }

    private bool IsFirstInLine()
    {
        return position == 0 || Current.Line > (tokens[position - 1].End ?? tokens[position - 1].Position).Line;
    }

    /// <summary>Keywords that start a statement, wherever they are.</summary>
    private static bool StartsStatement(TokenType type)
    {
        return StartsDeclaration(type) || type is TokenType.Out or TokenType.Shout or TokenType.Exit
            or TokenType.If or TokenType.Else or TokenType.Switch or TokenType.Case or TokenType.Default
            or TokenType.Repeat or TokenType.Iterate or TokenType.While or TokenType.Continue or TokenType.Break;
    }

    private static bool StartsDeclaration(TokenType type)
    {
        return IsType(type) || type == TokenType.Const;
    }

    private static bool IsType(TokenType type)
    {
        return type is TokenType.Str or TokenType.Int or TokenType.Dec or TokenType.Bool;
    }

    /// <summary>
    /// Whether a token is the type in "value | type". A type in a new line with a name behind it
    /// rather starts a declaration, and the type after the pipe is missing.
    /// </summary>
    private bool IsConversionType(int index)
    {
        if (index == 0 || tokens[index - 1].TokenType != TokenType.Pipe || !IsType(tokens[index].TokenType))
            return false;

        bool isFirstInLine = tokens[index].Line > tokens[index - 1].Line;
        return !isFirstInLine || tokens[index + 1].TokenType is not (TokenType.Identifier or TokenType.LeftBracket);
    }

    /// <summary>Moves to the next token of one of these types, but only if it belongs to the same statement.</summary>
    private bool MoveTo(params TokenType[] types)
    {
        for (int i = position; i < tokens.Count; i++)
        {
            TokenType type = tokens[i].TokenType;

            if (types.Contains(type))
            {
                while (position < i)
                    Advance();

                return true;
            }

            if (StartsStatement(type) && !IsConversionType(i) || type is TokenType.Semicolon or TokenType.LeftBrace or TokenType.RightBrace
                or TokenType.Entrypoint or TokenType.Hashtag)
                return false;
        }

        return false;
    }

    /// <summary>Skips the rest of a statement that could not be read completely.</summary>
    private void SkipStatement(int start, bool isTopLevel = false)
    {
        // Such a statement was read up to its end, and only something inside of it is wrong.
        if (position > start && tokens[position - 1].TokenType is TokenType.Semicolon or TokenType.RightBrace)
            return;

        while (Current.TokenType is not (TokenType.LeftBrace or TokenType.RightBrace or TokenType.EOF))
        {
            if (position > start &&
                (StartsStatement(Current.TokenType) && !IsConversionType(position) ||
                    Current.TokenType == TokenType.Identifier && IsFirstInLine()))
                return;

            if (isTopLevel && Current.TokenType is TokenType.Entrypoint or TokenType.Hashtag)
                return;

            if (Advance().TokenType == TokenType.Semicolon)
                return;
        }

        Note(Place.Other);
    }

    /// <summary>Parses "{ statements }".</summary>
    private BlockNode ParseBody()
    {
        if (Current.TokenType != TokenType.LeftBrace)
        {
            Report($"Expected {TokenType.LeftBrace}, got {Current.TokenType}", MissingRange);

            if (!MoveTo(TokenType.LeftBrace))
            {
                // Without a closing brace left over, there is probably no body yet, or only a single statement.
                if (missingOpeningBraces <= 0)
                    return ParseBodyWithoutBraces();

                missingOpeningBraces--;
                return ParseBlockAndEnd();
            }
        }

        Advance();
        return ParseBlockAndEnd();
    }

    private BlockNode ParseBlockAndEnd()
    {
        BlockNode body = ParseBlock();
        body.IsOpen = Current.TokenType == TokenType.EOF;
        body.End = Expect(TokenType.RightBrace).Range.End;
        return body;
    }

    private BlockNode ParseBodyWithoutBraces()
    {
        BlockNode body = new() { Range = Current.Range };

        // A declaration rather belongs to the surrounding block.
        if (Current.TokenType == TokenType.Identifier ||
            StartsStatement(Current.TokenType) && !StartsDeclaration(Current.TokenType) &&
            Current.TokenType is not (TokenType.Else or TokenType.Case or TokenType.Default))
            ParseStatement(body.Statements);

        return body;
    }
}
