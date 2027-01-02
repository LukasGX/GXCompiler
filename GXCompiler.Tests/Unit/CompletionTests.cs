using System.Text.RegularExpressions;
using GXCompiler.LanguageServer;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

namespace GXCompiler.Tests.Unit;

/// <summary>In these tests, ¦ is the cursor. It is not part of the source.</summary>
public class CompletionTests
{
    private const string Statements = "out shout exit const int dec str bool if switch repeat iterate while";

    [Theory]
    // Start of a statement
    [InlineData("¦", Statements)]
    [InlineData("ou¦", Statements)]
    [InlineData("o¦ut 1;", Statements)]
    [InlineData("int a = 1;\n¦\nint b = 2;", "a " + Statements)]
    [InlineData("int[] a = [1];\n¦", Statements)]
    [InlineData("if (true) {}\n¦", "else if,else " + Statements)]
    [InlineData("if (true) {} else if (true) {} // note\n el¦", "else if,else " + Statements)]
    [InlineData("if (true) {} else {} ¦", Statements)]
    [InlineData("if (true) { ¦ }", Statements)]
    [InlineData("while (true) { ¦", Statements + " break continue")]
    [InlineData("repeat (3) { if (true) { b¦ } }", "i " + Statements + " break continue")]
    [InlineData("while (true) { break; } ¦", Statements)]
    [InlineData("int a = 1; switch (a) { ¦ }", "case default")]
    [InlineData("int a = 1; switch (a) { case 1 {} d¦ }", "case default")]
    [InlineData("int a = 1; switch (a) { case 1 { ¦ } }", "a " + Statements)]
    // Only the variables that exist at the cursor
    [InlineData("int a = 1; if (true) { int b = 2; } out ¦; int c = 3;", "a true false")]
    [InlineData("int a = 1; if (true) { int b = 2; out ¦ }", "b a true false")]
    [InlineData("repeat (2 | row) { out ¦ }", "row true false")]
    [InlineData("int[] s = [1]; iterate (s) { out ¦ }", "e s true false")]
    [InlineData("repeat (¦) { out i; }", "true false")]
    [InlineData("int a = ¦", "true false")]
    [InlineData("int a = 1 + a¦;", "true false")]
    [InlineData("int a = ;\nint b = 2\nout @ 5;\nout ¦", "a b true false")]
    // Expressions
    [InlineData("int a = 1; a = ¦", "a true false")]
    [InlineData("int a = 1; a += ¦", "a true false")]
    [InlineData("int a = 1; out a + ¦", "a true false")]
    [InlineData("int a = 1; out (¦", "a true false")]
    [InlineData("int a = 1; out !¦", "a true false")]
    [InlineData("int a = 1; if (¦) {}", "a true false")]
    [InlineData("int a = 1; while (true && ¦", "a true false")]
    [InlineData("int[] a = [1]; out a[¦]", "a true false")]
    [InlineData("int a = 1; int[] b = [¦", "a true false")]
    [InlineData("int a = 1; int[] b = [1, ¦]", "a true false")]
    [InlineData("out true ¦", "xor")]
    [InlineData("if (true x¦) {}", "xor")]
    [InlineData("out (true) ¦;", "xor")]
    // Conversions
    [InlineData("out 1 | ¦", "int dec str")]
    [InlineData("out (1 + 2) | s¦;", "int dec str")]
    [InlineData("repeat ((1 | ¦", "int dec str")]
    [InlineData("out 1 | int ¦", "xor")]
    // Constants cannot be changed, and their values can only contain constants
    [InlineData("const int A = 1; int b = 2; ¦", "b " + Statements)]
    [InlineData("const ¦", "int dec str bool")]
    [InlineData("const int A = 1; int b = 2; out ¦", "A b true false")]
    [InlineData("const int A = 1; int b = 2; int c = ¦", "A b true false")]
    [InlineData("const int A = 1; int b = 2; const int C = ¦", "A true false")]
    [InlineData("const int A = 1; const dec B = 1; const str C = \"\"; int d = 1; switch (d) { case ¦ }", "A")]
    [InlineData("const int A = 1; const dec B = 1; const str C = \"\"; dec d = 1; switch (d) { case ¦ }", "A B")]
    [InlineData("const bool A = true; bool b = A; switch (b) { case ¦ }", "A true false")]
    // Only fitting variables
    [InlineData("int a = 1; str[] s = [\"a\"]; iterate (¦) {}", "s")]
    [InlineData("int a = 1; str[] s = [\"a\"]; switch (¦) {}", "a")]
    [InlineData("bool a = true; switch (a) { case ¦ }", "true false")]
    [InlineData("int a = 1; switch (a) { case ¦ }", "")]
    [InlineData("if (true) {} else ¦", "if")]
    // Nothing: a new name, a text, a number, or a certain symbol
    [InlineData("int ¦", "")]
    [InlineData("int a¦", "")]
    [InlineData("int a ¦", "")]
    [InlineData("int[] ¦", "")]
    [InlineData("repeat (3 | ¦) {}", "")]
    [InlineData("repeat ¦", "")]
    [InlineData("if (true) ¦", "")]
    [InlineData("int a = 1; a ¦", "")]
    [InlineData("out 5¦", "")]
    [InlineData("out 5a¦", "")]
    [InlineData("out 1.¦", "")]
    [InlineData("out \"¦\";", "")]
    [InlineData("out \"a ¦ b\";", "")]
    [InlineData("out \"a ¦", "")]
    [InlineData("// a¦", "")]
    [InlineData("// a ¦ b\nout 1;", "")]
    [InlineData("/// a\n¦\n///", "")]
    [InlineData("/// a\n¦", "")]
    [InlineData("exit ¦", "")]
    // Directly behind texts that are complete
    [InlineData("// a\n¦", Statements)]
    [InlineData("/// a ///¦", Statements)]
    [InlineData("out \"a\"¦", "xor")]
    public void Suggestions_in_the_entrypoint(string body, string expected)
    {
        AssertSuggestions($"entrypoint() {{\n{body}\n}}", expected);
    }

