using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using LspPosition = OmniSharp.Extensions.LanguageServer.Protocol.Models.Position;
using LspRange = OmniSharp.Extensions.LanguageServer.Protocol.Models.Range;

namespace GXCompiler.LanguageServer;

/// <summary>Turns the errors of the compiler into diagnostics, which is how editors mark errors.</summary>
public static class Diagnostics
{
    public static List<Diagnostic> Create(string source)
    {
        return [.. Checker.Check(source).Errors.Select(error => new Diagnostic
        {
            Severity = DiagnosticSeverity.Error,
            Source = "gxcode",
            Message = error.Message,
            Range = VisibleRange(source, error.Range)
        })];
    }

    private static LspRange VisibleRange(string source, Range? range)
    {
        // An error without a place in the source code is shown on the first line.
        if (range is not Range r)
            return new LspRange(0, 0, 0, source.Split('\n')[0].TrimEnd('\r').Length);

        // An empty range is hard to see, so the last visible character before it is marked instead.
        if (r.Start == r.End)
            r = LastCharacterBefore(source, r.Start) ?? r;

        return new LspRange(ToLsp(r.Start), ToLsp(r.End));
    }

    private static Range? LastCharacterBefore(string source, Position position)
    {
        string[] lines = source.Split('\n');
        string before = lines[position.Line - 1][..(position.Column - 1)];

        for (int line = position.Line; ; before = lines[line - 1])
        {
            int length = before.TrimEnd().Length;

            if (length > 0)
                return new Range(new Position(line, length), 1);

            if (--line == 0)
                return null;
        }
    }

    /// <summary>In the protocol, lines and columns start at 0.</summary>
    private static LspPosition ToLsp(Position position)
    {
        return new LspPosition(position.Line - 1, position.Column - 1);
    }
}
