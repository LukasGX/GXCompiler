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
        using Process server = Process.Start(new ProcessStartInfo("dotnet")
        {
            ArgumentList = { Path.Combine(AppContext.BaseDirectory, "GXCompiler.LanguageServer.dll") },
            RedirectStandardInput = true,
            RedirectStandardOutput = true
        })!;

        try
        {
            Stream input = server.StandardInput.BaseStream;
            Stream output = server.StandardOutput.BaseStream;

            await Send(input, "initialize", new { processId = (int?)null, rootUri = (string?)null, capabilities = new { } }, id: 1);
            await ReadUntil(output, m => (int?)m["id"] == 1, cancel.Token);
            await Send(input, "initialized", new { });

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
