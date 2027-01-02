using GXCompiler.GXLexer;
using GXCompiler.LanguageServer;

namespace GXCompiler.Tests.Unit;

/// <summary>
/// Everything after a syntax error must still be understood, without follow-on errors.
/// In these tests, « and » surround each part where an error is expected. They are not part of the source.
/// </summary>
public class RecoveryTests
{
    [Theory]
    // Missing symbols
    [InlineData("int a = 1«»\nint b = 2«»\nout a + b;")]
    [InlineData("int a = 1«» // note\na = 2;")]
    [InlineData("out 1«»\nif (true) { out 2«»\n}\nout 3«»\n")]
    [InlineData("int a = (1 + 2«»;\nout a;")]
    [InlineData("int[] a = [1, 2«»;\nout a[5];")]
    [InlineData("int[] a = [1«» 2, 3];\nout a[5];")]
    [InlineData("int[] a = [1, «,» 2];\nout a[5];")]
    [InlineData("int[] a = [1, 2«,»];\nout a[5];")]
    [InlineData("int[] a =«» 5;\nout a[5];")]
    [InlineData("while (true«» { break; }")]
    [InlineData("while«» true) { break; }")]
    [InlineData("repeat (3«» { out i; }")]
    [InlineData("repeat (3 | n«» { out n; }")]
    [InlineData("while (true)«»\n  break;\n}\nout 1;")]
    [InlineData("while (true)«» break;\nout 1;")]
    [InlineData("repeat (3)«» out i;\nout 1;")]
    [InlineData("if (true)«»\nint a = 1;\nout a;")]
    // Missing or wrong values
    [InlineData("int a =«» ;\nout a; a = 1;")]
    [InlineData("int a«»;\nout a;")]
    [InlineData("str s = 5 + «;»\nout s;")]
    [InlineData("int a = 5 * «*» 3;\nout a;")]
    [InlineData("if («») { out 1; } else { out 2; }")]
    [InlineData("int[] a = [1];\na«[»0] = 5;\nout a[0];")]
    [InlineData("bool b = 1 < 2«» < 3;")]
    [InlineData("int a = 1; bool b = a«» === 1;")]
    [InlineData("int a = 1; if (a«» = 1) { out a; }")]
    [InlineData("int a = 1; while (a«» a > 1) { break; }")]
    [InlineData("int[] a = [1]; out a[0«» 1];")]
    // Conversions
    [InlineData("out 1 |«»;\nout 2;")]
    [InlineData("out 1 |«» integer;\nout 2;")]
    [InlineData("out 1 |«»\nint a = 2;\nout a;")]
    [InlineData("out 1 |«»\nint[] a = [2];\nout a[0];")]
    [InlineData("int a = 1;\nout a |«»\na = 2;")]
    [InlineData("if ((1 |«» foo) == 1) { out 1; }")]
    [InlineData("repeat ((1 |«» foo) | n) { out n; }")]
    [InlineData("int[] a = [1 |«» foo, 2]; out a[1];")]
    [InlineData("int a = 1; a «@» 1.5 | int;\nout a;")]
    [InlineData("int a = 1; if (a«» a | int > 1) { out a; }")]
    [InlineData("int a = 1; switch (a) { case 1«» | int { out 1; } }")]
    [InlineData("out «true | int»;")]
    [InlineData("out 1 + «(\"a\" | dec)»;")]
    // Wrong names
    [InlineData("int«» out = 5;\nout 1;")]
    [InlineData("int«» 5a = 5;\nout a; str s = a;")]
    [InlineData("int«»[ a = [1];\nout a[0];")]
    [InlineData("int«» = 5;\nout 1;")]
    [InlineData("iterate («»[1, 2] | n) { out n; }")]
    [InlineData("iterate («») { out e; }")]
    [InlineData("switch («»5) { case 1 { out 1; } case true {} }")]
    [InlineData("int a = 1; switch (a) { case«» { out 1; } default {} }")]
    [InlineData("repeat (3 |«» 5) { out 1; }")]
    // The missing name could be any unknown name
    [InlineData("int«» = 5;\nout a; if (true) { out a; }")]
    [InlineData("repeat (3 |«») { out n; }\nout «n»;")]
    [InlineData("repeat (3«» n) { out n; }")]
    // Something unknown
    [InlineData("whle «(»true) { break; out e; }\nout 1;")]
    [InlineData("iff «(»true) { out 1; } else { out 2; }")]
    [InlineData("«5»;\nout 1;")]
    [InlineData("«)»\nout 1;")]
    [InlineData("«return» 5;\nout 1;")]
    [InlineData("«class» A { int b = 1; out b; }\nout 1;")]
    [InlineData("«{» int a = 1; out a; }\nout 1;")]
    [InlineData("int a = 1; a«;»\nunknown«;»\nout a;")]
    [InlineData("str s = \"a\"; s +«» \"b\";\nout s;")]
    [InlineData("int a = 1; switch (a) { foo«;» case 1 {} }")]
    // Characters and strings
    [InlineData("out «@»;\nout 1;")]
    [InlineData("int a «@»= 1;\nout a;")]
    [InlineData("int a = 1; bool b = a «&» a;")]
    [InlineData("out «😀»1;")]
    [InlineData("out 1.2«.»3.4;\nout «@»«@»1;")]
    [InlineData("out \"a«\\q»b«\\w»\";\nout 1;")]
    [InlineData("out «\"»a;\nout \"b\";\nstr s = \"c\";\nout s;")]
    [InlineData("out \"a\";\nout «\"»b;\r\nout \"c\nd\";\nout \"e\";")]
    [InlineData("int a = 1; «///» open\nout b; }")]
    // Together with type errors
    [InlineData("int a = «\"x\"»«»\nout «b»;\nout 1«»\n«break»;")]
    [InlineData("int a = 1 + «c»«» 5;")]
    [InlineData("str[] s = [\"a\"]; out \"b\" + s«» 0];")]
    public void Errors_in_statements(string marked)
    {
        AssertErrors($"entrypoint() {{\n{marked}\n}}");
    }

