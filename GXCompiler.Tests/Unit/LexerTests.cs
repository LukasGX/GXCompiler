using GXCompiler.GXLexer;

namespace GXCompiler.Tests.Unit;

public class LexerTests
{
    private static Token Single(string source)
    {
        List<Token> tokens = Gx.Lex(source);
        Assert.Equal(2, tokens.Count);
        Assert.Equal(TokenType.EOF, tokens[1].TokenType);
        return tokens[0];
    }

    private static TokenType[] Types(string source) =>
        [.. Gx.Lex(source).Select(t => t.TokenType)];

    [Theory]
    [InlineData("")]
    [InlineData(" \t\r\n ")]
    public void Blank_source_yields_only_EOF(string source)
    {
        Assert.Equal([TokenType.EOF], Types(source));
    }

    [Theory]
    [InlineData("out", TokenType.Out)]
    [InlineData("shout", TokenType.Shout)]
    [InlineData("exit", TokenType.Exit)]
    [InlineData("str", TokenType.Str)]
    [InlineData("int", TokenType.Int)]
    [InlineData("dec", TokenType.Dec)]
    [InlineData("bool", TokenType.Bool)]
    [InlineData("true", TokenType.BoolLiteral)]
    [InlineData("false", TokenType.BoolLiteral)]
    [InlineData("if", TokenType.If)]
    [InlineData("else", TokenType.Else)]
    [InlineData("switch", TokenType.Switch)]
    [InlineData("case", TokenType.Case)]
    [InlineData("default", TokenType.Default)]
    [InlineData("repeat", TokenType.Repeat)]
    [InlineData("iterate", TokenType.Iterate)]
    [InlineData("while", TokenType.While)]
    [InlineData("continue", TokenType.Continue)]
    [InlineData("break", TokenType.Break)]
    [InlineData("entrypoint", TokenType.Entrypoint)]
    [InlineData("ns", TokenType.Ns)]
    [InlineData("xor", TokenType.Xor)]
    public void Keywords(string source, TokenType expected)
    {
        Token token = Single(source);
        Assert.Equal(expected, token.TokenType);
        Assert.Equal(source, token.Value);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("a1_b")]
    [InlineData("output")]
    [InlineData("Int")]
    public void Identifiers(string source)
    {
        Token token = Single(source);
        Assert.Equal(TokenType.Identifier, token.TokenType);
        Assert.Equal(source, token.Value);
    }

    [Theory]
    [InlineData("+", TokenType.Plus)]
    [InlineData("-", TokenType.Minus)]
    [InlineData("*", TokenType.Multiply)]
    [InlineData("^", TokenType.Power)]
    [InlineData("==", TokenType.Equal)]
    [InlineData("===", TokenType.StrictEqual)]
    [InlineData("!=", TokenType.NotEqual)]
    [InlineData("<", TokenType.Lower)]
    [InlineData("<=", TokenType.LowerOrEqual)]
    [InlineData(">", TokenType.Greater)]
    [InlineData(">=", TokenType.GreaterOrEqual)]
    [InlineData("!", TokenType.Not)]
    [InlineData("=", TokenType.Assign)]
    [InlineData("+=", TokenType.PlusAssign)]
    [InlineData("-=", TokenType.MinusAssign)]
    [InlineData("*=", TokenType.MultiplyAssign)]
    [InlineData("/=", TokenType.DivideAssign)]
    [InlineData("^=", TokenType.PowerAssign)]
    [InlineData("&&", TokenType.And)]
    [InlineData("||", TokenType.Or)]
    [InlineData("|", TokenType.Pipe)]
    [InlineData(";", TokenType.Semicolon)]
    [InlineData(",", TokenType.Comma)]
    [InlineData(".", TokenType.Dot)]
    [InlineData(":", TokenType.Colon)]
    [InlineData("#", TokenType.Hashtag)]
    [InlineData("(", TokenType.LeftParen)]
    [InlineData(")", TokenType.RightParen)]
    [InlineData("{", TokenType.LeftBrace)]
    [InlineData("}", TokenType.RightBrace)]
    [InlineData("[", TokenType.LeftBracket)]
    [InlineData("]", TokenType.RightBracket)]
    public void Symbols(string source, TokenType expected)
    {
        Token token = Single(source);
        Assert.Equal(expected, token.TokenType);
        Assert.Equal(source, token.Value);
    }

