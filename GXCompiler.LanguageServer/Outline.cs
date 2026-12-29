using GXCompiler.GXParser;
using GXCompiler.GXValidator;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

namespace GXCompiler.LanguageServer;

/// <summary>Lists the namespace, the entrypoint and all variables that are named in the source code.</summary>
public static class Outline
{
    public static List<DocumentSymbol> Create(CheckResult result)
    {
        if (result.Program is not ProgramNode program)
            return [];

        List<DocumentSymbol> outline = [];

        foreach (DirectiveNode directive in program.Directives)
            if (directive.ValueRange is Range name)
                outline.Add(Entry(directive.Value, "namespace", SymbolKind.Namespace, name, name));

        if (program.Entrypoint is { Range: Range keyword, FullRange: Range all })
            outline.Add(Entry("entrypoint", "", SymbolKind.Function, keyword, all) with
            {
                Children = new Container<DocumentSymbol>(VariablesOf(result))
            });

        return outline;
    }

    private static IEnumerable<DocumentSymbol> VariablesOf(CheckResult result)
    {
        foreach (Symbol variable in result.Variables)
            if (variable.NameRange is Range name)
                yield return Entry(variable.Name, Variables.TypeName(variable), SymbolKind.Variable, name, name);
    }

    private static DocumentSymbol Entry(string name, string detail, SymbolKind kind, Range nameRange, Range fullRange)
    {
        return new DocumentSymbol
        {
            Name = name,
            Detail = detail,
            Kind = kind,
            SelectionRange = Convert.ToLsp(nameRange),
            Range = Convert.ToLsp(fullRange)
        };
    }
}
