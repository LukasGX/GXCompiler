using GXCompiler.GXLexer;
using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler.Tests.Unit;

/// <summary>In these tests, « and » surround each part where an error is expected. They are not part of the source.</summary>
public class ErrorRangeTests
{
    [Theory]
    [InlineData("out 1;\n «@»")]
    [InlineData("a «&» b")]
    [InlineData("out 1.2«.»3")]
    [InlineData("out -1.2«.»3")]
    [InlineData("out «\"»open\nout 1;")]
    [InlineData("out \"a«\\q»\"")]
    [InlineData("out \"a\nb«\\q»\"")]
    [InlineData("out 1; «///» open\n")]
    public void Lexer_errors(string marked)
    {
        AssertRanges(marked, source =>
            [Assert.Throws<LexerException>(() => Gx.Lex(source)).Range]);
    }

    [Theory]
    // Something is missing
    [InlineData("int a = 1«»\nint b = 2;")]
    [InlineData("int a = 1«» // note\nint b = 2;")]
    [InlineData("int a = 1«» /// long\nnote ///\nint b = 2;")]
    [InlineData("out \"a\nb\"«»\nout 1;")]
    [InlineData("int a =«» ;")]
    [InlineData("if («») {}")]
    [InlineData("out a[«»];")]
    [InlineData("out (1 + 2«»;")]
    [InlineData("int[] a = [1«» 2];")]
    [InlineData("exit«»")]
    // Something is there that should not be
    [InlineData("int[] a = [1«,»];")]
    [InlineData("out 5 + «;»")]
    [InlineData("out 1;\n«5»;")]
    [InlineData("x«;»")]
    public void Parser_errors(string marked)
    {
        AssertRanges(Gx.InEntrypoint(marked), source =>
            [Assert.Throws<ParserException>(() => Gx.Parse(source)).Range]);
    }

    [Theory]
    [InlineData("«out» 1;")]
    [InlineData("entrypoint() { exit;«»\n\n")]
    public void Parser_errors_outside_of_statements(string marked)
    {
        AssertRanges(marked, source =>
            [Assert.Throws<ParserException>(() => Gx.Parse(source)).Range]);
    }

    [Theory]
    // Types: the whole expression
    [InlineData("int[] a = [1]; str s = «a[0]»;")]
    [InlineData("str s = «-(1 + 2)»;")]
    [InlineData("str s = «- 5»;")]
    [InlineData("int i = «\"a\" +\n\"b\"»;")]
    [InlineData("str s = «-2 ^ 2»;")]
    [InlineData("int i = «\"abc\"»;")]
    [InlineData("int i = «\"abc\" + \"def\"»;")]
    [InlineData("int i = «(\"abc\" + \"def\")»;")]
    [InlineData("int i = «(\"abc\") + \"def\"»;")]
    [InlineData("int i = 1; i = «1.5 + 1»;")]
    [InlineData("int i = 1; i += «1.5»;")]
    [InlineData("int i = 1; i ^= «1.5»;")]
    [InlineData("int[] a = [1, «2.5»];")]
    [InlineData("int[] a = [1]; out a[«0.5»];")]
    [InlineData("if («1 + 1») {}")]
    [InlineData("if (true) {} else if («5») {}")]
    [InlineData("while («-1») {}")]
    [InlineData("repeat («\"a\"») {}")]
    [InlineData("int x = 1; switch (x) { case «\"a\"» {} }")]
    // Operators
    [InlineData("out 1 «+» true;")]
    [InlineData("out (1 + 2) «&&» true;")]
    [InlineData("out \"a\" «<» \"b\";")]
    [InlineData("out true «^» 2;")]
    [InlineData("out «!»1;")]
    [InlineData("out «-»true;")]
    // Values
    [InlineData("out 1 / «0»;")]
    [InlineData("out 1 / «(0)»;")]
    [InlineData("out 2 ^ «-1»;")]
    [InlineData("int[] a = [1]; out a[«1»];")]
    [InlineData("out 1 + «9223372036854775808»;")]
    [InlineData("out -«9223372036854775808» ^ 2;")]
    [InlineData("repeat («9223372036854775808.5») {}")]
    // Names
    [InlineData("out 1 + («x»);")]
    [InlineData("«x» = 1;")]
    [InlineData("out «x»[0];")]
    [InlineData("int x = 1; out «x»[0];")]
    [InlineData("int x = 1; int «x» = 2;")]
    [InlineData("int x = 1; int[] «x» = [2];")]
    [InlineData("int n = 1; repeat (3 | «n») {}")]
    [InlineData("int i = 1; «repeat» (3) {}")]
    [InlineData("int[] a = [1]; «a» = 1;")]
    [InlineData("int[] a = [1]; «a»++;")]
    [InlineData("str s = \"a\"; «s» -= 1;")]
    [InlineData("int[] a = [1]; switch («a») {}")]
    [InlineData("int x = 1; iterate («x») {}")]
    // Misplaced statements
    [InlineData("exit; «else» {}")]
    [InlineData("exit; «else» if (true) {}")]
    [InlineData("if (true) { «break»; }")]
    [InlineData("«case» 1 {}")]
    [InlineData("int x = 1; switch (x) { «exit»; }")]
    // Several errors
    [InlineData("out «x»;\nout 1 «+» true;\n«break»;")]
    public void Validator_errors(string marked)
    {
        AssertRanges(Gx.InEntrypoint(marked), ValidatorRanges);
    }

    [Fact]
    public void Errors_are_sorted_by_position()
    {
        // The validator checks directives first, and an index before its array.
        AssertRanges("entrypoint() {\nout «x»[«y»];\n}\n#ns a\n#«ns» b", ValidatorRanges);
    }

    [Fact]
    public void Missing_entrypoint_has_no_range()
    {
        Assert.Equal([null], ValidatorRanges("#ns demo"));
    }

    private static Range?[] ValidatorRanges(string source)
    {
        ProgramNode program = Gx.Parse(source);
        return [.. Assert.Throws<ValidatorException>(() => new Validator().Val(program))
            .Errors.Select(e => e.Range)];
    }

    /// <summary>Removes the marks and checks that errors are reported exactly there, in this order.</summary>
    private static void AssertRanges(string marked, Func<string, Range?[]> getRanges)
    {
        List<Range?> expected = [];
        Position start = default;
        string source = "";

        foreach (char c in marked)
        {
            Position current = new(source.Count(x => x == '\n') + 1, source.Length - source.LastIndexOf('\n'));

            if (c == '«')
                start = current;
            else if (c == '»')
                expected.Add(new Range(start, current));
            else
                source += c;
        }

        Assert.Equal(expected, getRanges(source));
    }
}
