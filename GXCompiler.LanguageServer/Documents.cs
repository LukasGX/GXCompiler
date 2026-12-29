using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

namespace GXCompiler.LanguageServer;

/// <summary>One state of an open file. It is checked at most once, when the result is first needed.</summary>
public class Document(string source)
{
    private readonly Lazy<CheckResult> result = new(() => Checker.Check(source));

    public string Source => source;

    /// <summary>Throws if the compiler itself fails, which only a bug can cause.</summary>
    public CheckResult Result => result.Value;
}

/// <summary>The current state of all open files.</summary>
public class Documents
{
    private readonly ConcurrentDictionary<DocumentUri, Document> documents = [];
    private readonly ConcurrentDictionary<DocumentUri, List<DocumentSymbol>> outlines = [];

    public Document Open(DocumentUri uri, string source)
    {
        return documents[uri] = new Document(source);
    }

    public void Close(DocumentUri uri)
    {
        documents.TryRemove(uri, out _);
        outlines.TryRemove(uri, out _);
    }

    /// <summary>Finds an open file whose source code could be parsed.</summary>
    public bool TryGetParsed(DocumentUri uri, [NotNullWhen(true)] out Document? document)
    {
        return documents.TryGetValue(uri, out document) && IsParsed(document);
    }

    /// <summary>During a syntax error, this is the last known outline, so that it does not flicker while typing.</summary>
    public List<DocumentSymbol> GetOutline(DocumentUri uri)
    {
        if (TryGetParsed(uri, out Document? document))
            return outlines[uri] = Outline.Create(document.Result);

        return outlines.GetValueOrDefault(uri, []);
    }

    private static bool IsParsed(Document document)
    {
        try
        {
            return document.Result.Program is not null;
        }
        catch (Exception)
        {
            // The document handler checks every document too, and logs this failure there.
            return false;
        }
    }
}
