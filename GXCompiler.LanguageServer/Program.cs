using GXCompiler.LanguageServer;
using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Server;
using Server = OmniSharp.Extensions.LanguageServer.Server.LanguageServer;

Stream input = Console.OpenStandardInput();
Stream output = Console.OpenStandardOutput();

// Standard output belongs to the protocol, so nothing else may write to it.
Console.SetOut(Console.Error);

Server server = await Server.From(options => options
    .WithInput(input)
    .WithOutput(output)
    .ConfigureLogging(logging => logging.AddLanguageProtocolLogging().SetMinimumLevel(LogLevel.Warning))
    .WithHandler<DocumentHandler>());

await server.WaitForExit;