    [Theory]
    [InlineData("«out» 1;\nout 2;\nentrypoint() { out «x»; }")]
    [InlineData("entrypoint() {\nif (true) { out 1; } }\n«out» 2;\nout 3;\n}")]
    [InlineData("«entrypoin»() { out 1; }")]
    [InlineData("entrypoint«» { out «x»; }")]
    [InlineData("entrypoint(«» { out «x»; }")]
    [InlineData("#«» foo\nentrypoint() {}")]
    [InlineData("#ns«» 5\nentrypoint() {}")]
    // Only one closing brace is reported, however many are missing
    [InlineData("entrypoint() {\nif (true) {\nwhile (true) {\nbreak;«»\n")]
    [InlineData("entrypoint() {\nout 1«»\n")]
    [InlineData("entrypoint() {\nint a = 1;\nswitch (a) {\ncase 1 { out 1;\ncase 2 {}\n}\nout 2;\n}«»\n")]
    [InlineData("entrypoint() {\nif (true) { out 1;\nelse { out 2; }\n}«»\n")]
    [InlineData("entrypoint() {\nrepeat (3) { out i;\nrepeat (3) { out i; }\n}«»\n")]
    [InlineData("entrypoint() {\nif (true«»\n")]
    [InlineData("entrypoint() {\nint a = 1«»\nout a;\nif (true) {«»\n")]
    public void Errors_in_programs(string marked)
    {
        AssertErrors(marked);
    }

    [Fact]
    public void Variables_after_an_error_are_known()
    {
        CheckResult result = Checker.Check("entrypoint() {\nint a = ;\nint[] b = [1, 2\nrepeat (2 | n { dec c = 1; }\nstr d = \"x\n}");

        Assert.True(result.HasSyntaxErrors);
        Assert.Equal(["a: Int", "b: Int[]", "n: Int", "c: Dec", "d: Str"], result.Variables.Select(v => $"{v.Name}: {v.Type}"));
    }

