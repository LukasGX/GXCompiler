using GXCompiler.GXValidator;
using GXCompiler.LanguageServer;

namespace GXCompiler.Tests.Unit;

/// <summary>In these tests, « and » surround the name at the cursor. They are not part of the source.</summary>
public class RenamingTests
{
    [Theory]
    [InlineData("int «a» = 1;\nout a + a; a++;", "int total = 1;\nout total + total; total++;")]
    [InlineData("int a = 1;\nout a + «a»;", "int total = 1;\nout total + total;")]
    [InlineData("int[] «a» = [1]; out a[a[0]];", "int[] total = [1]; out total[total[0]];")]
    [InlineData("repeat (2 | «n») { out n; } repeat (2 | n) { out n; }", "repeat (2 | total) { out total; } repeat (2 | n) { out n; }")]
    // An output variable without a name gets one
    [InlineData("repeat (3) { out «i»; }", "repeat (3 | total) { out total; }")]
    [InlineData("repeat (2.5 | int) { out «i» | str; }", "repeat (2.5 | int | total) { out total | str; }")]
    [InlineData("repeat ((1 + 2) ) {\n out i + «i»; }", "repeat ((1 + 2) | total ) {\n out total + total; }")]
    [InlineData("str[] s = [\"a\"]; iterate (s) { out «e»; }", "str[] s = [\"a\"]; iterate (s | total) { out total; }")]
    // Errors that exist already do not matter
    [InlineData("int «a» = \"x\"; out unknown;", "int total = \"x\"; out unknown;")]
    [InlineData("int a = 1; int «a» = 2; out a;", "int a = 1; int total = 2; out a;")]
    // The same name in a scope that ended before
    [InlineData("if (true) { int total = 1; } int «a» = 2;", "if (true) { int total = 1; } int total = 2;")]
    public void Rename_to_total(string marked, string expected)
    {
        Assert.Equal(Gx.InEntrypoint(expected), Rename(marked, "total"));
    }

    [Theory]
    [InlineData("a")]
    [InlineData("a_1")]
    [InlineData("größe")]
    public void Allowed_names(string name)
    {
        Assert.Equal(Gx.InEntrypoint($"int {name} = 1; out {name};"), Rename("int «a» = 1; out a;", name));
    }

    [Theory]
    [InlineData("while")]
    [InlineData("true")]
    [InlineData("2x")]
    [InlineData("_x")]
    [InlineData("a b")]
    [InlineData(" b")]
    [InlineData("b ")]
    [InlineData("b//")]
    [InlineData("a-b")]
    [InlineData("\"")]
    [InlineData("")]
    public void Names_that_are_not_allowed(string name)
    {
        RenameException thrown = Assert.Throws<RenameException>(() => Rename("int «a» = 1;", name));
        Assert.Equal($"'{name}' is not a valid name.", thrown.Message);
    }

    [Theory]
    [InlineData("int «a» = 1; int b = 2;")]
    [InlineData("int b = 1; int «a» = 2;")]
    [InlineData("int «a» = 1; if (true) { int b = 2; out b; }")]
    [InlineData("int «a» = 1; repeat (2 | b) { out b; }")]
    [InlineData("int b = 1; repeat (2) { out «i»; }")]
    // An unknown name must not become this variable
    [InlineData("int «a» = 1; out b;")]
    // The number of errors stays the same, but the last b would be the other variable
    [InlineData("int b = 1; int b = 2; int «a» = 3; int a = 4; out a;")]
    public void Names_that_are_in_use(string marked)
    {
        RenameException thrown = Assert.Throws<RenameException>(() => Rename(marked, "b"));
        Assert.Equal("The name 'b' is already in use here.", thrown.Message);
    }

    [Fact]
    public void Name_of_an_unnamed_output_variable_is_in_use()
    {
        RenameException thrown = Assert.Throws<RenameException>(() => Rename("int «a» = 1; repeat (2) { out i; }", "i"));
        Assert.Equal("The name 'i' is already in use here.", thrown.Message);
    }

    [Fact]
    public void Every_variable_of_the_feature_tour_can_be_renamed_and_back()
    {
        string source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "feature-tour.gxc"));
        CheckResult result = Checker.Check(source);

        for (int i = 0; i < result.Variables.Count; i++)
        {
            Symbol variable = result.Variables[i];
            string renamed = Renaming.Apply(source, Renaming.Rename(source, result, variable, "renamed"));
            CheckResult renamedResult = Checker.Check(renamed);
            Assert.Empty(renamedResult.Errors);

            string back = Renaming.Apply(renamed, Renaming.Rename(renamed, renamedResult, renamedResult.Variables[i], variable.Name));

            // An output variable that got a name keeps it in the loop.
            Assert.Equal(source, variable.NameRange is null ? back.Replace($" | {variable.Name})", ")") : back);
        }
    }

    private static string Rename(string marked, string newName)
    {
        (string source, List<Range> ranges) = Gx.ReadMarks(Gx.InEntrypoint(marked));
        CheckResult result = Checker.Check(source);
        Symbol variable = Variables.Find(result, Assert.Single(ranges).Start)!.Value.Variable;
        return Renaming.Apply(source, Renaming.Rename(source, result, variable, newName));
    }
}