    [Theory]
    [InlineData("¦", "entrypoint #ns const")]
    [InlineData("en¦", "entrypoint #ns const")]
    [InlineData("entrypoint¦", "entrypoint #ns const")]
    [InlineData("#¦", "ns")]
    [InlineData("#n¦", "ns")]
    [InlineData("#ns ¦", "")]
    [InlineData("#ns Demo\n¦", "entrypoint const")]
    [InlineData("¦\nentrypoint() {}", "#ns const")]
    [InlineData("#ns Demo\nentrypoint() {}\n¦", "const")]
    [InlineData("entrypoint¦() {}", "entrypoint #ns const")]
    // Constants
    [InlineData("const ¦", "int dec str bool")]
    [InlineData("const int ¦", "")]
    [InlineData("const int A = ¦", "true false")]
    [InlineData("const int A = 1;\nconst int B = ¦;\nentrypoint() {}", "A true false")]
    [InlineData("const int A = 1;\nentrypoint() { out ¦ }", "A true false")]
    [InlineData("entrypoint() { out ¦ }\nconst int A = 1;", "true false")]
    [InlineData("entrypoint(¦", "")]
    [InlineData("entrypoint() {} } ¦", "")]
    public void Suggestions_outside_of_the_entrypoint(string source, string expected)
    {
        AssertSuggestions(source, expected);
    }

    [Fact]
    public void Variables_show_their_type_and_come_first()
    {
        List<CompletionItem> items = Complete("entrypoint() { int[] z = [1]; out ¦ }");
        Assert.Equal(("z", "int[]"), (items[0].Label, items[0].Detail));
        Assert.Equal("z", items.OrderBy(item => item.SortText, StringComparer.Ordinal).First().Label);
    }

    [Theory]
    [InlineData("¦", "entrypoint")]
    [InlineData("¦\nentrypoint() {}", "#ns")]
    [InlineData("#¦\nentrypoint() {}", "ns")]
    [InlineData("entrypoint() { ¦ }", "if", "true")]
    [InlineData("entrypoint() { if (true) {} ¦ }", "else if", "true")]
    [InlineData("entrypoint() { if (true) {} ¦ }", "else")]
    [InlineData("entrypoint() { if (true) {} else ¦ }", "if", "true")]
    [InlineData("entrypoint() { ¦ }", "while", "true")]
    [InlineData("entrypoint() { ¦ }", "repeat", "3")]
    [InlineData("entrypoint() { int[] a = [1]; ¦ }", "iterate", "a")]
    [InlineData("entrypoint() { int a = 1; ¦ }", "switch", "a")]
    [InlineData("entrypoint() { int a = 1; switch (a) { ¦ } }", "case", "1")]
    [InlineData("entrypoint() { int a = 1; switch (a) { ¦ } }", "default")]
    public void Filled_snippets_are_valid(string source, string label, string value = "Name")
    {
        CompletionItem item = Complete(source).Single(item => item.Label == label);
        Assert.Equal(InsertTextFormat.Snippet, item.InsertTextFormat);

        string filled = Regex.Replace(item.InsertText!, @"\$\{1:\w+\}", value).Replace("$0", "");
        Assert.DoesNotContain("$", filled);

        string program = source.Replace("¦", filled);
        Assert.Empty(Checker.Check(program.Contains("entrypoint") ? program : program + "\nentrypoint() {}").Errors);
    }

    [Fact]
    public void Every_place_in_the_feature_tour_works()
    {
        string source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "feature-tour.gxc"));
        Document document = new(source);
        int line = 1;
        int column = 1;

        foreach (char c in source)
        {
            // Every known variable that is written here must be suggested here.
            Position position = new(line, column);
            List<string> labels = [.. Completion.Create(document, position).Select(item => item.Label)];

            if (Variables.Find(document.Result, position) is var (variable, name) && name != variable.NameRange)
                Assert.Contains(variable.Name, labels);

            (line, column) = c == '\n' ? (line + 1, 1) : (line, column + 1);
        }
    }

    private static void AssertSuggestions(string source, string expected)
    {
        // Only "else if" contains a space, so it is separated by a comma.
        IEnumerable<string> labels = expected.Split(',').SelectMany(part => part.StartsWith("else if") ? [part] : part.Split(' '));
        Assert.Equal(labels.Where(label => label != ""), Complete(source).Select(item => item.Label));
    }

    private static List<CompletionItem> Complete(string marked)
    {
        string before = marked[..marked.IndexOf('¦')];
        Position cursor = new(before.Count(c => c == '\n') + 1, before.Length - before.LastIndexOf('\n'));
        return Completion.Create(new Document(marked.Replace("¦", "")), cursor);
    }
}