    [Fact]
    public void Every_missing_token_is_survived()
    {
        string source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "feature-tour.gxc"));
        List<Token> tokens = Gx.Lex(source);
        int variables = Checker.Check(source).Variables.Count;

        foreach (Token token in tokens.SkipLast(1))
        {
            (int start, int end) = (IndexOf(source, token.Position), IndexOf(source, token.End!.Value));
            string broken = source[..start] + new string(' ', end - start) + source[end..];
            string place = $"{token.Position} {token.Value}";
            CheckResult result = Checker.Check(broken);

            // One missing token must not cause a flood of errors.
            int syntaxErrors = Gx.ParserErrors(broken).Count + Gx.LexerErrors(broken).Count;
            Assert.True(syntaxErrors <= 2, $"{place}: {syntaxErrors} errors");
            Assert.Equal(syntaxErrors > 0, result.HasSyntaxErrors);

            // Without its type, a declaration looks like an assignment, so the variable is unknown everywhere.
            if (token.TokenType is not (TokenType.Str or TokenType.Int or TokenType.Dec or TokenType.Bool or TokenType.LeftBrace))
                Assert.True(result.Errors.Count <= 3, $"{place}: {string.Join("\n", result.Errors)}");

            // Without these, blocks end somewhere else.
            if (token.TokenType is not (TokenType.LeftBrace or TokenType.RightBrace or TokenType.Entrypoint))
                Assert.True(result.Variables.Count >= variables - 1, $"{place}: {result.Variables.Count} variables");
        }
    }

    [Fact]
    public void Every_doubled_token_is_survived()
    {
        string source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "feature-tour.gxc"));

        foreach (Token token in Gx.Lex(source).SkipLast(1))
        {
            (int start, int end) = (IndexOf(source, token.Position), IndexOf(source, token.End!.Value));
            string broken = source[..end] + " " + source[start..end] + source[end..];
            int syntaxErrors = Gx.ParserErrors(broken).Count + Gx.LexerErrors(broken).Count;
            Assert.True(syntaxErrors <= 2, $"{token.Position} {token.Value}: {syntaxErrors} errors");
            Checker.Check(broken);
        }
    }

    [Fact]
    public void Many_random_errors_are_survived()
    {
        string source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "feature-tour.gxc"));
        List<string> tokens = [.. Gx.Lex(source).SkipLast(1).Select(t => source[IndexOf(source, t.Position)..IndexOf(source, t.End!.Value)])];
        string[] extra = ["@", "\"", "///", "{", "}", "class", "\n", "1.2.3", "\\"];
        Random random = new(1);

        for (int round = 0; round < 1000; round++)
        {
            List<string> broken = [.. tokens];

            for (int i = 0; i < 10; i++)
            {
                int index = random.Next(broken.Count);

                switch (random.Next(3))
                {
                    case 0: broken.RemoveAt(index); break;
                    case 1: broken[index] = random.GetItems(extra, 1)[0]; break;
                    case 2: broken.Insert(index, tokens[random.Next(tokens.Count)]); break;
                }
            }

            string text = string.Join(' ', broken);
            CheckResult result = Checker.Check(text);
            Outline.Create(result);
            Diagnostics.Create(new Document(text));
            Completion.Create(new Document(text), new Position(1, random.Next(text.Length)));
            Assert.All(result.Variables, variable => Assert.NotNull(Variables.Declaration(variable)));
        }
    }

    private static int IndexOf(string source, Position position)
    {
        return source.Split('\n').Take(position.Line - 1).Sum(line => line.Length + 1) + position.Column - 1;
    }

    private static void AssertErrors(string marked)
    {
        (string source, List<Range> expected) = Gx.ReadMarks(marked);
        IReadOnlyList<SourceError> errors = Checker.Check(source).Errors;
        Assert.True(
            expected.Select(range => (Range?)range).SequenceEqual(errors.Select(error => error.Range)),
            $"Expected {expected.Count} errors in\n{marked}\ngot\n{string.Join("\n", errors)}");
    }
}
