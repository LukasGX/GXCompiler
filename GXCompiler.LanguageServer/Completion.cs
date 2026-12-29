using GXCompiler.GXParser;
using GXCompiler.GXValidator;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

namespace GXCompiler.LanguageServer;

/// <summary>Suggests what can be written at the cursor.</summary>
public static class Completion
{
    /// <summary>
    /// Everything that is inserted with more than its own word. The gaps are visited with the tab key:
    /// ${1:text} is the first one, and $0 is where the cursor ends.
    /// </summary>
    private static readonly Dictionary<string, string> Snippets = new()
    {
        ["entrypoint"] = Block("entrypoint()"),
        ["#ns"] = "#ns ${1:Name}",
        ["ns"] = "ns ${1:Name}",
        ["if"] = Block("if (${1:condition})"),
        ["else if"] = Block("else if (${1:condition})"),
        ["else"] = Block("else"),
        ["switch"] = Block("switch (${1:variable})"),
        ["case"] = Block("case ${1:value}"),
        ["default"] = Block("default"),
        ["repeat"] = Block("repeat (${1:count})"),
        ["iterate"] = Block("iterate (${1:array})"),
        ["while"] = Block("while (${1:condition})")
    };

    public static List<CompletionItem> Create(Document document, Position position)
    {
        Cursor cursor = Cursor.Find(document.Source, position);
        IEnumerable<Symbol> variables = (cursor.Block?.Variables ?? []).DistinctBy(variable => variable.Name);

        return cursor.Place switch
        {
            Place.OutsideOfEntrypoint => Words(OutsideOfEntrypoint(document.Result.Program, position)),
            Place.DirectiveType => Words(["ns"]),
            Place.Statement when cursor.Block is OpenBlock block => block.SwitchType is null
                ? [.. Items(variables.Where(variable => !IsArray(variable))), .. Words(Statements(block))]
                : Words(["case", "default"]),
            Place.AfterElse => Words(["if"]),
            Place.Expression =>
                [.. Items(variables.Where(variable => !IsBeingDeclared(variable, cursor.Block))), .. Words(["true", "false"])],
            Place.AfterValue => Words(["xor"]),
            Place.ArrayName => Items(variables.Where(variable => IsArray(variable) || variable.Type == "")),
            Place.SwitchVariable => Items(variables.Where(variable => !IsArray(variable))),
            Place.CaseValue when cursor.Block?.SwitchType is "Bool" or "" => Words(["true", "false"]),
            _ => []
        };
    }

    private static IEnumerable<string> OutsideOfEntrypoint(ProgramNode program, Position position)
    {
        // The keyword itself is suggested as long as the cursor is still behind it.
        if (program.Entrypoint is null || program.Entrypoint.Range?.End == position)
            yield return "entrypoint";

        if (program.Directives.Count == 0)
            yield return "#ns";
    }

    private static IEnumerable<string> Statements(OpenBlock block)
    {
        if (block.LastStatement is IfNode or ElseIfNode)
        {
            yield return "else if";
            yield return "else";
        }

        foreach (string word in (string[])["out", "shout", "exit", "int", "dec", "str", "bool", "if", "switch", "repeat", "iterate", "while"])
            yield return word;

        if (block.IsInLoop)
        {
            yield return "break";
            yield return "continue";
        }
    }

    private static bool IsArray(Symbol variable) => variable.Type.EndsWith("[]");

    /// <summary>In "int a = a", the second one does not exist yet.</summary>
    private static bool IsBeingDeclared(Symbol variable, OpenBlock? block)
    {
        return block?.LastStatement is VariableDeclarationNode declaration && declaration.NameRange == variable.NameRange;
    }

    private static List<CompletionItem> Items(IEnumerable<Symbol> variables)
    {
        return [.. variables.Select(variable => new CompletionItem
        {
            Label = variable.Name,
            Detail = Variables.TypeName(variable),
            Kind = CompletionItemKind.Variable,
            // Variables come before words.
            SortText = $"0{variable.Name}"
        })];
    }

    private static List<CompletionItem> Words(IEnumerable<string> words)
    {
        return [.. words.Select(word => Snippets.TryGetValue(word, out string? snippet)
            ? new CompletionItem
            {
                Label = word,
                Kind = CompletionItemKind.Snippet,
                InsertText = snippet,
                InsertTextFormat = InsertTextFormat.Snippet,
                SortText = $"1{word}"
            }
            : new CompletionItem { Label = word, Kind = CompletionItemKind.Keyword, SortText = $"1{word}" })];
    }

    private static string Block(string header) => $"{header} {{\n\t$0\n}}";
}
