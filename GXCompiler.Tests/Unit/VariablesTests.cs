using GXCompiler.GXValidator;
using GXCompiler.LanguageServer;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

namespace GXCompiler.Tests.Unit;

/// <summary>In these tests, « and » surround the names of one variable. They are not part of the source.</summary>
public class VariablesTests
{
    [Theory]
    // Everywhere a variable can be read or changed
    [InlineData("int «a» = 1; out «a»; shout «a» + -«a» * («a»);")]
    [InlineData("int «a» = 1; «a»++; «a»--; «a» = «a»; «a» += «a»; «a» -= 1; «a» *= 1; «a» /= «a»; «a» ^= «a»;")]
    [InlineData("int «a» = 1; if («a» > 1) {} else if («a» ^ «a» == 1) { out «a»; } else { out «a»; }")]
    [InlineData("int «a» = 1; switch («a») { case 1 { out «a»; } default { out «a»; } }")]
    [InlineData("int «a» = 1; while («a» < 3) { «a»++; } repeat («a») {} repeat («a» + 1 | n) { out «a»; }")]
    [InlineData("int[] «a» = [1]; out «a»[0]; out «a»[«a»[0]]; iterate («a») { out «a»[0]; }")]
    [InlineData("int «a» = 1; int[] b = [«a», 2, «a»]; out b[«a»];")]
    // Constants
    [InlineData("const int «A» = 1; const int B = «A» + 1; out «A»; int[] s = [«A»]; out s[«A» - 1];")]
    [InlineData("const int «A» = 1; int b = «A»; switch (b) { case «A» { out «A»; } } «A» = 2; «A»++; «A» += «A»;")]
    // Only the same variable
    [InlineData("int «n» = 1; int nn = 2; out \"n\"; // n\nout «n»;")]
    [InlineData("if (true) { int «n» = 1; out «n»; } if (true) { int n = 2; out n; }")]
    [InlineData("if (true) { int n = 1; out n; } if (true) { int «n» = 2; out «n»; }")]
    [InlineData("repeat (1 | «n») { out «n»; } repeat (2 | n) { out n; }")]
    // An output variable without a name
    [InlineData("repeat (3) { out «i» + «i»; } repeat (3) { out i; }")]
    [InlineData("str[] s = [\"a\"]; iterate (s) { out «e»; }")]
    // Type errors change nothing
    [InlineData("int «a» = \"x\"; str s = «a»; out s + «a»; out unknown; break;")]
    [InlineData("int «a» = 1; int[] b = [\"x\", «a», true, «a»]; out «a»[0];")]
    [InlineData("iterate (unknown | «n») { out «n»; }")]
    // After a duplicate declaration, the name still means the first variable
    [InlineData("int «a» = 1; int a = 2; out «a»;")]
    [InlineData("int a = 1; int «a» = 2; out a;")]
    public void Names_of_a_variable(string marked)
    {
        (string source, List<Range> names) = Gx.ReadMarks(Gx.InEntrypoint(marked));
        CheckResult result = Checker.Check(source);

        foreach (Range name in names)
        {
            // The cursor can be anywhere in the name, or directly after it.
            for (int column = name.Start.Column; column <= name.End.Column; column++)
            {
                (Symbol variable, Range found) = Variables.Find(result, name.Start with { Column = column })!.Value;
                Assert.Equal(name, found);
                Assert.Equal(names, Variables.Names(variable));
            }
        }
    }

    [Theory]
    [InlineData("«»int  a = 1;")]
    [InlineData("int «» a = 1;")]
    [InlineData("int a =«» 1;")]
    [InlineData("out «x»;")]
    [InlineData("int a = 1; // «a»")]
    [InlineData("int a = 1; out \"«a»\";")]
    [InlineData("«repeat» (2) {}")]
    public void No_variable_at_the_cursor(string marked)
    {
        (string source, List<Range> ranges) = Gx.ReadMarks(Gx.InEntrypoint(marked));
        Assert.Null(Variables.Find(Checker.Check(source), Assert.Single(ranges).Start));
    }

    [Theory]
    [InlineData("int «a» = 1; out a;")]
    [InlineData("repeat (2 | «a») { out a; }")]
    [InlineData("«repeat» (2) { out i; }")]
    [InlineData("int[] x = [1]; «iterate» (x) { out e; }")]
    public void Declaration_of_a_variable(string marked)
    {
        (string source, List<Range> ranges) = Gx.ReadMarks(Gx.InEntrypoint(marked));
        Symbol variable = Checker.Check(source).Variables[^1];
        Assert.Equal(Assert.Single(ranges), Variables.Declaration(variable));
    }

    [Theory]
    [InlineData("int a = 1;", "int a")]
    [InlineData("str a = \"x\";", "str a")]
    [InlineData("dec[] a = [1, 2.5];", "dec[] a", "2 elements")]
    [InlineData("bool[] a = [true];", "bool[] a", "1 element")]
    [InlineData("int[] a = [];", "int[] a", "0 elements")]
    [InlineData("const int A = 60 * 60 * 24;", "const int A = 86400")]
    [InlineData("const dec A = 1;", "const dec A = 1.0")]
    [InlineData("const str A = \"a\\n\" + \"b\nc\";", "const str A = \"a\\nb\\nc\"")]
    [InlineData("const bool A = 1 > 2;", "const bool A = false")]
    [InlineData("const int A = 1 / 0;", "const int A")]
    [InlineData("repeat (2) {}", "int i", "output variable of `repeat`")]
    [InlineData("str[] s = []; iterate (s | a) {}", "str a", "output variable of `iterate`")]
    [InlineData("iterate (unknown | a) {}", "a", "output variable of `iterate`")]
    public void Description(string body, string declaration, string? note = null)
    {
        Symbol variable = Checker.Check(Gx.InEntrypoint(body)).Variables[^1];
        string expected = $"```gxc\n{declaration}\n```" + (note is null ? "" : $"\n\n{note}");
        Assert.Equal(expected, Variables.Describe(variable));
    }

    [Fact]
    public void Outline_lists_everything_that_is_named()
    {
        const string source = """
            #ns Demo
            const int TOP = 1;
            entrypoint() {
                const int INNER = 1;
                int a = 1;
                repeat (2 | row) { dec[] b = [1]; }
                repeat (2) { out i; }
            }
            """;
        List<DocumentSymbol> outline = Outline.Create(Checker.Check(source));

        Assert.Equal(["Demo", "TOP", "entrypoint"], outline.Select(entry => entry.Name));
        Assert.Equal((SymbolKind.Constant, SymbolKind.Constant), (outline[1].Kind, outline[2].Children!.First().Kind));
        Assert.Equal((7, 1), (outline[2].Range.End.Line, outline[2].Range.End.Character));
        Assert.Equal(
            ["INNER: int", "a: int", "row: int", "b: dec[]"],
            outline[2].Children!.Select(entry => $"{entry.Name}: {entry.Detail}"));
    }

    [Fact]
    public void Incomplete_code_never_breaks_the_features()
    {
        string source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "feature-tour.gxc"));

        for (int length = 0; length <= source.Length; length++)
        {
            CheckResult result = Checker.Check(source[..length]);
            Outline.Create(result);

            foreach (Symbol variable in result.Variables)
            {
                Variables.Describe(variable);
                Assert.NotNull(Variables.Declaration(variable));
                Assert.All(Variables.Names(variable), name => Assert.Equal(variable, Variables.Find(result, name.Start)!.Value.Variable));
            }
        }
    }
}
