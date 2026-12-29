using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace GXCompiler.Tests.Integration;

/// <summary>Starts the real server and talks to it like an editor does.</summary>
public class LanguageServerTests
{
    private const string Uri = "file:///demo.gxc";

    [Fact]
    public async Task Errors_follow_the_open_document()
    {
        using CancellationTokenSource cancel = new(TimeSpan.FromSeconds(30));
        using Process server = Start();

        try
        {
            Stream input = server.StandardInput.BaseStream;
            Stream output = server.StandardOutput.BaseStream;

            await Initialize(input, output, cancel.Token);

            await Send(input, "textDocument/didOpen", new
            {
                textDocument = new { uri = Uri, languageId = "gxc", version = 1, text = "entrypoint() { out x; }" }
            });
            Assert.Equal((1, "Unknown identifier 'x'."), await ReadErrors(output, cancel.Token));

            // Only the last of several quick changes is checked.
            await SendChange(input, 2, "entrypoint() { out y; }");
            await SendChange(input, 3, "entrypoint() { break; }");
            Assert.Equal((3, "Orphaned break statement."), await ReadErrors(output, cancel.Token));

            await SendChange(input, 4, "entrypoint() { }");
            Assert.Equal((4, ""), await ReadErrors(output, cancel.Token));

            // Closing clears the errors, and the waiting check must not bring them back.
            await SendChange(input, 5, "entrypoint() { out z; }");
            await Send(input, "textDocument/didClose", new { textDocument = new { uri = Uri } });
            Assert.Equal((null, ""), await ReadErrors(output, cancel.Token));

            await Send(input, "shutdown", null, id: 2);
            JsonNode last = await ReadUntil(output, m => (int?)m["id"] == 2 || IsErrors(m), cancel.Token);
            Assert.False(IsErrors(last));

            await Send(input, "exit", null);
            await server.WaitForExitAsync(cancel.Token);
            Assert.Equal(0, server.ExitCode);
        }
        finally
        {
            if (!server.HasExited)
                server.Kill(entireProcessTree: true);
        }
    }

    [Fact]
    public async Task Features_answer_for_the_newest_text()
    {
        using CancellationTokenSource cancel = new(TimeSpan.FromSeconds(30));
        using Process server = Start();

        try
        {
            Stream input = server.StandardInput.BaseStream;
            Stream output = server.StandardOutput.BaseStream;
            int id = 1;

            async Task<JsonNode> Ask(string method, object? more = null)
            {
                JsonObject parameters = JsonSerializer.SerializeToNode(more ?? new { })!.AsObject();
                parameters["textDocument"] = new JsonObject { ["uri"] = Uri };
                parameters["position"] = new JsonObject { ["line"] = 1, ["character"] = 4 };

                int current = ++id;
                await Send(input, method, parameters, current);
                return await ReadUntil(output, m => (int?)m["id"] == current, cancel.Token);
            }

            JsonNode capabilities = (await Initialize(input, output, cancel.Token))["result"]!["capabilities"]!;
            Assert.True((bool?)capabilities["renameProvider"]!["prepareProvider"]);

            await Send(input, "textDocument/didOpen", new
            {
                textDocument = new { uri = Uri, languageId = "gxc", version = 1, text = "" }
            });
            // The questions come before the typing pause is over.
            await SendChange(input, 2, "entrypoint() { int n = 1;\nout n; }");

            JsonNode hover = (await Ask("textDocument/hover"))["result"]!;
            Assert.Equal("```gxc\nint n\n```", (string?)hover["contents"]!["value"]);

            JsonNode definition = (await Ask("textDocument/definition"))["result"]!;
            Assert.Equal(["0:19"], Starts(definition is JsonArray ? definition : new JsonArray(definition.DeepClone())));

            object context = new { context = new { includeDeclaration = true } };
            Assert.Equal(["0:19", "1:4"], Starts((await Ask("textDocument/references", context))["result"]!));
            context = new { context = new { includeDeclaration = false } };
            Assert.Equal(["1:4"], Starts((await Ask("textDocument/references", context))["result"]!));
            Assert.Equal(["0:19", "1:4"], Starts((await Ask("textDocument/documentHighlight"))["result"]!));

            JsonNode outline = (await Ask("textDocument/documentSymbol"))["result"]!;
            Assert.Equal("n", (string?)outline[0]!["children"]![0]!["name"]);

            Assert.Equal(4, (int?)(await Ask("textDocument/prepareRename"))["result"]!["start"]!["character"]);
            JsonNode edits = (await Ask("textDocument/rename", new { newName = "sum" }))["result"]!["changes"]![Uri]!;
            Assert.Equal(["0:19", "1:4"], Starts(edits));
            Assert.All(edits.AsArray(), edit => Assert.Equal("sum", (string?)edit!["newText"]));

            JsonNode refused = await Ask("textDocument/rename", new { newName = "while" });
            Assert.Equal("'while' is not a valid variable name.", (string?)refused["error"]!["message"]);

            JsonNode suggestions = (await Ask("textDocument/completion"))["result"]!;
            suggestions = suggestions is JsonArray ? suggestions : suggestions["items"]!;
            Assert.Equal(["n", "true", "false"], suggestions.AsArray().Select(item => (string?)item!["label"]));

            // During a syntax error, only renaming is refused.
            await SendChange(input, 3, "entrypoint() { int n = ;\nout n; }");
            Assert.NotNull((await Ask("textDocument/hover"))["result"]);

            foreach (JsonNode answer in new[]
            {
                await Ask("textDocument/prepareRename"),
                await Ask("textDocument/rename", new { newName = "sum" })
            })
                Assert.Equal("Fix the syntax errors first.", (string?)answer["error"]!["message"]);
        }
        finally
        {
            if (!server.HasExited)
                server.Kill(entireProcessTree: true);
        }
    }

