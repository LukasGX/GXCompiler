using System.Diagnostics;
using System.Net.Mime;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace GXCompiler.GXLexer;

public class Lexer()
{
    readonly Dictionary<string, TokenType> Keywords = new()
    {
        ["out"] = TokenType.Out,
        ["shout"] = TokenType.Shout,
        ["exit"] = TokenType.Exit,
        ["str"] = TokenType.Str,
        ["int"] = TokenType.Int,
        ["dec"] = TokenType.Dec,
        ["bool"] = TokenType.Bool,
        ["const"] = TokenType.Const,
        ["rex"] = TokenType.Rex,
        ["true"] = TokenType.BoolLiteral,
        ["false"] = TokenType.BoolLiteral,
        ["if"] = TokenType.If,
        ["else"] = TokenType.Else,
        ["switch"] = TokenType.Switch,
        ["repeat"] = TokenType.Repeat,
        ["iterate"] = TokenType.Iterate,
        ["while"] = TokenType.While,
        ["class"] = TokenType.Class,
        ["init"] = TokenType.Init,
        ["entrypoint"] = TokenType.Entrypoint,
        ["method"] = TokenType.Method,
        ["private"] = TokenType.Private,
        ["return"] = TokenType.Return,
        ["inst"] = TokenType.Inst,
        ["case"] = TokenType.Case,
        ["new"] = TokenType.New,
        ["using"] = TokenType.Using,
        ["try"] = TokenType.Try,
        ["treat"] = TokenType.Treat,
        ["afterwards"] = TokenType.Afterwards,
        ["ns"] = TokenType.Ns,
        ["default"] = TokenType.Default,
        ["continue"] = TokenType.Continue,
        ["break"] = TokenType.Break,
        ["xor"] = TokenType.Xor
    };

    /// <summary>The errors of the last source code. The tokens around them are still usable.</summary>
    public List<SourceError> Errors { get; } = [];

    public List<Token> Lex(string source)
    {
        // One missing quote makes every later quote open instead of close, or the other way round, so it is
        // noticed at the end of the file. The first string that runs over a line break is probably the unclosed one.
        return Lex(source, null, out int unclosedString) ?? Lex(source, unclosedString, out _)!;
    }

