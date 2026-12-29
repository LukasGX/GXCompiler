using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using OmniSharp.Extensions.LanguageServer.Protocol;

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

    public Document Open(DocumentUri uri, string source)
    {
        return documents[uri] = new Document(source);
    }

    public void Close(DocumentUri uri)
    {
        documents.TryRemove(uri, out _);
    }

    /// <summary>Finds an open file that the compiler can check.</summary>
    public bool TryGet(DocumentUri uri, [NotNullWhen(true)] out Document? document)
    {
        try
        {
            return documents.TryGetValue(uri, out document) && document.Result is not null;
        }
        catch (Exception)
        {
            // The document handler checks every document too, and logs this failure there.
            document = null;
            return false;
        }
    }
}
