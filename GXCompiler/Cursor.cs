using GXCompiler.GXLexer;
using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler;

/// <summary>
/// What can be written at a cursor, and what is known there.
/// The block is null if nothing is known, such as inside of a text.
/// </summary>
public record Cursor(Place Place, OpenBlock? Block)
{
    /// <summary>
    /// Reads the source code up to the cursor, as if it ended there.
    /// A word that the cursor is in or directly behind is still being typed, so it is left out.
    /// </summary>
    public static Cursor Find(string source, Position cursor)
    {
        List<Token> tokens = [];

        foreach (Token token in new Lexer().Lex(source))
        {
            Position end = token.End ?? token.Position;

            if (token.TokenType == TokenType.EOF || !IsBefore(token.Position, cursor))
                break;

            if (!IsBefore(end, cursor))
            {
                bool isInside = IsBefore(cursor, end);

                if (token.TokenType == TokenType.Number || IsText(token) && (isInside || IsOpen(token)))
                    return new Cursor(Place.Other, null);

                if (char.IsLetter(token.Value.FirstOrDefault()) && !IsText(token))
                {
                    // A name cannot start directly behind a number.
                    if (tokens.LastOrDefault() is { TokenType: TokenType.Number } number && number.End == token.Position)
                        return new Cursor(Place.Other, null);

                    break;
                }

                if (isInside)
                    return new Cursor(Place.Other, null);
            }

            tokens.Add(token);
        }

        tokens.Add(new Token(TokenType.EOF, "", cursor.Line, cursor.Column));

        Parser parser = new(tokens);
        ProgramNode program = parser.Parse();
        Validator validator = new();
        Checker.Validate(validator, program);

        return new Cursor(parser.PlaceAtEnd ?? Place.Other, validator.OpenBlock);
    }

    private static bool IsText(Token token) => token.TokenType is TokenType.Literal or TokenType.Comment;

    /// <summary>Whether typing directly behind the token still belongs to it.</summary>
    private static bool IsOpen(Token token)
    {
        // A line comment starts with two slashes, and its value contains the second one.
        return token.IsBroken || token.TokenType == TokenType.Comment && IsLineComment(token);
    }

    private static bool IsLineComment(Token token)
    {
        return token.End is Position end && end.Line == token.Line && end.Column - token.Column == token.Value.Length + 1;
    }

    private static bool IsBefore(Position a, Position b)
    {
        return a.Line < b.Line || a.Line == b.Line && a.Column < b.Column;
    }
}