    [Fact]
    public void Division_operator()
    {
        Assert.Equal(TokenType.Divide, Single("/").TokenType);
    }

    [Fact]
    public void Pipe_without_surrounding_spaces()
    {
        Assert.Equal(
            [TokenType.Identifier, TokenType.Pipe, TokenType.Identifier, TokenType.EOF],
            Types("a|b"));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("42")]
    [InlineData("3.14")]
    [InlineData("-7")]
    [InlineData("-1.5")]
    public void Numbers(string source)
    {
        Token token = Single(source);
        Assert.Equal(TokenType.Number, token.TokenType);
        Assert.Equal(source, token.Value);
    }

    [Theory]
    [InlineData("a -1")]
    [InlineData("2-1")]
    [InlineData(")-1")]
    [InlineData("]-1")]
    public void Minus_after_an_operand_is_an_operator(string source)
    {
        Assert.Equal([TokenType.Minus, TokenType.Number, TokenType.EOF], Types(source)[1..]);
    }

    [Fact]
    public void Minus_after_an_operator_belongs_to_the_number()
    {
        List<Token> tokens = Gx.Lex("a = -1");
        Assert.Equal("-1", tokens[2].Value);
    }

    [Theory]
    [InlineData("\"\"", "")]
    [InlineData("\"hello world\"", "hello world")]
    [InlineData("\"// no comment\"", "// no comment")]
    [InlineData("\"a\\\"b\"", "a\\\"b")]
    [InlineData("\"a\\\\\"", "a\\\\")]
    [InlineData("\"\\n\\t\"", "\\n\\t")]
    public void String_literals_keep_their_raw_text(string source, string expected)
    {
        Token token = Single(source);
        Assert.Equal(TokenType.Literal, token.TokenType);
        Assert.Equal(expected, token.Value);
    }

    [Theory]
    [InlineData("// note\nout")]
    [InlineData("/// first\nsecond /// out")]
    public void Comments_end_where_they_should(string source)
    {
        Assert.Equal([TokenType.Comment, TokenType.Out, TokenType.EOF], Types(source));
    }

    [Fact]
    public void Tokens_know_their_position()
    {
        List<Token> tokens = Gx.Lex("int x;\n  out x;");

        Assert.Equal(
            [(1, 1), (1, 5), (1, 6), (2, 3), (2, 7), (2, 8), (2, 9)],
            tokens.Select(t => (t.Line, t.Column)));
    }

    [Theory]
    [InlineData("/// a\nb /// out", 2, 7)]
    [InlineData("/// a /// out", 1, 11)]
    [InlineData("// a\r\nout", 2, 1)]
    [InlineData("\"a\nb\" out", 2, 4)]
    [InlineData("\tout", 1, 2)]
    [InlineData("-12 out", 1, 5)]
    public void Position_after_other_tokens(string source, int line, int column)
    {
        Token token = Gx.Lex(source).Single(t => t.TokenType == TokenType.Out);
        Assert.Equal(new Position(line, column), token.Position);
    }

    [Theory]
    [InlineData("@", "Unknown character: @")]
    [InlineData("&", "Unknown character: &")]
    [InlineData("1.2.3", "Unknown character .")]
    [InlineData("\"open", "Unterminated string literal")]
    [InlineData("\"a\\q\"", "Unknown escape sequence: \\q")]
    [InlineData("/// open", "Unterminated multi-line comment")]
    public void Invalid_source_is_rejected(string source, string message)
    {
        Assert.Equal(message, Assert.Throws<LexerException>(() => Gx.Lex(source)).Message);
    }
}