    private static Process Start()
    {
        return Process.Start(new ProcessStartInfo("dotnet")
        {
            ArgumentList = { Path.Combine(AppContext.BaseDirectory, "GXCompiler.LanguageServer.dll") },
            RedirectStandardInput = true,
            RedirectStandardOutput = true
        })!;
    }

    private static async Task<JsonNode> Initialize(Stream input, Stream output, CancellationToken cancel)
    {
        object capabilities = new { textDocument = new { documentSymbol = new { hierarchicalDocumentSymbolSupport = true } } };
        await Send(input, "initialize", new { processId = (int?)null, rootUri = (string?)null, capabilities }, id: 1);
        JsonNode answer = await ReadUntil(output, m => (int?)m["id"] == 1, cancel);
        await Send(input, "initialized", new { });
        return answer;
    }

    /// <summary>Returns the start of every range as "line:character".</summary>
    private static IEnumerable<string> Starts(JsonNode places)
    {
        return places.AsArray().Select(place => place!["range"]!["start"]!).Select(start => $"{start["line"]}:{start["character"]}");
    }

    private static Task SendChange(Stream input, int version, string text)
    {
        return Send(input, "textDocument/didChange", new
        {
            textDocument = new { uri = Uri, version },
            contentChanges = new[] { new { text } }
        });
    }

    private static async Task Send(Stream input, string method, object? parameters, int? id = null)
    {
        JsonObject message = new() { ["jsonrpc"] = "2.0", ["method"] = method };

        if (id is not null)
            message["id"] = id;

        if (parameters is not null)
            message["params"] = JsonSerializer.SerializeToNode(parameters);

        byte[] body = Encoding.UTF8.GetBytes(message.ToJsonString());
        await input.WriteAsync(Encoding.ASCII.GetBytes($"Content-Length: {body.Length}\r\n\r\n"));
        await input.WriteAsync(body);
        await input.FlushAsync();
    }

    private static bool IsErrors(JsonNode message)
    {
        return (string?)message["method"] == "textDocument/publishDiagnostics";
    }

    /// <summary>Returns the document version and the joined messages of the next published errors.</summary>
    private static async Task<(int?, string)> ReadErrors(Stream output, CancellationToken cancel)
    {
        JsonNode parameters = (await ReadUntil(output, IsErrors, cancel))["params"]!;
        IEnumerable<string?> messages = parameters["diagnostics"]!.AsArray().Select(d => (string?)d!["message"]);
        return ((int?)parameters["version"], string.Join("\n", messages));
    }

    private static async Task<JsonNode> ReadUntil(Stream output, Func<JsonNode, bool> matches, CancellationToken cancel)
    {
        while (true)
        {
            JsonNode message = await Read(output, cancel);

            if (matches(message))
                return message;
        }
    }

    private static async Task<JsonNode> Read(Stream output, CancellationToken cancel)
    {
        StringBuilder header = new();
        byte[] single = new byte[1];

        while (!header.ToString().EndsWith("\r\n\r\n"))
        {
            await output.ReadExactlyAsync(single, cancel);
            header.Append((char)single[0]);
        }

        string length = header.ToString().Split("\r\n").First(h => h.StartsWith("Content-Length:"));
        byte[] body = new byte[int.Parse(length["Content-Length:".Length..])];
        await output.ReadExactlyAsync(body, cancel);
        return JsonNode.Parse(body)!;
    }
}
