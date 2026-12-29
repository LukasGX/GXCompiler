using MediatR;
using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Protocol.Server;
using OmniSharp.Extensions.LanguageServer.Protocol.Server.Capabilities;

namespace GXCompiler.LanguageServer;

/// <summary>Checks open documents, and again after every typing pause.</summary>
public class DocumentHandler(Documents documents, ILanguageServerFacade server, ILogger<DocumentHandler> logger) : TextDocumentSyncHandlerBase
{
    private static readonly TimeSpan TypingPause = TimeSpan.FromMilliseconds(50);

    private readonly Lock checkLock = new();

    /// <summary>For every open document, cancels its check that is still waiting for a typing pause.</summary>
    private readonly Dictionary<DocumentUri, CancellationTokenSource> waiting = [];

    public override TextDocumentAttributes GetTextDocumentAttributes(DocumentUri uri) => new(uri, "gxc");

    protected override TextDocumentSyncRegistrationOptions CreateRegistrationOptions(
        TextSynchronizationCapability capability, ClientCapabilities clientCapabilities)
    {
        return new TextDocumentSyncRegistrationOptions(TextDocumentSyncKind.Full)
        {
            DocumentSelector = TextDocumentSelector.ForLanguage("gxc")
        };
    }

    public override Task<Unit> Handle(DidOpenTextDocumentParams request, CancellationToken cancellationToken)
    {
        TextDocumentItem document = request.TextDocument;
        Schedule(document.Uri, document.Version, document.Text, TimeSpan.Zero);
        return Unit.Task;
    }

    public override Task<Unit> Handle(DidChangeTextDocumentParams request, CancellationToken cancellationToken)
    {
        // With full synchronization, the last change contains the whole text.
        Schedule(request.TextDocument.Uri, request.TextDocument.Version, request.ContentChanges.Last().Text, TypingPause);
        return Unit.Task;
    }

    public override Task<Unit> Handle(DidSaveTextDocumentParams request, CancellationToken cancellationToken)
    {
        return Unit.Task;
    }

    public override Task<Unit> Handle(DidCloseTextDocumentParams request, CancellationToken cancellationToken)
    {
        lock (checkLock)
        {
            CancelWaiting(request.TextDocument.Uri);
            documents.Close(request.TextDocument.Uri);
            Publish(request.TextDocument.Uri, null, []);
        }

        return Unit.Task;
    }

    private void Schedule(DocumentUri uri, int? version, string source, TimeSpan delay)
    {
        lock (checkLock)
        {
            CancelWaiting(uri);
            CancellationTokenSource cancel = new();
            waiting[uri] = cancel;
            _ = CheckAfter(delay, uri, version, documents.Open(uri, source), cancel.Token);
        }
    }

    private void CancelWaiting(DocumentUri uri)
    {
        if (waiting.Remove(uri, out CancellationTokenSource? cancel))
            cancel.Cancel();
    }

    private async Task CheckAfter(TimeSpan delay, DocumentUri uri, int? version, Document document, CancellationToken cancel)
    {
        try
        {
            await Task.Delay(delay, cancel);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        List<Diagnostic> diagnostics = Check(uri, document);

        lock (checkLock)
        {
            // The document may have changed or been closed in the meantime.
            if (!cancel.IsCancellationRequested)
                Publish(uri, version, diagnostics);
        }
    }

    private List<Diagnostic> Check(DocumentUri uri, Document document)
    {
        try
        {
            return Diagnostics.Create(document);
        }
        catch (Exception e)
        {
            // A bug in the compiler must not stop the server, and outdated errors would mislead.
            logger.LogError(e, "The compiler failed on {Uri}", uri);
            return [];
        }
    }

    private void Publish(DocumentUri uri, int? version, List<Diagnostic> diagnostics)
    {
        server.TextDocument.PublishDiagnostics(new PublishDiagnosticsParams
        {
            Uri = uri,
            Version = version,
            Diagnostics = diagnostics
        });
    }
}