    /// <summary>
    /// Returns null if a string is not closed and it is not known yet which one.
    /// A string that is known to be unclosed ends at the end of its line.
    /// </summary>
    private List<Token>? Lex(string source, int? knownUnclosed, out int unclosedString)
    {
        Errors.Clear();
        unclosedString = -1;

        List<Token> tokens = [];
        List<int> brokenTokens = [];

        int line = 1;
        int column = 1;
        int reached = 0;

        // Moves line and column forward to an index of the source.
        Position MoveTo(int index)
        {
            for (; reached < index; reached++)
            {
                if (source[reached] == '\n')
                {
                    line++;
                    column = 1;
                }
                else
                    column++;
            }

            return new Position(line, column);
        }

        int i = 0;

        while (i < source.Length)
        {
            Position start = MoveTo(i);

            // Only the first round after a token starts directly behind it.
            if (tokens.Count > 0)
                tokens[^1].End ??= start;

            char c = source[i];

            void SkipUnknown()
            {
                int length = char.IsSurrogatePair(source, i) ? 2 : 1;
                Report($"Unknown character: {source.Substring(i, length)}", new Range(start, length));
                brokenTokens.Add(tokens.Count);
                i += length;
            }

            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            if (char.IsDigit(c))
            {
                string number = ReadNumber(source, ref i, start);

                tokens.Add(new Token(
                    TokenType.Number,
                    number,
                    line,
                    column
                ));
                continue;
            }

            if (char.IsLetter(c))
            {
                string value = "";

                while (i < source.Length && (char.IsLetter(source[i]) || char.IsDigit(source[i]) || source[i] == '_'))
                {
                    value += source[i];
                    i++;
                }

                if (Keywords.TryGetValue(value, out TokenType type))
                    tokens.Add(new Token(
                        type,
                        value,
                        line,
                        column
                    ));
                else
                    tokens.Add(new Token(
                        TokenType.Identifier,
                        value,
                        line,
                        column
                    ));
                continue;
            }

            if (c == '"')
            {
                int open = i;
                bool closed = ReadString(source, ref i, open == knownUnclosed, out string value, out List<int> unknownEscapes);

                if (unclosedString < 0 && (!closed || value.Contains('\n')))
                    unclosedString = open;

                if (!closed && knownUnclosed is null)
                    return null;

                if (!closed && open != knownUnclosed)
                {
                    i = open;
                    ReadString(source, ref i, true, out value, out unknownEscapes);
                }

                foreach (int escape in unknownEscapes)
                    Report($"Unknown escape sequence: {source.Substring(escape, 2)}", new Range(MoveTo(escape), 2));

                if (!closed)
                {
                    Report("Unterminated string literal", new Range(start, 1));
                    brokenTokens.Add(tokens.Count);
                }

                tokens.Add(new Token(
                    TokenType.Literal,
                    value,
                    start.Line,
                    start.Column
                ));
                continue;
            }

            if (c == '/')
            {
                string value = "";

                if (i < source.Length - 1 && source[i+1] == '=')
                {
                    tokens.Add(new Token(
                        TokenType.DivideAssign,
                        "/=",
                        line,
                        column
                    ));
                    i += 2;
                    continue;
                }
                else if (i < source.Length - 1 && source[i+1] == '/')
                {
                    i++;

                    if (i < source.Length - 1 && source[i+1] == '/')
                    {
                        i++;

                        int slashes = 0;
                        bool closed = false;

                        while (i < source.Length)
                        {
                            if (source[i] == '/') slashes++;
                            else slashes = 0;

                            if (slashes >= 3)
                            {
                                closed = true;
                                i++;
                                break;
                            }

                            value += source[i];
                            i++;
                        }

                        if (closed)
                            value = value[..^2];
                        else
                        {
                            Report("Unterminated multi-line comment", new Range(start, 3));

                            // The rest of the file is missing, so everything the end lacks is a follow-on error.
                            brokenTokens.Add(tokens.Count);
                            brokenTokens.Add(tokens.Count + 1);
                        }

                        tokens.Add(new Token(
                            TokenType.Comment,
                            value,
                            line,
                            column
                        ));
                        continue;
                    }
                    else
                    {
                        while (i < source.Length && source[i] != '\n')
                        {
                            value += source[i];
                            i++;
                        }

                        tokens.Add(new Token(
                            TokenType.Comment,
                            value,
                            line,
                            column
                        ));
                        continue;
                    }
                }
                else
                {
                    tokens.Add(new Token(
                        TokenType.Divide,
                        "/",
                        line,
                        column
                    ));
                    i++;
                    continue;
                }
            }

            // Negative number literal: '-' directly followed by a digit,
            // where the previous token cannot end an operand (otherwise it is a binary minus).
            if (c == '-' &&
                i < source.Length - 1 && char.IsDigit(source[i + 1]) &&
                (tokens.Count == 0 || !EndsOperand(tokens[^1].TokenType)))
            {
                i++;
                string number = "-" + ReadNumber(source, ref i, MoveTo(i));

                tokens.Add(new Token(
                    TokenType.Number,
                    number,
                    start.Line,
                    start.Column
                ));
                continue;
            }

            if (c == '+' || c == '-' || c == '*' || c == '^' || c == '<' || c == '>')
            {
                if (i < source.Length - 1 && source[i+1] == '=')
                {
                    if (c == '+')
                        tokens.Add(new Token(
                            TokenType.PlusAssign,
                            "+=",
                            line,
                            column
                        ));
                    else if (c == '-')
                        tokens.Add(new Token(
                            TokenType.MinusAssign,
                            "-=",
                            line,
                            column
                        ));
                    else if (c == '*')
                        tokens.Add(new Token(
                            TokenType.MultiplyAssign,
                            "*=",
                            line,
                            column
                        ));
                    else if (c == '^')
                        tokens.Add(new Token(
                            TokenType.PowerAssign,
                            "^=",
                            line,
                            column
                        ));
                    else if (c == '<')
                        tokens.Add(new Token(
                            TokenType.LowerOrEqual,
                            "<=",
                            line,
                            column
                        ));
                    else if (c == '>')
                        tokens.Add(new Token(
                            TokenType.GreaterOrEqual,
                            ">=",
                            line,
                            column
                        ));
                    i += 2;
                    continue;
                }
                else
                {
                    if (c == '+')
                        tokens.Add(new Token(
                            TokenType.Plus,
                            "+",
                            line,
                            column
                        ));
                    else if (c == '-')
                        tokens.Add(new Token(
                            TokenType.Minus,
                            "-",
                            line,
                            column
                        ));
                    else if (c == '*')
                        tokens.Add(new Token(
                            TokenType.Multiply,
                            "*",
                            line,
                            column
                        ));
                    else if (c == '^')
                        tokens.Add(new Token(
                            TokenType.Power,
                            "^",
                            line,
                            column
                        ));
                    else if (c == '<')
                        tokens.Add(new Token(
                            TokenType.Lower,
                            "<",
                            line,
                            column
                        ));
                    else if (c == '>')
                        tokens.Add(new Token(
                            TokenType.Greater,
                            ">",
                            line,
                            column
                        ));
                    i++;
                    continue;
                }
            }

            if (c == '=')
            {
                if (i < source.Length - 2 && source[i+1] == '=' && source[i+2] == '=')
                {
                    tokens.Add(new Token(
                        TokenType.StrictEqual,
                        "===",
                        line,
                        column
                    ));
                    i += 3;
                    continue;
                }
                else if (i < source.Length - 1 && source[i+1] == '=')
                {
                    tokens.Add(new Token(
                        TokenType.Equal,
                        "==",
                        line,
                        column
                    ));
                    i += 2;
                    continue;
                }
                else
                {
                    tokens.Add(new Token(
                        TokenType.Assign,
                        "=",
                        line,
                        column
                    ));
                    i++;
                    continue;
                }
            }

            if (c == '!')
            {
                if (i < source.Length - 1 && source[i+1] == '=')
                {
                    tokens.Add(new Token(
                        TokenType.NotEqual,
                        "!=",
                        line,
                        column
                    ));
                    i += 2;
                    continue;
                }
                else
                {
                    tokens.Add(new Token(
                        TokenType.Not,
                        "!",
                        line,
                        column
                    ));
                    i++;
                    continue;
                }
            }

            if (c == '&')
            {
                if (i < source.Length - 1 && source[i+1] == '&')
                {
                    tokens.Add(new Token(
                        TokenType.And,
                        "&&",
                        line,
                        column
                    ));
                    i += 2;
                    continue;
                }
                else
                {
                    SkipUnknown();
                    continue;
                }
            }

            if (c == '|')
            {
                if (i < source.Length - 1 && source[i+1] == '|')
                {
                    tokens.Add(new Token(
                        TokenType.Or,
                        "||",
                        line,
                        column
                    ));
                    i += 2;
                    continue;
                }
                else
                {
                    tokens.Add(new Token(
                        TokenType.Pipe,
                        "|",
                        line,
                        column
                    ));
                    i++;
                    continue;
                }
            }

            switch (c)
            {
                case ';':
                    tokens.Add(new Token(
                        TokenType.Semicolon,
                        ";",
                        line,
                        column
                    ));
                    i++;
                    break;

                case ',':
                    tokens.Add(new Token(
                        TokenType.Comma,
                        ",",
                        line,
                        column
                    ));
                    i++;
                    break;

                case '.':
                    tokens.Add(new Token(
                        TokenType.Dot,
                        ".",
                        line,
                        column
                    ));
                    i++;
                    break;

                case ':':
                    tokens.Add(new Token(
                        TokenType.Colon,
                        ":",
                        line,
                        column
                    ));
                    i++;
                    break;

                case '#':
                    tokens.Add(new Token(
                        TokenType.Hashtag,
                        "#",
                        line,
                        column
                    ));
                    i++;
                    break;

                case '(':
                    tokens.Add(new Token(
                        TokenType.LeftParen,
                        "(",
                        line,
                        column
                    ));
                    i++;
                    break;

                case ')':
                    tokens.Add(new Token(
                        TokenType.RightParen,
                        ")",
                        line,
                        column
                    ));
                    i++;
                    break;

                case '{':
                    tokens.Add(new Token(
                        TokenType.LeftBrace,
                        "{",
                        line,
                        column
                    ));
                    i++;
                    break;

                case '}':
                    tokens.Add(new Token(
                        TokenType.RightBrace,
                        "}",
                        line,
                        column
                    ));
                    i++;
                    break;

                case '[':
                    tokens.Add(new Token(
                        TokenType.LeftBracket,
                        "[",
                        line,
                        column
                    ));
                    i++;
                    break;

                case ']':
                    tokens.Add(new Token(
                        TokenType.RightBracket,
                        "]",
                        line,
                        column
                    ));
                    i++;
                    break;

                default:
                    SkipUnknown();
                    break;
            }
        }

        Position end = MoveTo(source.Length);

        if (tokens.Count > 0)
            tokens[^1].End ??= end;

        tokens.Add(new Token(
            TokenType.EOF,
            "",
            line,
            column
        ));

        foreach (int broken in brokenTokens)
            tokens[broken].IsBroken = true;

        return tokens;
    }

