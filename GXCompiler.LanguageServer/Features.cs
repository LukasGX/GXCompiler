using GXCompiler.GXValidator;
using OmniSharp.Extensions.JsonRpc;
using OmniSharp.Extensions.JsonRpc.Server;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Server;
using LspPosition = OmniSharp.Extensions.LanguageServer.Protocol.Models.Position;

namespace GXCompiler.LanguageServer;

/// <summary>
/// Answers the requests of the editor about open files.
/// Without a variable at the cursor, there is no result.
/// </summary>
public class Features(Documents documents)
{
    private static readonly TextDocumentSelector Selector = TextDocumentSelector.ForLanguage("gxc");

    public void Register(LanguageServerOptions options)
    {
        options.OnHover(
            (request, _) => Task.FromResult(Hover(request)),
            (_, _) => new HoverRegistrationOptions { DocumentSelector = Selector });
        options.OnDefinition(
            (request, _) => Task.FromResult(Definition(request)),
            (_, _) => new DefinitionRegistrationOptions { DocumentSelector = Selector });
        options.OnReferences(
            (request, _) => Task.FromResult(References(request)),
            (_, _) => new ReferenceRegistrationOptions { DocumentSelector = Selector });
        options.OnDocumentHighlight(
            (request, _) => Task.FromResult(Highlights(request)),
            (_, _) => new DocumentHighlightRegistrationOptions { DocumentSelector = Selector });
        options.OnPrepareRename(
            (request, _) => Task.FromResult(PrepareRename(request)),
            (_, _) => new RenameRegistrationOptions { DocumentSelector = Selector, PrepareProvider = true });
        options.OnRename(
            (request, _) => Task.FromResult(Rename(request)),
            (_, _) => new RenameRegistrationOptions { DocumentSelector = Selector, PrepareProvider = true });
        options.OnDocumentSymbol(
            (request, _) => Task.FromResult<SymbolInformationOrDocumentSymbolContainer?>(
                new(GetOutline(request.TextDocument.Uri).Select(SymbolInformationOrDocumentSymbol.Create))),
            (_, _) => new DocumentSymbolRegistrationOptions { DocumentSelector = Selector });
        options.OnCompletion(
            (request, _) => Task.FromResult(new CompletionList(Complete(request))),
            (_, _) => new CompletionRegistrationOptions { DocumentSelector = Selector, TriggerCharacters = new Container<string>("#") });
    }

    private (Document Document, Symbol Variable, Range Name)? Find(DocumentUri uri, LspPosition position)
    {
        if (documents.TryGet(uri, out Document? document) &&
            Variables.Find(document.Result, Convert.FromLsp(position)) is var (variable, name))
            return (document, variable, name);

        return null;
    }

    private List<DocumentSymbol> GetOutline(DocumentUri uri)
    {
        return documents.TryGet(uri, out Document? document) ? Outline.Create(document.Result) : [];
    }

    private List<CompletionItem> Complete(CompletionParams request)
    {
        return documents.TryGet(request.TextDocument.Uri, out Document? document)
            ? Completion.Create(document, Convert.FromLsp(request.Position))
            : [];
    }

    private Hover? Hover(HoverParams request)
    {
        if (Find(request.TextDocument.Uri, request.Position) is not var (_, variable, name))
            return null;

        return new Hover
        {
            Contents = new MarkedStringsOrMarkupContent(new MarkupContent
            {
                Kind = MarkupKind.Markdown,
                Value = Variables.Describe(variable)
            }),
            Range = Convert.ToLsp(name)
        };
    }

    private LocationOrLocationLinks? Definition(DefinitionParams request)
    {
        if (Find(request.TextDocument.Uri, request.Position) is not var (_, variable, _) || Variables.Declaration(variable) is not Range declaration)
            return null;

        return new LocationOrLocationLinks(ToLocation(request.TextDocument.Uri, declaration));
    }

    private LocationContainer? References(ReferenceParams request)
    {
        if (Find(request.TextDocument.Uri, request.Position) is not var (_, variable, _))
            return null;

        IEnumerable<Range> ranges = variable.References;

        if (request.Context.IncludeDeclaration && Variables.Declaration(variable) is Range declaration)
            ranges = ranges.Prepend(declaration);

        return new LocationContainer(ranges.Select(range => ToLocation(request.TextDocument.Uri, range)));
    }

    private DocumentHighlightContainer? Highlights(DocumentHighlightParams request)
    {
        if (Find(request.TextDocument.Uri, request.Position) is not var (_, variable, _))
            return null;

        return new DocumentHighlightContainer(Variables.Names(variable).Select(name => new DocumentHighlight
        {
            Range = Convert.ToLsp(name),
            Kind = DocumentHighlightKind.Text
        }));
    }

    private RangeOrPlaceholderRange? PrepareRename(PrepareRenameParams request)
    {
        if (Find(request.TextDocument.Uri, request.Position) is not var (document, _, name))
            return null;

        return Explain(() =>
        {
            Renaming.CheckIsPossible(document.Result);
            return new RangeOrPlaceholderRange(Convert.ToLsp(name));
        });
    }

    private WorkspaceEdit? Rename(RenameParams request)
    {
        if (Find(request.TextDocument.Uri, request.Position) is not var (document, variable, _))
            return null;

        return Explain(() =>
        {
            List<Edit> edits = Renaming.Rename(document.Source, document.Result, variable, request.NewName);

            return new WorkspaceEdit
            {
                Changes = new Dictionary<DocumentUri, IEnumerable<TextEdit>>
                {
                    [request.TextDocument.Uri] = edits.Select(edit => new TextEdit
                    {
                        Range = Convert.ToLsp(edit.Range),
                        NewText = edit.Text
                    })
                }
            };
        });
    }

    /// <summary>If renaming is refused, the editor shows the reason to the user.</summary>
    private static T Explain<T>(Func<T> rename)
    {
        try
        {
            return rename();
        }
        catch (RenameException e)
        {
            throw new RpcErrorException(ErrorCodes.RequestFailed, null!, e.Message);
        }
    }

    private static Location ToLocation(DocumentUri uri, Range range)
    {
        return new Location { Uri = uri, Range = Convert.ToLsp(range) };
    }
}
