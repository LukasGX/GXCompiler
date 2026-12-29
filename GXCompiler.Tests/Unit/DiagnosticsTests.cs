using GXCompiler.LanguageServer;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

namespace GXCompiler.Tests.Unit;

public class DiagnosticsTests
{
    [Fact]
    public void Valid_code_has_no_diagnostics()
    {
        Assert.Empty(Create("entrypoint() { out 1; }"));
    }

    [Fact]
    public void Validator_errors_are_all_reported()
    {
        List<Diagnostic> diagnostics = Create("entrypoint() {\n  out x;\n  break;\n}");

        Assert.Equal(["Unknown identifier 'x'.", "Orphaned break statement."], diagnostics.Select(d => d.Message));
        Assert.All(diagnostics, d => Assert.Equal(DiagnosticSeverity.Error, d.Severity));
        AssertRange((1, 6, 1, 7), diagnostics[0]);
        AssertRange((2, 2, 2, 7), diagnostics[1]);
    }

    [Theory]
    // A missing token marks the last character before the gap
    [InlineData("entrypoint() {\n  int a = 10 // note\n}", 1, 11, 1, 12)]
    [InlineData("entrypoint() {\n  out 1 +\n\n", 1, 8, 1, 9)]
    // An error about the whole file is on the first line
    [InlineData("#ns demo\r\n", 0, 0, 0, 8)]
    [InlineData("", 0, 0, 0, 0)]
    // Only the opening of an unclosed string or comment
    [InlineData("entrypoint() {\n  out \"a;\n}", 1, 6, 1, 7)]
    [InlineData("/// a\nb", 0, 0, 0, 3)]
    public void Range_of_a_single_error(string source, int startLine, int start, int endLine, int end)
    {
        AssertRange((startLine, start, endLine, end), Assert.Single(Create(source)));
    }

    [Fact]
    public void Incomplete_code_never_breaks_the_compiler()
    {
        string source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "feature-tour.gxc"));
        Assert.Empty(Create(source));

        for (int length = 0; length < source.Length; length++)
        {
            string incomplete = source[..length];
            Exception? thrown = Record.Exception(() =>
            {
                Create(incomplete);

                foreach (SourceError error in Checker.Check(incomplete).Errors)
                    ErrorFormat.Format("a.gxc", incomplete, error.Message, error.Range);
            });

            Assert.True(thrown is null, $"Failed on the first {length} characters: {thrown}");
        }
    }

    private static List<Diagnostic> Create(string source) => Diagnostics.Create(new Document(source));

    private static void AssertRange((int, int, int, int) expected, Diagnostic diagnostic)
    {
        Assert.Equal(expected, (
            diagnostic.Range.Start.Line, diagnostic.Range.Start.Character,
            diagnostic.Range.End.Line, diagnostic.Range.End.Character));
    }
}
