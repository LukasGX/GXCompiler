using LspPosition = OmniSharp.Extensions.LanguageServer.Protocol.Models.Position;
using LspRange = OmniSharp.Extensions.LanguageServer.Protocol.Models.Range;

namespace GXCompiler.LanguageServer;

/// <summary>Converts positions. In the protocol, lines and columns start at 0.</summary>
public static class Convert
{
    public static LspPosition ToLsp(Position position) => new(position.Line - 1, position.Column - 1);

    public static LspRange ToLsp(Range range) => new(ToLsp(range.Start), ToLsp(range.End));

    public static Position FromLsp(LspPosition position) => new(position.Line + 1, position.Character + 1);
}