    private void Report(string message, Range range)
    {
        Errors.Add(new SourceError(message, range));
    }

    /// <summary>Reads a string and returns whether it is closed.</summary>
    private static bool ReadString(
        string source, ref int i, bool endsAtLine, out string value, out List<int> unknownEscapes)
    {
        int start = ++i;
        int backslashCount = 0;
        bool closed = false;
        unknownEscapes = [];

        for (; i < source.Length; i++)
        {
            char current = source[i];

            if (current == '"' && backslashCount % 2 == 0)
            {
                closed = true;
                break;
            }

            if (endsAtLine && current is ('\r' or '\n'))
                break;

            if (backslashCount % 2 == 1 && current is not ('"' or '\\' or 'n' or 't'))
                unknownEscapes.Add(i - 1);

            backslashCount = current == '\\' ? backslashCount + 1 : 0;
        }

        value = source[start..i];

        if (closed)
            i++;

        return closed;
    }

    /// <summary>Everything from a second dot on is reported and left out.</summary>
    private string ReadNumber(string source, ref int i, Position start)
    {
        string number = "";

        int dots = 0;

        while (i < source.Length && (char.IsDigit(source[i]) || source[i] == '.'))
        {
            if (source[i] == '.' && ++dots == 2)
                Report("Unknown character .", new Range(start with { Column = start.Column + number.Length }, 1));

            if (dots < 2)
                number += source[i];

            i++;
        }

        return number;
    }

    private static bool EndsOperand(TokenType type)
    {
        return type is TokenType.Number
            or TokenType.Identifier
            or TokenType.RightParen
            or TokenType.RightBracket
            or TokenType.BoolLiteral
            or TokenType.Literal;
    }
}